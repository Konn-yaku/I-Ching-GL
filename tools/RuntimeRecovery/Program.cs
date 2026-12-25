using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;

internal static class Program
{
    private static readonly int[] ProbeTokens =
    [
        0x0600021C, // ActionRangeHook.Dispose
        0x0600021D, // ActionRangeHook.ActionRangeDetour
        0x0600021E, // ActionRangeHook..cctor
        0x0600021F, // ActionRangeHook..ctor
        0x0600022E, // CastHook.Dispose
        0x0600022F, // CastHook.GetAdjustedCastTimeDetour
        0x06000230, // CastHook.CastInfoUpdateTotalDetour
        0x06001CC5, // runtime string helper
        0x06001CC6, // runtime string helper
        0x06001CC7, // runtime native-delegate helper
        0x06001CC8, // runtime memory initializer
    ];

    private static int Main(string[] args)
    {
        if (args.Length is not (2 or 3))
        {
            Console.Error.WriteLine("Usage: RuntimeRecovery <assembly-copy> <output-directory> [dependency-directory]");
            return 2;
        }

        string input = Path.GetFullPath(args[0]);
        string output = Path.GetFullPath(args[1]);
        string? dependencyDirectory = args.Length == 3 ? Path.GetFullPath(args[2]) : null;
        if (dependencyDirectory is not null && !Directory.Exists(dependencyDirectory))
        {
            Console.Error.WriteLine("Dependency directory not found: " + dependencyDirectory);
            return 2;
        }
        Directory.CreateDirectory(output);
        if (!File.Exists(input))
        {
            Console.Error.WriteLine("Input not found: " + input);
            return 2;
        }

        byte[] originalFile = File.ReadAllBytes(input);
        Console.WriteLine("Input: " + input);
        Console.WriteLine("Bytes: " + originalFile.Length);

        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            foreach (string directory in new[] { dependencyDirectory, Path.GetDirectoryName(input) })
            {
                if (directory is null || name.Name is null)
                {
                    continue;
                }
                string candidate = Path.Combine(directory, name.Name + ".dll");
                if (File.Exists(candidate))
                {
                    try
                    {
                        Assembly resolved = context.LoadFromAssemblyPath(candidate);
                        Console.WriteLine("Resolved dependency: " + name.Name + " -> " + candidate);
                        return resolved;
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine("Dependency candidate failed: " + candidate + " | " + ex.Message);
                    }
                }
            }
            Console.Error.WriteLine("Could not resolve dependency: " + name.FullName);
            return null;
        };

        Assembly assembly;
        try
        {
            assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(input);
            Console.WriteLine("Loaded: " + assembly.FullName);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Load failed: " + ex);
            return 3;
        }

        Module module = assembly.ManifestModule;
        IntPtr baseAddress = Marshal.GetHINSTANCE(module);
        int sizeOfImage = Marshal.ReadInt32(baseAddress, 0x3c);
        sizeOfImage = Marshal.ReadInt32(baseAddress, sizeOfImage + 24 + 56);
        Console.WriteLine("Image base: 0x" + baseAddress.ToInt64().ToString("X"));
        Console.WriteLine("Size of image: 0x" + sizeOfImage.ToString("X"));

        var sections = ParseSections(originalFile);
        byte[] before = SnapshotImage(baseAddress, sizeOfImage, sections);
        File.WriteAllBytes(Path.Combine(output, "before.mem"), before);

        Exception? initError = null;
        try
        {
            RuntimeHelpers.RunModuleConstructor(module.ModuleHandle);
            Console.WriteLine("RunModuleConstructor succeeded.");
        }
        catch (Exception ex)
        {
            initError = ex;
            Console.Error.WriteLine("RunModuleConstructor failed: " + ex);
        }

        byte[] after = SnapshotImage(baseAddress, sizeOfImage, sections);
        File.WriteAllBytes(Path.Combine(output, "after.mem"), after);

        int changed = 0;
        var changedRanges = new List<(int Start, int Length)>();
        int rangeStart = -1;
        for (int i = 0; i <= after.Length; i++)
        {
            bool differs = i < after.Length && before[i] != after[i];
            if (differs)
            {
                changed++;
                if (rangeStart < 0)
                {
                    rangeStart = i;
                }
            }
            else if (rangeStart >= 0)
            {
                changedRanges.Add((rangeStart, i - rangeStart));
                rangeStart = -1;
            }
        }
        Console.WriteLine("Changed bytes in mapped image: " + changed);
        Console.WriteLine("Changed ranges: " + changedRanges.Count);

