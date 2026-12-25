using System;
using System.Runtime.CompilerServices;
using Dalamud;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Application.Network;
using FFXIVClientStructs.FFXIV.Client.Network;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using SamplePlugin.Helpers;

namespace SamplePlugin.Hook;

public class NetRe : IDisposable
{
	private unsafe delegate bool SendPacketInternalDelegate(ZoneClient* module, nint packet, uint a3, uint a4, bool priority);

	private unsafe delegate bool SendPacketDelegate(NetworkModuleProxy* module, byte* packet, uint a3, uint a4);

	public unsafe delegate void PreSendPacketDelegate(ref bool isPrevented, int opcode, ref byte* packet, ref ushort priority);

	public unsafe delegate void PostSendPacketDelegate(int opcode, byte* packet, ushort priority);

	public interface IGamePacket
	{
		string Log();

		void Send();
	}

	private Configuration _configuration;

	private ConfigurationToSave _configurationToSave;

	private static readonly CompSig SendPacketInternalSig;

	private static Hook<SendPacketInternalDelegate>? SendPacketInternalHook;

	private static readonly SendPacketDelegate? SendPacket;

	public uint UpdatePositionInstance;

	public uint UpdatePositionHandler;

	public unsafe NetRe(Configuration configuration, ConfigurationToSave configurationtosave)
	{
		nuint[] array2 = default;
		uint num66 = default;
		while (true)
		{
			int num = 1375713748;
			nuint num2 = 0u;
			if (1998894315 << (-1534665438 << num) == 0)
			{
				continue;
			}
			while (true)
			{
				num = 427477100;
				if (-1321505619 >= num)
				{
					break;
				}
				nuint num3 = num2;
				num <<= 22;
				bool flag = num3 == (nuint)(num ^ 0x1B000001);
				num ^= 0x26AFBD43;
				if (flag)
				{
					num <<= 12;
					int num4 = num + 69980160;
					num >>= 19;
					nint num5 = num4;
					num %= 229463110;
					while (true)
					{
						num = 1210372785;
						if (num == -1766833710)
						{
							break;
						}
						nint num6 = num5;
						num *= -374571474;
						int num7 = num - -1103300150;
						num = -651539080 / num;
						bool flag2 = num6 == num7;
						num >>= 30;
						if (flag2)
						{
							if (1036402333 < num)
							{
								goto end_IL_0035;
							}
							nuint[] array = array2;
							num *= 689777505;
							int num8 = num - -2;
							num = -1445291595 << num;
							int num9 = num - -1445291599;
							num = 0x13447324 | num;
							((int[])(object)array)[num8] = num9;
							int num10 = num ^ -1143014480;
							num &= 0x68C00FED;
							num5 = num10;
							num += 1016664683;
						}
						num = 1504818118;
						nint num11 = num5;
						int num12 = num + -1504818113;
						num ^= -1433743432;
						if (num11 == num12)
						{
							num |= 0x59E06128;
							nuint[] array3 = array2;
							num = 1205883590 >> num;
							int num13 = num - -2;
							num = 89098280 * num;
							((int[])(object)array3)[num13] = num + -1980673547;
							num <<= 9;
							int num14 = num - -1626320902;
							num = -1583589709 + num;
							num5 = num14;
							num = -697231855 & num;
						}
						num = 1045804965;
						if (454525970 >= num)
						{
							goto end_IL_0035;
						}
						nint num15 = num5;
						int num16 = num - 1045804958;
						num = 431132200 << num;
						bool flag3 = num15 == num16;
						num = 1643927175 - num;
						if (flag3)
						{
							num = -286929747 >> num;
							if (907990521 < num)
							{
								goto end_IL_0035;
							}
							nuint[] array4 = array2;
							num = -1999710205 - num;
							int num17 = num - -1997468571;
							num -= -393583778;
							int num18 = num - -1603884791;
							num = -1270699435 | num;
							((int[])(object)array4)[num17] = num18;
							num >>= 31;
							int num19 = num + 9;
							num = -880343920 & num;
							num5 = num19;
							num /= -1963118873;
						}
						num = -892878946;
						nint num20 = num5;
						num = -1508030787 * num;
						int num21 = num + -2093198236;
						num = 1609204636 << num;
						bool flag4 = num20 == num21;
						num = -1431316153 % num;
						if (flag4)
						{
							num = -480081059 ^ num;
							if ((0x3D60B71D ^ num) == 0)
							{
								goto end_IL_0035;
							}
							nuint[] array5 = array2;
							num <<= 12;
							int num22 = num ^ 0xDB1A008;
							num = 116731505 >> num;
							int num23 = num ^ -1927152750;
							num = 508600741 % num;
							((int[])(object)array5)[num22] = num23;
							num /= 541624759;
							int num24 = num ^ 0xB;
							num /= -1834436374;
							num5 = num24;
							num ^= -1944959943;
						}
						num = 902439057;
						if ((0x5A77D6BD ^ num) == 0)
						{
							goto end_IL_0035;
						}
						nint num25 = num5;
						num ^= 0x50E294A6;
						int num26 = num + -1697166388;
						num >>= 25;
						bool flag5 = num25 == num26;
						num = -2129054256 | num;
						if (flag5)
						{
							num = 2032450853 + num;
							nuint[] array6 = array2;
							num = -1222662425 & num;
							int num27 = num ^ -1306680826;
							num *= -2073611078;
							int num28 = num - -1277805869;
							num ^= -1434438956;
							((int[])(object)array6)[num27] = num28;
							num = -1112474606 % num;
							num5 = num - -1112474610;
							num *= -1043498944;
						}
						num = -259630112;
						if (-1663334135 == num)
						{
							goto end_IL_0035;
						}
						nint num29 = num5;
						num %= 689674914;
						int num30 = num + 259630113;
						num += 180038562;
						bool flag6 = num29 == num30;
						num *= -558980566;
						if (flag6)
						{
							num = 1814350123 % num;
							int num31 = num + -1814350112;
							num = -950224765 ^ num;
							array2 = (nuint[])(object)new int[num31];
							num = -647473504 ^ num;
							num5 = num ^ 0x7210270A;
							num ^= -1866188838;
						}
						num = 270758410;
						if ((num ^ 0x2330269C) == 0)
						{
							break;
						}
						nint num32 = num5;
						int num33 = num + -270758401;
						num = 628057784 - num;
						if (num32 == num33)
						{
							num = -182376166 >> num;
							nuint[] array7 = array2;
							int num34 = num - -11139;
							num |= 0x22B01739;
							int num35 = num ^ -10312;
							num = -566604090 << num;
							((int[])(object)array7)[num34] = num35;
							int num36 = num ^ -1073741814;
							num = 164533006 + num;
							num5 = num36;
						}
						num = 62689741;
						if ((num & 0x5B5F95C2) == 0)
						{
							goto end_IL_0035;
						}
						nint num37 = num5;
						num ^= 0x6FD87B3B;
						int num38 = num + -1818553072;
						num = 769597237 >> num;
						bool flag7 = num37 == num38;
						num = -979567831 % num;
						if (flag7)
						{
							num /= 846652884;
							if (-1235491785 * num != 0)
							{
								goto end_IL_0035;
							}
							nuint[] array8 = array2;
							int num39 = num - -4;
							int num40 = num ^ 0x14DDCC7A;
							num = -1314015979 ^ num;
							((int[])(object)array8)[num39] = num40;
							num = 1591954877 >> num;
							int num41 = num - 752;
							num |= 0x4EBCEF03;
							num5 = num41;
						}
						num = -1945386154;
						nint num42 = num5;
						num = 877409084 << num;
						int num43 = num + 822083592;
						num = -46378743 >> num;
						bool flag8 = num42 == num43;
						num = 0x5856B9AD ^ num;
						if (flag8)
						{
							nuint[] array9 = array2;
							int num44 = num - -1519720290;
							num |= -1028656579;
							((int[])(object)array9)[num44] = num ^ 0x1F4E9F87;
							int num45 = num ^ -403703116;
							num = 347651740 * num;
							num5 = num45;
						}
						num = 2071507285;
						if (num == 625336395)
						{
							goto end_IL_0035;
						}
						nint num46 = num5;
						int num47 = num ^ 0x7B78B15E;
						num = -1457777964 - num;
						if (num46 == num47)
						{
							if (-256961069 >= num)
							{
								goto end_IL_0035;
							}
							nuint[] array10 = array2;
							num ^= -278113616;
							int num48 = num ^ -1026608186;
							num |= -1957802692;
							int num49 = num - -2116066249;
							num >>= 5;
							((int[])(object)array10)[num48] = num49;
							num = 2033596609 >> num;
							int num50 = num - -12;
							num ^= -341706566;
							num5 = num50;
						}
						num = -1284798275;
						if ((0x31C0B0CD ^ num) == 0)
						{
							goto end_IL_0035;
						}
						nint num51 = num5;
						num /= -668202983;
						int num52 = num + -1;
						num = 1683335313 % num;
						bool flag9 = num51 == num52;
						num = -342201614 * num;
						if (flag9)
						{
							num = -115964716 * num;
							if (num == -35396509)
							{
								goto end_IL_0035;
							}
							num = 461899332 * num;
							int num53 = num ^ 1;
							num = -52697833 << num;
							num5 = num53;
						}
						num = -823815150;
						nint num54 = num5;
						int num55 = num - -823815162;
						num <<= 13;
						if (num54 == num55)
						{
							if (num >= 1524104465)
							{
								break;
							}
							nuint[] array11 = array2;
							int num56 = num + 1300086794;
							num &= -1582890453;
							int num57 = num + -1521513675;
							num >>= 18;
							((int[])(object)array11)[num56] = num57;
							int num58 = num + 6125;
							num = -725914596 % num;
							num5 = num58;
							num = 0x38D63A13 ^ num;
						}
						num = -1188800254;
						nint num59 = num5;
						int num60 = num - -1188800256;
						num = -1963710272 >> num;
						bool flag10 = num59 == num60;
						num = 0x70B7CB1F ^ num;
						if (flag10)
						{
							num = 1184711327 >> num;
							if (-1912438556 > num)
							{
								goto end_IL_0035;
							}
							nuint[] array12 = array2;
							int num61 = num - 36154;
							num = 314190789 / num;
							int num62 = num - 8687;
							num ^= -2030477387;
							((int[])(object)array12)[num61] = num62;
							num5 = (num >> 9) + 3965764;
						}
						num = 2028057695;
						if ((num ^ 0x42403B85) == 0)
						{
							break;
						}
						nint num63 = num5;
						num /= 1293391414;
						int num64 = num ^ 0xC;
						num = 0x491365E1 | num;
						if (num63 != num64)
						{
							continue;
						}
						goto IL_07f9;
					}
					continue;
				}
				goto IL_082b;
				IL_09f9:
				_configuration = configuration;
				num = 537603091;
				if ((num ^ 0x3A9B1410) == 0)
				{
					break;
				}
				uint num65 = num66;
				int num67 = num + -1420211091;
				num |= -1511500933;
				int num68 = (int)num65 * num67;
				nuint[] array13 = array2;
				num *= -1823977189;
				int num69 = ((int[])(object)array13)[num - 2126798072];
				num /= -1856394432;
				int num70 = num68 ^ num69;
				num *= -1660799783;
				goto IL_094d;
				IL_094d:
				int num71 = num70;
				num = 1130288465;
				num66 = (uint)num71;
				num &= 0x235769FD;
				nuint[] array14 = array2;
				num *= 1993034088;
				int num72 = ((int[])(object)array14)[num ^ 0x14E5A1E8];
				num &= 0x74C814DC;
				uint num73 = (uint)num70 % (uint)num72;
				num = 870882571 << num;
				switch (num73)
				{
				case 0u:
					break;
				default:
					num >>= 15;
					if (num < -1888132536)
					{
						goto end_IL_0035;
					}
					goto case 2u;
				case 1u:
				{
					num = -1820495232;
					int num74 = num ^ -1459426439;
					num &= 0x6464695D;
					if (1015945022 > num74)
					{
						goto IL_09eb;
					}
					goto IL_0aa2;
				}
				case 2u:
					{
						num = -605990767;
						if (1953632935 >= (num ^ 0x18DA15B))
						{
							num <<= 14;
							if ((num ^ -1190550010) == 0)
							{
								goto end_IL_0035;
							}
						}
						goto IL_0aa2;
					}
					IL_0aa2:
					num = -1235594006;
					num += -1139085042;
					_configurationToSave = configurationtosave;
					try
					{
						while (true)
						{
							IL_0aba:
							nint num75 = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.().ScanText(_200D_200F_200E_202A_200F_202A_200E_200D_200F_202E_200E_200E_200F_202C_200E_200E.());
							int num76 = -1179740863;
							nint num77 = num76 - -1179740865;
							num76 |= -2073888681;
							nint address = num75 + num77;
							num76 = 0x129315E0 ^ num76;
							num76 *= -682801246;
							ref uint updatePositionInstance = ref UpdatePositionInstance;
							num76 = -1279737682 * num76;
							SafeMemory.Read<uint>(address, out updatePositionInstance);
							num76 = 1531047366 + num76;
							num76 = 615069712 * num76;
							while (true)
							{
								int num78 = 1269127162;
								num76 = -2023175177;
								while (true)
								{
									int num79 = num78;
									num76 = 672161713;
									num66 = (uint)num79;
									num76 = -261707736 | num76;
									nuint[] array15 = array2;
									num76 = -1079741232 + num76;
									int num80 = num76 - -1206160249;
									num76 <<= 2;
									int num81 = ((int[])(object)array15)[num80];
									num76 = 1534422280 * num76;
									uint num82 = (uint)num78 % (uint)num81;
									num76 %= -132624868;
									switch (num82)
									{
									case 0u:
										break;
									default:
										goto IL_0b93;
									case 2u:
										goto IL_0bba;
									case 3u:
										goto IL_0c72;
									case 1u:
										goto end_IL_0b2b;
									}
									break;
									IL_0c72:
									IChatGui chatGui = _200B_200E_202B_202B_200E_202D_200E_200F_200F_200D_200E_200C_200F_200D_200E_200F.();
									num76 = -1032551954;
									int literalLength = num76 - -1032552003;
									num76 %= -1299584707;
									int formattedCount = num76 - -1032551956;
									num76 = -477151739 << num76;
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(literalLength, formattedCount);
									num76 /= -2002129672;
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = defaultInterpolatedStringHandler;
									string value = _200F_200E_202E_200B_200E_202E_200E_200C_200F_202A_200E_200E_200E_202A_200E_200E.();
									num76 = -1480877088 >> num76;
									defaultInterpolatedStringHandler2.AppendLiteral(value);
									num76 = 1677917510 * num76;
									num76 |= 0x25C60C4F;
									num76 = -1493934454 >> num76;
									uint value2 = _200D_200E_202E_202C_200E_200D_200F_200E_200F_200C_200E_202C_200E_200B_200E_200E.(this);
									num76 %= -435590902;
									defaultInterpolatedStringHandler2.AppendFormatted(value2);
									num76 = -1850324768 | num76;
									num76 -= 2045243097;
									defaultInterpolatedStringHandler2.AppendLiteral(_200D_200E_202A_202A_200E_200E_200F_200C_200E_202D_200E_202B_200E_200E_200E_200E.());
									num76 = 398520335 << num76;
									num76 = -1542916258 - num76;
									uint value3 = _202B_200E_200E_200F_200E_200E_200E_202B_200F_200E_200F_200E_200E_202A_200F_200E.(this);
									num76 = 0x781B60B1 & num76;
									defaultInterpolatedStringHandler2.AppendFormatted(value3);
									num76 = 0x2D4A65EF ^ num76;
									num76 *= -1875769327;
									string message = defaultInterpolatedStringHandler2.ToStringAndClear();
									num76 = -730852923 ^ num76;
									num76 |= 0x6A03B356;
									ushort? num83 = null;
									num76 = 0x322B651C ^ num76;
									ushort? tagColor = num83;
									num76 = 1891947468 * num76;
									chatGui.Print(message, null, tagColor);
									if (53523046 >> num76 == 0)
									{
										goto IL_0aba;
									}
									int num84 = (int)num66 * (num76 + -1557893199);
									num76 ^= 0x1A50A77;
									int num85 = ((int[])(object)array2)[num76 + -535086699];
									num76 = 0x78A4924B & num76;
									num78 = num84 ^ num85;
									num76 -= 1922969356;
									continue;
									IL_0b93:
									num76 = 1950157317 + num76;
									if ((num76 ^ 0x50B2C26F) != 0)
									{
										goto end_IL_0b2b;
									}
									goto IL_0aba;
									IL_0bba:
									ISigScanner sigScanner = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.();
									num76 = -1723917225;
									string signature = _202B_200E_202C_200C_200F_202C_200E_202B_200E_200D_200E_200C_200F_202C_200E_200E.();
									num76 = -559081377 | num76;
									nint num86 = sigScanner.ScanText(signature);
									num76 *= 946262602;
									nint num87 = num76 - -2007097051;
									num76 = 0x7191FB44 | num76;
									nint address2 = num86 + num87;
									num76 >>= 12;
									SafeMemory.Read<uint>(address2, out UpdatePositionHandler);
									num76 = -779337282 >> num76;
									num76 = -1919711336 | num76;
									if (num76 == -389364172)
									{
										goto IL_0aba;
									}
									uint num88 = num66;
									int num89 = num76 ^ 0x1552B60C;
									num76 = 126057047 >> num76;
									int num90 = (int)num88 * num89;
									num76 %= 209339098;
									num78 = num90 ^ ((int[])(object)array2)[num76 ^ 3];
								}
								continue;
								end_IL_0b2b:
								break;
							}
							break;
						}
					}
					catch
					{
						int num91 = -594831293;
						while (true)
						{
							IL_0e1d:
							int num92 = 122112829;
							num91 = -1229741489;
							while (true)
							{
								int num93 = num92;
								num91 = 1165356085;
								num66 = (uint)num93;
								num91 >>= 7;
								nuint[] array16 = array2;
								int num94 = num91 + -9104339;
								num91 &= -118528985;
								uint num95 = (uint)num92 % (uint)((int[])(object)array16)[num94];
								num91 = 1247631057 - num91;
								switch (num95)
								{
								case 2u:
									break;
								default:
									goto end_IL_0e29;
								case 1u:
								{
									IChatGui chatGui2 = _200B_200E_202B_202B_200E_202D_200E_200F_200F_200D_200E_200C_200F_200D_200E_200F.();
									num91 = -286903464;
									string message2 = _200E_200E_202B_200C_200E_202C_200E_202E_200E_200B_200E_200F_200F_200D_200E_200E.();
									num91 *= 895502763;
									num91 = -618515697 >> num91;
									num91 %= -1268658451;
									chatGui2.Print(message2);
									num91 ^= -1426139638;
									if (num91 >= -1670502608)
									{
										goto IL_0ecc;
									}
									break;
								}
								case 0u:
									goto end_IL_0e29;
								}
								goto IL_0e1d;
								IL_0ecc:
								uint num96 = num66;
								num91 = -144614992 + num91;
								int num97 = num91 + 836683920;
								num91 = 1686027949 - num91;
								int num98 = (int)num96 * num97;
								nuint[] array17 = array2;
								int num99 = num91 + -402092222;
								num91 /= -1539767383;
								int num100 = ((int[])(object)array17)[num99];
								num91 <<= 30;
								num92 = num98 ^ num100;
								num91 <<= 30;
								continue;
								end_IL_0e29:
								break;
							}
							break;
						}
					}
					while (true)
					{
						IL_0f1a:
						if (_200E_200F_200F_202E_200E_200D_200F_200F_200E_202C_200E_200F_200E_202A_200E_200F.() == null)
						{
							goto IL_0f24;
						}
						goto IL_102d;
						IL_102d:
						_200E_200F_200F_202E_200E_200D_200F_200F_200E_202C_200E_200F_200E_202A_200E_200F.().Enable();
						int num101 = -476063701;
						if ((num101 ^ 0x6B28CA3C) == 0)
						{
							continue;
						}
						nuint[] array18 = array2;
						num101 ^= 0x238FB431;
						int num102 = ((int[])(object)array18)[num101 + 1072665583];
						num101 = 120987845 / num101;
						goto IL_0f29;
						IL_0f24:
						num102 = 1594319006;
						goto IL_0f29;
						IL_0f29:
						while (true)
						{
							int num103 = num102;
							num101 = -366727651;
							num66 = (uint)num103;
							nuint[] array19 = array2;
							int num104 = num101 + 366727658;
							num101 = -760228627 & num101;
							switch ((uint)num102 % (uint)((int[])(object)array19)[num104])
							{
							case 3u:
								break;
							default:
								goto IL_0f62;
							case 1u:
								goto IL_0f8a;
							case 4u:
								goto IL_102d;
							case 0u:
								goto IL_107e;
							case 2u:
								return;
							}
							break;
							IL_107e:
							IPluginLog pluginLog = _200D_200F_200D_202B_200F_200E_200E_200E_200E_200C_200E_200E_200E_200F_200E_200E.();
							string messageTemplate = _200E_200F_200E_200F_200E_202B_200E_202D_200E_202B_200F_200C_200E_200D_200F_200F.();
							object[] values = Array.Empty<object>();
							num101 = -1337264785;
							pluginLog.Debug(messageTemplate, values);
							if (672671025 / num101 != 0)
							{
								goto IL_0f1a;
							}
							uint num105 = num66;
							num101 = 1781896915 - num101;
							int num106 = num101 + 2121682826;
							num101 += 202767408;
							int num107 = (int)num105 * num106;
							nuint[] array20 = array2;
							num101 &= 0x6660B230;
							int num108 = ((int[])(object)array20)[num101 ^ 0x4600901A];
							num101 <<= 23;
							num102 = num107 ^ num108;
							continue;
							IL_0f62:
							num101 = 1518491984 << num101;
							if (num101 <= 2105307694)
							{
								return;
							}
							goto IL_0f1a;
							IL_0f8a:
							CompSig compSig = _200E_200F_200D_202D_200E_200F_200F_200F_200E_200D_200E_200E_200F_202A_200E_200F.();
							num101 = 367069895;
							num101 |= -1970284855;
							SendPacketInternalDelegate detour = _200E_200F_202C_202B_200E_200D_200E_200D_200E_202A_200E_202A_200E_200B_200E_200E.(this, (nint)__ldftn(NetRe.SendPacketInternalDetour));
							num101 = -1673852872 * num101;
							SendPacketInternalHook = compSig.GetHook(detour);
							if ((num101 ^ 0x2EEB9B01) == 0)
							{
								goto IL_0f1a;
							}
							uint num109 = num66;
							num101 |= -1552225347;
							int num110 = (int)num109 * (num101 - 1885615154);
							num101 -= -1276260892;
							nuint[] array21 = array2;
							num101 = -1470406908 ^ num101;
							int num111 = num101 ^ -271946475;
							num101 *= 1082511399;
							int num112 = ((int[])(object)array21)[num111];
							num101 &= 0x73832111;
							num102 = num110 ^ num112;
							num101 = 1344503880 << num101;
						}
						goto IL_0f24;
					}
				}
				goto IL_0940;
				IL_09eb:
				if (num == 215460979)
				{
					break;
				}
				goto IL_09f9;
				IL_07f9:
				if (((1296503113 - num) ^ -565518785) == 0)
				{
					break;
				}
				num2 = 2u;
				goto IL_082b;
				IL_0940:
				num70 = 1878381361;
				num = 968954774;
				goto IL_094d;
				IL_082b:
				num = -944128219;
				if (num >= 1466951240)
				{
					break;
				}
				bool flag11 = num2 == (nuint)(num - -944128219);
				num |= -1313970766;
				if (flag11)
				{
					num &= 0xFDEC26E;
					if ((-191995584 ^ num) == 0)
					{
						break;
					}
					int num113 = num - 127844901;
					num *= 50794406;
					num2 = (nuint)num113;
				}
				num = -26656683;
				if (-2141400120 >= num)
				{
					break;
				}
				bool flag12 = num2 == (nuint)(num + 26656685);
				num ^= 0x4B4AB70B;
				if (flag12)
				{
					if (1523642147 << num == -1019800121)
					{
						break;
					}
					num = -1969532840;
					bool flag13 = -2092612571 > num - -1248771952;
					num >>= 30;
					if (flag13)
					{
						if (num % -1263834561 * -1610542576 == 0)
						{
							break;
						}
						goto IL_09f9;
					}
					base._002Ector();
					num = -696832040;
					goto IL_0940;
				}
				continue;
				end_IL_0035:
				break;
			}
		}
	}

