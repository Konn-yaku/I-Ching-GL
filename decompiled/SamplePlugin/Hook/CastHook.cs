using System;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace SamplePlugin.Hook;

public class CastHook : IDisposable
{
	private unsafe delegate int GetAdjustedCastTimeDelegate(ActionType actionType, uint actionID, bool applyProcess, byte* castTimeProc);

	private delegate uint CastInfoUpdateTotalDelegate(nint data, uint spellActionID, float process, float processTotal);

	private Configuration _configuration;

	private static Hook<GetAdjustedCastTimeDelegate>? _GetAdjustedCastTimeHook;

	private static Hook<CastInfoUpdateTotalDelegate>? _CastInfoUpdateTotalHook;

	private unsafe static float* CastTimeCurrent;

	public unsafe CastHook(Configuration configuration)
	{
		nuint[] array2 = default;
		nint num70 = default;
		while (true)
		{
			int num = 0;
			if (unchecked(860907593 * 803241227) == 0)
			{
				continue;
			}
			while (true)
			{
				IL_0024:
				int num2 = -2068826639;
				if (1130995387 + num2 == 0)
				{
					break;
				}
				int num3 = num;
				num2 = -427424896 / num2;
				int num4 = num2 - 0;
				num2 >>= 12;
				bool flag = num3 == num4;
				num2 = 1524471108 + num2;
				if (flag)
				{
					num2 *= -1074520434;
					if (-1775996802 >= num2)
					{
						break;
					}
					num = (1120172540 % num2) ^ 0x42C479FD;
				}
				int num5 = num;
				num2 = 368607417;
				int num6 = num2 ^ 0x15F880B8;
				num2 = 1732953939 + num2;
				bool flag2 = num5 == num6;
				num2 -= -171964334;
				if (flag2)
				{
					int num7 = num2 - -2021441606;
					num2 += -777903656;
					nint num8 = num7;
					if (-1096607087 >> (num2 >> 11) == 0)
					{
						break;
					}
					while (true)
					{
						num2 = 1869681386;
						if ((num2 ^ 0x4C0904B4) == 0)
						{
							break;
						}
						nint num9 = num8;
						num2 = -927025255 - num2;
						int num10 = num2 - 1498260647;
						num2 = -1656292417 | num2;
						bool flag3 = num9 == num10;
						num2 -= 1139927565;
						if (flag3)
						{
							nuint[] array = array2;
							num2 = -1169707153 / num2;
							int num11 = num2 ^ 6;
							num2 = -1790086699 * num2;
							((int[])(object)array)[num11] = num2 ^ 0xD165C32;
							int num12 = num2 ^ 9;
							num2 = 257964619 << num2;
							num8 = num12;
						}
						num2 = -538352434;
						if (-2030590508 % num2 == 0)
						{
							break;
						}
						nint num13 = num8;
						num2 = -773989252 << num2;
						int num14 = num2 + -1998520313;
						num2 -= 476822887;
						bool flag4 = num13 == num14;
						num2 = 1098986617 - num2;
						if (flag4)
						{
							num2 -= -1641178552;
							nuint[] array3 = array2;
							num2 %= -1388288034;
							int num15 = num2 - 1218467731;
							num2 = 2119292941 / num2;
							((int[])(object)array3)[num15] = num2 + -423788423;
							num2 |= -2004151396;
							int num16 = num2 - -2004151403;
							num2 = 417614292 / num2;
							num8 = num16;
						}
						num2 = 419572048;
						if (num2 < -2020127497)
						{
							break;
						}
						nint num17 = num8;
						num2 >>= 17;
						bool flag5 = num17 == num2 - 3192;
						num2 = 0x29705BE0 ^ num2;
						if (flag5)
						{
							num2 *= -1474655617;
							if (45173696 == num2)
							{
								break;
							}
							nuint[] array4 = array2;
							num2 = -404886895 ^ num2;
							int num18 = num2 - 1114786183;
							int num19 = num2 ^ -534226509;
							num2 /= 1986140274;
							((int[])(object)array4)[num18] = num19;
							num2 *= -1789275274;
							num8 = num2 ^ 0xA;
							num2 %= 657670241;
						}
						num2 = 2067427100;
						if (num2 < 442760238)
						{
							break;
						}
						nint num20 = num8;
						num2 = -1484729887 & num2;
						int num21 = num2 ^ 0x2300410B;
						num2 = 317070842 >> num2;
						bool flag6 = num20 == num21;
						num2 = -1043146736 ^ num2;
						if (flag6)
						{
							num2 |= -884186741;
							if (689812283 < num2)
							{
								break;
							}
							nuint[] array5 = array2;
							num2 <<= 23;
							int num22 = num2 + 176160777;
							int num23 = num2 ^ -2128438333;
							num2 -= 305680982;
							((int[])(object)array5)[num22] = num23;
							int num24 = num2 + 481841762;
							num2 >>= 13;
							num8 = num24;
							num2 += 422333717;
						}
						num2 = -476723317;
						if (558318268 < num2)
						{
							break;
						}
						nint num25 = num8;
						num2 /= 1632714052;
						int num26 = num2 - -6;
						num2 = 2064034588 * num2;
						bool flag7 = num25 == num26;
						num2 -= 208917179;
						if (flag7)
						{
							if ((num2 & -249861032) == 0)
							{
								break;
							}
							nuint[] array6 = array2;
							num2 |= -245492528;
							int num27 = num2 + 203538991;
							int num28 = num2 - 107987316;
							num2 = -2044287651 | num2;
							((int[])(object)array6)[num27] = num28;
							num2 = 940286783 + num2;
							int num29 = num2 ^ 0x300A611B;
							num2 &= 0x2117013D;
							num8 = num29;
							num2 |= -1543557708;
						}
						num2 = -1385547268;
						if (-1097359201 < num2)
						{
							break;
						}
						nint num30 = num8;
						int num31 = num2 - -1385547268;
						num2 %= 838519104;
						bool flag8 = num30 == num31;
						num2 = 1378404896 - num2;
						if (flag8)
						{
							num2 >>= 1;
							if (-1644529945 > num2)
							{
								break;
							}
							num8 = num2 + -962716529;
							num2 = -312398149 << num2;
						}
						num2 = -1827207405;
						if ((num2 ^ 0x53F999F) == 0)
						{
							break;
						}
						nint num32 = num8;
						num2 = 1055304412 - num2;
						int num33 = num2 ^ -1412455478;
						num2 += 1887388582;
						bool flag9 = num32 == num33;
						num2 -= -1936866404;
						if (flag9)
						{
							num2 %= 1917134390;
							if ((num2 ^ -471912296) == 0)
							{
								break;
							}
							nuint[] array7 = array2;
							num2 = 95819137 - num2;
							int num34 = num2 - 1978986925;
							num2 = -2092427086 >> num2;
							int num35 = num2 - -1925693169;
							num2 = -1002649014 ^ num2;
							((int[])(object)array7)[num34] = num35;
							num2 = 770279967 - num2;
							num8 = num2 ^ -232340815;
							num2 = -94990390 << num2;
						}
						num2 = -1115165977;
						if ((-990891068 ^ num2) == 0)
						{
							break;
						}
						nint num36 = num8;
						num2 &= 0x3C08891E;
						int num37 = num2 - 1006667777;
						num2 = -2107248928 + num2;
						if (num36 == num37)
						{
							if (854118573 == num2)
							{
								break;
							}
							nuint[] array8 = array2;
							num2 ^= -267888410;
							((int[])(object)array8)[num2 - 1315843581] = num2 - -1792084615;
							num2 = -1869436286 ^ num2;
							int num38 = num2 - -553876356;
							num2 = 316175836 << num2;
							num8 = num38;
							num2 /= 1750022611;
						}
						num2 = -1450348566;
						if ((num2 ^ 0x500797C8) == 0)
						{
							break;
						}
						nint num39 = num8;
						num2 = 0xE4E4567 ^ num2;
						bool flag10 = num39 == num2 + 1480381821;
						num2 /= -1790712590;
						if (flag10)
						{
							num2 *= 663141893;
							if (-140107514 == num2)
							{
								break;
							}
							nuint[] array9 = array2;
							num2 = 0x6D4B0D7A ^ num2;
							int num40 = num2 - 1833635186;
							num2 |= 0xFB573EE;
							int num41 = num2 ^ 0x920B099;
							num2 = 2049636226 / num2;
							((int[])(object)array9)[num40] = num41;
							num2 = -1617935375 + num2;
							int num42 = num2 + 1617935385;
							num2 = 2097036843 + num2;
							num8 = num42;
							num2 %= -1410925555;
						}
						num2 = 1436703604;
						if (num2 - 927240045 == 0)
						{
							break;
						}
						nint num43 = num8;
						num2 |= -1258764167;
						int num44 = num2 ^ -168109199;
						num2 ^= 0x2874598;
						if (num43 == num44)
						{
							num2 -= -1660637209;
							if (num2 <= 1044689032)
							{
								break;
							}
							nuint[] array10 = array2;
							int num45 = num2 - 1517874932;
							num2 /= -1349002106;
							int num46 = num2 - -972689416;
							num2 <<= 23;
							((int[])(object)array10)[num45] = num46;
							num2 = -1860067899 >> num2;
							int num47 = num2 ^ -1860067896;
							num2 &= 0x77EB899A;
							num8 = num47;
							num2 = 769689105 >> num2;
						}
						num2 = -1818452483;
						if (2129725889 == num2)
						{
							break;
						}
						nint num48 = num8;
						num2 = -579963891 + num2;
						int num49 = num2 + -1896550918;
						num2 -= -3212378;
						bool flag11 = num48 == num49;
						num2 = 0x2E3B1551 | num2;
						if (flag11)
						{
							num2 = 1328059346 % num2;
							nuint[] array11 = array2;
							num2 <<= 6;
							int num50 = num2 - -903547778;
							num2 &= 0x5935D1D5;
							((int[])(object)array11)[num50] = num2 - 54048620;
							num8 = num2 + -1210372219;
							num2 <<= 8;
						}
						num2 = -700448211;
						if (num2 == 479008815)
						{
							goto IL_0024;
						}
						nint num51 = num8;
						num2 += 1302193043;
						int num52 = num2 + -601744831;
						num2 %= -1242858397;
						if (num51 == num52)
						{
							int[] array12 = new int[num2 - 601744821];
							num2 += 1452790100;
							array2 = (nuint[])(object)array12;
							num2 ^= -545275361;
							num8 = num2 - -1526041335;
							num2 = -956564949 << num2;
						}
						num2 = -1205932107;
						if (num2 / 1227218566 != 0)
						{
							break;
						}
						nint num53 = num8;
						num2 >>= 11;
						int num54 = num2 - -588837;
						num2 = 1405944168 - num2;
						bool flag12 = num53 == num54;
						num2 = -1370161721 >> num2;
						if (flag12)
						{
							if (num2 == -1061449086)
							{
								break;
							}
							nuint[] array13 = array2;
							int num55 = num2 - -669025;
							num2 = 0x76C86B6A & num2;
							int num56 = num2 + -1992313340;
							num2 = 0x117DA700 & num2;
							((int[])(object)array13)[num55] = num56;
							int num57 = num2 ^ 0x10400203;
							num2 = 1695667374 - num2;
							num8 = num57;
							num2 %= 973769480;
						}
						num2 = -202213046;
						if (num2 > 1794748773)
						{
							goto IL_0024;
						}
						nint num58 = num8;
						num2 &= 0xD0125FC;
						int num59 = num2 - 16785723;
						num2 = 1816616904 >> num2;
						bool flag13 = num58 == num59;
						num2 *= 1690192402;
						if (!flag13)
						{
							continue;
						}
						goto IL_08cc;
					}
					break;
				}
				goto IL_091d;
				IL_091d:
				int num60 = num;
				num2 = -1290579181;
				int num61 = num2 ^ -1290579183;
				num2 = 1872587945 >> num2;
				bool flag14 = num60 == num61;
				num2 <<= 7;
				if (!flag14)
				{
					continue;
				}
				if (1764051428 / num2 == -511641826)
				{
					break;
				}
				base._002Ector();
				while (true)
				{
					int num62 = 1173640381;
					num2 = 1954471369;
					while (true)
					{
						uint num63 = (uint)num62;
						num2 = -886629599;
						nuint[] array14 = array2;
						num2 += 2118317649;
						int num64 = num2 + -1231688050;
						num2 = -554624583 << num2;
						int num65 = ((int[])(object)array14)[num64];
						num2 = 1933300051 / num2;
						switch ((uint)num62 % (uint)num65)
						{
						case 8u:
							break;
						default:
							return;
						case 4u:
						{
							num2 = -1299168123;
							int num75 = num2 ^ -493571476;
							num2 %= 1035040226;
							int num76 = (int)num63 * num75;
							num2 |= 0x452B6C99;
							num62 = num76 ^ (num2 - 232546994);
							num2 = -582786822 + num2;
							continue;
						}
						case 2u:
							goto IL_0a56;
						case 10u:
						{
							nint num69 = num70;
							num2 = -2090145063;
							int num71;
							int num72;
							if (num69 == _200C_200F_200D_200F_200F_202C_200E_200E_200F_200E_200E_202C_200E_202B_200E_200F.())
							{
								num2 |= -1261411133;
								num71 = num2 ^ -436477192;
								num2 >>= 1;
								num72 = num71;
								num2 <<= 0;
							}
							else
							{
								num71 = 693929011;
								num2 = -1888314264;
								num72 = num71;
							}
							num2 = -500945476;
							num2 ^= 0x7DA7573E;
							int num73 = num2 ^ 0x25795B97;
							num2 = -169253792 >> num2;
							int num74 = (int)num63 * num73;
							num2 *= 828789908;
							num62 = num71 ^ num74;
							num2 += 2007065526;
							continue;
						}
						case 7u:
							goto IL_0bb7;
						case 11u:
							goto IL_0c31;
						case 13u:
						{
							IGameInteropProvider gameInteropProvider = _202C_200E_200E_202B_200F_202D_200E_200C_200E_200C_200F_200F_200F_202E_200E_200E.();
							num2 = -1714176100;
							num2 = 1013289154 >> num2;
							gameInteropProvider.InitializeFromAttributes(this);
							nuint[] array16 = array2;
							num2 = -1273492611 << num2;
							int num68 = num2 ^ -1598006304;
							num2 |= -531435630;
							num62 = ((int[])(object)array16)[num68];
							num2 = 439378131 + num2;
							continue;
						}
						case 6u:
							goto IL_0d22;
						case 1u:
							goto IL_0db2;
						case 3u:
						{
							IChatGui chatGui = _200B_200E_202B_202B_200E_202D_200E_200F_200F_200D_200E_200C_200F_200D_200E_200F.();
							num2 = 1930645952;
							string message = _202A_200E_200D_200C_200F_200B_200E_200E_200F_200D_200F_200D_200E_202B_200E_200E.();
							num2 = -1197572160 + num2;
							num2 = -452938362 - num2;
							num2 >>= 19;
							ushort? num66 = null;
							ushort? tagColor = num66;
							num2 = 1691829153 + num2;
							chatGui.PrintError(message, null, tagColor);
							num2 &= -1645122941;
							nuint[] array15 = array2;
							num2 -= 998898659;
							int num67 = num2 ^ -918081895;
							num2 = 137818799 - num2;
							num62 = ((int[])(object)array15)[num67];
							num2 = 1089942023 * num2;
							continue;
						}
						case 9u:
							goto IL_0efc;
						case 0u:
							goto IL_0fa9;
						case 12u:
							goto IL_1042;
						case 5u:
							return;
						}
						break;
						IL_1042:
						IGameInteropProvider gameInteropProvider2 = _202C_200E_200E_202B_200F_202D_200E_200C_200E_200C_200F_200F_200F_202E_200E_200E.();
						num2 = 1117593363;
						ISigScanner sigScanner = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.();
						num2 >>= 6;
						string signature = _200E_200F_200C_202A_200F_200C_200E_202E_200E_200E_200F_200D_200E_202B_200F_200F.();
						num2 = 0x39E2E322 ^ num2;
						nint procAddress = sigScanner.ScanText(signature);
						num2 &= 0x17312841;
						num2 <<= 25;
						CastInfoUpdateTotalDelegate detour = _200D_200F_200E_200C_200E_202B_200E_200E_200E_200D_200E_202E_200E_200E.(this, (nint)__ldftn(CastHook.CastInfoUpdateTotalDetour));
						num2 = -644930254 - num2;
						_CastInfoUpdateTotalHook = gameInteropProvider2.HookFromAddress(procAddress, detour, (IGameInteropProvider.HookBackend)(num2 + -1502553394));
						num2 >>= 16;
						if ((0x656385 ^ num2) == 0)
						{
							goto end_IL_0979;
						}
						num2 += 428841363;
						int num77 = (int)num63 * (num2 - -373779990);
						num2 *= 313754447;
						nuint[] array17 = array2;
						num2 = -1497426735 << num2;
						num62 = num77 ^ ((int[])(object)array17)[num2 ^ 0x40000003];
						num2 = 1558517390 >> num2;
						continue;
						IL_0db2:
						ISigScanner sigScanner2 = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.();
						num2 = 684524571;
						string signature2 = _200D_200F_202B_202D_200E_202A_200F_202B_200F_200C_200E_200E_200F_202A_200E_200E.();
						num2 = -1059431059 & num2;
						nint staticAddressFromSig = sigScanner2.GetStaticAddressFromSig(signature2, num2 - 13108215);
						num2 = -1564959403 ^ num2;
						num70 = staticAddressFromSig;
						num2 <<= 28;
						if (num2 == -1333571857)
						{
							goto end_IL_0979;
						}
						num2 <<= 23;
						int num78 = num2 - -1569934565;
						num2 = -481874575 << num2;
						int num79 = (int)num63 * num78;
						num2 -= -1829363264;
						nuint[] array18 = array2;
						num2 -= 1275081520;
						int num80 = num2 - 72407165;
						num2 -= -455401231;
						int num81 = ((int[])(object)array18)[num80];
						num2 = 766469146 << num2;
						num62 = num79 ^ num81;
						num2 = 1535968729 / num2;
						continue;
						IL_0efc:
						Hook<GetAdjustedCastTimeDelegate> hook = _200B_200E_200F_200B_200E_200D_200F_202B_200F_200F_200E_202D_200E_200D_200E_200F.();
						if (hook == null)
						{
							num2 = -151211597;
							if (1350995835 <= num2)
							{
								goto IL_0024;
							}
							goto IL_0fa9;
						}
						hook.Enable();
						num2 = -784897756;
						if (1413179766 / num2 == 0)
						{
							goto end_IL_0979;
						}
						num2 = -1456097235 % num2;
						int num82 = num2 ^ 0x552E11B2;
						num2 = 1118649982 - num2;
						int num83 = (int)num63 * num82;
						num2 = -961387162 - num2;
						nuint[] array19 = array2;
						int num84 = num2 ^ 0x5C0375F8;
						num2 <<= 21;
						int num85 = ((int[])(object)array19)[num84];
						num2 = -845454657 * num2;
						num62 = num83 ^ num85;
						num2 = -2096000370 % num2;
						continue;
						IL_0a56:
						IGameInteropProvider gameInteropProvider3 = _202C_200E_200E_202B_200F_202D_200E_200C_200E_200C_200F_200F_200F_202E_200E_200E.();
						num2 = 1962071446;
						nint procAddress2 = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.().ScanText(_200F_200E_200D_202A_200F_202A_200F_200E_200E_200F_200E_200F_200F_200F_200F_200E.());
						num2 = 0x2A5AAFF5 & num2;
						num2 = -604821860 ^ num2;
						num2 = -570441774 >> num2;
						GetAdjustedCastTimeDelegate detour2 = _202C_200E_202B_202C_200E_202B_200E_202C_200E_200D_200E_202C_200E_200B_200E_200E.(this, (nint)__ldftn(CastHook.GetAdjustedCastTimeDetour));
						int backend = num2 - -2228289;
						num2 = -1893838908 & num2;
						Hook<GetAdjustedCastTimeDelegate> getAdjustedCastTimeHook = gameInteropProvider3.HookFromAddress(procAddress2, detour2, (IGameInteropProvider.HookBackend)backend);
						num2 <<= 18;
						_GetAdjustedCastTimeHook = getAdjustedCastTimeHook;
						if (num2 == -1918100048)
						{
							goto end_IL_0979;
						}
						num2 = 476944729 - num2;
						int num86 = (int)num63 * (num2 - -1629592111);
						num2 <<= 27;
						nuint[] array20 = array2;
						num2 = 552209007 - num2;
						int num87 = ((int[])(object)array20)[num2 ^ 0x58EA0A6D];
						num2 /= 2011685424;
						num62 = num86 ^ num87;
						continue;
						IL_0fa9:
						Hook<CastInfoUpdateTotalDelegate> hook2 = _202C_200E_200E_200D_200E_200F_200E_200B_200E_202D_200E_200E_200E_200B_200E_200F.();
						num2 = 459137030;
						if (hook2 == null)
						{
							num2 += -103116511;
							num2 = -156377866 << num2;
							if (-1984536521 == num2)
							{
								goto end_IL_0979;
							}
							return;
						}
						hook2.Enable();
						num2 = 1636120273;
						if ((num2 ^ 0x7816B39) == 0)
						{
							goto end_IL_0979;
						}
						nuint[] array21 = array2;
						num2 = -1364306581 + num2;
						int num88 = num2 ^ 0x10338C36;
						num2 = 1787272820 / num2;
						num62 = ((int[])(object)array21)[num88];
						num2 *= 1092690332;
						continue;
						IL_0d22:
						nuint castTimeCurrent = 0u;
						num2 = 1771885492;
						CastTimeCurrent = (float*)castTimeCurrent;
						num2 ^= 0x61AEDB2E;
						if (num2 / 140332637 != 0)
						{
							goto end_IL_0979;
						}
						num2 *= 1238005111;
						int num89 = num2 - -1803376468;
						num2 |= 0x17FB2F80;
						int num90 = (int)num63 * num89;
						num2 -= 1701104523;
						nuint[] array22 = array2;
						int num91 = num2 - 312124420;
						num2 += 596273272;
						int num92 = ((int[])(object)array22)[num91];
						num2 = -436372709 % num2;
						num62 = num90 ^ num92;
						num2 = -1064252760 << num2;
						continue;
						IL_0bb7:
						CastTimeCurrent = (float*)num70;
						num2 = 105914281;
						if (1662799800 <= num2)
						{
							goto end_IL_0979;
						}
						int num93 = num2 + -460935451;
						num2 = -1981456195 ^ num2;
						int num94 = (int)num63 * num93;
						num2 %= -1929760983;
						nuint[] array23 = array2;
						num2 = 397901771 >> num2;
						int num95 = num2 - 374;
						num2 = 1385430409 / num2;
						num62 = num94 ^ ((int[])(object)array23)[num95];
						num2 = 478486417 / num2;
						continue;
						IL_0c31:
						num2 = -1772522732;
						num2 += 515039837;
						_configuration = configuration;
						num2 >>= 30;
						if (num2 == 995343527)
						{
							goto end_IL_0979;
						}
						num2 = 731599585 / num2;
						int num96 = num2 + 1203958527;
						num2 |= -1122512066;
						int num97 = (int)num63 * num96;
						nuint[] array24 = array2;
						num2 *= -1267594158;
						int num98 = num2 ^ 0x89C02DD;
						num2 *= 1726265535;
						int num99 = ((int[])(object)array24)[num98];
						num2 /= -1570964778;
						num62 = num97 ^ num99;
						num2 = 0xC35AA8E ^ num2;
					}
					continue;
					end_IL_0979:
					break;
				}
				break;
				IL_08cc:
				if (-572651615 < num2 * 1999840782)
				{
					break;
				}
				num2 = -64404842;
				num = num2 - -64404844;
				num2 += 450139852;
				goto IL_091d;
			}
		}
	}