        string patchedPath = Path.Combine(output, "I-Ching-GL.recovered.dll");
        byte[] patchedFile = (byte[])originalFile.Clone();
        int applied = 0;
        var unmappedRanges = new List<(int Start, int Length)>();
        foreach ((int start, int length) in changedRanges)
        {
            (int rva, int rawOffset, int rawSize)? destination = null;
            foreach (Section section in sections)
            {
                if (start >= section.VirtualAddress &&
                    start + length <= section.VirtualAddress + section.VirtualSize)
                {
                    destination = (section.VirtualAddress, section.PointerToRawData, section.SizeOfRawData);
                    break;
                }
            }

            if (destination is null || start + length - destination.Value.rva > destination.Value.rawSize)
            {
                unmappedRanges.Add((start, length));
                continue;
            }

            int fileOffset = destination.Value.rawOffset + (start - destination.Value.rva);
            Buffer.BlockCopy(after, start, patchedFile, fileOffset, length);
            applied += length;
        }

        File.WriteAllBytes(patchedPath, patchedFile);
        Console.WriteLine("Applied bytes to PE file: " + applied);
        Console.WriteLine("Unmapped/runtime-only changed ranges: " + unmappedRanges.Count);
        Console.WriteLine("Patched output: " + patchedPath);

        var report = new StringBuilder();
        report.AppendLine("Input: " + input);
        report.AppendLine("Output: " + patchedPath);
        report.AppendLine("ImageBase: 0x" + baseAddress.ToInt64().ToString("X"));
        report.AppendLine("SizeOfImage: 0x" + sizeOfImage.ToString("X"));
        report.AppendLine("InitSucceeded: " + (initError is null));
        report.AppendLine("ChangedBytes: " + changed);
        report.AppendLine("ChangedRanges: " + changedRanges.Count);
        report.AppendLine("AppliedBytes: " + applied);
        report.AppendLine("UnmappedChangedRanges: " + unmappedRanges.Count);
        if (initError is not null)
        {
            report.AppendLine(initError.ToString());
        }
        report.AppendLine("Changed ranges (start, length):");
        foreach ((int start, int length) in changedRanges.Take(500))
        {
            report.AppendLine("  0x" + start.ToString("X") + ", " + length);
        }
        File.WriteAllText(Path.Combine(output, "recovery-report.txt"), report.ToString());

        if (initError is null)
        {
            Console.WriteLine("Probing method bodies through reflection:");
            foreach (int token in ProbeTokens)
            {
                try
                {
                    MethodBase method = module.ResolveMethod(token)!;
                    MethodBody? body = method.GetMethodBody();
                    byte[]? bytes = body?.GetILAsByteArray();
                    Console.WriteLine(
                        "  0x" + token.ToString("X8") + " " + method.DeclaringType?.FullName + "::" + method.Name +
                        " IL=" + (bytes?.Length.ToString() ?? "null") +
                        (bytes is null || bytes.Length == 0 ? "" : " head=" + Convert.ToHexString(bytes.AsSpan(0, Math.Min(bytes.Length, 16)))));
                    if (bytes is not null)
                    {
                        Directory.CreateDirectory(Path.Combine(output, "bodies"));
                        File.WriteAllBytes(Path.Combine(output, "bodies", token.ToString("X8") + ".il"), bytes);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  0x" + token.ToString("X8") + " probe failed: " + ex.GetType().Name + ": " + ex.Message);
                }
            }

            ProbeConfigurationGetters(assembly, module, output);
            ProbeConfigStringHelpers(assembly, module, configType: null, output);
            ProbeNoArgStringHelpers(assembly, module, output);
            ProbeBoolConfigHelpers(assembly, module, output);
            ProbeNetReHelpers(assembly, module, output);
            ProbeProxyObjectArrays(assembly, output);
        }

        return initError is null ? 0 : 4;
    }