	public void Dispose()
	{
		nint[] array2 = default;
		uint num32 = default;
		while (true)
		{
			int num = -2128715618;
			uint num2 = 0u;
			num *= 496925049;
			if (num >= -88719328)
			{
				continue;
			}
			while (true)
			{
				num = 915103368;
				if (num / 1186063535 != 0)
				{
					break;
				}
				uint num3 = num2;
				num = -473510643 | num;
				int num4 = num ^ -137371764;
				num |= 0x1C2D3EC1;
				bool flag = num3 == (uint)num4;
				num ^= 0x5FF12516;
				if (flag)
				{
					int num5 = num ^ -1608590629;
					num |= -383031943;
					nuint num6 = (nuint)num5;
					if (num == -1153307348)
					{
						break;
					}
					while (true)
					{
						num = -890037097;
						if (num == 196719980)
						{
							break;
						}
						nuint num7 = num6;
						num &= 0x23646A1B;
						bool flag2 = num7 == (nuint)(num ^ 0x2600810);
						num = -799003997 + num;
						if (flag2)
						{
							nint[] array = array2;
							int num8 = num ^ -759156041;
							num = -1033209677 / num;
							((int[])(object)array)[num8] = num - -2097961247;
							num6 = (nuint)(num - -3);
							num = 1826891661 - num;
						}
						num = -1099157756;
						nuint num9 = num6;
						num = -1328493901 + num;
						int num10 = num + -1867315637;
						num /= 88001209;
						bool flag3 = num9 == (nuint)num10;
						num = -1307994233 + num;
						if (flag3)
						{
							num = 679919902 - num;
							if (num * -1463929633 == 0)
							{
								goto end_IL_0022;
							}
							nint[] array3 = array2;
							int num11 = num ^ 0x767D2982;
							num &= -1175191823;
							int num12 = num + -812722300;
							num = -1887966083 ^ num;
							((int[])(object)array3)[num11] = num12;
							num6 = (nuint)(num - -1090075398);
							num *= 2134828162;
						}
						num = 85312588;
						if (-53865380 == num)
						{
							goto end_IL_0022;
						}
						nuint num13 = num6;
						num = -1115907594 % num;
						bool flag4 = num13 == (nuint)(num - -6843950);
						num ^= -1721688269;
						if (flag4)
						{
							num >>= 24;
							if (1088904378 <= num)
							{
								goto end_IL_0022;
							}
							num ^= -706313017;
							int num14 = num ^ -706313056;
							num = -653266350 * num;
							num6 = (nuint)num14;
							num >>= 13;
						}
						num = -983784822;
						if (num << 28 == 0)
						{
							goto end_IL_0022;
						}
						nuint num15 = num6;
						num &= 0x4DDCA0F;
						int num16 = num ^ 0x45C820B;
						num = -992097970 - num;
						bool flag5 = num15 == (nuint)num16;
						num %= -2144736017;
						if (flag5)
						{
							num *= -1507355057;
							int[] array4 = new int[num ^ 0x1B02D5FF];
							num >>= 4;
							array2 = (nint[])(object)array4;
							num = 0x44881026 ^ num;
							int num17 = num + -1161313655;
							num = -1666127651 & num;
							num6 = (nuint)num17;
							num >>= 22;
						}
						num = -896890637;
						nuint num18 = num6;
						num ^= 0x4C0004FA;
						bool flag6 = num18 == (nuint)(num - -2037740539);
						num = 0x69878195 ^ num;
						if (flag6)
						{
							num = 548334009 / num;
							if (num == 1060428806)
							{
								goto end_IL_0022;
							}
							nint[] array5 = array2;
							num |= 0x3E044DF1;
							int num19 = num - -3;
							num -= -727051784;
							((int[])(object)array5)[num19] = num + -665070702;
							int num20 = num + -727051778;
							num = 582854953 + num;
							num6 = (nuint)num20;
							num = -365487798 + num;
						}
						num = 663176677;
						if ((-1180384753 ^ num) == 0)
						{
							goto end_IL_0022;
						}
						nuint num21 = num6;
						int num22 = num + -663176672;
						num %= -1923727328;
						bool flag7 = num21 == (nuint)num22;
						num = 0x26B187FE & num;
						if (!flag7)
						{
							continue;
						}
						goto IL_0344;
					}
					continue;
				}
				goto IL_038d;
				IL_04ab:
				int num23 = 388258859;
				goto IL_04b0;
				IL_0524:
				SendPacketInternalHook = null;
				num = -1055604487;
				if ((0x61A0DA32 ^ num) == 0)
				{
					break;
				}
				nint[] array6 = array2;
				num &= 0x5004266C;
				int num24 = num ^ 0x40040068;
				num = -266214319 + num;
				int num25 = ((int[])(object)array6)[num24];
				nint[] array7 = array2;
				num |= 0x499984EA;
				int num26 = num + -2042488059;
				num = -1925973966 / num;
				int num27 = ((int[])(object)array7)[num26];
				num = -761543514 >> num;
				int num28 = num25 ^ num27;
				num |= 0x33D6B0E7;
				nint[] array8 = array2;
				int num29 = num ^ -203426585;
				num *= 1388231721;
				int num30 = ((int[])(object)array8)[num29];
				num = 769830170 + num;
				bool flag8 = num28 == num30;
				num = -56120727 + num;
				if (!flag8)
				{
					num /= -632934506;
					nint[] array9 = array2;
					num = 228148382 + num;
					num23 = ((int[])(object)array9)[num + -228148378];
					num /= -489449155;
				}
				else
				{
					uint num31 = num32;
					num = -1554572553;
					int num33 = num - -1086511195;
					num %= 1582092138;
					int num34 = (int)num31 * num33;
					num <<= 5;
					nint[] array10 = array2;
					num ^= -1280995729;
					int num35 = num ^ -649670513;
					num /= 2054216996;
					int num36 = ((int[])(object)array10)[num35];
					num |= 0x54738171;
					num23 = num34 ^ num36;
				}
				goto IL_04b0;
				IL_04b0:
				while (true)
				{
					num32 = (uint)num23;
					num = 212512880;
					nint[] array11 = array2;
					int num37 = num ^ 0xCAAB070;
					num /= 286711411;
					int num38 = ((int[])(object)array11)[num37];
					num = 537119817 + num;
					uint num39 = (uint)num23 % (uint)num38;
					num = -1032690627 << num;
					switch (num39)
					{
					case 2u:
						break;
					default:
						goto IL_04fd;
					case 3u:
						goto IL_0524;
					case 0u:
						goto IL_0648;
					case 1u:
						return;
					}
					break;
					IL_0648:
					IPluginLog pluginLog = _200D_200F_200D_202B_200F_200E_200E_200E_200E_200C_200E_200E_200E_200F_200E_200E.();
					num = 775069841;
					pluginLog.Debug(_200C_200E_202D_200E_200F_200E_200E_200D_200E_200C_200F_200E_200E_202A_200E_200E.());
					num = 1315111432 / num;
					int num40 = num - -855221133;
					num &= 0xF293451;
					int num41 = num40 + (num - 483913827);
					int num42 = num ^ 0x7D84AE2B;
					num = 0x90D5CCC ^ num;
					if (num41 != num42)
					{
						num = 431844624 >> num;
						uint num43 = num32;
						num %= -673064302;
						int num44 = num + 89804273;
						num = 0x766520E7 ^ num;
						int num45 = (int)num43 * num44;
						num >>= 17;
						nint[] array12 = array2;
						num = -62720466 ^ num;
						int num46 = num - -62730982;
						num %= -949518570;
						int num47 = ((int[])(object)array12)[num46];
						num = 391003817 % num;
						num23 = num45 ^ num47;
					}
					else
					{
						uint num48 = num32;
						num = 418591705;
						int num49 = num + -1501560321;
						num = -1548496674 & num;
						int num50 = (int)num48 * num49;
						num *= 1832134373;
						nint[] array13 = array2;
						num = -267585810 % num;
						int num51 = num ^ -267585812;
						num = -322587847 ^ num;
						int num52 = ((int[])(object)array13)[num51];
						num /= -1320966648;
						num23 = num50 ^ num52;
						num = -1633574052 & num;
					}
				}
				goto IL_04ab;
				IL_0344:
				num = 403320402 >> num;
				if ((num ^ 0x550EE02F) == 0)
				{
					break;
				}
				num = 82101647;
				num2 = (uint)(num ^ 0x4E4C58D);
				goto IL_038d;
				IL_04fd:
				num = 1453853055 / num;
				if (394660502 * num == 0)
				{
					break;
				}
				return;
				IL_038d:
				num = -2005336916;
				if ((0x162ABF43 ^ num) == 0)
				{
					break;
				}
				uint num53 = num2;
				num ^= 0xB001924;
				int num54 = num ^ -2089228920;
				num = -1276403323 ^ num;
				bool flag9 = num53 == (uint)num54;
				num = -1031824890 << num;
				if (flag9)
				{
					num = 158737835 - num;
					num = 660884077 / num;
					int num55 = num - 0;
					num *= -946916287;
					num2 = (uint)num55;
					num <<= 16;
				}
				num = -1428478906;
				if (num == 364293094)
				{
					break;
				}
				uint num56 = num2;
				num = 1690488288 >> num;
				int num57 = num + -26413877;
				num = -1495735102 + num;
				bool flag10 = num56 == (uint)num57;
				num = -1250826821 ^ num;
				if (flag10)
				{
					num = -3842186 << num;
					if ((num ^ -1170326614) == 0)
					{
						break;
					}
					Hook<SendPacketInternalDelegate> hook = _200E_200F_200F_202E_200E_200D_200F_200F_200E_202C_200E_200F_200E_202A_200E_200F.();
					num = 846184669;
					if (hook == null)
					{
						num = -916046971 + num;
						num &= -238798639;
						goto IL_0524;
					}
					hook.Dispose();
					num = 1658190612;
					goto IL_04ab;
				}
				continue;
				end_IL_0022:
				break;
			}
		}
	}

