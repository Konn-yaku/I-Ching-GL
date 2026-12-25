using System;
using System.Runtime.CompilerServices;
using Dalamud.Game;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace SamplePlugin.Hook;

public class ActionRangeHook : IDisposable
{
	private delegate float ActionRangeDelegate(uint a1);

	private Configuration _configuration;

	private Hook<ActionRangeDelegate>? _ActionRangeHook;

	private static readonly uint[] SkipRowIds;

	public unsafe ActionRangeHook(Configuration configuration)
	{
		bool[] array2 = default;
		while (true)
		{
			int num = -776298698;
			nuint num2 = 0u;
			while (true)
			{
				IL_0019:
				num = -156326030;
				while (true)
				{
					IL_0021:
					nuint num3 = num2;
					int num4 = num ^ -156326029;
					num <<= 9;
					bool flag = num3 == (nuint)num4;
					num = -176779362 * num;
					if (flag)
					{
						num = 1360171719 << num;
						int num5 = num - 1360171719;
						num >>= 1;
						uint num6 = (uint)num5;
						if ((0x219646DF ^ (num * 932096201)) == 0)
						{
							break;
						}
						while (true)
						{
							num = 2079616879;
							if (-433726320 == num)
							{
								break;
							}
							uint num7 = num6;
							num ^= 0x33E57A38;
							int num8 = num ^ 0x48111551;
							num = 274008021 % num;
							if (num7 == (uint)num8)
							{
								num = 1423699036 >> num;
								if ((num ^ -577063433) == 0)
								{
									break;
								}
								bool[] array = array2;
								num = -805458066 | num;
								int num9 = num + 805457942;
								num = -65252186 - num;
								int num10 = num + -347390207;
								num = -1612329463 << num;
								((int[])(object)array)[num9] = num10;
								num6 = (uint)(num / -1283725709 + 7);
							}
							num = -736840598;
							if (-694965446 == num)
							{
								goto IL_0019;
							}
							uint num11 = num6;
							num >>= 28;
							int num12 = num - -8;
							num = 0x7D7B5A21 ^ num;
							if (num11 == (uint)num12)
							{
								if (-216164863 < num)
								{
									break;
								}
								bool[] array3 = array2;
								num = 0x4714C34 & num;
								int num13 = num + -1041;
								num += -107096404;
								int num14 = num ^ 0x6A023805;
								num = 1192588506 - num;
								((int[])(object)array3)[num13] = num14;
								num6 = (uint)(num ^ 0x4D779A1C);
								num += 80671037;
							}
							num = -1345088083;
							if ((-1588453210 ^ num) == 0)
							{
								break;
							}
							uint num15 = num6;
							num >>= 15;
							int num16 = num - -41049;
							num <<= 31;
							bool flag2 = num15 == (uint)num16;
							num = 0x3109D373 | num;
							if (flag2)
							{
								num = -1660477327 + num;
								if ((num ^ 0x690D835D) == 0)
								{
									break;
								}
								num %= 495478499;
								int num17 = num + -318776861;
								num = 0x1E8ADE32 ^ num;
								num6 = (uint)num17;
							}
							num = -782027486;
							if (num == -503539883)
							{
								break;
							}
							uint num18 = num6;
							int num19 = num - -782027490;
							num = -1795455104 ^ num;
							if (num18 == (uint)num19)
							{
								num -= -354222195;
								if (-1836194730 >= num)
								{
									goto IL_0021;
								}
								bool[] array4 = array2;
								num >>= 4;
								int num20 = num + -95116079;
								int num21 = num ^ 0xA57C960;
								num <<= 7;
								((int[])(object)array4)[num20] = num21;
								num = 0x5A989BE4 | num;
								int num22 = num + 541221921;
								num >>= 29;
								num6 = (uint)num22;
							}
							num = 153390712;
							if (num / 2103395757 != 0)
							{
								goto IL_0019;
							}
							if (num6 == (uint)(num ^ 0x9248E79))
							{
								num -= -611963574;
								int num23 = num - 765354281;
								num ^= 0x3A1D6C43;
								int[] array5 = new int[num23];
								num = 66861123 * num;
								array2 = (bool[])(object)array5;
								num6 = (uint)(num - 1351113605);
								num ^= 0x353F8647;
							}
							num = 1870113598;
							uint num24 = num6;
							num = 2073664824 / num;
							int num25 = num ^ 2;
							num = 354356423 - num;
							if (num24 == (uint)num25)
							{
								num ^= -1125788784;
								if (num < -2146769201)
								{
									break;
								}
								bool[] array6 = array2;
								num = -950001667 / num;
								int num26 = num - -1;
								num = -526214505 & num;
								((int[])(object)array6)[num26] = num + -832179214;
								num += 2015723495;
								num6 = (uint)(num - 2015723491);
								num = -536525196 + num;
							}
							num = 1986997373;
							if ((num ^ -258742050) == 0)
							{
								break;
							}
							uint num27 = num6;
							num = -1299066173 ^ num;
							int num28 = num ^ -989921604;
							num = 96692548 >> num;
							bool flag3 = num27 == (uint)num28;
							num = -1374655037 + num;
							if (flag3)
							{
								num = 1220652325 - num;
								if (79400084 <= num)
								{
									break;
								}
								bool[] array7 = array2;
								num = -1150076862 / num;
								int num29 = num + 0;
								num = 0x78A08463 & num;
								int num30 = num ^ 6;
								num = 0x17025DF3 ^ num;
								((int[])(object)array7)[num29] = num30;
								num <<= 22;
								int num31 = num - 2092957693;
								num = -1350715002 << num;
								num6 = (uint)num31;
								num = 0x36318035 & num;
							}
							num = -1889093160;
							if (-2127703859 == num)
							{
								break;
							}
							uint num32 = num6;
							num = 851481764 - num;
							int num33 = num + 1554392379;
							num |= 0x215C9075;
							bool flag4 = num32 == (uint)num33;
							num = 47701352 + num;
							if (!flag4)
							{
								continue;
							}
							goto IL_0480;
						}
						break;
					}
					goto IL_04d3;
					IL_0480:
					if (-935427147 << num <= -859701612)
					{
						break;
					}
					num = -2122412799;
					num2 = (nuint)(num - -2122412801);
					num ^= 0x73D466F;
					goto IL_04d3;
					IL_04d3:
					num = -444568972;
					if (num + -906049951 == 0)
					{
						break;
					}
					nuint num34 = num2;
					num %= -390466603;
					int num35 = num ^ -54102369;
					num <<= 4;
					bool flag5 = num34 == (nuint)num35;
					num = -1491249548 * num;
					if (flag5)
					{
						num >>= 3;
						if (num == -367173183)
						{
							continue;
						}
						num = -2034599832 / num;
						int num36 = num + -49;
						num = -257846265 * num;
						num2 = (nuint)num36;
						num = 94573430 - num;
					}
					num = 324080601;
					if (-632090813 == num)
					{
						break;
					}
					goto IL_0563;
				}
				break;
				IL_0563:
				nuint num37 = num2;
				num = 1601068239 >> num;
				int num38 = num ^ 0x2D;
				num *= 702020963;
				if (num37 != (nuint)num38)
				{
					continue;
				}
				if (462397284 == (num | -449239716))
				{
					break;
				}
				num = -1768261172;
				base._002Ector();
				num = 1385901571 % num;
				while (true)
				{
					int num39 = 328017503;
					num = 1384866025;
					while (true)
					{
						int num40 = num39;
						num = 2123521829;
						uint num41 = (uint)num40;
						num >>= 26;
						int num42 = ((int[])(object)array2)[num ^ 0x1F];
						num ^= -1787334303;
						uint num43 = (uint)num39 % (uint)num42;
						num -= -1578785040;
						switch (num43)
						{
						case 4u:
							break;
						default:
							goto end_IL_05c3;
						case 1u:
							goto IL_063e;
						case 0u:
							goto IL_0787;
						case 5u:
							goto IL_0882;
						case 2u:
							goto IL_0999;
						case 3u:
							return;
						}
						break;
						IL_0999:
						Hook<ActionRangeDelegate> hook = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this);
						num = -1540754268;
						if (hook == null)
						{
							num = 266048224 >> num;
							if (-671407269 >= num)
							{
								goto end_IL_0019;
							}
							return;
						}
						hook.Enable();
						num = 1352375261;
						if (1835027017 << num == 0)
						{
							goto end_IL_0019;
						}
						num = -1897822116 | num;
						int num44 = (int)num41 * (num ^ 0x249FE09E);
						num %= 380587732;
						bool[] array8 = array2;
						num /= -694830906;
						int num45 = num + 4;
						num %= -1121384158;
						int num46 = ((int[])(object)array8)[num45];
						num *= -485211587;
						num39 = num44 ^ num46;
						continue;
						IL_0882:
						num = -1359963400;
						_configuration = configuration;
						int num47 = num - -268545866;
						num -= -623868057;
						int num48 = num - 1972312718;
						num /= 637627065;
						int num49 = num47 + num48;
						num *= -1045670511;
						int num50 = num + -1256580489;
						num -= -1138246157;
						bool flag6 = num49 < num50;
						num = -1694179584 + num;
						if (!flag6)
						{
							num <<= 30;
							if (286495233 < num)
							{
								goto end_IL_0019;
							}
							int num51 = num ^ -2053594386;
							num *= -1263617009;
							int num52 = (int)num41 * num51;
							bool[] array9 = array2;
							num = -1616162536 - num;
							int num53 = num + 1616162537;
							num += 547732477;
							int num54 = ((int[])(object)array9)[num53];
							num /= 180592780;
							num39 = num52 ^ num54;
						}
						else
						{
							num = 344134402;
							int num55 = num - -419469799;
							num += -1961531724;
							int num56 = (int)num41 * num55;
							bool[] array10 = array2;
							num = -2094897543 * num;
							int num57 = num - 2075921157;
							num = -1472213100 & num;
							int num58 = ((int[])(object)array10)[num57];
							num %= 872092190;
							num39 = num56 ^ num58;
						}
						continue;
						IL_0787:
						num = -1477532094;
						IGameInteropProvider gameInteropProvider = _202C_200E_200E_202B_200F_202D_200E_200C_200E_200C_200F_200F_200F_202E_200E_200E.();
						num *= -405056821;
						ISigScanner sigScanner = _200E_200E_202E_202D_200E_200E_200F_200C_200F_200E_200F_200D_200E_202A_200F_200E.();
						num = -2121501722 % num;
						num = -778117902 & num;
						Configuration configuration2 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num = -404308739 << num;
						string signature = _202C_200E_202E_200C_200F_200D_200F_200D_200F_200E_200E_202B_200E_200F_200F_200E.(configuration2);
						num |= 0x1DD72816;
						nint procAddress = sigScanner.ScanText(signature);
						num >>= 7;
						num <<= 21;
						_ActionRangeHook = gameInteropProvider.HookFromAddress(procAddress, _200B_200E_200E_200C_200E_200C_200E_202A_200E_200E_200E_202E_200E_200E.(this, (nint)__ldftn(ActionRangeHook.ActionRangeDetour)), (IGameInteropProvider.HookBackend)(num + 905969664));
						num <<= 14;
						if (num >= 721679523)
						{
							goto end_IL_0019;
						}
						int num59 = num - 1667842115;
						num = -562075585 ^ num;
						int num60 = (int)num41 * num59;
						num &= 0x1737B90A;
						bool[] array11 = array2;
						num %= -716928237;
						int num61 = num + -372713480;
						num = 1636636606 - num;
						int num62 = ((int[])(object)array11)[num61];
						num = 0x2BF7D108 & num;
						num39 = num60 ^ num62;
						num *= 540802862;
						continue;
						IL_063e:
						IGameInteropProvider gameInteropProvider2 = _202C_200E_200E_202B_200F_202D_200E_200C_200E_200C_200F_200F_200F_202E_200E_200E.();
						num = 121059407;
						num = 1427774841 % num;
						gameInteropProvider2.InitializeFromAttributes(this);
						if (num >= 1975330824)
						{
							goto end_IL_0019;
						}
						bool[] array12 = array2;
						int num63 = num ^ 0x5BAB216;
						num *= -1050986321;
						int num64 = ((int[])(object)array12)[num63];
						num = -815915708 - num;
						bool[] array13 = array2;
						int num65 = num + 1397882475;
						num = 2100421050 >> num;
						int num66 = ((int[])(object)array13)[num65];
						num = -377353674 >> num;
						int num67 = num64 + num66;
						bool[] array14 = array2;
						num /= -378726178;
						int num68 = num - 0;
						num -= -1966246352;
						int num69 = ((int[])(object)array14)[num68];
						num = 530201090 * num;
						bool flag7 = num67 < num69;
						num %= -497756387;
						if (flag7)
						{
							num = -438029847 * num;
							if ((num ^ -1999135301) == 0)
							{
								goto end_IL_0019;
							}
							int num70 = num ^ 0x3FA4640;
							num = 2146220129 >> num;
							int num71 = (int)num41 * num70;
							num = 1354893639 % num;
							bool[] array15 = array2;
							num = 0x76955432 | num;
							num39 = num71 ^ ((int[])(object)array15)[num ^ 0x76955CB8];
							num = 0x7DC232D2 ^ num;
						}
						else
						{
							num = 1199873918;
							int num72 = num + 1773809139;
							num <<= 17;
							int num73 = (int)num41 * num72;
							bool[] array16 = array2;
							num /= -1852718967;
							num39 = num73 ^ ((int[])(object)array16)[num + 3];
						}
					}
					continue;
					end_IL_05c3:
					break;
				}
				num <<= 20;
				if (num >= -1010740440)
				{
					continue;
				}
				return;
				continue;
				end_IL_0019:
				break;
			}
		}
	}

	public void Dispose()
	{
		nint[] array2 = default;
		while (true)
		{
			nint num = 0;
			int num2 = -151713476;
			if ((num2 ^ 0x4559AAA1) == 0)
			{
				continue;
			}
			while (true)
			{
				IL_0025:
				num2 = -152513277;
				if (num2 >= 743950629)
				{
					break;
				}
				nint num3 = num;
				num2 |= 0x7B3095C9;
				if (num3 == (num2 ^ -469558))
				{
					num2 = 1243225362 >> num2;
					int num4 = num2 + -607043;
					num2 = 32099336 * num2;
					nint num5 = num4;
					num2 %= -1673871896;
					if (num2 >= -47227139)
					{
						break;
					}
					while (true)
					{
						num2 = -1653560286;
						if (num2 + 146872398 == 0)
						{
							break;
						}
						nint num6 = num5;
						num2 >>= 24;
						int num7 = num2 + 99;
						num2 ^= -1551361741;
						if (num6 == num7)
						{
							if ((num2 & -1898019555) == 0)
							{
								break;
							}
							num2 = -1437568243 >> num2;
							int num8 = num2 - -87744;
							num2 = -365678358 + num2;
							num5 = num8;
							num2 /= 1966179132;
						}
						num2 = -637354231;
						if (-493239348 <= num2)
						{
							break;
						}
						nint num9 = num5;
						num2 += -1999549281;
						int num10 = num2 - 1658063781;
						num2 *= 442473813;
						bool flag = num9 == num10;
						num2 = 0x4DAA274F ^ num2;
						if (flag)
						{
							num2 = -1199749600 / num2;
							if ((-503559075 ^ num2) == 0)
							{
								goto IL_0025;
							}
							nint[] array = array2;
							num2 %= 690715026;
							int num11 = num2 ^ 1;
							num2 = 792628345 + num2;
							int num12 = num2 - 707232367;
							num2 = -894522298 * num2;
							((int[])(object)array)[num11] = num12;
							num2 = -1203144242 + num2;
							int num13 = num2 - -1643958560;
							num2 = -2100918282 | num2;
							num5 = num13;
							num2 = -498815488 - num2;
						}
						num2 = -1406250954;
						if ((0x6EF47B18 ^ num2) == 0)
						{
							break;
						}
						nint num14 = num5;
						num2 >>= 4;
						int num15 = num2 + 87890686;
						num2 = 0x4A257A54 & num2;
						bool flag2 = num14 == num15;
						num2 -= 1501275618;
						if (flag2)
						{
							num2 = -1251883290 << num2;
							int[] array3 = new int[num2 + -2147483646];
							num2 ^= 0x6421465A;
							array2 = (nint[])(object)array3;
							num2 = 1405284861 * num2;
							num5 = num2 - 1179730160;
						}
						num2 = 1377500822;
						if ((0x359EE764 & num2) == 0)
						{
							break;
						}
						nint num16 = num5;
						int num17 = num2 + -1377500820;
						num2 = 962987995 << num2;
						bool flag3 = num16 == num17;
						num2 = 549215586 * num2;
						if (flag3)
						{
							num2 |= -1746221651;
							if (107817653 + num2 == 0)
							{
								break;
							}
							nint[] array4 = array2;
							num2 >>= 16;
							((int[])(object)array4)[num2 + 18454] = num2 + 18457;
							num2 /= 1375868784;
							int num18 = num2 + 3;
							num2 = 202554761 >> num2;
							num5 = num18;
							num2 = 1173297770 * num2;
						}
						num2 = -144799991;
						if ((num2 ^ -775811926) == 0)
						{
							break;
						}
						nint num19 = num5;
						int num20 = num2 + 144799995;
						num2 = 34607719 - num2;
						bool flag4 = num19 == num20;
						num2 %= -2145423073;
						if (!flag4)
						{
							continue;
						}
						goto IL_0312;
					}
					break;
				}
				goto IL_0358;
				IL_0465:
				int num21 = 1863915934;
				num2 = -46370969;
				goto IL_0472;
				IL_04e7:
				num2 = -1757044946;
				Hook<ActionRangeDelegate> hook = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this);
				if (hook == null)
				{
					num2 <<= 0;
					num2 = -866128882 * num2;
					if (-127735192 / num2 != 0)
					{
						break;
					}
					return;
				}
				hook.Dispose();
				num2 = -445547595;
				if ((num2 ^ 0x38C395AE) == 0)
				{
					continue;
				}
				nint[] array5 = array2;
				int num22 = num2 + 445547596;
				num2 |= 0x11C3382D;
				num21 = ((int[])(object)array5)[num22];
				num2 &= 0x375C8793;
				goto IL_0472;
				IL_0472:
				int num23 = num21;
				num2 = -1190452897;
				uint num24 = (uint)num23;
				num2 = -1645721456 ^ num2;
				nint[] array6 = array2;
				num2 = -992665862 & num2;
				int num25 = num2 ^ 0x4C108CA;
				num2 <<= 0;
				int num26 = ((int[])(object)array6)[num25];
				num2 = 1310117438 + num2;
				switch ((uint)num21 % (uint)num26)
				{
				case 2u:
					break;
				default:
					goto IL_04be;
				case 1u:
					goto IL_04e7;
				case 0u:
					return;
				}
				goto IL_0465;
				IL_0312:
				if (-537165527 == num2)
				{
					break;
				}
				num2 = 583390306;
				int num27 = num2 - 583390304;
				num2 = -1375373132 | num2;
				num = num27;
				goto IL_0358;
				IL_04be:
				num2 = -433143125 % num2;
				if (-626661836 >= num2)
				{
					break;
				}
				return;
				IL_0358:
				num2 = -841230983;
				if (-73364954 == num2)
				{
					break;
				}
				nint num28 = num;
				num2 <<= 23;
				bool flag5 = num28 == num2 - -1132462080;
				num2 /= 1759062720;
				if (flag5)
				{
					num2 = 776293842 >> num2;
					int num29 = num2 + -776293841;
					num2 /= 14934321;
					num = num29;
					num2 -= -1559687777;
				}
				num2 = -2134403310;
				if (-730067955 == num2)
				{
					break;
				}
				nint num30 = num;
				num2 &= -898866210;
				int num31 = num2 + 2143026416;
				num2 += 204993655;
				if (num30 == num31)
				{
					num2 = -912723958 / num2;
					if ((num2 ^ -1396831288) == 0)
					{
						break;
					}
					num2 = 559456546;
					Hook<ActionRangeDelegate> hook2 = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this);
					num2 %= 1960978122;
					if (hook2 == null)
					{
						num2 = -466561466 | num2;
						num2 /= -1727463894;
						if (1938217585 == num2)
						{
							break;
						}
						goto IL_04e7;
					}
					hook2.Disable();
					num2 = -1375881358;
					goto IL_0465;
				}
			}
		}
	}

	private float ActionRangeDetour(uint a1)
	{
		bool[] array2 = default;
		float num77 = default;
		Lumina.Excel.Sheets.Action action4 = default;
		while (true)
		{
			int num = -2075343687;
			nint num2 = 0;
			if (-1951104137 < num)
			{
				continue;
			}
			while (true)
			{
				IL_001a:
				num = 1182953866;
				if (1520697352 < num)
				{
					break;
				}
				bool flag = num2 == num + -1182953865;
				num |= -528296155;
				if (flag)
				{
					num = 1068913594 * num;
					int num3 = num + -417313318;
					num = -1522695902 - num;
					uint num4 = (uint)num3;
					num = 1664912020 * num;
					if (1244039629 + num == 0)
					{
						break;
					}
					while (true)
					{
						num = 1815819674;
						if (-2058404880 + num == 0)
						{
							break;
						}
						uint num5 = num4;
						num *= 2114208045;
						int num6 = num ^ -1318287855;
						num -= 259007874;
						bool flag2 = num5 == (uint)num6;
						num = 2086242473 * num;
						if (flag2)
						{
							num <<= 24;
							bool[] array = array2;
							int num7 = num - 268435455;
							num = 108040621 + num;
							((int[])(object)array)[num7] = num + 1341518698;
							num >>= 16;
							int num8 = num + -5740;
							num = -635189070 % num;
							num4 = (uint)num8;
							num = 0x275F35CB & num;
						}
						num = -2109587591;
						if (-1803499327 % num == 0)
						{
							break;
						}
						uint num9 = num4;
						num *= -288928859;
						bool flag3 = num9 == (uint)(num ^ 0x325A5BF4);
						num = -1403988658 << num;
						if (flag3)
						{
							num = -1498989768 - num;
							if (-530574095 >= num)
							{
								break;
							}
							bool[] array3 = array2;
							num = -1333309155 % num;
							int num10 = num ^ -57565326;
							num /= -332349695;
							int num11 = num - -2136037546;
							num = 0x75B430D | num;
							((int[])(object)array3)[num10] = num11;
							num <<= 29;
							int num12 = num + 1610612746;
							num = -1095335107 ^ num;
							num4 = (uint)num12;
							num ^= 0x70BD3C6E;
						}
						num = -380450654;
						if (2041399303 + num == 0)
						{
							break;
						}
						uint num13 = num4;
						num = -1103212877 % num;
						int num14 = num ^ -342311576;
						num = -1955703966 << num;
						if (num13 == (uint)num14)
						{
							if ((num ^ -137165699) == 0)
							{
								break;
							}
							bool[] array4 = array2;
							num = 1647611109 << num;
							int num15 = num + -1647611104;
							num = -267969848 * num;
							int num16 = num - 1593097365;
							num = 0x544F1965 & num;
							((int[])(object)array4)[num15] = num16;
							num >>= 31;
							num4 = (uint)(num - -8);
						}
						num = 1095636007;
						if ((-594188877 ^ num) == 0)
						{
							break;
						}
						uint num17 = num4;
						num = -1742643779 & num;
						bool flag4 = num17 == (uint)(num + -5143);
						num = 446941369 * num;
						if (flag4)
						{
							bool[] array5 = array2;
							int num18 = num ^ -1520798031;
							num %= -108184530;
							int num19 = num ^ -1312027251;
							num = 908874987 << num;
							((int[])(object)array5)[num18] = num19;
							num4 = (uint)(num ^ -704643057);
							num = -1341197883 ^ num;
						}
						uint num20 = num4;
						num = -1820515701;
						int num21 = num ^ -1820515705;
						num = 1750410133 >> num;
						if (num20 == (uint)num21)
						{
							num ^= 0x3303A52D;
							if (67376298 == num)
							{
								break;
							}
							bool[] array6 = array2;
							int num22 = num - 856600447;
							num -= 1473605232;
							((int[])(object)array6)[num22] = num - 1450030055;
							num4 = (uint)(num ^ -617004780);
							num = -168900845 & num;
						}
						num = 1863921948;
						if (-1342810851 == num)
						{
							break;
						}
						if (num4 == (uint)(num + -1863921946))
						{
							num = 0x4EC8C2B0 ^ num;
							if (-1920589480 == num)
							{
								break;
							}
							((int[])(object)array2)[num ^ 0x21D1F3AC] = num ^ 0x21D1F3BD;
							num = -1687430620 * num;
							int num23 = num ^ -2014659533;
							num = 696003265 - num;
							num4 = (uint)num23;
						}
						num = -1293957238;
						if (-1435579687 << num == 0)
						{
							goto IL_001a;
						}
						uint num24 = num4;
						num = -1687412805 & num;
						int num25 = num ^ -1840511093;
						num = -822086387 / num;
						if (num24 == (uint)num25)
						{
							int num26 = num ^ 0x10;
							num &= 0x7164425D;
							array2 = (bool[])(object)new int[num26];
							num = 0x26240CB2 & num;
							int num27 = num ^ 2;
							num = -291279111 + num;
							num4 = (uint)num27;
							num &= 0x76DC71F7;
						}
						num = 202551768;
						if (45032680 > num)
						{
							break;
						}
						uint num28 = num4;
						int num29 = num ^ 0xC12B1D0;
						num = 1399209091 << num;
						bool flag5 = num28 == (uint)num29;
						num = 1031415953 + num;
						if (flag5)
						{
							num *= 771179907;
							if (num == -815173549)
							{
								break;
							}
							bool[] array7 = array2;
							num = -333254509 * num;
							int num30 = num ^ -108436913;
							num = -281929379 + num;
							int num31 = num - 1923796298;
							num |= 0x7156D6CF;
							((int[])(object)array7)[num30] = num31;
							int num32 = num - -100663322;
							num += -96680780;
							num4 = (uint)num32;
						}
						num = 197870347;
						if (-204520645 / num == 0)
						{
							break;
						}
						uint num33 = num4;
						int num34 = num - 197870347;
						num *= -1781511468;
						bool flag6 = num33 == (uint)num34;
						num /= 918819892;
						if (flag6)
						{
							num ^= -359094001;
							if ((-1473878324 ^ num) == 0)
							{
								break;
							}
							num = -979377117 ^ num;
							int num35 = num ^ 0x2F074D2C;
							num = 1789441741 / num;
							num4 = (uint)num35;
						}
						num = -811261397;
						if (num + -840621882 == 0)
						{
							break;
						}
						uint num36 = num4;
						num = -1148087263 % num;
						int num37 = num - -336825883;
						num = 791163283 - num;
						bool flag7 = num36 == (uint)num37;
						num = -2141941439 & num;
						if (flag7)
						{
							num = 0x7049D6B1 | num;
							bool[] array8 = array2;
							num &= -1934129170;
							int num38 = num + -1148817;
							num = 445070298 << num;
							int num39 = num + -978422678;
							num |= -642418441;
							((int[])(object)array8)[num38] = num39;
							num %= -38458379;
							int num40 = num ^ -31856458;
							num >>= 13;
							num4 = (uint)num40;
							num = 1182826822 >> num;
						}
						num = -637320055;
						if ((0x1BA7E1A7 ^ num) == 0)
						{
							break;
						}
						uint num41 = num4;
						int num42 = num ^ -637320061;
						num /= -450431953;
						bool flag8 = num41 == (uint)num42;
						num |= 0x1550D9AE;
						if (flag8)
						{
							num = -298600940 % num;
							if ((-1206649848 ^ num) == 0)
							{
								break;
							}
							bool[] array9 = array2;
							int num43 = num ^ -298600932;
							int num44 = num + -815834752;
							num ^= 0x49C16D51;
							((int[])(object)array9)[num43] = num44;
							num = 1628604216 + num;
							num4 = (uint)(num ^ 0x9056276);
							num %= -218813286;
						}
						num = 632480390;
						if ((0xDAB1B4C ^ num) == 0)
						{
							break;
						}
						uint num45 = num4;
						num = 407562296 << num;
						int num46 = num ^ 0x12BA0E0B;
						num = -1439920815 + num;
						if (num45 == (uint)num46)
						{
							if (1741486587 <= num)
							{
								break;
							}
							bool[] array10 = array2;
							num <<= 10;
							int num47 = num + 1704115209;
							num >>= 31;
							int num48 = num ^ 0xBDEC576;
							num = -1671340841 ^ num;
							((int[])(object)array10)[num47] = num48;
							num = 63273314 + num;
							int num49 = num - 1734614142;
							num = -1525035603 ^ num;
							num4 = (uint)num49;
						}
						uint num50 = num4;
						num = 457870779;
						int num51 = num - 457870775;
						num |= -295019089;
						if (num50 == (uint)num51)
						{
							num <<= 1;
							if (num == 2029993565)
							{
								break;
							}
							bool[] array11 = array2;
							num = 0x6F27FA22 & num;
							int num52 = num + -1845869088;
							int num53 = num - 651211972;
							num %= -17254781;
							((int[])(object)array11)[num52] = num53;
							num = 0x736A1046 ^ num;
							int num54 = num + -1919638561;
							num *= -525402300;
							num4 = (uint)num54;
						}
						num = 1953046114;
						if ((num ^ 0x69540056) == 0)
						{
							break;
						}
						uint num55 = num4;
						num = 0x3CA3DE50 & num;
						int num56 = num - 874585658;
						num = 352212942 >> num;
						bool flag9 = num55 == (uint)num56;
						num = -1167033277 & num;
						if (flag9)
						{
							num -= 1533108349;
							if (num == 1293227688)
							{
								break;
							}
							bool[] array12 = array2;
							num |= -1045009064;
							int num57 = num + 172032039;
							num = 1886094176 << num;
							int num58 = num - -1192584424;
							num ^= 0x6283BB2D;
							((int[])(object)array12)[num57] = num58;
							num ^= -1814578141;
							num4 = (uint)(num + 246151417);
						}
						num = 316064775;
						uint num59 = num4;
						num = -1947875235 % num;
						int num60 = num + 51486600;
						num %= -1964147197;
						bool flag10 = num59 == (uint)num60;
						num %= 1994054409;
						if (flag10)
						{
							num /= -306623479;
							bool[] array13 = array2;
							num = 0x665AA6F8 & num;
							int num61 = num + 13;
							int num62 = num - -1838546735;
							num %= -870356560;
							((int[])(object)array13)[num61] = num62;
							num = 930491338 - num;
							num4 = (uint)(num - 930491322);
							num = -175228535 >> num;
						}
						num = -1738209326;
						if (12482068 == num)
						{
							break;
						}
						uint num63 = num4;
						num |= 0x570325BA;
						int num64 = num - -546887702;
						num = -1906161948 / num;
						bool flag11 = num63 == (uint)num64;
						num = 0x2E62EC96 | num;
						if (flag11)
						{
							num %= -702068239;
							if (num / -812379409 != 0)
							{
								break;
							}
							bool[] array14 = array2;
							num /= 1870155166;
							((int[])(object)array14)[num + 14] = num - 1525028917;
							num = -1590456877 ^ num;
							int num65 = num ^ -1590456894;
							num &= -1520874105;
							num4 = (uint)num65;
						}
						num = 337930868;
						if ((-855652246 ^ num) == 0)
						{
							break;
						}
						uint num66 = num4;
						num = 2102202002 >> num;
						bool flag12 = num66 == (uint)(num + -1991);
						num *= -888122780;
						if (flag12)
						{
							bool[] array15 = array2;
							num ^= -828982732;
							int num67 = num + -1431456985;
							num %= -1052912275;
							int num68 = num - -192279257;
							num = -1426451503 & num;
							((int[])(object)array15)[num67] = num68;
							num &= -937084552;
							int num69 = num + -66;
							num *= -48908064;
							num4 = (uint)num69;
							num = 2146989779 << num;
						}
						num = -428732179;
						if (1499447824 == num)
						{
							break;
						}
						uint num70 = num4;
						num = 960217812 << num;
						int num71 = num - 2019196923;
						num &= 0x43CFD9A3;
						bool flag13 = num70 == (uint)num71;
						num -= 1103235674;
						if (flag13)
						{
							num |= 0x74E41F1A;
							if ((-2082651726 ^ num) == 0)
							{
								break;
							}
							bool[] array16 = array2;
							int num72 = num + 18055237;
							num = 1335022074 - num;
							((int[])(object)array16)[num72] = num - -367496443;
							num4 = (uint)(num ^ 0x50A6523A);
							num = 685607965 + num;
						}
						num = 1480831039;
						if (num - -232010572 == 0)
						{
							break;
						}
						uint num73 = num4;
						num &= 0x74811609;
						int num74 = num - 1342246903;
						num &= 0x73104E37;
						bool flag14 = num73 == (uint)num74;
						num &= 0x412768CB;
						if (!flag14)
						{
							continue;
						}
						goto IL_0b0b;
					}
					break;
				}
				goto IL_0b5b;
				IL_0b0b:
				if (num * 909710558 == 0)
				{
					break;
				}
				num = -1604486745;
				int num75 = num ^ -1604486747;
				num = 0x6B598A05 & num;
				num2 = num75;
				num = -719486607 * num;
				goto IL_0b5b;
				IL_1125:
				float num76 = num77;
				num = 1245544688;
				int num78 = num + 841361585;
				num = 729385705 >> num;
				int num79 = num + 1008959016;
				num = -1846016108 * num;
				int value = num78 ^ num79;
				num = 0x164201B2 ^ num;
				byte[] bytes = BitConverter.GetBytes(value);
				num += 1638882872;
				float num80 = BitConverter.ToSingle(bytes, num - 326291326);
				num = -2066326933 ^ num;
				return num76 + num80;
				IL_0b5b:
				num = -1881637904;
				nint num81 = num2;
				int num82 = num + 1881637904;
				num -= -1094401749;
				bool flag15 = num81 == num82;
				num = -888786520 * num;
				if (flag15)
				{
					num &= -101246317;
					if ((0x4C286B99 ^ num) == 0)
					{
						break;
					}
					num = -1502205697 + num;
					int num83 = num ^ 0x37C62AFE;
					num &= -790833653;
					num2 = num83;
					num += -1054046506;
				}
				num = -203375139;
				if (num < -212197573)
				{
					continue;
				}
				nint num84 = num2;
				num = 0x3FBACE15 & num;
				int num85 = num + -866159635;
				num = 0xC224083 | num;
				if (num84 != num85)
				{
					continue;
				}
				if (-109302322 > num)
				{
					break;
				}
				num = 1265264773;
				int num86 = num - -1113455522;
				num >>= 10;
				if (300828468 < num86)
				{
					if ((-559979975 ^ num) == 0)
					{
						break;
					}
					goto IL_1125;
				}
				IDataManager dataManager = _202B_200F_202C_200F_200F_202C_200E_202A_200E_200B_200E_200E_200F_202E_200E_200E.();
				num = -782648838;
				num += 949477676;
				ClientLanguage? clientLanguage = null;
				ClientLanguage? language = clientLanguage;
				num = 709766895 >> num;
				num = -1720386548 % num;
				ExcelSheet<Lumina.Excel.Sheets.Action> excelSheet = dataManager.GetExcelSheet<Lumina.Excel.Sheets.Action>(language);
				num ^= 0x239C6740;
				num -= 1790128828;
				Lumina.Excel.Sheets.Action? action2;
				if (excelSheet == null)
				{
					num = 1686990727 << num;
					num = 1911755919 / num;
					if (421674770 + num == 0)
					{
						break;
					}
					num = 222373556 - num;
					Lumina.Excel.Sheets.Action? action = null;
					num += 387016100;
					if (-1254703432 >= num)
					{
						break;
					}
					action2 = action;
					num = 1922217412 % num;
				}
				else
				{
					num = -2021671883;
					action2 = excelSheet.GetRowOrDefault(a1);
				}
				Lumina.Excel.Sheets.Action? action3 = action2;
				num = -229016033;
				while (true)
				{
					int num87 = 2119903210;
					while (true)
					{
						int num88 = num87;
						num = 1072068889;
						uint num89 = (uint)num88;
						switch ((uint)num87 % (uint)((int[])(object)array2)[num - 1072068889])
						{
						case 10u:
							break;
						default:
							num = 166368924 * num;
							goto IL_1fc0;
						case 3u:
							goto IL_0dc5;
						case 9u:
							goto IL_0fad;
						case 0u:
							goto IL_10ed;
						case 1u:
							goto IL_1246;
						case 5u:
							goto IL_1371;
						case 12u:
							goto IL_157c;
						case 2u:
							goto IL_162b;
						case 14u:
							goto IL_17db;
						case 4u:
							goto IL_18ac;
						case 13u:
							goto IL_197c;
						case 6u:
							goto IL_1a38;
						case 8u:
							goto IL_1aec;
						case 15u:
							goto IL_1b93;
						case 7u:
							goto IL_1dc5;
						case 11u:
							goto IL_1e8d;
						case 16u:
							goto IL_1fc0;
						}
						break;
						IL_1e8d:
						num = -420964069;
						int num90 = num - 817556043;
						num %= -1027915993;
						if (-1169545777 == num90)
						{
							num ^= 0x5294C43B;
							if (-1804964476 + num == 0)
							{
								goto end_IL_0d47;
							}
							goto IL_18fd;
						}
						goto IL_1eda;
						IL_1a93:
						num = 1096708040;
						Lumina.Excel.Sheets.Action value2 = action3.Value;
						num -= -179238576;
						action4 = value2;
						num = 0x5C81942D ^ num;
						if (469822216 == num)
						{
							goto end_IL_0d47;
						}
						bool[] array17 = array2;
						num >>= 28;
						num87 = ((int[])(object)array17)[num ^ 6];
						num = -392866555 ^ num;
						continue;
						IL_1dc5:
						num = -1390461000;
						int num91 = num + -1249051352;
						num = 1991530711 - num;
						bool flag16 = 1230018065 > num91;
						num *= 815418874;
						if (flag16)
						{
							num /= 813455835;
							goto IL_18fd;
						}
						num = 875624370;
						if (action4.CanTargetHostile)
						{
							num &= 0x45EE1AC1;
							if (396468704 < num)
							{
								goto end_IL_0d47;
							}
							num = 517933816 - num;
							int num92 = (int)num89 * (num ^ -86752874);
							num %= 1471058463;
							int num93 = ((int[])(object)array2)[num + -448723056];
							num = -925082111 << num;
							num87 = num92 ^ num93;
							num %= -447093939;
							continue;
						}
						goto IL_1b3b;
						IL_1371:
						num = 1660586137;
						int num94 = num + 1798497548;
						num += 1781084476;
						bool flag17 = -1997744564 > num94;
						num = 27379548 / num;
						if (!flag17)
						{
							if ((num ^ 0x2132E718) == 0)
							{
								goto end_IL_0d47;
							}
							num = -360664714;
							ActionRangeDelegate original = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this).Original;
							num %= 1009359785;
							num = -102498317 / num;
							float num95 = _202C_200E_200D_200B_200E_202C_200E_200F_200F_202C_200E_200F_200F_200B_200E_200F.(original, a1);
							num = 133154698 >> num;
							Configuration configuration = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
							num = 1165573652 >> num;
							int literalLength = num - 1138245;
							num = 304046622 + num;
							int formattedCount = num + -305184876;
							num = -119930205 * num;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(literalLength, formattedCount);
							num = -1774027351 - num;
							string value3 = _202D_200E_200F_200F_200F_200E_200F_200B_200E_202E_200E_200E_200F_202A_200E_200E.();
							num ^= -1742503165;
							defaultInterpolatedStringHandler.AppendLiteral(value3);
							num ^= 0x61071656;
							num = 1724493875 * num;
							num = -524654435 >> num;
							defaultInterpolatedStringHandler.AppendFormatted(a1);
							num %= 1984110775;
							num %= -179590816;
							_200E_200E_200C_200E_200E_202C_200E_202D_200E_202C_200E_200E_200E_200F.(configuration, defaultInterpolatedStringHandler.ToStringAndClear());
							num += 1327829969;
							num &= 0x13A80156;
							Configuration configuration2 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
							num %= -1552465346;
							float result = num95 + _200B_200E_202B_202E_200E_200E_200E_200C_200E_202B_200F_200F_200F_202E_200E_200E.(configuration2);
							num = 132358354 + num;
							return result;
						}
						goto IL_0e22;
						IL_157c:
						num = 1712641603;
						int num96 = num + -1741605432;
						num = -1759224731 % num;
						if (-1307144909 != num96)
						{
							num = 92839157 << num;
							if (385639326 << num == 0)
							{
								goto end_IL_0d47;
							}
							goto IL_15d0;
						}
						goto IL_166d;
						IL_1b3b:
						num = 1665582638;
						ActionRangeDelegate original2 = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this).Original;
						num %= 186812466;
						num |= 0x5992F04D;
						float num97 = _202C_200E_200D_200B_200E_202C_200E_200F_200F_202C_200E_200F_200F_200B_200E_200F.(original2, a1);
						num /= 107209580;
						num77 = num97;
						num += 1687858761;
						num87 = ((int[])(object)array2)[num ^ 0x649AAE5B];
						continue;
						IL_1246:
						num = 476959337;
						bool flag18 = 1615314249 == num - 541886980;
						num <<= 21;
						if (!flag18)
						{
							num ^= -643846436;
							if (-1317789537 << num == 0)
							{
								goto end_IL_0d47;
							}
							goto IL_1287;
						}
						goto IL_1b3b;
						IL_1b93:
						num = -320642669;
						int num98 = num ^ -695567183;
						num /= -1456691952;
						bool flag19 = 1212057796 < num98;
						num <<= 9;
						if (!flag19)
						{
							goto IL_1be7;
						}
						num /= 1950894247;
						if ((0x7C609C71 ^ num) == 0)
						{
							goto end_IL_0d47;
						}
						goto IL_1eda;
						IL_15d0:
						num = -1897444430;
						int num99 = num ^ -1897448904;
						num |= -1581106405;
						if (a1 == (uint)num99)
						{
							num <<= 12;
							if (num + -2120060553 == 0)
							{
								goto IL_001a;
							}
							num87 = ((int[])(object)array2)[num - 2008788987];
							num += 1491018241;
							continue;
						}
						goto IL_1a93;
						IL_1eda:
						Hook<ActionRangeDelegate> hook = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this);
						num = 2013836701;
						ActionRangeDelegate original3 = hook.Original;
						num = -1205470117 ^ num;
						num ^= 0x5F6C24BE;
						float result2 = _202C_200E_200D_200B_200E_202C_200E_200F_200F_202C_200E_200F_200F_200B_200E_200F.(original3, a1);
						num = -1501964020 - num;
						return result2;
						IL_1aec:
						num = 1695836933;
						int num100 = num + -1622897779;
						num %= 439596607;
						bool flag20 = 258564992 < num100;
						num = 2112532037 >> num;
						if (flag20)
						{
							if (1941392026 + num == 0)
							{
								goto IL_001a;
							}
							goto IL_19ba;
						}
						goto IL_1b3b;
						IL_1287:
						num = 2008453926;
						Configuration configuration3 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num = 0x313F972F & num;
						float num101 = _200B_200E_202B_202E_200E_200E_200E_200C_200E_202B_200F_200F_200F_202E_200E_200E.(configuration3);
						num >>= 7;
						int num102 = num - -959279912;
						int num103 = num + 2033021736;
						num = -499325342 | num;
						float num104 = BitConverter.ToSingle(BitConverter.GetBytes(num102 ^ num103), num + 494997658);
						num = -2056993482 - num;
						if (num101 >= num104)
						{
							num %= 559352405;
							if (num < -1451521740)
							{
								goto end_IL_0d47;
							}
							num /= -1506185246;
							int num105 = num + 1892324175;
							num &= -338746112;
							int num106 = (int)num89 * num105;
							bool[] array18 = array2;
							num = -652229346 ^ num;
							int num107 = num - -652229360;
							num %= 989651080;
							int num108 = ((int[])(object)array18)[num107];
							num %= 1337910131;
							num87 = num106 ^ num108;
							num = -2015558133 + num;
							continue;
						}
						goto IL_2009;
						IL_1a38:
						num = -1852147062;
						int num109 = num + 329282949;
						num &= 0x47213BB6;
						bool flag21 = -1700925013 < num109;
						num = 211321764 / num;
						if (!flag21)
						{
							num = 371175425 >> num;
							if (-905925187 + num == 0)
							{
								goto end_IL_0d47;
							}
							goto IL_19ba;
						}
						goto IL_1a93;
						IL_0e22:
						num = 787110161;
						float num110 = _202C_200E_200D_200B_200E_202C_200E_200F_200F_202C_200E_200F_200F_200B_200E_200F.(_202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this).Original, a1);
						num -= 292881179;
						Configuration configuration4 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num %= -180238987;
						num <<= 21;
						int literalLength2 = num ^ 0x1C00000A;
						num = -638149200 - num;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(literalLength2, num + 1107911249);
						num *= 923495215;
						string value4 = _202D_200E_200F_200F_200F_200E_200F_200B_200E_202E_200E_200E_200F_202A_200E_200E.();
						num <<= 20;
						defaultInterpolatedStringHandler2.AppendLiteral(value4);
						num = 0x1255BB73 | num;
						num ^= 0x2FD32399;
						defaultInterpolatedStringHandler2.AppendFormatted(a1);
						num = -1102046723 - num;
						num <<= 14;
						string text = defaultInterpolatedStringHandler2.ToStringAndClear();
						num = -1813059094 << num;
						_200E_200E_200C_200E_200E_202C_200E_202D_200E_202C_200E_200E_200E_200F.(configuration4, text);
						num = 1627401008 + num;
						Configuration configuration5 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num -= -1931976789;
						return num110 + _200B_200E_202B_202E_200E_200E_200E_200C_200E_202B_200F_200F_200F_202E_200E_200E.(configuration5);
						IL_197c:
						num = -1344829725;
						bool flag22 = -614457158 > num + -1506521991;
						num = 0x1068E410 & num;
						if (flag22)
						{
							goto IL_18fd;
						}
						num += 1445713479;
						goto IL_19ba;
						IL_1fc0:
						num = -631053511;
						bool flag23 = -819270946 > num + -238426370;
						num = 2037984083 + num;
						if (!flag23)
						{
							goto IL_1a93;
						}
						num <<= 9;
						if ((-1522852580 ^ num) == 0)
						{
							goto end_IL_0d47;
						}
						goto IL_2009;
						IL_19ba:
						num = 1975297024;
						Lumina.Excel.Sheets.Action value5 = action3.Value;
						num = -1682352758 * num;
						action4 = value5;
						if ((num ^ -717607824) == 0)
						{
							goto end_IL_0d47;
						}
						int num111 = num + 543184106;
						num %= -867687100;
						int num112 = (int)num89 * num111;
						num >>= 22;
						bool[] array19 = array2;
						int num113 = num - -194;
						num /= 310702918;
						num87 = num112 ^ ((int[])(object)array19)[num113];
						num = -1059368700 << num;
						continue;
						IL_10ed:
						num = 1824697830;
						int num114 = num + 1033331735;
						num = -280087416 >> num;
						if (-1872930956 <= num114)
						{
							goto IL_1125;
						}
						num &= -803801224;
						goto IL_2009;
						IL_18ac:
						num = 1468466765;
						int num115 = num + -1108136921;
						num %= 1114970093;
						bool flag24 = 1055066762 == num115;
						num >>= 11;
						if (!flag24)
						{
							goto IL_18fd;
						}
						num |= 0x4013A55C;
						if (num + 1590217867 == 0)
						{
							goto end_IL_0d47;
						}
						goto IL_1be7;
						IL_0dc5:
						num = 2076594808;
						int num116 = num ^ -875591091;
						num = 1101180378 % num;
						bool flag25 = 1010301534 > num116;
						num = 654281353 >> num;
						if (flag25)
						{
							goto IL_0e22;
						}
						num = 1781647980 - num;
						if (num + 1928256648 == 0)
						{
							goto end_IL_0d47;
						}
						goto IL_18fd;
						IL_1be7:
						Hook<ActionRangeDelegate> hook2 = _202E_200E_202D_200E_200E_202B_200E_202A_200E_202B_200F_202C_200E_200C_200E_200E.(this);
						num = -488858933;
						ActionRangeDelegate original4 = hook2.Original;
						num = -983663572 | num;
						float result3 = _202C_200E_200D_200B_200E_202C_200E_200F_200F_202C_200E_200F_200F_200B_200E_200F.(original4, a1);
						num |= 0x5A7D2BD8;
						return result3;
						IL_17db:
						num = -1347454611;
						int num117 = num ^ 0x5B558518;
						num <<= 26;
						bool flag26 = -656598528 < num117;
						num /= -891679524;
						if (flag26)
						{
							num = 24138193 + num;
							if (num == 1482290102)
							{
								goto IL_001a;
							}
							num = -224007923;
							if (!action3.HasValue)
							{
								num ^= 0x7C12D204;
								num = 0x5AEA4B89 & num;
								int num118 = num + -1383179318;
								num ^= 0x26BC855A;
								int num119 = (int)num89 * num118;
								bool[] array20 = array2;
								int num120 = num - 740200018;
								num = -590804692 + num;
								int num121 = ((int[])(object)array20)[num120];
								num = -1649490574 | num;
								num87 = num119 ^ num121;
								num = -529466337 + num;
								continue;
							}
						}
						goto IL_166d;
						IL_0fad:
						num = 1489279459;
						int num122 = num + -495386098;
						num = 783174323 >> num;
						bool flag27 = 1158128256 > num122;
						num -= 1372074367;
						if (!flag27)
						{
							num /= -777744626;
							goto IL_166d;
						}
						Configuration configuration6 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num = -1948258318;
						num = 0x75038ED4 ^ num;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(num + 19111652, num + 19111643);
						num &= -1571682559;
						num *= 2045891127;
						string value6 = _202D_200E_200F_200F_200F_200E_200F_200B_200E_202E_200E_200E_200F_202A_200E_200E.();
						num /= -1747355446;
						defaultInterpolatedStringHandler3.AppendLiteral(value6);
						num = 1450420601 / num;
						num = -1632499744 / num;
						defaultInterpolatedStringHandler3.AppendFormatted(a1);
						string text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
						num += -247921056;
						_200E_200E_200C_200E_200E_202C_200E_202D_200E_202C_200E_200E_200E_200F.(configuration6, text2);
						num = -1107408743 / num;
						if (num >= 1453864479)
						{
							goto end_IL_0d47;
						}
						int num123 = (int)num89 * (num ^ 0x1D44DFEE);
						num |= -1373638878;
						bool[] array21 = array2;
						num ^= 0x13522990;
						int num124 = num + 1118976343;
						num *= 110918331;
						num87 = num123 ^ ((int[])(object)array21)[num124];
						num = 0x5DE29F3A & num;
						continue;
						IL_2009:
						float num125 = num77;
						num = 1266021717;
						num >>= 13;
						Configuration configuration7 = _200C_200F_200D_202D_200E_202C_200E_200F_200E_202A_200E_202A_200F_202A_200E_200F.(this);
						num *= 1700816066;
						return num125 + _200B_200E_202B_202E_200E_200E_200E_200C_200E_202B_200F_200F_200F_202E_200E_200E.(configuration7);
						IL_166d:
						uint[] array22 = _200C_200E_200D_202B_200E_200B_200E_200B_200E_200D_200E_200F_200F_200F.();
						num = 955898702;
						ReadOnlySpan<uint> span = array22;
						num ^= 0x51877CEE;
						num += 1828450675;
						Lumina.Excel.Sheets.Action value7 = action3.Value;
						num /= -1785037646;
						action4 = value7;
						num -= 602133765;
						num >>= 23;
						uint rowId = action4.RowId;
						num <<= 19;
						bool flag28 = span.Contains(rowId);
						num = 0x16CBD3D2 | num;
						if (flag28)
						{
							if (1883999815 * num == 0)
							{
								goto end_IL_0d47;
							}
							bool[] array23 = array2;
							num = -1047456742 * num;
							int num126 = num + -858909523;
							num = 731614955 + num;
							int num127 = ((int[])(object)array23)[num126];
							num <<= 14;
							bool[] array24 = array2;
							num >>= 7;
							int num128 = num - 12394367;
							num &= 0x47A808FF;
							int num129 = ((int[])(object)array24)[num128];
							num = -1156365790 + num;
							int num130 = num127 ^ num129;
							num = -1467186208 % num;
							bool[] array25 = array2;
							num ^= -1199087095;
							int num131 = num - 1414945591;
							num = 1314905866 + num;
							int num132 = ((int[])(object)array25)[num131];
							num = -666925753 % num;
							bool flag29 = num130 > num132;
							num = -86079889 & num;
							if (!flag29)
							{
								num <<= 8;
								bool[] array26 = array2;
								num = 1596750749 % num;
								int num133 = num + -60794522;
								num -= 631383150;
								num87 = ((int[])(object)array26)[num133];
								num = -172856816 % num;
							}
							else
							{
								num87 = -857593517;
								num = 165695660;
							}
							continue;
						}
						goto IL_15d0;
						IL_162b:
						num = -1053990979;
						int num134 = num + -825671490;
						num = -179438590 - num;
						bool flag30 = -385024653 == num134;
						num >>= 20;
						if (flag30)
						{
							if (num >> 797522999 != 0)
							{
								goto IL_001a;
							}
							goto IL_1287;
						}
						goto IL_166d;
						IL_18fd:
						num = -1016017999;
						if (action4.AffectsPosition)
						{
							num = 1912098434 + num;
							if ((0x39CA14EC ^ num) == 0)
							{
								goto end_IL_0d47;
							}
							num %= 1204534208;
							int num135 = num ^ 0x3111EB18;
							num ^= -2003794244;
							int num136 = (int)num89 * num135;
							num = 732967520 + num;
							int num137 = ((int[])(object)array2)[num - -374747419];
							num %= 97545659;
							num87 = num136 ^ num137;
							num |= -1397165427;
							continue;
						}
						goto IL_1b3b;
					}
					continue;
					end_IL_0d47:
					break;
				}
				break;
			}
		}
	}

	static ActionRangeHook()
	{
		bool[] array2 = default;
		while (true)
		{
			nuint num = 0u;
			int num2 = -294947122;
			while (true)
			{
				num2 = 941942330;
				while (true)
				{
					IL_0022:
					nuint num3 = num;
					num2 %= 441190671;
					int num4 = num2 - 59560988;
					num2 = -476192787 * num2;
					bool flag = num3 == (nuint)num4;
					num2 = -750795804 / num2;
					if (flag)
					{
						if (num2 == -1184740161)
						{
							break;
						}
						num2 >>= 18;
						num = (nuint)(num2 + 1);
						num2 ^= 0x6FBE1FA3;
					}
					num2 = 264372654;
					nuint num5 = num;
					num2 = 948516248 + num2;
					int num6 = num2 ^ 0x484B3747;
					num2 /= 1837913425;
					bool flag2 = num5 == (nuint)num6;
					num2 |= 0x4BDDB54A;
					if (flag2)
					{
						num2 <<= 14;
						uint num7 = (uint)(num2 ^ 0x6D528000);
						num2 -= 1113969386;
						if (num2 - 866017410 == 0)
						{
							goto end_IL_001a;
						}
						while (true)
						{
							num2 = 1773267382;
							if (num2 < -1382936285)
							{
								break;
							}
							bool flag3 = num7 == (uint)(num2 - 1773267382);
							num2 *= -366308430;
							if (flag3)
							{
								num2 = -1582254810 & num2;
								if (797910908 <= num2)
								{
									break;
								}
								num7 = (uint)(num2 + -8388611);
							}
							num2 = 1008829498;
							if ((num2 ^ -336143566) == 0)
							{
								break;
							}
							uint num8 = num7;
							num2 *= -2001714725;
							int num9 = num2 ^ -1424042081;
							num2 |= 0x53B1DBB0;
							bool flag4 = num8 == (uint)num9;
							num2 = 0x7A90CAD8 ^ num2;
							if (flag4)
							{
								int num10 = num2 ^ -2127620761;
								num2 = 733866805 >> num2;
								int[] array = new int[num10];
								num2 = -377173607 << num2;
								array2 = (bool[])(object)array;
								num2 = 1111779703 + num2;
								int num11 = num2 ^ -1898055307;
								num2 = 0x7A1DC272 & num2;
								num7 = (uint)num11;
							}
							num2 = 2093806402;
							if (num2 < -1917536508)
							{
								goto IL_0022;
							}
							uint num12 = num7;
							num2 = 2070139957 << num2;
							int num13 = num2 ^ -309374762;
							num2 = 1849175372 - num2;
							bool flag5 = num12 == (uint)num13;
							num2 = 1749391920 >> num2;
							if (flag5)
							{
								num2 &= -930243547;
								if (1715428738 < num2)
								{
									break;
								}
								bool[] array3 = array2;
								int num14 = num2 + -32;
								num2 = -1677398956 % num2;
								int num15 = num2 + 14;
								num2 = -459605863 / num2;
								((int[])(object)array3)[num14] = num15;
								int num16 = num2 - 38300485;
								num2 >>= 24;
								num7 = (uint)num16;
							}
							num2 = 1507938416;
							uint num17 = num7;
							num2 = -555399809 ^ num2;
							bool flag6 = num17 == (uint)(num2 + 2029775604);
							num2 &= 0x7D2702D0;
							if (!flag6)
							{
								continue;
							}
							goto IL_0281;
						}
						goto end_IL_001a;
					}
					goto IL_02af;
					IL_0281:
					if (-1576004586 * num2 == 0)
					{
						goto end_IL_001a;
					}
					num2 = 155014676;
					num = (nuint)(num2 - 155014674);
					goto IL_02af;
					IL_02af:
					num2 = 1461940521;
					if ((-710693202 ^ num2) == 0)
					{
						break;
					}
					nuint num18 = num;
					num2 <<= 11;
					int num19 = num2 + -461981694;
					num2 |= 0x2AC945D3;
					bool flag7 = num18 == (nuint)num19;
					num2 &= -1338146866;
					if (!flag7)
					{
						break;
					}
					num2 *= 141225915;
					num2 = 1064946506;
					uint[] array4 = new uint[4];
					num2 = 646416927 - num2;
					num2 -= -359998175;
					num2 %= 854159643;
					RuntimeHelpers.InitializeArray(array4, __ldtoken(_003CPrivateImplementationDetails_003E._211B698A95EC40D0F0B1A3A6F86CAB13FCCA9AE4BAAFA0CAF43ACA5CCE0B56CB));
					num2 = 0x19195F87 & num2;
					SkipRowIds = array4;
					while (true)
					{
						num2 = 1987288852;
						uint num20 = 374860891u;
						num2 -= -1229665555;
						bool[] array5 = array2;
						num2 = 1675942457 % num2;
						int num21 = num2 ^ 0x23A3AE60;
						num2 |= 0x7B0ACFA7;
						int num22 = ((int[])(object)array5)[num21];
						num2 = 932780892 * num2;
						switch (374860891u % (uint)num22)
						{
						case 0u:
							continue;
						case 1u:
							return;
						}
						num2 = -1767252714 >> num2;
						return;
					}
				}
				continue;
				end_IL_001a:
				break;
			}
		}
	}
}