    private static unsafe byte[] SnapshotImage(IntPtr baseAddress, int size, List<Section> sections)
    {
        byte[] result = new byte[size];
        fixed (byte* buffer = result)
        {
            foreach (Section section in sections)
            {
                if (section.VirtualSize <= 0)
                {
                    continue;
                }
                nuint read = 0;
                void* destination = buffer + section.VirtualAddress;
                void* source = (byte*)baseAddress + section.VirtualAddress;
                if (!ReadProcessMemory(new IntPtr(-1), source, destination, (nuint)section.VirtualSize, out read))
                {
                    int error = Marshal.GetLastWin32Error();
                    throw new InvalidOperationException(
                        "ReadProcessMemory failed for section " + section.Name + ": " + error);
                }
                if (read != (nuint)section.VirtualSize)
                {
                    throw new InvalidOperationException(
                        "ReadProcessMemory read " + read + " of " + section.VirtualSize +
                        " for section " + section.Name);
                }
            }
        }
        return result;
    }

    private sealed record Section(
        string Name,
        int VirtualAddress,
        int VirtualSize,
        int PointerToRawData,
        int SizeOfRawData);

    private static List<Section> ParseSections(byte[] data)
    {
        int peOffset = BitConverter.ToInt32(data, 0x3c);
        int sectionCount = BitConverter.ToUInt16(data, peOffset + 6);
        int optionalHeaderSize = BitConverter.ToUInt16(data, peOffset + 20);
        int sectionStart = peOffset + 24 + optionalHeaderSize;
        var result = new List<Section>();
        for (int i = 0; i < sectionCount; i++)
        {
            int offset = sectionStart + i * 40;
            string name = Encoding.ASCII.GetString(data, offset, 8).TrimEnd('\0');
            int virtualSize = BitConverter.ToInt32(data, offset + 8);
            int virtualAddress = BitConverter.ToInt32(data, offset + 12);
            int rawSize = BitConverter.ToInt32(data, offset + 16);
            int rawOffset = BitConverter.ToInt32(data, offset + 20);
            result.Add(new Section(name, virtualAddress, virtualSize, rawOffset, rawSize));
        }
        return result;
    }

    private static void ProbeConfigurationGetters(Assembly assembly, Module module, string output)
    {
        Type? configType = assembly.GetType("SamplePlugin.Configuration");
        if (configType is null)
        {
            Console.Error.WriteLine("Configuration type not found for getter mapping.");
            return;
        }

        object? config;
        try
        {
            config = Activator.CreateInstance(configType, nonPublic: true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Configuration constructor failed: " + ex.GetType().Name + ": " + ex.Message);
            config = FormatterServices.GetUninitializedObject(configType);
        }
        if (config is null)
        {
            return;
        }

        var floatProperties = configType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(float) && p.CanWrite)
            .ToArray();
        for (int i = 0; i < floatProperties.Length; i++)
        {
            try
            {
                floatProperties[i].SetValue(config, 1000f + i);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Could not set " + floatProperties[i].Name + ": " + ex.Message);
            }
        }

        Console.WriteLine("Configuration float getter probe:");
        var lines = new List<string> { "Float property probes:" };
        var signatureLines = new List<string> { "Configuration string fields:" };
        foreach (FieldInfo field in configType
                     .GetFields(BindingFlags.Public | BindingFlags.Instance)
                     .Where(f => f.FieldType == typeof(string)))
        {
            try
            {
                signatureLines.Add("  " + field.Name + " = " + field.GetValue(config));
            }
            catch (Exception ex)
            {
                signatureLines.Add("  " + field.Name + " = <error: " + ex.Message + ">");
            }
        }
        File.WriteAllLines(Path.Combine(output, "config-string-fields.txt"), signatureLines);
        Console.WriteLine("Configuration string fields:");
        foreach (string line in signatureLines.Skip(1))
        {
            Console.WriteLine(line);
        }
        foreach (int token in new[] { 0x06000FCB, 0x06001010 })
        {
            try
            {
                MethodBase method = module.ResolveMethod(token)!;
                object? value = method.Invoke(null, [config]);
                string? property = floatProperties
                    .Select((p, i) => (p.Name, Value: 1000f + i))
                    .Where(x => Equals(value, x.Value))
                    .Select(x => x.Name)
                    .FirstOrDefault();
                string line = "  0x" + token.ToString("X8") + " -> " + value + " => " +
                              (property ?? "(no matching float property)");
                Console.WriteLine(line);
                lines.Add(line);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Getter probe 0x" + token.ToString("X8") + " failed: " + ex);
            }
        }
        lines.Add("Testable float properties and marker values:");
        for (int i = 0; i < floatProperties.Length; i++)
        {
            lines.Add("  [0x" + (1000 + i).ToString("X") + "] " + floatProperties[i].Name);
        }
        File.WriteAllLines(Path.Combine(output, "config-getter-probe.txt"), lines);
    }