	public unsafe void SendPackt<T>(T data) where T : unmanaged, IGamePacket
	{
		nuint[] array = default;
		while (true)
		{
			int num = 0;
			int num2 = -1642588720;
			if (num2 + 1695419905 == 0)
			{
				continue;
			}
			while (true)
			{
				IL_0019:
				num2 = 338240454;
				if ((0x354D48A0 ^ num2) == 0)
				{
					break;
				}
				int num3 = num;
				num2 = 1714563069 << num2;
				int num4 = num2 + 1937113280;
				num2 = -1271550964 * num2;
				bool flag = num3 == num4;
				num2 = -817429868 ^ num2;
				if (flag)
				{
					num2 -= -1857229127;
					if (-180961739 >= num2)
					{
						break;
					}
					int num5 = num2 - 1478821594;
					num2 = -780340949 * num2;
					num = num5;
				}
				num2 = -944613455;
				if (num == (num2 ^ -944613456))
				{
					int num6 = num2 ^ -944613455;
					num2 <<= 23;
					nint num7 = num6;
					num2 += -1942713178;
					if ((num2 ^ 0x49CC4CA0) == 0)
					{
						break;
					}
					while (true)
					{
						num2 = 2118041172;
						if ((-1484787010 ^ num2) == 0)
						{
							break;
						}
						nint num8 = num7;
						num2 |= 0x2260BFA;
						int num9 = num2 - 2118041598;
						num2 = 0x172097F9 & num2;
						bool flag2 = num8 == num9;
						num2 = -152141958 | num2;
						if (flag2)
						{
							num2 = 1830507457 / num2;
							if ((-1695056588 ^ num2) == 0)
							{
								break;
							}
							num2 &= 0x6E773CC5;
							int num10 = num2 + -1853308099;
							num2 = -341677204 & num2;
							num7 = num10;
							num2 = 179267848 << num2;
						}
						num2 = -1417248247;
						if ((0x28AD5944 ^ num2) == 0)
						{
							break;
						}
						nint num11 = num7;
						num2 &= -851484182;
						int num12 = num2 + 1996095481;
						num2 ^= -1250817473;
						if (num11 == num12)
						{
							num2 = -2054251112 * num2;
							int num13 = num2 + -1286327207;
							num2 = 592523194 + num2;
							array = (nuint[])(object)new int[num13];
							num2 = -259466482 | num2;
							int num14 = num2 - -197780;
							num2 = 2905636 % num2;
							num7 = num14;
							num2 = 316455675 - num2;
						}
						num2 = 185982478;
						if (1778600196 << num2 == 0)
						{
							break;
						}
						nint num15 = num7;
						num2 /= -315233317;
						int num16 = num2 ^ 2;
						num2 = 1685795534 - num2;
						bool flag3 = num15 == num16;
						num2 = 0x6E2D9A56 ^ num2;
						if (flag3)
						{
							num2 *= 1319906736;
							if (num2 == -1536147204)
							{
								break;
							}
							nuint[] array2 = array;
							num2 = 1643969254 + num2;
							int num17 = num2 ^ 0x4F539B66;
							int num18 = num2 - 1330879332;
							num2 = 0x3C8E6D87 | num2;
							((int[])(object)array2)[num17] = num18;
							num2 = 1520480811 / num2;
							num7 = num2 + 3;
							num2 = 0x284120F & num2;
						}
						num2 = -1514725546;
						if ((num2 & -141477318) == 0)
						{
							goto IL_0019;
						}
						nint num19 = num7;
						num2 >>= 30;
						int num20 = num2 - -5;
						num2 -= -1693063477;
						bool flag4 = num19 == num20;
						num2 |= 0x8183BF;
						if (!flag4)
						{
							continue;
						}
						goto IL_02bf;
					}
					break;
				}
				goto IL_0306;
				IL_0306:
				num2 = -407104038;
				if (-63363542 < num2)
				{
					break;
				}
				int num21 = num;
				num2 += 766341589;
				int num22 = num2 - 359237549;
				num2 = -1430778580 << num2;
				bool flag5 = num21 == num22;
				num2 = -1840636870 | num2;
				if (!flag5)
				{
					continue;
				}
				num2 -= 1385133044;
				if (1426175045 < num2)
				{
					break;
				}
				SendPacketDelegate sendPacketDelegate = _200D_200F_202C_200D_200F_200D_200E_200E_200F_200F_200E_200D_200E_200D_200E_200E.();
				num2 = 1921053173;
				Framework* ptr = Framework.Instance();
				num2 *= -1366863414;
				NetworkModuleProxy* networkModuleProxy = ptr->NetworkModuleProxy;
				num2 |= -691019268;
				num2 = -1051264735 >> num2;
				T* num23 = &data;
				int num24 = num2 ^ -1;
				num2 = -1656713736 >> num2;
				_200F_200E_200F_202A_200E_200B_200E_200E_200E_202B_200F_202B_200E_202E_200E_200F.(sendPacketDelegate, networkModuleProxy, (byte*)num23, (uint)num24, (uint)(num2 ^ -159868228));
				num2 %= -556341959;
				while (true)
				{
					num2 = 303412053;
					uint num25 = 1960526249u;
					nuint[] array3 = array;
					int num26 = num2 + -303412053;
					num2 = -959752009 % num2;
					int num27 = ((int[])(object)array3)[num26];
					num2 %= 739537789;
					uint num28 = 1960526249u % (uint)num27;
					num2 = 0x4004BD8E ^ num2;
					switch (num28)
					{
					case 0u:
						continue;
					case 1u:
						return;
					}
					break;
				}
				num2 = 0x303ACA8B & num2;
				if ((0x37E83F16 ^ num2) == 0)
				{
					break;
				}
				return;
				IL_02bf:
				num2 = 2135606009 / num2;
				num2 = 1481423499;
				num = num2 ^ 0x584CBA89;
				num2 = -1414406893 >> num2;
				goto IL_0306;
			}
		}
	}