	public void Dispose()
	{
		bool[] array2 = default;
		while (true)
		{
			int num = -1395275471;
			uint num2 = 0u;
			num = -1263348575 << num;
			while (true)
			{
				IL_001d:
				uint num3 = num2;
				num = -1742733058;
				int num4 = num + 1742733058;
				num &= 0x6F8B6910;
				bool flag = num3 == (uint)num4;
				num ^= -1577207744;
				if (flag)
				{
					num ^= -1165778235;
					int num5 = num ^ 0x137E1A94;
					num -= 310993943;
					num2 = (uint)num5;
				}
				num = 1187852224;
				if (num >= 2130143396)
				{
					break;
				}
				uint num6 = num2;
				num /= 761085611;
				bool flag2 = num6 == (uint)(num + 0);
				num = -1559674690 + num;
				if (flag2)
				{
					num = 1116223172 * num;
					int num7 = num - 1781914684;
					num = 0x78DD3148 & num;
					nuint num8 = (nuint)num7;
					num = -460678595 >> num;
					if (num >= 171888601)
					{
						break;
					}
					while (true)
					{
						num = -1305594378;
						if (num8 == (nuint)(num ^ -1305594379))
						{
							if (num >= -1073872576)
							{
								break;
							}
							bool[] array = array2;
							int num9 = num - -1305594379;
							num <<= 6;
							((int[])(object)array)[num9] = num - 1417873766;
							num *= -980290736;
							int num10 = num - 2144843772;
							num <<= 10;
							num8 = (nuint)num10;
							num -= 2135424889;
						}
						num = 1044682162;
						nuint num11 = num8;
						int num12 = num - 1044682162;
						num -= 34461053;
						bool flag3 = num11 == (nuint)num12;
						num = 791098404 % num;
						if (flag3)
						{
							num -= 1480694827;
							if ((num ^ -199145039) == 0)
							{
								goto IL_001d;
							}
							int num13 = num ^ -689596424;
							num = 434337588 - num;
							num8 = (nuint)num13;
						}
						num = 1817697232;
						nuint num14 = num8;
						num = 1618129367 >> num;
						bool flag4 = num14 == (nuint)(num + -24688);
						num = 1085064637 * num;
						if (flag4)
						{
							if (num >= -278594525)
							{
								break;
							}
							bool[] array3 = array2;
							int num15 = num ^ -1760104918;
							num += 967694695;
							int num16 = num - -792410228;
							num = -2088564484 - num;
							((int[])(object)array3)[num15] = num16;
							num = 752800617 % num;
							num8 = (nuint)(num ^ 0x2CDED36A);
							num = -878687250 - num;
						}
						num = -1591242638;
						if (num < -1946502546)
						{
							break;
						}
						nuint num17 = num8;
						num &= 0x7BCE740E;
						bool flag5 = num17 == (nuint)(num + -554045437);
						num /= -637872274;
						if (flag5)
						{
							num = 0x3895EAA7 ^ num;
							if (183590091 == num)
							{
								break;
							}
							bool[] array4 = array2;
							int num18 = num - 949349028;
							num = -1883644177 / num;
							((int[])(object)array4)[num18] = num + 286129730;
							num |= -977628298;
							int num19 = num + 7;
							num %= 364491221;
							num8 = (nuint)num19;
							num ^= -830898993;
						}
						num = -1290664334;
						if (231171343 == num)
						{
							break;
						}
						nuint num20 = num8;
						num &= -540234086;
						int num21 = num ^ -1828714986;
						num = -1221784596 % num;
						bool flag6 = num20 == (nuint)num21;
						num *= 255050487;
						if (flag6)
						{
							if (527670325 == num)
							{
								break;
							}
							bool[] array5 = array2;
							num = 0x61A0CFE4 | num;
							int num22 = num - 1940119538;
							num *= -562019484;
							int num23 = num ^ -1714765786;
							num <<= 28;
							((int[])(object)array5)[num22] = num23;
							num &= -878546237;
							int num24 = num + 5;
							num |= -323289184;
							num8 = (nuint)num24;
							num = 1438755002 % num;
						}
						num = -601419216;
						if ((num ^ -1633526499) == 0)
						{
							break;
						}
						bool flag7 = num8 == (nuint)(num ^ -601419215);
						num &= -429802304;
						if (flag7)
						{
							int num25 = num + 1004466180;
							num = -1359522750 / num;
							int[] array6 = new int[num25];
							num *= -2019642231;
							array2 = (bool[])(object)array6;
							num = 1696547262 << num;
							int num26 = num ^ 0x3E837C02;
							num = -1189167119 * num;
							num8 = (nuint)num26;
							num ^= 0x56C5DBB4;
						}
						num = -1749576380;
						if (num >= -227200409)
						{
							break;
						}
						nuint num27 = num8;
						num >>= 11;
						int num28 = num - -854292;
						num >>= 22;
						bool flag8 = num27 == (nuint)num28;
						num <<= 5;
						if (!flag8)
						{
							continue;
						}
						goto IL_0413;
					}
					break;
				}
				goto IL_0456;
				IL_070e:
				Hook<CastInfoUpdateTotalDelegate> hook = _202C_200E_200E_200D_200E_200F_200E_200B_200E_202D_200E_200E_200E_200B_200E_200F.();
				if (hook == null)
				{
					num = -1912987800;
					if ((num ^ -1495756762) == 0)
					{
						break;
					}
					goto IL_0675;
				}
				hook.Disable();
				num = -1212937426;
				if (1690712796 == num)
				{
					break;
				}
				bool[] array7 = array2;
				num |= -1665294982;
				int num29 = num ^ -1078091905;
				num = -1226774836 << num;
				int num30 = ((int[])(object)array7)[num29];
				num |= -513332051;
				goto IL_0517;
				IL_0517:
				int num31 = num30;
				num = 1915677200;
				uint num32 = (uint)num31;
				bool[] array8 = array2;
				num = 0x7B200183 & num;
				int num33 = ((int[])(object)array8)[num + -1914699776];
				num += -318874536;
				uint num34 = (uint)num30 % (uint)num33;
				num %= -413211006;
				switch (num34)
				{
				case 0u:
					break;
				default:
					goto IL_0567;
				case 1u:
					goto IL_0583;
				case 2u:
					goto IL_0675;
				case 3u:
					goto IL_070e;
				case 4u:
					return;
				}
				goto IL_050a;
				IL_0675:
				Hook<GetAdjustedCastTimeDelegate> hook2 = _200B_200E_200F_200B_200E_200D_200F_202B_200F_200F_200E_202D_200E_200D_200E_200F.();
				num = 1423739113;
				num |= -1344705172;
				if (hook2 == null)
				{
					num = -1992466660 | num;
					num = -222003959 * num;
					if (285927126 > num)
					{
						break;
					}
					goto IL_0583;
				}
				hook2.Dispose();
				num = 1098074258;
				if (238792966 * num == 0)
				{
					continue;
				}
				bool[] array9 = array2;
				num = 1935836877 % num;
				int num35 = num + -837762617;
				num = 474669479 - num;
				num30 = ((int[])(object)array9)[num35];
				num += 84939880;
				goto IL_0517;
				IL_0567:
				num &= -1273990071;
				if (num == -780174208)
				{
					continue;
				}
				return;
				IL_0583:
				Hook<CastInfoUpdateTotalDelegate> hook3 = _202C_200E_200E_200D_200E_200F_200E_200B_200E_202D_200E_200E_200E_200B_200E_200F.();
				num = -770499527;
				if (hook3 == null)
				{
					num |= -2003471980;
					if ((num ^ -1325865878) == 0)
					{
						break;
					}
					return;
				}
				hook3.Dispose();
				num = 761393502;
				int num36 = num + -401203749;
				num = -1288717225 / num;
				int num37 = num - 1157151678;
				num >>= 24;
				int num38 = num36 ^ num37;
				int num39 = num + 1152009903;
				num = 1706239343 * num;
				bool flag9 = num38 < num39;
				num &= -1639477232;
				if (!flag9)
				{
					num = -1270318589 % num;
					num30 = num ^ -125968891;
					num |= -1651102256;
				}
				else
				{
					bool[] array10 = array2;
					num = -1325783643;
					int num40 = num ^ -1325783642;
					num ^= 0x19623F95;
					num30 = ((int[])(object)array10)[num40];
					num = 395231776 << num;
				}
				goto IL_0517;
				IL_0413:
				num &= 0x5B7578DE;
				if (num == -590585882)
				{
					break;
				}
				num = -662880729;
				num2 = (uint)(num ^ -662880731);
				num %= -1096292117;
				goto IL_0456;
				IL_050a:
				num30 = 999750933;
				num = -672591940;
				goto IL_0517;
				IL_0456:
				num = -1712456712;
				if (num * 371524691 == 0)
				{
					break;
				}
				uint num41 = num2;
				int num42 = num + 1712456714;
				num = -1661771297 % num;
				bool flag10 = num41 == (uint)num42;
				num = 721864775 / num;
				if (flag10)
				{
					num = 2014605204 * num;
					if ((num ^ 0x4BAC383B) == 0)
					{
						break;
					}
					Hook<GetAdjustedCastTimeDelegate> hook4 = _200B_200E_200F_200B_200E_200D_200F_202B_200F_200F_200E_202D_200E_200D_200E_200F.();
					num = 1217318503;
					if (hook4 == null)
					{
						num = 0x7EE12188 ^ num;
						if (-709147023 << num == 0)
						{
							break;
						}
						goto IL_070e;
					}
					hook4.Disable();
					num = 1588960301;
					goto IL_050a;
				}
			}
		}
	}

