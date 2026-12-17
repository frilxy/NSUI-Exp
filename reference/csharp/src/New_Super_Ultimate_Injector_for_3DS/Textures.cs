using System;
using System.Drawing;
using System.Drawing.Imaging;
using New_Super_Ultimate_Injector_for_3DS.CTR_Graphics;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class Textures
	{
		public enum ImageFormat : uint
		{
			RGBA8,
			RGB8,
			RGBA5551,
			RGB565,
			RGBA4,
			LA8,
			HILO8,
			L8,
			A8,
			LA4,
			L4,
			A4,
			ETC1,
			ETC1A4
		}

		private static float Texture_Insertion_Percentage;

		private static int[] Tile_Order = new int[64]
		{
			0, 1, 8, 9, 2, 3, 10, 11, 16, 17,
			24, 25, 18, 19, 26, 27, 4, 5, 12, 13,
			6, 7, 14, 15, 20, 21, 28, 29, 22, 23,
			30, 31, 32, 33, 40, 41, 34, 35, 42, 43,
			48, 49, 56, 57, 50, 51, 58, 59, 36, 37,
			44, 45, 38, 39, 46, 47, 52, 53, 60, 61,
			54, 55, 62, 63
		};

		private static int[,] Modulation_Table = new int[8, 4]
		{
			{ 2, 8, -2, -8 },
			{ 5, 17, -5, -17 },
			{ 9, 29, -9, -29 },
			{ 13, 42, -13, -42 },
			{ 18, 60, -18, -60 },
			{ 24, 80, -24, -80 },
			{ 33, 106, -33, -106 },
			{ 47, 183, -47, -183 }
		};

		private static readonly int[] Bpp = new int[14]
		{
			32, 24, 16, 16, 16, 16, 16, 8, 8, 8,
			4, 4, 4, 8
		};

		private static readonly int[] TileOrder = new int[16]
		{
			0, 1, 4, 5, 2, 3, 6, 7, 8, 9,
			12, 13, 10, 11, 14, 15
		};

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

		public static int GetBpp(ImageFormat Format)
		{
			return Bpp[(uint)Format];
		}

		public static Bitmap ToBitmap(byte[] Data, int Width, int Height, ImageFormat Format, bool ExactSize = false)
		{
			return ToBitmap(Data, 0, Width, Height, Format, ExactSize);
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

		public unsafe static Bitmap ToBitmap(byte[] Data, int Offset, int Width, int Height, ImageFormat Format, bool ExactSize = false)
		{
			if (Data == null || Data.Length < 1 || Offset < 0 || Offset >= Data.Length || Width < 1 || Height < 1)
			{
				return null;
			}
			if (ExactSize && (Width % 8 != 0 || Height % 8 != 0))
			{
				return null;
			}
			int num = Width;
			int num2 = Height;
			if (!ExactSize)
			{
				Width = 1 << (int)Math.Ceiling(Math.Log(Width, 2.0));
				Height = 1 << (int)Math.Ceiling(Math.Log(Height, 2.0));
			}
			Bitmap bitmap = new Bitmap(num, num2);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
			uint* ptr = (uint*)(void*)bitmapData.Scan0;
			int num3 = Offset;
			int num4 = bitmapData.Stride / 4;
			switch (Format)
			{
			case ImageFormat.RGBA8:
			{
				for (int num73 = 0; num73 < Height; num73 += 8)
				{
					for (int num74 = 0; num74 < Width; num74 += 8)
					{
						for (int num75 = 0; num75 < 64; num75++)
						{
							int num76 = num75 % 8;
							if (num74 + num76 < num)
							{
								int num77 = num75 / 8;
								if (num73 + num77 < num2)
								{
									int num78 = TileOrder[num76 % 4 + num77 % 4 * 4] + 16 * (num76 / 4) + 32 * (num77 / 4);
									ptr[(num73 + num77) * num4 + num74 + num76] = GFXUtil.ConvertColorFormat(IOUtil.ReadU32LE(Data, num3 + num78 * 4), ColorFormat.RGBA8888, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 256;
					}
				}
				break;
			}
			case ImageFormat.RGB8:
			{
				for (int num23 = 0; num23 < Height; num23 += 8)
				{
					for (int num24 = 0; num24 < Width; num24 += 8)
					{
						for (int num25 = 0; num25 < 64; num25++)
						{
							int num26 = num25 % 8;
							if (num24 + num26 < num)
							{
								int num27 = num25 / 8;
								if (num23 + num27 < num2)
								{
									int num28 = TileOrder[num26 % 4 + num27 % 4 * 4] + 16 * (num26 / 4) + 32 * (num27 / 4);
									ptr[(num23 + num27) * num4 + num24 + num26] = GFXUtil.ConvertColorFormat(IOUtil.ReadU24LE(Data, num3 + num28 * 3), ColorFormat.RGB888, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 192;
					}
				}
				break;
			}
			case ImageFormat.RGBA5551:
			{
				for (int num49 = 0; num49 < Height; num49 += 8)
				{
					for (int num50 = 0; num50 < Width; num50 += 8)
					{
						for (int num51 = 0; num51 < 64; num51++)
						{
							int num52 = num51 % 8;
							if (num50 + num52 < num)
							{
								int num53 = num51 / 8;
								if (num49 + num53 < num2)
								{
									int num54 = TileOrder[num52 % 4 + num53 % 4 * 4] + 16 * (num52 / 4) + 32 * (num53 / 4);
									ptr[(num49 + num53) * num4 + num50 + num52] = GFXUtil.ConvertColorFormat(IOUtil.ReadU16LE(Data, num3 + num54 * 2), ColorFormat.ARGB1555, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.RGB565:
			{
				for (int num85 = 0; num85 < Height; num85 += 8)
				{
					for (int num86 = 0; num86 < Width; num86 += 8)
					{
						for (int num87 = 0; num87 < 64; num87++)
						{
							int num88 = num87 % 8;
							if (num86 + num88 < num)
							{
								int num89 = num87 / 8;
								if (num85 + num89 < num2)
								{
									int num90 = TileOrder[num88 % 4 + num89 % 4 * 4] + 16 * (num88 / 4) + 32 * (num89 / 4);
									ptr[(num85 + num89) * num4 + num86 + num88] = GFXUtil.ConvertColorFormat(IOUtil.ReadU16LE(Data, num3 + num90 * 2), ColorFormat.RGB565, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.RGBA4:
			{
				for (int num61 = 0; num61 < Height; num61 += 8)
				{
					for (int num62 = 0; num62 < Width; num62 += 8)
					{
						for (int num63 = 0; num63 < 64; num63++)
						{
							int num64 = num63 % 8;
							if (num62 + num64 < num)
							{
								int num65 = num63 / 8;
								if (num61 + num65 < num2)
								{
									int num66 = TileOrder[num64 % 4 + num65 % 4 * 4] + 16 * (num64 / 4) + 32 * (num65 / 4);
									ptr[(num61 + num65) * num4 + num62 + num64] = GFXUtil.ConvertColorFormat(IOUtil.ReadU16LE(Data, num3 + num66 * 2), ColorFormat.RGBA4444, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.LA8:
			{
				for (int num36 = 0; num36 < Height; num36 += 8)
				{
					for (int num37 = 0; num37 < Width; num37 += 8)
					{
						for (int num38 = 0; num38 < 64; num38++)
						{
							int num39 = num38 % 8;
							if (num37 + num39 < num)
							{
								int num40 = num38 / 8;
								if (num36 + num40 < num2)
								{
									int num41 = TileOrder[num39 % 4 + num40 % 4 * 4] + 16 * (num39 / 4) + 32 * (num40 / 4);
									ptr[(num36 + num40) * num4 + num37 + num39] = GFXUtil.ToColorFormat(Data[num3 + num41 * 2], Data[num3 + num41 * 2 + 1], Data[num3 + num41 * 2 + 1], Data[num3 + num41 * 2 + 1], ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.HILO8:
			{
				for (int num91 = 0; num91 < Height; num91 += 8)
				{
					for (int num92 = 0; num92 < Width; num92 += 8)
					{
						for (int num93 = 0; num93 < 64; num93++)
						{
							int num94 = num93 % 8;
							if (num92 + num94 < num)
							{
								int num95 = num93 / 8;
								if (num91 + num95 < num2)
								{
									int num96 = TileOrder[num94 % 4 + num95 % 4 * 4] + 16 * (num94 / 4) + 32 * (num95 / 4);
									ptr[(num91 + num95) * num4 + num92 + num94] = GFXUtil.ToColorFormat(Data[num3 + num96 * 2], Data[num3 + num96 * 2 + 1], Data[num3 + num96 * 2 + 1], Data[num3 + num96 * 2 + 1], ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.L8:
			{
				for (int num79 = 0; num79 < Height; num79 += 8)
				{
					for (int num80 = 0; num80 < Width; num80 += 8)
					{
						for (int num81 = 0; num81 < 64; num81++)
						{
							int num82 = num81 % 8;
							if (num80 + num82 < num)
							{
								int num83 = num81 / 8;
								if (num79 + num83 < num2)
								{
									int num84 = TileOrder[num82 % 4 + num83 % 4 * 4] + 16 * (num82 / 4) + 32 * (num83 / 4);
									ptr[(num79 + num83) * num4 + num80 + num82] = GFXUtil.ToColorFormat(Data[num3 + num84], Data[num3 + num84], Data[num3 + num84], ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 64;
					}
				}
				break;
			}
			case ImageFormat.A8:
			{
				for (int num67 = 0; num67 < Height; num67 += 8)
				{
					for (int num68 = 0; num68 < Width; num68 += 8)
					{
						for (int num69 = 0; num69 < 64; num69++)
						{
							int num70 = num69 % 8;
							if (num68 + num70 < num)
							{
								int num71 = num69 / 8;
								if (num67 + num71 < num2)
								{
									int num72 = TileOrder[num70 % 4 + num71 % 4 * 4] + 16 * (num70 / 4) + 32 * (num71 / 4);
									ptr[(num67 + num71) * num4 + num68 + num70] = GFXUtil.ToColorFormat(Data[num3 + num72], 255, 255, 255, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 64;
					}
				}
				break;
			}
			case ImageFormat.LA4:
			{
				for (int num55 = 0; num55 < Height; num55 += 8)
				{
					for (int num56 = 0; num56 < Width; num56 += 8)
					{
						for (int num57 = 0; num57 < 64; num57++)
						{
							int num58 = num57 % 8;
							if (num56 + num58 < num)
							{
								int num59 = num57 / 8;
								if (num55 + num59 < num2)
								{
									int num60 = TileOrder[num58 % 4 + num59 % 4 * 4] + 16 * (num58 / 4) + 32 * (num59 / 4);
									ptr[(num55 + num59) * num4 + num56 + num58] = GFXUtil.ToColorFormat((byte)((Data[num3 + num60] & 0xF) * 17), (byte)((Data[num3 + num60] >> 4) * 17), (byte)((Data[num3 + num60] >> 4) * 17), (byte)((Data[num3 + num60] >> 4) * 17), ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 64;
					}
				}
				break;
			}
			case ImageFormat.L4:
			{
				for (int num42 = 0; num42 < Height; num42 += 8)
				{
					for (int num43 = 0; num43 < Width; num43 += 8)
					{
						for (int num44 = 0; num44 < 64; num44++)
						{
							int num45 = num44 % 8;
							if (num43 + num45 < num)
							{
								int num46 = num44 / 8;
								if (num42 + num46 < num2)
								{
									int num47 = TileOrder[num45 % 4 + num46 % 4 * 4] + 16 * (num45 / 4) + 32 * (num46 / 4);
									int num48 = (num47 & 1) * 4;
									ptr[(num42 + num46) * num4 + num43 + num45] = GFXUtil.ToColorFormat((byte)(((Data[num3 + num47 / 2] >> num48) & 0xF) * 17), (byte)(((Data[num3 + num47 / 2] >> num48) & 0xF) * 17), (byte)(((Data[num3 + num47 / 2] >> num48) & 0xF) * 17), ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 32;
					}
				}
				break;
			}
			case ImageFormat.A4:
			{
				for (int num29 = 0; num29 < Height; num29 += 8)
				{
					for (int num30 = 0; num30 < Width; num30 += 8)
					{
						for (int num31 = 0; num31 < 64; num31++)
						{
							int num32 = num31 % 8;
							if (num30 + num32 < num)
							{
								int num33 = num31 / 8;
								if (num29 + num33 < num2)
								{
									int num34 = TileOrder[num32 % 4 + num33 % 4 * 4] + 16 * (num32 / 4) + 32 * (num33 / 4);
									int num35 = (num34 & 1) * 4;
									ptr[(num29 + num33) * num4 + num30 + num32] = GFXUtil.ToColorFormat((byte)(((Data[num3 + num34 / 2] >> num35) & 0xF) * 17), 255, 255, 255, ColorFormat.ARGB8888);
								}
							}
						}
						num3 += 32;
					}
				}
				break;
			}
			case ImageFormat.ETC1:
			case ImageFormat.ETC1A4:
			{
				for (int i = 0; i < Height; i += 8)
				{
					for (int j = 0; j < Width; j += 8)
					{
						for (int k = 0; k < 8; k += 4)
						{
							for (int l = 0; l < 8; l += 4)
							{
								ulong num5 = ulong.MaxValue;
								if (Format == ImageFormat.ETC1A4)
								{
									num5 = IOUtil.ReadU64LE(Data, num3);
									num3 += 8;
								}
								ulong num6 = IOUtil.ReadU64LE(Data, num3);
								bool num7 = ((num6 >> 33) & 1) == 1;
								bool flag = ((num6 >> 32) & 1) == 1;
								int num11;
								int num12;
								int num13;
								int num14;
								int num15;
								int num16;
								if (num7)
								{
									int num8 = (int)((num6 >> 59) & 0x1F);
									int num9 = (int)((num6 >> 51) & 0x1F);
									int num10 = (int)((num6 >> 43) & 0x1F);
									num11 = (num8 << 3) | ((num8 & 0x1C) >> 2);
									num12 = (num9 << 3) | ((num9 & 0x1C) >> 2);
									num13 = (num10 << 3) | ((num10 & 0x1C) >> 2);
									num8 += (int)((num6 >> 56) & 7) << 29 >> 29;
									num9 += (int)((num6 >> 48) & 7) << 29 >> 29;
									num10 += (int)((num6 >> 40) & 7) << 29 >> 29;
									num14 = (num8 << 3) | ((num8 & 0x1C) >> 2);
									num15 = (num9 << 3) | ((num9 & 0x1C) >> 2);
									num16 = (num10 << 3) | ((num10 & 0x1C) >> 2);
								}
								else
								{
									num11 = (int)((num6 >> 60) & 0xF) * 17;
									num12 = (int)((num6 >> 52) & 0xF) * 17;
									num13 = (int)((num6 >> 44) & 0xF) * 17;
									num14 = (int)((num6 >> 56) & 0xF) * 17;
									num15 = (int)((num6 >> 48) & 0xF) * 17;
									num16 = (int)((num6 >> 40) & 0xF) * 17;
								}
								int num17 = (int)((num6 >> 37) & 7);
								int num18 = (int)((num6 >> 34) & 7);
								for (int m = 0; m < 4; m++)
								{
									for (int n = 0; n < 4; n++)
									{
										if (j + l + n < num && i + k + m < num2)
										{
											int num19 = (int)((num6 >> n * 4 + m) & 1);
											bool flag2 = ((num6 >> n * 4 + m + 16) & 1) == 1;
											uint num21;
											if ((flag && m < 2) || (!flag && n < 2))
											{
												int num20 = ETC1Modifiers[num17, num19] * ((!flag2) ? 1 : (-1));
												num21 = GFXUtil.ToColorFormat((byte)(((num5 >> (n * 4 + m) * 4) & 0xF) * 17), (byte)ColorClamp(num11 + num20), (byte)ColorClamp(num12 + num20), (byte)ColorClamp(num13 + num20), ColorFormat.ARGB8888);
											}
											else
											{
												int num22 = ETC1Modifiers[num18, num19] * ((!flag2) ? 1 : (-1));
												num21 = GFXUtil.ToColorFormat((byte)(((num5 >> (n * 4 + m) * 4) & 0xF) * 17), (byte)ColorClamp(num14 + num22), (byte)ColorClamp(num15 + num22), (byte)ColorClamp(num16 + num22), ColorFormat.ARGB8888);
											}
											ptr[(k + m) * num4 + j + l + n] = num21;
										}
									}
								}
								num3 += 8;
							}
						}
					}
					ptr += num4 * 8;
				}
				break;
			}
			}
			bitmap.UnlockBits(bitmapData);
			return bitmap;
		}

		public unsafe static byte[] FromBitmap(Bitmap Picture, ImageFormat Format, bool ExactSize = false)
		{
			if (ExactSize && (Picture.Width % 8 != 0 || Picture.Height % 8 != 0))
			{
				return null;
			}
			int width = Picture.Width;
			int height = Picture.Height;
			int num = Picture.Width;
			int num2 = Picture.Height;
			if (!ExactSize)
			{
				num = 1 << (int)Math.Ceiling(Math.Log(Picture.Width, 2.0));
				num2 = 1 << (int)Math.Ceiling(Math.Log(Picture.Height, 2.0));
			}
			byte[] array = new byte[num * num2 * GetBpp(Format) / 8];
			int num3 = 0;
			BitmapData bitmapData = Picture.LockBits(new Rectangle(0, 0, Picture.Width, Picture.Height), ImageLockMode.ReadOnly, Picture.PixelFormat);
			uint* ptr = (uint*)(void*)bitmapData.Scan0;
			switch (Format)
			{
			case ImageFormat.LA8:
			{
				for (int num10 = 0; num10 < num2; num10 += 8)
				{
					for (int num11 = 0; num11 < num; num11 += 8)
					{
						for (int num12 = 0; num12 < 64; num12++)
						{
							int num13 = num12 % 8;
							if (num11 + num13 < width)
							{
								int num14 = num12 / 8;
								if (num10 + num14 < height)
								{
									int num15 = TileOrder[num13 % 4 + num14 % 4 * 4] + 16 * (num13 / 4) + 32 * (num14 / 4);
									Color color = Color.FromArgb((int)ptr[(num10 + num14) * bitmapData.Stride / 4 + num11 + num13]);
									array[num3 + num15 * 2] = color.A;
									array[num3 + num15 * 2 + 1] = (byte)Math.Round((double)((color.R + color.G + color.B) / 3));
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.RGBA8:
			{
				for (int num22 = 0; num22 < num2; num22 += 8)
				{
					for (int num23 = 0; num23 < num; num23 += 8)
					{
						for (int num24 = 0; num24 < 64; num24++)
						{
							int num25 = num24 % 8;
							if (num23 + num25 < width)
							{
								int num26 = num24 / 8;
								if (num22 + num26 < height)
								{
									int num27 = TileOrder[num25 % 4 + num26 % 4 * 4] + 16 * (num25 / 4) + 32 * (num26 / 4);
									Color color2 = Color.FromArgb((int)ptr[(num22 + num26) * bitmapData.Stride / 4 + num23 + num25]);
									array[num3 + num27 * 4] = color2.A;
									array[num3 + num27 * 4 + 1] = color2.B;
									array[num3 + num27 * 4 + 2] = color2.G;
									array[num3 + num27 * 4 + 3] = color2.R;
								}
							}
						}
						num3 += 256;
					}
				}
				break;
			}
			case ImageFormat.RGB8:
			{
				for (int num28 = 0; num28 < num2; num28 += 8)
				{
					for (int num29 = 0; num29 < num; num29 += 8)
					{
						for (int num30 = 0; num30 < 64; num30++)
						{
							int num31 = num30 % 8;
							if (num29 + num31 < width)
							{
								int num32 = num30 / 8;
								if (num28 + num32 < height)
								{
									int num33 = TileOrder[num31 % 4 + num32 % 4 * 4] + 16 * (num31 / 4) + 32 * (num32 / 4);
									Color color3 = Color.FromArgb((int)ptr[(num28 + num32) * bitmapData.Stride / 4 + num29 + num31]);
									array[num3 + num33 * 3] = color3.B;
									array[num3 + num33 * 3 + 1] = color3.G;
									array[num3 + num33 * 3 + 2] = color3.R;
								}
							}
						}
						num3 += 192;
					}
				}
				break;
			}
			case ImageFormat.RGB565:
			{
				for (int num16 = 0; num16 < num2; num16 += 8)
				{
					for (int num17 = 0; num17 < num; num17 += 8)
					{
						for (int num18 = 0; num18 < 64; num18++)
						{
							int num19 = num18 % 8;
							if (num17 + num19 < width)
							{
								int num20 = num18 / 8;
								if (num16 + num20 < height)
								{
									int num21 = TileOrder[num19 % 4 + num20 % 4 * 4] + 16 * (num19 / 4) + 32 * (num20 / 4);
									IOUtil.WriteU16LE(array, num3 + num21 * 2, (ushort)GFXUtil.ConvertColorFormat(ptr[(num16 + num20) * bitmapData.Stride / 4 + num17 + num19], ColorFormat.ARGB8888, ColorFormat.RGB565));
								}
							}
						}
						num3 += 128;
					}
				}
				break;
			}
			case ImageFormat.ETC1:
			case ImageFormat.ETC1A4:
			{
				for (int i = 0; i < num2; i += 8)
				{
					for (int j = 0; j < num; j += 8)
					{
						for (int k = 0; k < 8; k += 4)
						{
							for (int l = 0; l < 8; l += 4)
							{
								if (Format == ImageFormat.ETC1A4)
								{
									ulong num4 = 0uL;
									int num5 = 0;
									for (int m = 0; m < 4; m++)
									{
										for (int n = 0; n < 4; n++)
										{
											uint num6 = ((j + l + m < width) ? ((i + k + n < height) ? ptr[(i + k + n) * (bitmapData.Stride / 4) + j + l + m] : 16777215u) : 16777215u);
											uint num7 = num6 >> 24;
											num7 >>= 4;
											num4 |= (ulong)num7 << num5 * 4;
											num5++;
										}
									}
									IOUtil.WriteU64LE(array, num3, num4);
									num3 += 8;
								}
								Color[] array2 = new Color[16];
								for (int num8 = 0; num8 < 4; num8++)
								{
									for (int num9 = 0; num9 < 4; num9++)
									{
										if (j + l + num9 >= width)
										{
											array2[num8 * 4 + num9] = Color.Transparent;
										}
										else if (i + k + num8 >= height)
										{
											array2[num8 * 4 + num9] = Color.Transparent;
										}
										else
										{
											array2[num8 * 4 + num9] = Color.FromArgb((int)ptr[(i + k + num8) * (bitmapData.Stride / 4) + j + l + num9]);
										}
									}
								}
								IOUtil.WriteU64LE(array, num3, ETC1.GenETC1(array2));
								num3 += 8;
							}
						}
					}
				}
				break;
			}
			default:
				throw new NotImplementedException("This format is not implemented yet.");
			}
			Picture.UnlockBits(bitmapData);
			return array;
		}
	}
}