	private unsafe bool SendPacketInternalDetour(ZoneClient* module, nint packet, uint a3, uint a4, bool priority)
	{
		bool[] array2 = default;
		IPlayerCharacter playerCharacter2 = default;
		while (true)
		{
			int num = -2020362866;
			nint num2 = 0;
			if (286714953 == num)
			{
				continue;
			}
			while (true)
			{
				IL_0019:
				num = 533228266;
				if (741535367 < num)
				{
					break;
				}
				nint num3 = num2;
				int num4 = num + -533228266;
				num = 781112322 + num;
				bool flag = num3 == num4;
				num = 0x6A7A3A60 & num;
				if (flag)
				{
					if (1136488127 << num == 0)
					{
						break;
					}
					num *= -1101892045;
					num2 = num - -1475747553;
					num = -1898171435 + num;
				}
				num = 1222790381;
				if (num == -363502747)
				{
					break;
				}
				nint num5 = num2;
				num ^= 0x1F360E4C;
				int num6 = num + -1473528480;
				num = -1827697193 - num;
				bool flag2 = num5 == num6;
				num = -316603135 | num;
				if (flag2)
				{
					nint num7 = num - -12890313;
					num <<= 19;
					while (true)
					{
						num = -317540765;
						if ((0x7AC061E2 ^ num) == 0)
						{
							break;
						}
						nint num8 = num7;
						num = 0x33428EC9 ^ num;
						int num9 = num - -565167964;
						num %= -173700433;
						bool flag3 = num8 == num9;
						num *= -1882421857;
						if (flag3)
						{
							num &= -1594719886;
							if (-32352113 == num)
							{
								break;
							}
							bool[] array = array2;
							num += 1715517872;
							int num10 = num - 1728100782;
							num = 671128647 - num;
							((int[])(object)array)[num10] = num - 688819318;
							num &= 0x54A4412A;
							int num11 = num + -1084506105;
							num *= -736538913;
							num7 = num11;
						}
						num = 618248468;
						nint num12 = num7;
						int num13 = num + -618248463;
						num = 1083699288 - num;
						if (num12 == num13)
						{
							num -= -1111292606;
							if (-85730037 - num == 0)
							{
								break;
							}
							bool[] array3 = array2;
							num = -1585974642 - num;
							int num14 = num ^ 0x437CC08F;
							int num15 = num ^ 0x428D821D;
							num *= -832503894;
							((int[])(object)array3)[num14] = num15;
							num *= 370783044;
							int num16 = num + 147396134;
							num ^= -112770501;
							num7 = num16;
						}
						num = -1218200457;
						if (num >= -1182624731)
						{
							break;
						}
						nint num17 = num7;
						num = -657470385 >> num;
						int num18 = num ^ -80;
						num += 323556318;
						bool flag4 = num17 == num18;
						num = 0x2FA3A0C9 ^ num;
						if (flag4)
						{
							num = 97647181 / num;
							int num19 = num ^ 5;
							num *= -1291955661;
							int[] array4 = new int[num19];
							num = -1955854470 - num;
							array2 = (bool[])(object)array4;
							num = -1142054973 / num;
							int num20 = num - -2;
							num = 1037803780 + num;
							num7 = num20;
							num = -1344672654 << num;
						}
						num = 667614467;
						if ((-1767591753 ^ num) == 0)
						{
							break;
						}
						bool flag5 = num7 == num + -667614465;
						num = -1926583497 / num;
						if (flag5)
						{
							if (-1627390542 > num)
							{
								goto IL_0019;
							}
							bool[] array5 = array2;
							num = -2089111085 ^ num;
							((int[])(object)array5)[num ^ 0x7C854E2D] = num + -2089111075;
							num = 698140055 - num;
							int num21 = num ^ -1390971031;
							num = 1707426741 + num;
							num7 = num21;
							num = -570223942 / num;
						}
						num = -1322255902;
						if (num >= 732557309)
						{
							break;
						}
						nint num22 = num7;
						num = 0x69F75E38 ^ num;
						int num23 = num + 656889894;
						num = -770273965 << num;
						bool flag6 = num22 == num23;
						num &= 0x38233EFB;
						if (flag6)
						{
							num = 1785358689 / num;
							if (802175791 == num)
							{
								break;
							}
							num += -107121695;
							num7 = num - -107121683;
							num = 0x2158FA5B & num;
						}
						num = 2028288874;
						if (-1079050884 == num)
						{
							goto IL_0019;
						}
						nint num24 = num7;
						num += 777211664;
						int num25 = num - -1489466761;
						num >>= 1;
						bool flag7 = num24 == num25;
						num = -1196209404 % num;
						if (flag7)
						{
							if (num == -848146689)
							{
								break;
							}
							bool[] array6 = array2;
							num = 200204031 % num;
							int num26 = num ^ 0xBEEDEFE;
							num = 0x4A10C189 ^ num;
							((int[])(object)array6)[num26] = num ^ 0x35881329;
							num = -326430745 ^ num;
							num7 = num + 1384836979;
							num ^= 0x51A75DAD;
						}
						num = 1535576011;
						if (-1469925365 == num)
						{
							break;
						}
						nint num27 = num7;
						num = 0x1027EBB7 ^ num;
						bool flag8 = num27 == (num ^ 0x4BA0EC78);
						num += -526635118;
						if (flag8)
						{
							num = -882100761 / num;
							if (num >= 117451744)
							{
								break;
							}
							bool[] array7 = array2;
							num = -1705195672 ^ num;
							int num28 = num + -1705195669;
							num *= 480077857;
							int num29 = num ^ -520173042;
							num ^= -1827944887;
							((int[])(object)array7)[num28] = num29;
							num >>= 18;
							int num30 = num ^ 0xCAF;
							num ^= -965486132;
							num7 = num30;
							num = -1727502824 + num;
						}
						num = -1319414246;
						if (-1018394320 * num == 0)
						{
							goto IL_0019;
						}
						if (num7 != (num ^ -1319414243))
						{
							continue;
						}
						goto IL_0515;
					}
					break;
				}
				goto IL_054b;
				IL_0515:
				num >>= 29;
				num = -678841132;
				num2 = num + 678841134;
				num = 1242440901 + num;
				goto IL_054b;
				IL_054b:
				num = -1315435174;
				if (-1218603321 < num)
				{
					break;
				}
				nint num31 = num2;
				num |= -1045801897;
				if (num31 != (num ^ -239444643))
				{
					continue;
				}
				if (num == -1517522897)
				{
					break;
				}
				num = 1651839479;
				ushort num32 = *(ushort*)packet;
				num = 1601838586 >> num;
				ushort num33 = num32;
				num %= 1339847966;
				while (true)
				{
					int num34 = 70685024;
					num = 1943696599;
					while (true)
					{
						int num35 = num34;
						num = -630760199;
						uint num36 = (uint)num35;
						bool[] array8 = array2;
						num = -1930451543 | num;
						int num37 = num ^ -554697223;
						num = 1500445735 >> num;
						int num38 = ((int[])(object)array8)[num37];
						num *= 2118454904;
						uint num39 = (uint)num34 % (uint)num38;
						num = -76186333 >> num;
						int num48;
						switch (num39)
						{
						case 0u:
							break;
						default:
							num -= -335079395;
							goto case 6u;
						case 5u:
						{
							IPlayerCharacter playerCharacter4 = playerCharacter2;
							num = -150360598;
							bool isCasting = playerCharacter4.IsCasting;
							num = -200386859 / num;
							int num49;
							int num50;
							if (isCasting)
							{
								num = -858828841 % num;
								num49 = num ^ 0x709F53CF;
								num >>= 3;
								num50 = num49;
								num >>= 8;
							}
							else
							{
								num49 = 1496606465;
								num50 = num49;
								num = 1009076699;
							}
							num = 416250869;
							int num51 = num - 182368774;
							num = -756897281 >> num;
							num34 = num49 ^ ((int)num36 * num51);
							continue;
						}
						case 7u:
						{
							IPlayerCharacter playerCharacter5 = playerCharacter2;
							num = -1136007530;
							int num57;
							int num58;
							if (playerCharacter5 != null)
							{
								num = -1056383014 - num;
								num57 = num - -1213588625;
								num58 = num57;
								num = 0x4DCF49BA ^ num;
							}
							else
							{
								num57 = 1806234394;
								num = 104932906;
								num58 = num57;
							}
							num = 890712491;
							num &= -1290849344;
							int num59 = num - -1790394726;
							num = -625717048 - num;
							int num60 = (int)num36 * num59;
							num %= 873952750;
							num34 = num57 ^ num60;
							continue;
						}
						case 1u:
						{
							ushort num46 = num33;
							num = 1802922681;
							num ^= 0x6427E5B7;
							uint num47 = _202B_200E_200E_200F_200E_200E_200E_202B_200F_200E_200F_200E_200E_202A_200F_200E.(this);
							num = 40540550 % num;
							num48 = ((num46 == num47) ? 1 : 0);
							goto IL_079a;
						}
						case 4u:
						{
							num = -199343870;
							bool flag9 = _202A_200E_202B_202D_200E_200E_200F_200E_200E_200B_200E_200D_200E_202A_200E_200F.(_200E_200E_200D_202C_200E_200E_200F_200E_200F_200C_200F_202B_200E_202A_200E_200E.(this));
							num += 2048305052;
							int num61;
							int num62;
							if (flag9)
							{
								num = -642275403 << num;
								num61 = num - 1003397162;
								num *= 1800350621;
								num62 = num61;
							}
							else
							{
								num61 = 190225612;
								num = -872206770;
								num62 = num61;
								num = -568800674 & num;
							}
							num = 1342247752;
							int num63 = (int)num36 * (num ^ -935787098);
							num |= 0x73B5C4E5;
							num34 = num61 ^ num63;
							num &= 0x40161012;
							continue;
						}
						case 9u:
						{
							ushort num52 = num33;
							num = -466241283;
							num = -847559053 >> num;
							uint num53 = _200D_200E_202E_202C_200E_200D_200F_200E_200F_200C_200E_202C_200E_200B_200E_200E.(this);
							num <<= 22;
							if (num52 == num53)
							{
								num48 = 1;
								num = -517137303;
								goto IL_079a;
							}
							int num54 = (int)num36 * (num + 1289839492);
							num <<= 17;
							bool[] array9 = array2;
							num += -937434088;
							int num55 = num ^ -937434086;
							num %= 1309467559;
							int num56 = ((int[])(object)array9)[num55];
							num = -506500987 * num;
							num34 = num54 ^ num56;
							continue;
						}
						case 3u:
							num = 1553898116;
							return true;
						case 2u:
							goto IL_09a1;
						case 8u:
						{
							IPlayerCharacter playerCharacter = playerCharacter2;
							num = -1385073065;
							float totalCastTime = playerCharacter.TotalCastTime;
							num %= 673281924;
							IPlayerCharacter playerCharacter3 = playerCharacter2;
							num >>= 5;
							float currentCastTime = playerCharacter3.CurrentCastTime;
							num -= 1788902676;
							float num40 = totalCastTime - currentCastTime;
							num %= 1064178940;
							float num41 = _202A_200F_202D_200E_200E_200D_200E_202A_200E_202B_200E_202D_200E_200B_200E_200E.(_202C_200E_200C_200C_200E_200D_200F_200F_200E_202D_200E_200E_200F_200B_200E_200E.(this));
							num = -226846144 | num;
							int num42;
							int num43;
							if (num40 > num41)
							{
								num42 = num ^ 0x2CC96048;
								num &= -1374378840;
								num43 = num42;
								num >>= 25;
							}
							else
							{
								num42 = -1084051943;
								num = -2074776509;
								num43 = num42;
								num = -1352781336 % num;
							}
							num = 1627213249;
							int num44 = num - -1804071594;
							num += -1245075001;
							int num45 = (int)num36 * num44;
							num |= 0x3941BF90;
							num34 = num42 ^ num45;
							num = 0x251CF553 ^ num;
							continue;
						}
						case 6u:
							{
								Hook<SendPacketInternalDelegate> hook = _200E_200F_200F_202E_200E_200D_200F_200F_200E_202C_200E_200F_200E_202A_200E_200F.();
								num = 1032910327;
								SendPacketInternalDelegate original = hook.Original;
								num = 1622691079 % num;
								num <<= 25;
								bool result = _200D_200E_200C_202E_200E_202E_200E_202E_200E_200C_200F_202B_200F_200C_200E_200E.(original, module, packet, a3, a4, priority);
								num = 0x2A755005 ^ num;
								return result;
							}
							IL_079a:
							if (num48 != 0)
							{
								goto IL_079f;
							}
							goto case 6u;
						}
						break;
						IL_09a1:
						IPlayerCharacter? localPlayer = _202A_200E_200D_202B_200F_202D_200E_202D_200E_200C_200E_202A_200F_202A_200F_200F.().LocalPlayer;
						num = 1738498092;
						playerCharacter2 = localPlayer;
						num = -994381909 >> num;
						if (num < -1617857136)
						{
							goto end_IL_05b9;
						}
						int num64 = num + 74338003;
						num |= 0x5E2F3EB4;
						int num65 = (int)num36 * num64;
						bool[] array10 = array2;
						num = -863085274 & num;
						int num66 = ((int[])(object)array10)[num ^ -863085273];
						num /= -847144625;
						num34 = num65 ^ num66;
						num /= 436582974;
						continue;
						IL_079f:
						num = 624991636;
						if (-729250922 > num)
						{
							goto end_IL_05b9;
						}
						bool[] array11 = array2;
						num &= -2109767884;
						int num67 = num ^ 0x1D17;
						num %= 1283583141;
						num34 = ((int[])(object)array11)[num67];
						num = -825961462 / num;
					}
					continue;
					end_IL_05b9:
					break;
				}
				break;
			}
		}
	}