	private unsafe int GetAdjustedCastTimeDetour(ActionType actionType, uint actionID, bool applyProcess, byte* castTimeProc)
	{
		while (true)
		{
			nint num = 0;
			int num2 = 1274156857;
			if ((num2 ^ 0x287C420B) == 0)
			{
				continue;
			}
			while (true)
			{
				num2 = 359806149;
				nint num3 = num;
				num2 <<= 11;
				int num4 = num2 ^ -1851381760;
				num2 /= -1081456858;
				bool flag = num3 == num4;
				num2 &= 0xB72C995;
				if (flag)
				{
					num2 ^= -1061731483;
					if (num2 == -164389623)
					{
						break;
					}
					int num5 = num2 ^ -1061731483;
					num2 ^= -835604279;
					num = num5;
					num2 += 12934323;
				}
				num2 = 2142374025;
				if (-1712062149 == num2)
				{
					break;
				}
				nint num6 = num;
				num2 = -103223604 / num2;
				int num7 = num2 + 1;
				num2 |= 0x1386998F;
				if (num6 == num7)
				{
					num2 = 0x5E13DBA0 & num2;
					nuint num8 = (nuint)(num2 - 302160256);
					if (-1334128669 == num2)
					{
						break;
					}
					while (true)
					{
						num2 = 291196824;
						if (2123536797 < num2)
						{
							break;
						}
						bool flag2 = num8 == (nuint)(num2 ^ 0x115B4F99);
						num2 ^= -2105800773;
						if (flag2)
						{
							int num9 = num2 - -1826142173;
							num2 = -2013789188 >> num2;
							bool[] array = (bool[])(object)new int[num9];
							num2 = -2023274855 / num2;
							int num10 = num2 ^ 0xA;
							num2 = 567892821 << num2;
							num8 = (nuint)num10;
							num2 = -392264548 + num2;
						}
						num2 = -109186195;
						if (num2 < -1479859990)
						{
							break;
						}
						nuint num11 = num8;
						num2 ^= 0x2F3F10A7;
						bool flag3 = num11 == (nuint)(num2 - -700259382);
						num2 >>= 28;
						if (flag3)
						{
							if (num2 == -1624652264)
							{
								break;
							}
							int num12 = num2 ^ -4;
							num2 -= -260990423;
							num8 = (nuint)num12;
							num2 -= 1430609025;
						}
						num2 = 1559354761;
						if (num2 == -155949999)
						{
							break;
						}
						nuint num13 = num8;
						num2 >>= 30;
						bool flag4 = num13 == (nuint)(num2 ^ 3);
						num2 &= -670896542;
						if (!flag4)
						{
							continue;
						}
						goto IL_01f3;
					}
					break;
				}
				goto IL_023b;
				IL_023b:
				num2 = -257551134;
				nint num14 = num;
				int num15 = num2 + 257551136;
				num2 <<= 28;
				bool flag5 = num14 == num15;
				num2 ^= 0x1A21B279;
				if (flag5)
				{
					num2 = 608027949 + num2;
					if ((-400713099 ^ num2) == 0)
					{
						break;
					}
					GetAdjustedCastTimeDelegate original = _200B_200E_200F_200B_200E_200D_200F_202B_200F_200F_200E_202D_200E_200D_200E_200F.().Original;
					num2 = 600741144;
					num2 &= 0x87A5A54;
					bool flag6 = applyProcess;
					num2 = 1407984240 >> num2;
					int num16 = _200D_200E_202D_202C_200E_200F_200E_200C_200E_200F_200E_202D_200E_200B_200E_200E.(original, actionType, actionID, flag6, castTimeProc);
					num2 = -2040798937 | num2;
					float num17 = _202D_200E_202C_202E_200E_202C_200E_202C_200E_202B_200F_202E_200E_202A_200E_200E.(_202B_200E_200E_200F_200F_200F_200F_202E_200E_200F_200E_202A_200F_200E_200F_200F.(this));
					int num18 = num2 ^ 0x17EA4A6A;
					num2 += -499375827;
					int value = num18 ^ (num2 - -1832100969);
					num2 %= 169588819;
					byte[] bytes = BitConverter.GetBytes(value);
					num2 /= 437906159;
					float num19 = BitConverter.ToSingle(bytes, num2 ^ 0);
					num2 /= 348193680;
					int num20 = (int)(num17 * num19);
					num2 = -1574118321 * num2;
					int val = num16 - num20;
					num2 %= 831987345;
					int val2 = num2 ^ 0;
					num2 = -1742829626 & num2;
					return Math.Max(val, val2);
				}
				continue;
				IL_01f3:
				if ((0x196E17DB ^ num2) == 0)
				{
					break;
				}
				num2 = -1909133286;
				int num21 = num2 - -1909133288;
				num2 = 0x1CC1E7FA ^ num2;
				num = num21;
				num2 = -419501444 >> num2;
				goto IL_023b;
			}
		}
	}