    private static void ProbeConfigStringHelpers(Assembly assembly, Module module, Type? configType, string output)
    {
        configType ??= assembly.GetType("SamplePlugin.Configuration");
        if (configType is null)
        {
            return;
        }

        object config = FormatterServices.GetUninitializedObject(configType);
        var stringProperties = configType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string) && p.CanWrite)
            .ToArray();
        for (int i = 0; i < stringProperties.Length; i++)
        {
            stringProperties[i].SetValue(config, "PROBE_VALUE_" + i + "_" + stringProperties[i].Name);
        }

        var lines = new List<string> { "String config helper probes:" };
        try
        {
            MethodBase getter = module.ResolveMethod(0x060014E1)!;
            object? value = getter.Invoke(null, [config]);
            int index = stringProperties
                .Select((p, i) => (p.Name, Marker: "PROBE_VALUE_" + i + "_" + p.Name))
                .Where(x => Equals(value, x.Marker))
                .Select(x => Array.FindIndex(stringProperties, p => p.Name == x.Name))
                .DefaultIfEmpty(-1)
                .First();
            lines.Add("  0x060014E1 -> " + (index >= 0 ? stringProperties[index].Name : "(no match) " + value));
        }
        catch (Exception ex)
        {
            lines.Add("  0x060014E1 failed: " + ex.GetType().Name + ": " + ex.Message);
        }

        try
        {
            MethodBase setter = module.ResolveMethod(0x06001853)!;
            setter.Invoke(null, [config, "MESSAGE_PROBE_12345"]);
            foreach (PropertyInfo property in stringProperties)
            {
                if (Equals(property.GetValue(config), "MESSAGE_PROBE_12345"))
                {
                    lines.Add("  0x06001853 sets string property " + property.Name);
                }
            }
        }
        catch (Exception ex)
        {
            lines.Add("  0x06001853 failed: " + ex.GetType().Name + ": " + ex.Message);
        }
        File.WriteAllLines(Path.Combine(output, "config-string-helper-probe.txt"), lines);
        Console.WriteLine("Configuration string helper probe:");
        foreach (string line in lines.Skip(1))
        {
            Console.WriteLine(line);
        }
    }

    private static void ProbeNoArgStringHelpers(Assembly assembly, Module module, string output)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public |
                                   BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var results = new List<string>();
        int invoked = 0;
        int failures = 0;
        try
        {
            foreach (Type type in assembly.GetTypes())
            {
                if (!typeof(Delegate).IsAssignableFrom(type))
                {
                    continue;
                }
                foreach (MethodInfo method in type.GetMethods(flags))
                {
                    if (method.ReturnType != typeof(string) || method.GetParameters().Length != 0)
                    {
                        continue;
                    }
                    try
                    {
                        invoked++;
                        string? value = (string?)method.Invoke(null, null);
                        int token = method.MetadataToken;
                        results.Add("0x" + token.ToString("X8") + "\t" + value?.Replace("\r", "\\r").Replace("\n", "\\n"));
                    }
                    catch
                    {
                        failures++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("No-arg string helper scan failed: " + ex);
        }
        File.WriteAllLines(Path.Combine(output, "string-helpers.tsv"), results);
        Console.WriteLine("No-arg string helpers: invoked=" + invoked + " failures=" + failures + " results=" + results.Count);

        try
        {
            MethodBase skipRowsHelper = module.ResolveMethod(0x0600184D)!;
            uint[]? skipRows = skipRowsHelper.Invoke(null, null) as uint[];
            string skipRowsLine = skipRows is null
                ? "SkipRowIds: <null>"
                : "SkipRowIds: " + string.Join(", ", skipRows);
            File.WriteAllText(Path.Combine(output, "skip-rowids.txt"), skipRowsLine);
            Console.WriteLine(skipRowsLine);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("SkipRowIds probe failed: " + ex);
        }

        foreach (string row in results)
        {
            string value = row.Split('\t', 2).ElementAtOrDefault(1) ?? "";
            if (value.Contains("移动") || value.Contains("读条") || value.Contains("距离") ||
                value.Contains("技能") || value.Contains("角色") || value.Contains("攻击"))
            {
                Console.WriteLine("  " + row);
            }
        }
    }

    private static void ProbeBoolConfigHelpers(Assembly assembly, Module module, string output)
    {
        Type? configType = assembly.GetType("SamplePlugin.Configuration");
        if (configType is null)
        {
            return;
        }

        var boolProperties = configType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(bool) && p.CanWrite)
            .ToArray();
        var lines = new List<string> { "Bool config helper probes:" };

        foreach (int token in new[] { 0x06000863, 0x060007C4 })
        {
            try
            {
                MethodBase getter = module.ResolveMethod(token)!;
                object config = FormatterServices.GetUninitializedObject(configType);
                var matches = new List<string>();
                foreach (PropertyInfo property in boolProperties)
                {
                    property.SetValue(config, true);
                    object? value = getter.Invoke(null, [config]);
                    if (Equals(value, true))
                    {
                        matches.Add(property.Name);
                    }
                    property.SetValue(config, false);
                }
                lines.Add("  0x" + token.ToString("X8") + " reads: " + string.Join(", ", matches));
            }
            catch (Exception ex)
            {
                lines.Add("  0x" + token.ToString("X8") + " failed: " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        foreach (int token in new[] { 0x06000857, 0x060007B8 })
        {
            try
            {
                MethodBase setter = module.ResolveMethod(token)!;
                object config = FormatterServices.GetUninitializedObject(configType);
                setter.Invoke(null, [config, true]);
                var matches = boolProperties
                    .Where(p => Equals(p.GetValue(config), true))
                    .Select(p => p.Name)
                    .ToArray();
                lines.Add("  0x" + token.ToString("X8") + " writes: " + string.Join(", ", matches));
            }
            catch (Exception ex)
            {
                lines.Add("  0x" + token.ToString("X8") + " failed: " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        File.WriteAllLines(Path.Combine(output, "config-bool-helper-probe.txt"), lines);
        Console.WriteLine("Configuration bool helper probe:");
        foreach (string line in lines.Skip(1))
        {
            Console.WriteLine(line);
        }
    }

    private static void ProbeNetReHelpers(Assembly assembly, Module module, string output)
    {
        var lines = new List<string> { "NetRe helper probes:" };

        Type? netReType = assembly.GetType("SamplePlugin.Hook.NetRe");
        if (netReType is not null)
        {
            var uintFields = netReType
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.FieldType == typeof(uint))
                .ToArray();
            foreach (int token in new[] { 0x06001C25, 0x06001C2B })
            {
                try
                {
                    MethodBase getter = module.ResolveMethod(token)!;
                    object instance = FormatterServices.GetUninitializedObject(netReType);
                    for (int i = 0; i < uintFields.Length; i++)
                    {
                        uintFields[i].SetValue(instance, 5000u + (uint)i);
                    }
                    object? value = getter.Invoke(null, [instance]);
                    string? field = uintFields
                        .Select((f, i) => (f.Name, Value: 5000u + (uint)i))
                        .Where(x => Equals(value, x.Value))
                        .Select(x => x.Name)
                        .FirstOrDefault();
                    lines.Add("  0x" + token.ToString("X8") + " -> " + value + " => " + (field ?? "(no match)"));
                }
                catch (Exception ex)
                {
                    lines.Add("  0x" + token.ToString("X8") + " failed: " + ex.GetType().Name + ": " + ex.Message +
                              " | inner: " + (ex.InnerException?.GetType().Name ?? "-") + ": " +
                              (ex.InnerException?.Message ?? "-"));
                }
            }
        }

        Type? saveType = assembly.GetType("SamplePlugin.ConfigurationToSave");
        if (saveType is not null)
        {
            var floatProperties = saveType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(float) && p.CanWrite)
                .ToArray();
            try
            {
                MethodBase getter = module.ResolveMethod(0x06000FB0)!;
                object instance = FormatterServices.GetUninitializedObject(saveType);
                for (int i = 0; i < floatProperties.Length; i++)
                {
                    floatProperties[i].SetValue(instance, 2000f + i);
                }
                object? value = getter.Invoke(null, [instance]);
                string? property = floatProperties
                    .Select((p, i) => (p.Name, Value: 2000f + i))
                    .Where(x => Equals(value, x.Value))
                    .Select(x => x.Name)
                    .FirstOrDefault();
                lines.Add("  0x06000FB0 -> " + value + " => " + (property ?? "(no match)"));
            }
            catch (Exception ex)
            {
                lines.Add("  0x06000FB0 failed: " + ex.GetType().Name + ": " + ex.Message);
            }
            try
            {
                MethodBase setter = module.ResolveMethod(0x06001C4F)!;
                object instance = FormatterServices.GetUninitializedObject(
                    assembly.GetType("SamplePlugin.Configuration")!);
                setter.Invoke(null, [instance, 4242f]);
                var changed = assembly.GetType("SamplePlugin.Configuration")!
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.PropertyType == typeof(float) && Equals(p.GetValue(instance), 4242f))
                    .Select(p => p.Name)
                    .ToArray();
                lines.Add("  0x06001C4F sets: " + string.Join(", ", changed));
            }
            catch (Exception ex)
            {
                lines.Add("  0x06001C4F failed: " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        File.WriteAllLines(Path.Combine(output, "netre-helper-probe.txt"), lines);
        Console.WriteLine("NetRe helper probe:");
        foreach (string line in lines.Skip(1))
        {
            Console.WriteLine(line);
        }
    }

    private static void ProbeProxyObjectArrays(Assembly assembly, string output)
    {
        var lines = new List<string> { "Proxy object-array probes (indices 1814 and 1816):" };
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public |
                                   BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        try
        {
            foreach (Type type in assembly.GetTypes())
            {
                foreach (FieldInfo field in type.GetFields(flags))
                {
                    if (field.FieldType != typeof(object[]))
                    {
                        continue;
                    }
                    try
                    {
                        if (field.GetValue(null) is not object?[] array || array.Length <= 1816)
                        {
                            continue;
                        }
                        string? target1814 = (array[1814] as Delegate)?.Method.ToString();
                        string? target1816 = (array[1816] as Delegate)?.Method.ToString();
                        if (target1814 is not null || target1816 is not null)
                        {
                            lines.Add("  field " + type.FullName + "::" + field.Name + " length=" + array.Length);
                            lines.Add("    [1814] = " + (target1814 ?? array[1814]?.GetType().FullName ?? "null"));
                            lines.Add("    [1816] = " + (target1816 ?? array[1816]?.GetType().FullName ?? "null"));
                            Type? netReType = assembly.GetType("SamplePlugin.Hook.NetRe");
                            if (netReType is not null && array[1814] is Delegate d1814 && array[1816] is Delegate d1816)
                            {
                                var uintFields = netReType
                                    .GetFields(BindingFlags.Public | BindingFlags.Instance)
                                    .Where(f => f.FieldType == typeof(uint))
                                    .ToArray();
                                object probeNetRe = FormatterServices.GetUninitializedObject(netReType);
                                for (int i = 0; i < uintFields.Length; i++)
                                {
                                    uintFields[i].SetValue(probeNetRe, 5000u + (uint)i);
                                }
                                foreach ((string index, Delegate callback) in new[] { ("1814", d1814), ("1816", d1816) })
                                {
                                    try
                                    {
                                        object? result = callback.DynamicInvoke(probeNetRe);
                                        string? fieldName = uintFields
                                            .Select((f, i) => (f.Name, Value: 5000u + (uint)i))
                                            .Where(x => Equals(result, x.Value))
                                            .Select(x => x.Name)
                                            .FirstOrDefault();
                                        lines.Add("    [" + index + "] direct invoke -> " + result + " => " +
                                                  (fieldName ?? "(no match)"));
                                    }
                                    catch (Exception ex)
                                    {
                                        lines.Add("    [" + index + "] direct invoke failed: " + ex.GetType().Name +
                                                  ": " + ex.Message + " | inner: " +
                                                  (ex.InnerException?.GetType().Name ?? "-") + ": " +
                                                  (ex.InnerException?.Message ?? "-"));
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Type initializers for unrelated helper types may need the actual game process.
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lines.Add("  scan failed: " + ex.GetType().Name + ": " + ex.Message);
        }
        File.WriteAllLines(Path.Combine(output, "proxy-object-array-probe.txt"), lines);
        Console.WriteLine("Proxy object-array probe:");
        foreach (string line in lines.Skip(1))
        {
            Console.WriteLine(line);
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern unsafe bool ReadProcessMemory(
        IntPtr process,
        void* baseAddress,
        void* buffer,
        nuint size,
        out nuint bytesRead);
}