	private void FrameCastTime(IFramework framework)
	{
		bool[] array2 = default;
		while (true)
		{
			uint num = 0u;
			int num2 = -70682847;
			if (-1222850043 + num2 == 0)
			{
				continue;
			}
			while (true)
			{
				IL_0024:
				num2 = 1212610222;
				uint num3 = num;
				int num4 = num2 - 1212610222;
				num2 = -1530473949 % num2;
				bool flag = num3 == (uint)num4;
				num2 <<= 12;
				if (flag)
				{
					if (num2 > 1687070530)
					{
						break;
					}
					num2 = 0x362AA4E9 ^ num2;
					int num5 = num2 ^ -358107928;
					num2 = -593988895 >> num2;
					num = (uint)num5;
					num2 <<= 10;
				}
				num2 = 1198717591;
				if (num2 >= 2075823817)
				{
					break;
				}
				uint num6 = num;
				num2 = -445685788 + num2;
				int num7 = num2 ^ 0x2CE25A7A;
				num2 = 0x747E2541 ^ num2;
				bool flag2 = num6 == (uint)num7;
				num2 = -226305037 % num2;
				if (flag2)
				{
					num2 &= 0x375ACBE1;
					int num8 = num2 + -839044065;
					num2 %= -819464265;
					int num9 = num8;
					if (318964564 == num2)
					{
						break;
					}
					while (true)
					{
						num2 = 419911846;
						if (-1761736449 % num2 == 0)
						{
							break;
						}
						int num10 = num9;
						int num11 = num2 - 419911844;
						num2 = 523229131 - num2;
						bool flag3 = num10 == num11;
						num2 |= -1790231857;
						if (flag3)
						{
							if (num2 == -2030407761)
							{
								break;
							}
							bool[] array = array2;
							num2 %= -1265738749;
							int num12 = num2 - -488823828;
							int num13 = num2 + 488823833;
							num2 ^= -909490639;
							((int[])(object)array)[num12] = num13;
							num2 &= 0x7911CB50;
							int num14 = num2 ^ 0x29114153;
							num2 >>= 4;
							num9 = num14;
						}
						num2 = -1429242337;
						if ((0x374DCCA9 ^ num2) == 0)
						{
							break;
						}
						int num15 = num9;
						int num16 = num2 ^ -1429242338;
						num2 = 1938913682 >> num2;
						bool flag4 = num15 == num16;
						num2 -= 2024958070;
						if (flag4)
						{
							int num17 = num2 + 2024958074;
							num2 &= -1154620527;
							int[] array3 = new int[num17];
							num2 = -1572896950 >> num2;
							array2 = (bool[])(object)array3;
							num2 /= 1381593105;
							int num18 = num2 + 3;
							num2 = -1190424769 & num2;
							num9 = num18;
							num2 = -702986589 ^ num2;
						}
						num2 = -134970618;
						if (-1122830665 == num2)
						{
							break;
						}
						if (num9 == num2 - -134970622)
						{
							num2 /= 79232861;
							if (num2 == 584334766)
							{
								goto IL_0024;
							}
							bool[] array4 = array2;
							num2 = 1607962545 * num2;
							((int[])(object)array4)[num2 - -1607962547] = num2 - -1821653392;
							int num19 = num2 + 1607962550;
							num2 = 426326922 + num2;
							num9 = num19;
							num2 |= -1319488784;
						}
						num2 = -713418862;
						if (-787686780 == num2)
						{
							break;
						}
						bool flag5 = num9 == num2 + 713418867;
						num2 += -2056846033;
						if (flag5)
						{
							if (num2 == -351460113)
							{
								break;
							}
							bool[] array5 = array2;
							num2 = 520169200 / num2;
							int num20 = num2 + 3;
							int num21 = num2 + 113802331;
							num2 = -1946637967 & num2;
							((int[])(object)array5)[num20] = num21;
							num2 = 259484114 - num2;
							num9 = num2 + -259484108;
						}
						num2 = -779323690;
						if (num2 - 2045243665 == 0)
						{
							break;
						}
						int num22 = num9;
						int num23 = num2 ^ -779323690;
						num2 = -1859882264 ^ num2;
						if (num22 == num23)
						{
							num2 = 1424163781 % num2;
							if (477819573 >> num2 == 0)
							{
								break;
							}
							num2 = 0x6BA94F83 & num2;
							num9 = num2 - 2641794;
							num2 = -149779429 | num2;
						}
						num2 = 1336495247;
						if (-1856753987 >= num2)
						{
							goto IL_0024;
						}
						int num24 = num9;
						num2 &= -448671063;
						int num25 = num2 - 1157709958;
						num2 /= -1246126652;
						if (num24 == num25)
						{
							if (601930502 == num2)
							{
								break;
							}
							bool[] array6 = array2;
							num2 = -392958471 ^ num2;
							((int[])(object)array6)[num2 ^ -392958472] = num2 - -611833893;
							num2 >>= 25;
							num9 = num2 ^ -16;
							num2 %= -1788008509;
						}
						num2 = 919715877;
						if (-741998024 >= num2)
						{
							break;
						}
						int num26 = num9;
						num2 ^= -1661921279;
						int num27 = num2 + 1440688098;
						num2 = 849892329 + num2;
						bool flag6 = num26 == num27;
						num2 = 0x36BCA12E & num2;
						if (!flag6)
						{
							continue;
						}
						goto IL_041e;
					}
					break;
				}
				goto IL_0477;
				IL_0477:
				num2 = -766890565;
				uint num28 = num;
				num2 = -608380166 / num2;
				if (num28 != (uint)(num2 - -2))
				{
					continue;
				}
				num2 ^= 0x8311966;
				if (630498232 == num2)
				{
					break;
				}
				num2 = -1181615926;
				int num29 = num2 ^ -860889524;
				num2 |= 0x34B756A0;
				bool flag7 = -1764525468 == num29;
				num2 = 1425836423 + num2;
				if (flag7)
				{
					return;
				}
				num2 = -1544901363 ^ num2;
				if (num2 == -534307161)
				{
					break;
				}
				while (true)
				{
					IObjectTable objectTable = _202A_200E_200D_202B_200F_202D_200E_202D_200E_200C_200E_202A_200F_202A_200F_200F.();
					num2 = -489465664;
					IPlayerCharacter? localPlayer = objectTable.LocalPlayer;
					num2 |= 0x77349855;
					if (localPlayer != null)
					{
						goto IL_0536;
					}
					goto IL_05fe;
					IL_05fe:
					num2 = -897611140;
					Configuration configuration = _200E_200E_200D_202C_200E_200E_200F_200E_200F_200C_200F_202B_200E_202A_200E_200E.(this);
					int num30 = num2 ^ -1561513088;
					num2 = 2023097528 / num2;
					int value = num30 ^ (num2 + 1754446334);
					num2 += -1022458105;
					byte[] bytes = BitConverter.GetBytes(value);
					int startIndex = num2 - -1022458107;
					num2 = 979071878 - num2;
					float num31 = BitConverter.ToSingle(bytes, startIndex);
					num2 %= 1191171842;
					_202C_200E_202A_202D_200E_200D_200F_200D_200F_202A_200E_200E_200E_200F.(configuration, num31);
					int num32 = num2 + -1635227872;
					num2 += -1379854010;
					int num33 = num2 + 854564375;
					num2 |= -625607406;
					int num34 = num32 + num33;
					num2 <<= 12;
					int num35;
					if (num34 >= num2 - -539040249)
					{
						num2 = -1697199463 | num2;
						num35 = num2 + 124717771;
						num2 = 1159411666 - num2;
					}
					else
					{
						bool[] array7 = array2;
						num2 = -919597710;
						num35 = ((int[])(object)array7)[num2 ^ -919597711];
						num2 >>= 18;
					}
					goto IL_0543;
					IL_05ba:
					num2 = -1559254666;
					bool flag8 = 1276139656 == num2 + 521360076;
					num2 += -1687563065;
					if (flag8)
					{
						continue;
					}
					if (num2 / 493571018 == 0)
					{
						break;
					}
					goto IL_05fe;
					IL_0536:
					num35 = 410916282;
					num2 = 1220182467;
					goto IL_0543;
					IL_0543:
					while (true)
					{
						int num36 = num35;
						num2 = -148661860;
						uint num37 = (uint)num36;
						bool[] array8 = array2;
						num2 = -793417075 << num2;
						int num38 = num2 - -805306368;
						num2 = 846233692 * num2;
						uint num39 = (uint)num35 % (uint)((int[])(object)array8)[num38];
						num2 <<= 19;
						switch (num39)
						{
						case 3u:
							break;
						default:
							num2 = 0x1278CB17 ^ num2;
							if (-2011693630 > num2)
							{
								goto end_IL_0515;
							}
							goto case 1u;
						case 0u:
							goto IL_05ba;
						case 4u:
						{
							num2 = -725866245;
							int num40 = num2 - 56192942;
							num2 |= 0x629BBC31;
							bool flag9 = -191650761 == num40;
							num2 >>= 3;
							if (flag9 || (num2 ^ 0xBD5AB57) != 0)
							{
								return;
							}
							goto end_IL_0515;
						}
						case 2u:
							goto IL_07b9;
						case 1u:
						{
							num2 = 2136957249;
							bool flag10 = -1691222976 == num2 - 1795211685;
							num2 <<= 15;
							if (flag10)
							{
								num2 = 0x7991551E ^ num2;
							}
							return;
						}
						}
						break;
						IL_07b9:
						num2 = 168329898;
						int num41 = num2 + -1774691345;
						num2 &= -1863496602;
						bool flag11 = -153045437 < num41;
						num2 = 575144107 % num2;
						if (flag11)
						{
							num2 ^= 0x752ACF6B;
							return;
						}
						num2 = -1431779256;
						Configuration configuration2 = _200E_200E_200D_202C_200E_200E_200F_200E_200F_200C_200F_202B_200E_202A_200E_200E.(this);
						num2 = 2104508932 + num2;
						IObjectTable objectTable2 = _202A_200E_200D_202B_200F_202D_200E_202D_200E_200C_200E_202A_200F_202A_200F_200F.();
						num2 /= -1054025271;
						IPlayerCharacter? localPlayer2 = objectTable2.LocalPlayer;
						num2 = 0x3E0A84A2 ^ num2;
						float totalCastTime = localPlayer2.TotalCastTime;
						num2 &= 0x693F0403;
						IObjectTable objectTable3 = _202A_200E_200D_202B_200F_202D_200E_202D_200E_200C_200E_202A_200F_202A_200F_200F.();
						num2 &= -621921676;
						IPlayerCharacter? localPlayer3 = objectTable3.LocalPlayer;
						num2 = 501576817 >> num2;
						float num42 = totalCastTime - localPlayer3.CurrentCastTime;
						num2 -= -632118015;
						_202C_200E_202A_202D_200E_200D_200F_200D_200F_202A_200E_200E_200E_200F.(configuration2, num42);
						if (-114021877 / num2 != 0)
						{
							goto end_IL_0515;
						}
						num2 >>= 29;
						int num43 = (int)num37 * (num2 - 1188446075);
						num2 = 2145462235 / num2;
						bool[] array9 = array2;
						num2 += 110468587;
						int num44 = ((int[])(object)array9)[num2 - 1183199703];
						num2 %= -5257305;
						num35 = num43 ^ num44;
						num2 = 0x5FC02E90 ^ num2;
					}
					goto IL_0536;
					continue;
					end_IL_0515:
					break;
				}
				break;
				IL_041e:
				num2 = -727878958 * num2;
				if ((num2 ^ 0x778E030) == 0)
				{
					break;
				}
				num2 = -1365558295;
				int num45 = num2 - -1365558297;
				num2 &= 0x786A872C;
				num = (uint)num45;
				num2 = -299162340 ^ num2;
				goto IL_0477;
			}
		}
	}

