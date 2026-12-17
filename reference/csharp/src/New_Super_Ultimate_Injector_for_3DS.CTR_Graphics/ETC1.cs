using System;
using System.Drawing;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class ETC1
	{
		private static readonly int[,] ETC1Modifiers = new int[8, 2]
		{
			{ 2, 8 },
			{ 5, 17 },
			{ 9, 29 },
			{ 13, 42 },
			{ 18, 60 },
			{ 24, 80 },
			{ 33, 106 },
			{ 47, 183 }
		};

		private static int GenModifier(out Color BaseColor, Color[] Pixels)
		{
			Color color = Color.White;
			Color color2 = Color.Black;
			int num = int.MaxValue;
			int num2 = int.MinValue;
			for (int i = 0; i < 8; i++)
			{
				if (Pixels[i].A != 0)
				{
					int num3 = (Pixels[i].R + Pixels[i].G + Pixels[i].B) / 3;
					if (num3 > num2)
					{
						num2 = num3;
						color = Pixels[i];
					}
					if (num3 < num)
					{
						num = num3;
						color2 = Pixels[i];
					}
				}
			}
			int num4 = (color.R - color2.R + (color.G - color2.G) + (color.B - color2.B)) / 3;
			int num5 = int.MaxValue;
			int num6 = -1;
			int num7 = -1;
			for (int j = 0; j < 8; j++)
			{
				int num8 = ETC1Modifiers[j, 0] * 2;
				int num9 = ETC1Modifiers[j, 0] + ETC1Modifiers[j, 1];
				int num10 = ETC1Modifiers[j, 1] * 2;
				if (num8 > 255)
				{
					num8 = 255;
				}
				if (num9 > 255)
				{
					num9 = 255;
				}
				if (num10 > 255)
				{
					num10 = 255;
				}
				if (Math.Abs(num4 - num8) < num5)
				{
					num5 = Math.Abs(num4 - num8);
					num6 = j;
					num7 = 0;
				}
				if (Math.Abs(num4 - num9) < num5)
				{
					num5 = Math.Abs(num4 - num9);
					num6 = j;
					num7 = 1;
				}
				if (Math.Abs(num4 - num10) < num5)
				{
					num5 = Math.Abs(num4 - num10);
					num6 = j;
					num7 = 2;
				}
			}
			if (num7 == 1)
			{
				float num11 = (float)ETC1Modifiers[num6, 0] / (float)ETC1Modifiers[num6, 1];
				float num12 = 1f - num11;
				BaseColor = Color.FromArgb((int)((float)(int)color2.R * num11 + (float)(int)color.R * num12), (int)((float)(int)color2.G * num11 + (float)(int)color.G * num12), (int)((float)(int)color2.B * num11 + (float)(int)color.B * num12));
			}
			else
			{
				BaseColor = Color.FromArgb((color2.R + color.R) / 2, (color2.G + color.G) / 2, (color2.B + color.B) / 2);
			}
			return num6;
		}

		private static ulong GenHorizontal(Color[] Colors)
		{
			ulong Data = 0uL;
			SetFlipMode(ref Data, Mode: false);
			Color[] leftColors = GetLeftColors(Colors);
			int num = GenModifier(out var BaseColor, leftColors);
			SetTable1(ref Data, num);
			GenPixDiff(ref Data, leftColors, BaseColor, num, 0, 2, 0, 4);
			Color[] rightColors = GetRightColors(Colors);
			num = GenModifier(out var BaseColor2, rightColors);
			SetTable2(ref Data, num);
			GenPixDiff(ref Data, rightColors, BaseColor2, num, 2, 4, 0, 4);
			SetBaseColors(ref Data, BaseColor, BaseColor2);
			return Data;
		}

		private static ulong GenVertical(Color[] Colors)
		{
			ulong Data = 0uL;
			SetFlipMode(ref Data, Mode: true);
			Color[] topColors = GetTopColors(Colors);
			int num = GenModifier(out var BaseColor, topColors);
			SetTable1(ref Data, num);
			GenPixDiff(ref Data, topColors, BaseColor, num, 0, 4, 0, 2);
			Color[] bottomColors = GetBottomColors(Colors);
			num = GenModifier(out var BaseColor2, bottomColors);
			SetTable2(ref Data, num);
			GenPixDiff(ref Data, bottomColors, BaseColor2, num, 0, 4, 2, 4);
			SetBaseColors(ref Data, BaseColor, BaseColor2);
			return Data;
		}

		private static int GetScore(Color[] Original, Color[] Encode)
		{
			int num = 0;
			for (int i = 0; i < 16; i++)
			{
				num += Math.Abs(Encode[i].R - Original[i].R);
				num += Math.Abs(Encode[i].G - Original[i].G);
				num += Math.Abs(Encode[i].B - Original[i].B);
			}
			return num;
		}

		public static ulong GenETC1(Color[] Colors)
		{
			ulong num = GenHorizontal(Colors);
			ulong num2 = GenVertical(Colors);
			int score = GetScore(Colors, DecodeETC1(num, ulong.MaxValue));
			int score2 = GetScore(Colors, DecodeETC1(num2, ulong.MaxValue));
			if (score >= score2)
			{
				return num2;
			}
			return num;
		}

		private static void GenPixDiff(ref ulong Data, Color[] Pixels, Color BaseColor, int Modifier, int XOffs, int XEnd, int YOffs, int YEnd)
		{
			int num = (BaseColor.R + BaseColor.G + BaseColor.B) / 3;
			int num2 = 0;
			for (int i = YOffs; i < YEnd; i++)
			{
				for (int j = XOffs; j < XEnd; j++)
				{
					int num3 = (Pixels[num2].R + Pixels[num2].G + Pixels[num2].B) / 3 - num;
					if (num3 < 0)
					{
						Data |= (ulong)(1L << j * 4 + i + 16);
					}
					int value = Math.Abs(num3) - ETC1Modifiers[Modifier, 0];
					if (Math.Abs(Math.Abs(num3) - ETC1Modifiers[Modifier, 1]) < Math.Abs(value))
					{
						Data |= (ulong)(1L << j * 4 + i);
					}
					num2++;
				}
			}
		}

		private static Color[] GetLeftColors(Color[] Pixels)
		{
			Color[] array = new Color[8];
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					array[i * 2 + j] = Pixels[i * 4 + j];
				}
			}
			return array;
		}

		private static Color[] GetRightColors(Color[] Pixels)
		{
			Color[] array = new Color[8];
			for (int i = 0; i < 4; i++)
			{
				for (int j = 2; j < 4; j++)
				{
					array[i * 2 + j - 2] = Pixels[i * 4 + j];
				}
			}
			return array;
		}

		private static Color[] GetTopColors(Color[] Pixels)
		{
			Color[] array = new Color[8];
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					array[i * 4 + j] = Pixels[i * 4 + j];
				}
			}
			return array;
		}

		private static Color[] GetBottomColors(Color[] Pixels)
		{
			Color[] array = new Color[8];
			for (int i = 2; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					array[(i - 2) * 4 + j] = Pixels[i * 4 + j];
				}
			}
			return array;
		}

		private static void SetFlipMode(ref ulong Data, bool Mode)
		{
			Data &= 18446744069414584319uL;
			Data |= (ulong)((long)(Mode ? 1 : 0) << 32);
		}

		private static void SetDiffMode(ref ulong Data, bool Mode)
		{
			Data &= 18446744065119617023uL;
			Data |= (ulong)((long)(Mode ? 1 : 0) << 33);
		}

		private static void SetTable1(ref ulong Data, int Table)
		{
			Data &= 18446743111636877311uL;
			Data |= (ulong)((long)(Table & 7) << 37);
		}

		private static void SetTable2(ref ulong Data, int Table)
		{
			Data &= 18446743953450467327uL;
			Data |= (ulong)((long)(Table & 7) << 34);
		}

		private static void SetBaseColors(ref ulong Data, Color Color1, Color Color2)
		{
			int r = Color1.R;
			int g = Color1.G;
			int b = Color1.B;
			int r2 = Color2.R;
			int g2 = Color2.G;
			int b2 = Color2.B;
			int num = (r2 - r) / 8;
			int num2 = (g2 - g) / 8;
			int num3 = (b2 - b) / 8;
			if (num > -4 && num < 3 && num2 > -4 && num2 < 3 && num3 > -4 && num3 < 3)
			{
				SetDiffMode(ref Data, Mode: true);
				r /= 8;
				g /= 8;
				b /= 8;
				Data |= (ulong)((long)r << 59);
				Data |= (ulong)((long)g << 51);
				Data |= (ulong)((long)b << 43);
				Data |= (ulong)((long)(num & 7) << 56);
				Data |= (ulong)((long)(num2 & 7) << 48);
				Data |= (ulong)((long)(num3 & 7) << 40);
			}
			else
			{
				Data |= (ulong)((long)(r / 17) << 60);
				Data |= (ulong)((long)(g / 17) << 52);
				Data |= (ulong)((long)(b / 17) << 44);
				Data |= (ulong)((long)(r2 / 17) << 56);
				Data |= (ulong)((long)(g2 / 17) << 48);
				Data |= (ulong)((long)(b2 / 17) << 40);
			}
		}

		public static Color[] DecodeETC1(ulong Data, ulong Alpha = ulong.MaxValue)
		{
			Color[] array = new Color[16];
			bool num = ((Data >> 33) & 1) == 1;
			bool flag = ((Data >> 32) & 1) == 1;
			int num5;
			int num6;
			int num7;
			int num8;
			int num9;
			int num10;
			if (num)
			{
				int num2 = (int)((Data >> 59) & 0x1F);
				int num3 = (int)((Data >> 51) & 0x1F);
				int num4 = (int)((Data >> 43) & 0x1F);
				num5 = (num2 << 3) | ((num2 & 0x1C) >> 2);
				num6 = (num3 << 3) | ((num3 & 0x1C) >> 2);
				num7 = (num4 << 3) | ((num4 & 0x1C) >> 2);
				num2 += (int)((Data >> 56) & 7) << 29 >> 29;
				num3 += (int)((Data >> 48) & 7) << 29 >> 29;
				num4 += (int)((Data >> 40) & 7) << 29 >> 29;
				num8 = (num2 << 3) | ((num2 & 0x1C) >> 2);
				num9 = (num3 << 3) | ((num3 & 0x1C) >> 2);
				num10 = (num4 << 3) | ((num4 & 0x1C) >> 2);
			}
			else
			{
				num5 = (int)((Data >> 60) & 0xF) * 17;
				num6 = (int)((Data >> 52) & 0xF) * 17;
				num7 = (int)((Data >> 44) & 0xF) * 17;
				num8 = (int)((Data >> 56) & 0xF) * 17;
				num9 = (int)((Data >> 48) & 0xF) * 17;
				num10 = (int)((Data >> 40) & 0xF) * 17;
			}
			int num11 = (int)((Data >> 37) & 7);
			int num12 = (int)((Data >> 34) & 7);
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int num13 = (int)((Data >> j * 4 + i) & 1);
					bool flag2 = ((Data >> j * 4 + i + 16) & 1) == 1;
					uint argb;
					if ((flag && i < 2) || (!flag && j < 2))
					{
						int num14 = ETC1Modifiers[num11, num13] * ((!flag2) ? 1 : (-1));
						argb = GFXUtil.ToColorFormat((byte)(((Alpha >> (j * 4 + i) * 4) & 0xF) * 17), (byte)ColorClamp(num5 + num14), (byte)ColorClamp(num6 + num14), (byte)ColorClamp(num7 + num14), ColorFormat.ARGB8888);
					}
					else
					{
						int num15 = ETC1Modifiers[num12, num13] * ((!flag2) ? 1 : (-1));
						argb = GFXUtil.ToColorFormat((byte)(((Alpha >> (j * 4 + i) * 4) & 0xF) * 17), (byte)ColorClamp(num8 + num15), (byte)ColorClamp(num9 + num15), (byte)ColorClamp(num10 + num15), ColorFormat.ARGB8888);
					}
					array[i * 4 + j] = Color.FromArgb((int)argb);
				}
			}
			return array;
		}

		private static int ColorClamp(int Color)
		{
			if (Color > 255)
			{
				Color = 255;
			}
			if (Color < 0)
			{
				Color = 0;
			}
			return Color;
		}
	}
}
