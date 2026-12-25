param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot ".."))
$project = Join-Path $root "src\IChingGL.Fix\IChingGL.Fix.csproj"
$release = Join-Path $root "src\IChingGL.Fix\bin\$Configuration"
$distRoot = [IO.Path]::GetFullPath((Join-Path $root "dist"))
$output = [IO.Path]::GetFullPath((Join-Path $distRoot "I-Ching-GL-Fix"))

$null = dotnet build $project -c $Configuration --nologo
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build failed with exit code $LASTEXITCODE"
}

$dll = Join-Path $release "I-Ching-GL-Fix.dll"
$manifest = Join-Path $release "I-Ching-GL-Fix.json"
$deps = Join-Path $release "I-Ching-GL-Fix.deps.json"
foreach ($file in @($dll, $manifest, $deps)) {
    if (-not (Test-Path -LiteralPath $file)) {
        throw "Missing build output: $file"
    }
}

$manifestObject = [IO.File]::ReadAllText($manifest, [Text.Encoding]::UTF8) | ConvertFrom-Json
if ($manifestObject.InternalName -ne "I-Ching-GL-Fix") {
    throw "Unexpected InternalName: $($manifestObject.InternalName)"
}
if ($manifestObject.AssemblyVersion -ne "0.1.3.0") {
    throw "Unexpected AssemblyVersion: $($manifestObject.AssemblyVersion)"
}

if (-not $output.StartsWith($distRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to clean an output directory outside dist/: $output"
}
if (Test-Path -LiteralPath $output) {
    Remove-Item -LiteralPath $output -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $output | Out-Null

Copy-Item -LiteralPath $dll -Destination $output
Copy-Item -LiteralPath $manifest -Destination $output
Copy-Item -LiteralPath $deps -Destination $output
Copy-Item -LiteralPath (Join-Path $root "packaging\I-Ching-GL-Fix.README.txt") -Destination (Join-Path $output "README.txt")
Copy-Item -LiteralPath (Join-Path $root "LICENSE") -Destination (Join-Path $output "LICENSE.txt")

$version = $manifestObject.AssemblyVersion
$zip = Join-Path $distRoot "I-Ching-GL-Fix-$version.zip"
Get-ChildItem -LiteralPath $distRoot -File -Filter "I-Ching-GL-Fix-*.zip" -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName -Force
}
if (Test-Path -LiteralPath $zip) {
    Remove-Item -LiteralPath $zip -Force
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($output, $zip)

$files = Get-ChildItem -LiteralPath $output -File | Sort-Object Name
$hashLines = foreach ($file in $files) {
    $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $($file.Name)"
}
$hashLines | Set-Content -LiteralPath (Join-Path $output "SHA256SUMS.txt") -Encoding ASCII

Write-Output "Packaged $output"
Write-Output "Archive: $zip"
Get-ChildItem -LiteralPath $output -File | Select-Object Length, Name | Format-Table -AutoSize