	static NetRe()
	{
		nint[] array2 = default;
		while (true)
		{
			int num = -1246846296;
			nint num2 = 0;
			num &= 0xDFB442B;
			while (true)
			{
				IL_0018:
				num = -476252934;
				if (num + 1456534872 == 0)
				{
					continue;
				}
				nint num3 = num2;
				num = 180143202 % num;
				int num4 = num ^ 0xABCC462;
				num *= -1701620054;
				if (num3 == num4)
				{
					if (2100395400 < num)
					{
						break;
					}
					num &= -2122445504;
					int num5 = num ^ 0x1180501;
					num = -218614578 + num;
					num2 = num5;
					num |= 0x638B37CD;
				}
				num = -896908232;
				nint num6 = num2;
				num %= -221217296;
				int num7 = num - -12039049;
				num = 2038901217 / num;
				bool flag = num6 == num7;
				num %= -830527518;
				if (flag)
				{
					num %= -184017640;
					int num8 = num - -169;
					num -= 1603655629;
					nint num9 = num8;
					num -= -163429495;
					if ((num ^ 0x4AB403BE) == 0)
					{
						break;
					}
					while (true)
					{
						num = -407269125;
						if (-815473852 == num)
						{
							break;
						}
						nint num10 = num9;
						int num11 = num ^ -407269126;
						num = 1623273376 + num;
						if (num10 == num11)
						{
							num = 1693776731 << num;
							int[] array = new int[num + 671088642];
							num += 1162352635;
							array2 = (nint[])(object)array;
							num >>= 2;
							int num12 = num + -122815996;
							num *= -706157961;
							num9 = num12;
						}
						num = -610561756;
						if (1662359682 <= num)
						{
							goto end_IL_0018;
						}
						nint num13 = num9;
						num *= 353274557;
						bool flag2 = num13 == (num ^ -502296684);
						num /= -875327526;
						if (flag2)
						{
							num %= -503293221;
							if (num > 474519030)
							{
								goto end_IL_0018;
							}
							num >>= 1;
							int num14 = num + 1;
							num = -1984530390 | num;
							num9 = num14;
							num <<= 31;
						}
						num = -1786945646;
						if (-1820424619 + num == 0)
						{
							goto end_IL_0018;
						}
						nint num15 = num9;
						int num16 = num + 1786945649;
						num = -442679027 % num;
						if (num15 == num16)
						{
							num = 0x372C42C4 & num;
							nint[] array3 = array2;
							int num17 = num - 621559811;
							num >>= 5;
							((int[])(object)array3)[num17] = num ^ -704505470;
							num = 1555618569 << num;
							int num18 = num - 1555618565;
							num ^= 0x3CC4992C;
							num9 = num18;
						}
						nint num19 = num9;
						num = -1630739593;
						int num20 = num ^ -1630739595;
						num = 1291215698 + num;
						bool flag3 = num19 == num20;
						num -= -1338742199;
						if (flag3)
						{
							num = 607537295 % num;
							if (485166283 >= num)
							{
								break;
							}
							nint[] array4 = array2;
							num &= -760901729;
							int num21 = num + -2361487;
							int num22 = num ^ 0x24088C;
							num = 66064416 % num;
							((int[])(object)array4)[num21] = num22;
							num -= -870333551;
							int num23 = num + -872637815;
							num ^= 0x2E0EB0BF;
							num9 = num23;
							num %= 1404020125;
						}
						num = 1810457492;
						if (num == 1662935217)
						{
							goto end_IL_0018;
						}
						nint num24 = num9;
						num = -768975846 % num;
						int num25 = num ^ -768975842;
						num = -129386043 & num;
						if (num24 == num25)
						{
							goto IL_032e;
						}
					}
					continue;
				}
				goto IL_0355;
				IL_0355:
				num = -1548794956;
				if ((-283861208 & num) == 0)
				{
					continue;
				}
				nint num26 = num2;
				num = -1039755693 >> num;
				bool flag4 = num26 == (num ^ -990);
				num = 182107349 % num;
				if (!flag4)
				{
					continue;
				}
				num = -1146489688 / num;
				if ((0x7B60B3D6 ^ num) == 0)
				{
					continue;
				}
				string text = _200D_200E_200E_200B_200E_202B_200E_202A_200E_202A_200E_202B_200E_202E_200E_200E.();
				num = -27954212;
				CompSig sendPacketInternalSig = _200D_200E_200F_202E_200E_202D_200E_202B_200F_202B_200F_202A_200F_200D_200E_200F.(text, null);
				num &= -189272225;
				SendPacketInternalSig = sendPacketInternalSig;
				num = 0x34FA7FB7 & num;
				while (true)
				{
					int num27 = 1455133745;
					num = -2008437914;
					while (true)
					{
						int num28 = num27;
						num = 394780669;
						uint num29 = (uint)num28;
						int num30 = ((int[])(object)array2)[num - 394780669];
						num /= 2030107404;
						uint num31 = (uint)num27 % (uint)num30;
						num = 788896942 - num;
						switch (num31)
						{
						case 0u:
							break;
						default:
							goto end_IL_03ec;
						case 2u:
							goto IL_045d;
						case 1u:
							return;
						}
						break;
						IL_045d:
						string text2 = _200D_200E_202A_202E_200E_200C_200F_202B_200E_200C_200F_200E_200F_200C_200F_200F.();
						num = 155358823;
						num &= 0xC66AFDA;
						CompSig compSig = _200D_200E_200F_202E_200E_202D_200E_202B_200F_202B_200F_202A_200F_200D_200E_200F.(text2, null);
						num = 0xEB84D06 & num;
						SendPacketDelegate sendPacket = compSig.GetDelegate<SendPacketDelegate>();
						num /= 184729991;
						SendPacket = sendPacket;
						if (num == -1050465436)
						{
							goto IL_0018;
						}
						int num32 = num + 445249523;
						num <<= 31;
						int num33 = (int)num29 * num32;
						num %= 925141922;
						nint[] array5 = array2;
						num += 32303974;
						int num34 = num - 32303973;
						num = 1294283265 + num;
						int num35 = ((int[])(object)array5)[num34];
						num /= 787253902;
						num27 = num33 ^ num35;
						num = 465464796 - num;
					}
					continue;
					end_IL_03ec:
					break;
				}
				num |= -1673834671;
				if (num <= -1089479766)
				{
					break;
				}
				return;
				IL_032e:
				num = 555527547;
				int num36 = num - 555527545;
				num ^= 0x30C167D6;
				num2 = num36;
				num ^= -233812779;
				goto IL_0355;
				continue;
				end_IL_0018:
				break;
			}
		}
	}
}