	private unsafe uint CastInfoUpdateTotalDetour(nint data, uint spellActionID, float processTotal, float processStart)
	{
		bool[] array2 = default;
		while (true)
		{
			int num = 1142534964;
			uint num2 = 0u;
			if ((num ^ -1127483216) == 0)
			{
				continue;
			}
			while (true)
			{
				num = -1958427974;
				if ((-1018116062 ^ num) == 0)
				{
					break;
				}
				uint num3 = num2;
				int num4 = num - -1958427974;
				num >>= 2;
				bool flag = num3 == (uint)num4;
				num *= -444770756;
				if (flag)
				{
					if (num == -2075782094)
					{
						break;
					}
					num /= -499317353;
					int num5 = num - 0;
					num <<= 11;
					num2 = (uint)num5;
					num *= -365234128;
				}
				num = -1556157077;
				if ((num ^ 0x501B1BC) == 0)
				{
					break;
				}
				uint num6 = num2;
				int num7 = num + 1556157078;
				num = -1464112716 ^ num;
				if (num6 == (uint)num7)
				{
					num = 1315390509 - num;
					int num8 = num - 1122090830;
					num /= -1359967900;
					nint num9 = num8;
					if ((0x6246127E ^ num) == 0)
					{
						break;
					}
					while (true)
					{
						num = 19246003;
						if (num == 1598326936)
						{
							break;
						}
						nint num10 = num9;
						int num11 = num ^ 0x125ABB3;
						num *= 967842999;
						bool flag2 = num10 == num11;
						num = 0x29E20E5E | num;
						if (flag2)
						{
							num = -1751005101 ^ num;
							if (-1259615961 == num)
							{
								goto end_IL_0023;
							}
							int num12 = num ^ 0x684696AD;
							num = 129817894 << num;
							num9 = num12;
							num *= 472872390;
						}
						num = 2055301487;
						if ((num ^ 0x62A6FC4) == 0)
						{
							goto end_IL_0023;
						}
						nint num13 = num9;
						int num14 = num ^ 0x7A81696D;
						num = -456615567 + num;
						if (num13 == num14)
						{
							num = -2113541497 >> num;
							if (num == 283241336)
							{
								goto end_IL_0023;
							}
							bool[] array = array2;
							num = 0x4D13D601 & num;
							int num15 = num ^ 0x1C201;
							num = -1503653385 | num;
							int num16 = num + 1503538190;
							num = -1058972029 << num;
							((int[])(object)array)[num15] = num16;
							int num17 = num + -1098907645;
							num ^= -1523714911;
							num9 = num17;
						}
						num = 1686516479;
						if (-1523616601 == num)
						{
							goto end_IL_0023;
						}
						nint num18 = num9;
						num = -483121174 % num;
						if (num18 == num + 483121177)
						{
							num *= 1730277009;
							if (-1528405591 >> num == 0)
							{
								break;
							}
							bool[] array3 = array2;
							num = -994459399 | num;
							int num19 = num - -50731014;
							num = -1834899389 % num;
							int num20 = num ^ 0x113CB1B;
							num = 808180562 * num;
							((int[])(object)array3)[num19] = num20;
							num *= -1317044146;
							num9 = num + -1797550368;
						}
						nint num21 = num9;
						num = 590371003;
						int num22 = num + -590370999;
						num *= 1240370334;
						bool flag3 = num21 == num22;
						num ^= 0x80F2F0C;
						if (flag3)
						{
							num = 2122958468 / num;
							if ((num ^ -1693494172) == 0)
							{
								goto end_IL_0023;
							}
							bool[] array4 = array2;
							num <<= 15;
							((int[])(object)array4)[num + 262146] = num - 1111684200;
							num9 = num + 262149;
							num <<= 9;
						}
						num = -1020143207;
						if (-1877158322 == num)
						{
							goto end_IL_0023;
						}
						nint num23 = num9;
						num |= 0x3ECCE64A;
						int num24 = num ^ -131110;
						num = -905404299 * num;
						bool flag4 = num23 == num24;
						num = 1279615863 / num;
						if (flag4)
						{
							num = -1809541855 | num;
							int num25 = num - -1809541858;
							num ^= 0xA851C62;
							int[] array5 = new int[num25];
							num %= -1812443029;
							array2 = (bool[])(object)array5;
							int num26 = num ^ -1633580735;
							num = -759945059 << num;
							num9 = num26;
							num -= 534829098;
						}
						num = 1156528200;
						if ((0x68BB5B51 ^ num) == 0)
						{
							goto end_IL_0023;
						}
						nint num27 = num9;
						num = 1443347313 * num;
						bool flag5 = num27 == num - -441684029;
						num %= -1391129514;
						if (!flag5)
						{
							continue;
						}
						goto IL_03c4;
					}
					continue;
				}
				goto IL_041d;
				IL_03c4:
				num |= -2059107781;
				if ((-218758193 ^ num) == 0)
				{
					break;
				}
				num = 813778680;
				int num28 = num - 813778678;
				num |= -1582278285;
				num2 = (uint)num28;
				num += -37623426;
				goto IL_041d;
				IL_041d:
				num = -136267100;
				if (num == -1880418770)
				{
					break;
				}
				uint num29 = num2;
				num /= 700044386;
				int num30 = num + 2;
				num = 2136767106 - num;
				bool flag6 = num29 == (uint)num30;
				num -= -224752420;
				if (!flag6)
				{
					continue;
				}
				if (-372152078 < num)
				{
					break;
				}
				num = 540772602;
				uint num31 = *(uint*)(data + (num - 540772598));
				num = 0x1E5B0C3F & num;
				num >>= 20;
				if (num31 == spellActionID)
				{
					num = 1858350073 * num;
					while (true)
					{
						int num32 = 1146569331;
						while (true)
						{
							int num33 = num32;
							num = -239983101;
							uint num34 = (uint)num33;
							bool[] array6 = array2;
							num = 31864641 % num;
							int num35 = num - 31864641;
							num = 0x46EB42E1 & num;
							uint num36 = (uint)num32 % (uint)((int[])(object)array6)[num35];
							num = -473548733 >> num;
							switch (num36)
							{
							case 2u:
								break;
							default:
								goto IL_0509;
							case 1u:
							{
								float* ptr = _200D_200F_200C_200F_200E_200C_200E_200D_200F_202A_200F_200D_200F_202C_200E_200F.();
								num = 419161522;
								nuint num37 = (uint)(num - 419161522);
								num /= -1434568297;
								int num38;
								int num39;
								if (ptr != (float*)num37)
								{
									num38 = num ^ 0x778B2DC2;
									num |= 0xCDEA9C2;
									num39 = num38;
									num <<= 9;
								}
								else
								{
									num38 = 770233309;
									num39 = num38;
									num = -2015092854;
								}
								num = 1342545786;
								num = -371986977 * num;
								int num40 = num + -599133971;
								num = 0x2DD7AD56 & num;
								int num41 = (int)num34 * num40;
								num &= -2116211365;
								num32 = num38 ^ num41;
								num = 977428854 / num;
								continue;
							}
							case 3u:
								goto IL_05d7;
							case 4u:
								goto IL_0650;
							case 0u:
								goto end_IL_04b0;
							}
							break;
							IL_0650:
							float num42 = processTotal;
							num = -828108055;
							num = -587049233 % num;
							Configuration configuration = _202B_200E_200E_200F_200F_200F_200F_202E_200E_200F_200E_202A_200F_200E_200F_200F.(this);
							num |= -355452939;
							float num43 = _202D_200E_202C_202E_200E_202C_200E_202C_200E_202B_200F_202E_200E_202A_200E_200E.(configuration);
							num = -588146075 % num;
							float val = num42 - num43;
							int num44 = num - 2077624310;
							num = -1043799985 + num;
							int value = num44 ^ (num + -1033824325);
							num *= -1951323367;
							byte[] bytes = BitConverter.GetBytes(value);
							int startIndex = num - 398838225;
							num += 1335646969;
							float val2 = BitConverter.ToSingle(bytes, startIndex);
							num |= -1133094725;
							float num45 = Math.Max(val, val2);
							num = 0x71C36C6A & num;
							processTotal = num45;
							num = -1017172310 * num;
							int num46 = num - -1381571197;
							num += 1986289379;
							int num47 = num ^ -720578299;
							num <<= 26;
							int num48 = num46 ^ num47;
							num /= -1235794436;
							int num49 = num + -2039266482;
							num = 0x5EE77A33 & num;
							if (num48 >= num49)
							{
								num %= -175098173;
								num &= -1989554273;
								int num50 = num + 843298834;
								num = -13647500 << num;
								int num51 = (int)num34 * num50;
								bool[] array7 = array2;
								num ^= 0x64052D73;
								int num52 = num ^ -1691685882;
								num -= -306407875;
								num32 = num51 ^ ((int[])(object)array7)[num52];
								num = 0x74207AF3 ^ num;
							}
							else
							{
								num32 = 271805103;
								num = -1150476216;
							}
							continue;
							IL_05d7:
							float* ptr2 = _200D_200F_200C_200F_200E_200C_200E_200D_200F_202A_200F_200D_200F_202C_200E_200F.();
							float num53 = processTotal;
							num = -1209942587;
							*ptr2 = num53;
							if (-1791372110 * num == 0)
							{
								goto end_IL_0023;
							}
							num = 2125262649 >> num;
							int num54 = (int)num34 * (num + 326224325);
							bool[] array8 = array2;
							num /= -1365866809;
							int num55 = num - -2;
							num = 0x5AACF9B5 ^ num;
							int num56 = ((int[])(object)array8)[num55];
							num = 1502914635 + num;
							num32 = num54 ^ num56;
							num /= 1119434887;
							continue;
							IL_0509:
							num += -1815373668;
							if ((-1266894229 ^ num) == 0)
							{
								goto end_IL_0023;
							}
							goto end_IL_04b0;
						}
						continue;
						end_IL_04b0:
						break;
					}
				}
				Hook<CastInfoUpdateTotalDelegate> hook = _202C_200E_200E_200D_200E_200F_200E_200B_200E_202D_200E_200E_200E_200B_200E_200F.();
				num = -580703265;
				CastInfoUpdateTotalDelegate original = hook.Original;
				num ^= -584527586;
				num ^= 0x7687EA84;
				num /= 2101575310;
				float num57 = processTotal;
				num |= -1340624490;
				num *= -2107594578;
				return _202B_200F_202E_200D_200F_200C_200E_200D_200F_200F_200F_200C_200F_200E.(original, data, spellActionID, num57, processStart);
				continue;
				end_IL_0023:
				break;
			}
		}
	}
}
