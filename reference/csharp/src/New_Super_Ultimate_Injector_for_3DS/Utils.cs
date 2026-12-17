using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS
{
	internal class Utils
	{
		public enum Platform
		{
			X86,
			X64,
			Unknown
		}

		internal struct SYSTEM_INFO
		{
			public ushort wProcessorArchitecture;

			public ushort wReserved;

			public uint dwPageSize;

			public IntPtr lpMinimumApplicationAddress;

			public IntPtr lpMaximumApplicationAddress;

			public UIntPtr dwActiveProcessorMask;

			public uint dwNumberOfProcessors;

			public uint dwProcessorType;

			public uint dwAllocationGranularity;

			public ushort wProcessorLevel;

			public ushort wProcessorRevision;
		}

		private static Random random = new Random();

		internal const ushort PROCESSOR_ARCHITECTURE_INTEL = 0;

		internal const ushort PROCESSOR_ARCHITECTURE_IA64 = 6;

		internal const ushort PROCESSOR_ARCHITECTURE_AMD64 = 9;

		internal const ushort PROCESSOR_ARCHITECTURE_UNKNOWN = ushort.MaxValue;

		[DllImport("kernel32.dll")]
		internal static extern void GetNativeSystemInfo(ref SYSTEM_INFO lpSystemInfo);

		[DllImport("kernel32.dll")]
		internal static extern void GetSystemInfo(ref SYSTEM_INFO lpSystemInfo);

		[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
		private static extern int memcmp(byte[] b1, byte[] b2, long count);

		public static Platform GetPlatform()
		{
			SYSTEM_INFO lpSystemInfo = default(SYSTEM_INFO);
			if (Environment.OSVersion.Version.Major > 5 || (Environment.OSVersion.Version.Major >= 5 && Environment.OSVersion.Version.Minor >= 1))
			{
				GetNativeSystemInfo(ref lpSystemInfo);
			}
			else
			{
				GetSystemInfo(ref lpSystemInfo);
			}
			switch (lpSystemInfo.wProcessorArchitecture)
			{
			case 6:
			case 9:
				return Platform.X64;
			case 0:
				return Platform.X86;
			default:
				return Platform.Unknown;
			}
		}

		public static byte[] GetSubArray(byte[] data, long index, long length)
		{
			byte[] array = new byte[length];
			Array.Copy(data, index, array, 0L, length);
			return array;
		}

		public static string GetSubstringByString(string a, string b, string c)
		{
			int num = c.IndexOf(a);
			int num2 = c.IndexOf(b, num + a.Length);
			return c.Substring(num + a.Length, num2 - num - a.Length);
		}

		public static Bitmap FillColor(Bitmap sourceBitmap, Color destColor, Rectangle sourceRectangle)
		{
			destColor = Color.FromArgb(255, destColor);
			Bitmap bitmap = new Bitmap(sourceBitmap);
			for (int i = sourceRectangle.X; i < sourceRectangle.Width; i++)
			{
				for (int j = sourceRectangle.Y; j < sourceRectangle.Height; j++)
				{
					bitmap.SetPixel(i, j, destColor);
				}
			}
			return bitmap;
		}

		public static Bitmap ResizeBitmap(Bitmap sourceBMP, int width, int height, bool transparency)
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
			Bitmap bitmap = ((!transparency) ? new Bitmap(width, height, PixelFormat.Format32bppRgb) : new Bitmap(width, height, PixelFormat.Format32bppArgb));
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.DrawImage(sourceBMP, new Rectangle(0, 0, width, height), 0, 0, sourceBMP.Width, sourceBMP.Height, GraphicsUnit.Pixel, imageAttributes);
				return bitmap;
			}
		}

		public static byte[] FillWithZeroUntil(byte[] arr, int until)
		{
			byte[] array = new byte[until];
			for (int i = 0; i < until; i++)
			{
				if (i < arr.Length)
				{
					array[i] = arr[i];
				}
				else
				{
					array[i] = 0;
				}
			}
			return array;
		}

		public static byte[] ReplaceByOffset(byte[] dataToModify, byte[] dataWithReplacer, int startIndex)
		{
			long num = Math.Max(dataToModify.Length, startIndex + dataWithReplacer.Length);
			List<byte> list = new List<byte>();
			for (int i = 0; i < num; i++)
			{
				if (i < startIndex || i >= startIndex + dataWithReplacer.Length)
				{
					list.Add(dataToModify[i]);
				}
				else
				{
					list.Add(dataWithReplacer[i - startIndex]);
				}
			}
			_ = new byte[num];
			return list.ToArray();
		}

		public static Bitmap MakeGrayscale3(Bitmap original)
		{
			Bitmap bitmap = new Bitmap(original.Width, original.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			System.Drawing.Imaging.ColorMatrix colorMatrix = new System.Drawing.Imaging.ColorMatrix(new float[5][]
			{
				new float[5] { 0.3f, 0.3f, 0.3f, 0f, 0f },
				new float[5] { 0.59f, 0.59f, 0.59f, 0f, 0f },
				new float[5] { 0.11f, 0.11f, 0.11f, 0f, 0f },
				new float[5] { 0f, 0f, 0f, 1f, 0f },
				new float[5] { 0f, 0f, 0f, 0f, 1f }
			});
			ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetColorMatrix(colorMatrix);
			graphics.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, imageAttributes);
			graphics.Dispose();
			return bitmap;
		}

		private static int OverlayByte(byte a, byte b)
		{
			float num = standarize(a);
			float num2 = standarize(b);
			if (num <= 0.49803922f)
			{
				return destandarize(2f * num * num2);
			}
			return destandarize(1f - 2f * (1f - num) * (1f - num2));
		}

		private static float standarize(byte a)
		{
			return (float)(int)a / 255f;
		}

		private static byte destandarize(float a)
		{
			return (byte)(a * 255f);
		}

		public static Bitmap ApplyColorBlend(Bitmap baseImg, Color color)
		{
			Bitmap bitmap = new Bitmap(baseImg.Width, baseImg.Height);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					Color pixel = baseImg.GetPixel(i, j);
					bitmap.SetPixel(i, j, Color.FromArgb(OverlayByte(pixel.A, color.A), OverlayByte(pixel.R, color.R), OverlayByte(pixel.G, color.G), OverlayByte(pixel.B, color.B)));
				}
			}
			return bitmap;
		}

		public static Bitmap AdjustBrightness(Bitmap Image, int Value)
		{
			float num = (float)Value / 255f;
			ColorMatrix colorMatrix = new ColorMatrix();
			colorMatrix.Matrix = new float[5][]
			{
				new float[5] { 1f, 0f, 0f, 0f, 0f },
				new float[5] { 0f, 1f, 0f, 0f, 0f },
				new float[5] { 0f, 0f, 1f, 0f, 0f },
				new float[5] { 0f, 0f, 0f, 1f, 0f },
				new float[5] { num, num, num, 1f, 1f }
			};
			return colorMatrix.Apply(Image);
		}

		public static bool CompareBitmaps(Bitmap bmp1, Bitmap bmp2)
		{
			if (bmp1 != null && bmp2 == null)
			{
				return false;
			}
			if (bmp1 == null && bmp2 != null)
			{
				return false;
			}
			if (bmp1 == null && bmp2 == null)
			{
				return true;
			}
			if (bmp1.Size != bmp2.Size)
			{
				return false;
			}
			for (int i = 0; i < bmp1.Width; i++)
			{
				for (int j = 0; j < bmp1.Height; j++)
				{
					Color pixel = bmp1.GetPixel(i, j);
					Color pixel2 = bmp2.GetPixel(i, j);
					if (pixel != pixel2)
					{
						return false;
					}
				}
			}
			return true;
		}

		public static Bitmap ReplaceColor(Bitmap sourceBitmap, Color sourceColor, Color destColor)
		{
			destColor = Color.FromArgb(255, destColor);
			int num = sourceColor.ToArgb();
			Bitmap bitmap = new Bitmap(sourceBitmap);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					if (bitmap.GetPixel(i, j).ToArgb() == num)
					{
						bitmap.SetPixel(i, j, destColor);
					}
				}
			}
			return bitmap;
		}

		public static string SplitInTrheeLines(string input)
		{
			string[] array = input.Split(' ');
			string text = "";
			int i;
			for (i = 0; i < array.Length && (text + " " + array[i]).Length < 24; i++)
			{
				text = text + " " + array[i];
			}
			string text2 = text + Environment.NewLine;
			for (text = ""; i < array.Length && (text + " " + array[i]).Length < 24; i++)
			{
				text = text + " " + array[i];
			}
			text2 = text2 + text + Environment.NewLine;
			for (text = ""; i < array.Length && (text + " " + array[i]).Length < 24; i++)
			{
				text = text + " " + array[i];
			}
			text2 += text;
			return text2.Trim();
		}

		public static int GetHexVal(char hex)
		{
			return hex - ((hex < ':') ? 48 : 55);
		}

		public static byte[] StringToByteArray(string hex)
		{
			if (hex.Length % 2 == 1)
			{
				throw new Exception("The binary key cannot have an odd number of digits");
			}
			byte[] array = new byte[hex.Length >> 1];
			for (int i = 0; i < hex.Length >> 1; i++)
			{
				array[i] = (byte)((GetHexVal(hex[i << 1]) << 4) + GetHexVal(hex[(i << 1) + 1]));
			}
			return array;
		}

		public static bool IsHex(char c)
		{
			if ((c < '0' || c > '9') && (c < 'a' || c > 'f'))
			{
				if (c >= 'A')
				{
					return c <= 'F';
				}
				return false;
			}
			return true;
		}

		public static bool IsLetterOrNumber(char c)
		{
			if ((c < '0' || c > '9') && (c < 'a' || c > 'z'))
			{
				if (c >= 'A')
				{
					return c <= 'Z';
				}
				return false;
			}
			return true;
		}

		public static bool AreLettersOrNumbers(string text)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (!IsLetterOrNumber(text[i]))
				{
					return false;
				}
			}
			return true;
		}

		internal static bool AreHex(string text)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (!IsHex(text[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static string RandomString(int length, string chars)
		{
			return new string((from s in Enumerable.Repeat(chars, length)
				select s[random.Next(s.Length)]).ToArray());
		}

		public static bool ByteArrayCompare(byte[] b1, byte[] b2)
		{
			if (b1.Length == b2.Length)
			{
				return memcmp(b1, b2, b1.Length) == 0;
			}
			return false;
		}

		public static bool IsNumeric(char c)
		{
			if (c >= '0')
			{
				return c <= '9';
			}
			return false;
		}

		public static Bitmap CropImage(Bitmap source, Rectangle section)
		{
			Bitmap bitmap = new Bitmap(section.Width, section.Height);
			Graphics.FromImage(bitmap).DrawImage(source, 0, 0, section, GraphicsUnit.Pixel);
			return bitmap;
		}

		public static T FromByteArray<T>(byte[] data)
		{
			if (data == null)
			{
				return default(T);
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (MemoryStream serializationStream = new MemoryStream(data))
			{
				return (T)binaryFormatter.Deserialize(serializationStream);
			}
		}

		public static Bitmap ApplyPalette(Bitmap image, Palette originalPalette, Palette replacementPalette)
		{
			Bitmap bitmap = new Bitmap(image.Width, image.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			ColorMap[] array = new ColorMap[4]
			{
				new ColorMap(),
				null,
				null,
				null
			};
			array[0].OldColor = originalPalette.Color0;
			array[0].NewColor = replacementPalette.Color0;
			array[1] = new ColorMap();
			array[1].OldColor = originalPalette.Color1;
			array[1].NewColor = replacementPalette.Color1;
			array[2] = new ColorMap();
			array[2].OldColor = originalPalette.Color2;
			array[2].NewColor = replacementPalette.Color2;
			array[3] = new ColorMap();
			array[3].OldColor = originalPalette.Color3;
			array[3].NewColor = replacementPalette.Color3;
			ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetRemapTable(array);
			Rectangle destRect = new Rectangle(0, 0, image.Width, image.Height);
			graphics.DrawImage(image, destRect, 0, 0, destRect.Width, destRect.Height, GraphicsUnit.Pixel, imageAttributes);
			return bitmap;
		}

		public static byte[] FillWithBytes(byte[] dataToModify, byte byteReplacer, int from, int to)
		{
			byte[] array = new byte[dataToModify.Length];
			Array.Copy(dataToModify, array, dataToModify.Length);
			for (int i = from; i <= to; i++)
			{
				array[i] = byteReplacer;
			}
			return array;
		}

		public static string UppercaseFirst(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return string.Empty;
			}
			return char.ToUpper(s[0]) + s.Substring(1);
		}

		private static bool BytesMatch(byte[] haystack, byte[] needle, int start)
		{
			if (needle.Length + start > haystack.Length)
			{
				return false;
			}
			for (int i = 0; i < needle.Length; i++)
			{
				if (needle[i] != haystack[i + start])
				{
					return false;
				}
			}
			return true;
		}

		public static int SearchByteArray(byte[] haystack, byte[] needle, int startindex)
		{
			for (int i = startindex; i <= haystack.Length - needle.Length; i++)
			{
				if (BytesMatch(haystack, needle, i))
				{
					return i;
				}
			}
			return -1;
		}

		public static Bitmap RemoveTransparency(Bitmap bmp, Color backColor)
		{
			Bitmap bitmap = new Bitmap(bmp.Size.Width, bmp.Size.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.DrawRectangle(new Pen(new SolidBrush(backColor)), 0, 0, bitmap.Width, bitmap.Height);
			graphics.DrawImage(bmp, 0, 0);
			return bitmap;
		}

		public static Bitmap DrawBitmapOver(Bitmap baseBmp, Bitmap topBmp, int x, int y)
		{
			Bitmap bitmap = new Bitmap(baseBmp);
			Graphics.FromImage(bitmap).DrawImage(topBmp, x, y);
			return bitmap;
		}

		public static Rectangle GetNonTransparentRectangle(Bitmap bitmap)
		{
			Point point = new Point(int.MaxValue, int.MaxValue);
			Point point2 = new Point(int.MinValue, int.MinValue);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					if (bitmap.GetPixel(i, j).A == byte.MaxValue)
					{
						if (i < point.X)
						{
							point.X = i;
						}
						if (j < point.Y)
						{
							point.Y = j;
						}
						if (i > point2.X)
						{
							point2.X = i;
						}
						if (j > point2.Y)
						{
							point2.Y = j;
						}
					}
				}
			}
			return new Rectangle(point.X, point.Y, point2.X - point.X, point2.Y - point.Y);
		}

		public static int StringCount(string haystack, string needle)
		{
			if (needle.Length < 1)
			{
				return 0;
			}
			return haystack.Length - haystack.Replace(needle, needle.Substring(0, needle.Length - 1)).Length;
		}

		public static Rectangle GetCursorRectangle(Cursor cursor)
		{
			Bitmap bitmap = new Bitmap(cursor.Size.Width, cursor.Size.Height);
			Graphics g = Graphics.FromImage(bitmap);
			cursor.Draw(g, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
			return GetNonTransparentRectangle(bitmap);
		}

		// NSUI-exp: IP local de la tarjeta de red que realmente llega al 3DS
		// (evita elegir adaptadores virtuales como Tailscale, WSL, Hyper-V o VirtualBox).
		public static string GetLocalIPFor(string remoteIp)
		{
			try
			{
				using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
				{
					socket.Connect(IPAddress.Parse(remoteIp.Trim()), 5000);
					return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
				}
			}
			catch
			{
				return GetLocalIP();
			}
		}

		public static string GetLocalIP()
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					return iPAddress.ToString();
				}
			}
			throw new Exception("Local IP Address Not Found!");
		}

		public static byte[] AppendTwoByteArrays(byte[] arrayA, byte[] arrayB)
		{
			byte[] array = new byte[arrayA.Length + arrayB.Length];
			Buffer.BlockCopy(arrayA, 0, array, 0, arrayA.Length);
			Buffer.BlockCopy(arrayB, 0, array, arrayA.Length, arrayB.Length);
			return array;
		}

		public static string RemoveDiacritics(string text)
		{
			string text2 = text.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder();
			string text3 = text2;
			foreach (char c in text3)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}

		public static string MakeValidFileName(string text, char? replacement = '_', bool fancy = true)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			bool flag = false;
			foreach (char c in text)
			{
				if (invalidFileNameChars.Contains(c))
				{
					flag = true;
					char c2 = replacement ?? '\0';
					if (fancy)
					{
						switch (c)
						{
						case '"':
							c2 = '”';
							break;
						case '\'':
							c2 = '’';
							break;
						case '/':
							c2 = '⁄';
							break;
						}
					}
					if (c2 != 0)
					{
						stringBuilder.Append(c2);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			if (stringBuilder.Length == 0)
			{
				return "_";
			}
			if (!flag)
			{
				return text;
			}
			return stringBuilder.ToString();
		}

		public static uint NextNearestPowerOfTwo(uint x)
		{
			if (x < 0)
			{
				return 0u;
			}
			x--;
			x |= x >> 1;
			x |= x >> 2;
			x |= x >> 4;
			x |= x >> 8;
			x |= x >> 16;
			return x + 1;
		}

		public static int GetBigEndianIntegerFromByteArray(byte[] data, int startIndex)
		{
			return (data[startIndex] << 24) | (data[startIndex + 1] << 16) | (data[startIndex + 2] << 8) | data[startIndex + 3];
		}

		public static int GetLittleEndianIntegerFromByteArray(byte[] data, int startIndex)
		{
			return (data[startIndex + 3] << 24) | (data[startIndex + 2] << 16) | (data[startIndex + 1] << 8) | data[startIndex];
		}

		public static byte[] GetByteArrayFromBigEndianInteger(int data)
		{
			byte[] array = new byte[4];
			array[3] = (byte)data;
			array[2] = (byte)(data >> 8);
			array[1] = (byte)(data >> 16);
			array[0] = (byte)(data >> 24);
			return array;
		}

		public static byte[] GetByteArrayFromLittleEndianInteger(int data)
		{
			return new byte[4]
			{
				(byte)data,
				(byte)(data >> 8),
				(byte)(data >> 16),
				(byte)(data >> 24)
			};
		}

		public static byte[] GetByteArrayFromLittleEndianInteger(uint data)
		{
			return new byte[4]
			{
				(byte)data,
				(byte)(data >> 8),
				(byte)(data >> 16),
				(byte)(data >> 24)
			};
		}

		public static bool IsFillerData(byte[] data)
		{
			int[] array = new int[256];
			for (int i = 0; i < data.Length; i++)
			{
				array[data[i]]++;
			}
			for (int j = 0; j < 256; j++)
			{
				if (array[j] >= data.Length / 2)
				{
					return true;
				}
			}
			return false;
		}

		public static int FindFreeSpace(byte[] data, uint startIndex, uint length)
		{
			for (uint num = startIndex; num >= 0; num -= 16)
			{
				if (IsFillerData(GetSubArray(data, num, length)))
				{
					return (int)num;
				}
			}
			return -1;
		}

		public static string FileSizeToHumanReadable(string fileName)
		{
			string[] array = new string[5] { "B", "KB", "MB", "GB", "TB" };
			double num = new FileInfo(fileName).Length;
			int num2 = 0;
			while (num >= 1024.0 && num2 < array.Length - 1)
			{
				num2++;
				num /= 1024.0;
			}
			return $"{num:0.##} {array[num2]}";
		}

		public static bool IsDirectoryEmpty(string path)
		{
			return !Directory.EnumerateFileSystemEntries(path).Any();
		}

		public static int GetLastUsedTempFolder()
		{
			int num = 0;
			DirectoryInfo[] directories = new DirectoryInfo(Path.GetDirectoryName(Application.ExecutablePath)).GetDirectories();
			foreach (DirectoryInfo directoryInfo in directories)
			{
				if (directoryInfo.Name.StartsWith("temp"))
				{
					int num2 = int.Parse(directoryInfo.Name.Substring(4, directoryInfo.Name.Length - 4));
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		public static int DeleteAllTempFolders()
		{
			int result = 1;
			DirectoryInfo[] directories = new DirectoryInfo(Path.GetDirectoryName(Application.ExecutablePath)).GetDirectories();
			foreach (DirectoryInfo directoryInfo in directories)
			{
				if (!directoryInfo.Name.StartsWith("temp"))
				{
					continue;
				}
				try
				{
					while (Directory.Exists(directoryInfo.FullName))
					{
						Directory.Delete(directoryInfo.FullName, recursive: true);
					}
				}
				catch (Exception)
				{
					result = -1;
				}
			}
			return result;
		}

		public static string PrepareAndGetTempFolder()
		{
			string text = Path.GetDirectoryName(Application.ExecutablePath) + "\\temp" + (GetLastUsedTempFolder() + 1);
			if (!Directory.Exists(text))
			{
				try
				{
					while (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					ToolLog.LastTempFolder = text;
					ToolLog.TempFolders.Add(text);
					return text;
				}
				catch
				{
					NsuiMessageBox.Show("Can't create a folder at:" + Environment.NewLine + text, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					Application.Exit();
					return null;
				}
			}
			NsuiMessageBox.Show("Error with the result of GetLastUsedTempFolder() + 1: The folder already exists!" + Environment.NewLine + text, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			Application.Exit();
			return null;
		}

		public static void DownloadFromPOSTRequest(string url, string postData, string path)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			byte[] bytes = Encoding.ASCII.GetBytes(postData);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			using (Stream destination = File.OpenWrite(path))
			{
				httpWebResponse.GetResponseStream().CopyTo(destination);
			}
		}

		public static string GetRelativePath(string filespec, string folder)
		{
			if (string.IsNullOrEmpty(filespec))
			{
				return "";
			}
			Uri uri = new Uri(filespec);
			if (!folder.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				folder += Path.DirectorySeparatorChar;
			}
			return Uri.UnescapeDataString(new Uri(folder).MakeRelativeUri(uri).ToString().Replace('/', Path.DirectorySeparatorChar));
		}

		public static string GetFullPath(string relativePath, string folder)
		{
			if (string.IsNullOrEmpty(relativePath))
			{
				return "";
			}
			return Path.Combine(folder, relativePath);
		}

		public static string GetMD5(byte[] file)
		{
			using (MD5 mD = MD5.Create())
			{
				return BitConverter.ToString(mD.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
			}
		}

		public static void ExtractCIA(string sourceCIA, string destFolder)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(destFolder);
			if (GetPlatform() == Platform.X64)
			{
				File.WriteAllBytes(destFolder + "\\ctrtool.exe", Resources.tool_ctrtool);
			}
			else
			{
				File.WriteAllBytes(destFolder + "\\ctrtool.exe", Resources.tool_ctrtool32);
			}
			File.WriteAllBytes(destFolder + "\\3dstool.exe", Resources.tool_3dstool);
			File.Copy(sourceCIA, destFolder + "\\" + Path.GetFileName(sourceCIA));
			Directory.CreateDirectory(destFolder + "\\extracted");
			Process process = Process.Start(new ProcessStartInfo(destFolder + "\\ctrtool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder,
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "--content=DecryptedApp \"" + Path.GetFileName(sourceCIA) + "\""
			});
			process.WaitForExit();
			process.StandardError.ReadToEnd();
			_ = process.ExitCode;
			process.Close();
			try
			{
				File.Move(directoryInfo.GetFiles("DecryptedApp.0000.*")[0].FullName, destFolder + "\\extracted\\DecryptedPartition0.bin");
			}
			catch
			{
			}
			try
			{
				File.Move(directoryInfo.GetFiles("DecryptedApp.0001.*")[0].FullName, destFolder + "\\extracted\\DecryptedPartition1.bin");
			}
			catch
			{
			}
			try
			{
				File.Move(directoryInfo.GetFiles("DecryptedApp.0002.*")[0].FullName, destFolder + "\\extracted\\DecryptedPartition2.bin");
			}
			catch
			{
			}
			Process process2 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf cxi DecryptedPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs DecryptedExeFS.bin --romfs DecryptedRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin"
			});
			process2.WaitForExit();
			process2.StandardError.ReadToEnd();
			_ = process2.ExitCode;
			process2.Close();
			Process process3 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf cfa DecryptedPartition1.bin --header HeaderNCCH1.bin --romfs DecryptedManual.bin"
			});
			process3.WaitForExit();
			process3.StandardError.ReadToEnd();
			_ = process3.ExitCode;
			process3.Close();
			Process process4 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf cfa DecryptedPartition2.bin --header HeaderNCCH2.bin --romfs DecryptedDownloadPlay.bin"
			});
			process4.WaitForExit();
			process4.StandardError.ReadToEnd();
			_ = process4.ExitCode;
			process4.Close();
			if (File.Exists(destFolder + "\\extracted\\DecryptedPartition0.bin"))
			{
				File.Delete(destFolder + "\\extracted\\DecryptedPartition0.bin");
			}
			if (File.Exists(destFolder + "\\extracted\\DecryptedPartition1.bin"))
			{
				File.Delete(destFolder + "\\extracted\\DecryptedPartition1.bin");
			}
			if (File.Exists(destFolder + "\\extracted\\DecryptedPartition2.bin"))
			{
				File.Delete(destFolder + "\\extracted\\DecryptedPartition2.bin");
			}
			Process process5 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xutf exefs DecryptedExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin"
			});
			process5.WaitForExit();
			process5.StandardError.ReadToEnd();
			_ = process5.ExitCode;
			process5.Close();
			Process process6 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf romfs DecryptedRomFS.bin --romfs-dir ExtractedRomFS"
			});
			process6.WaitForExit();
			process6.StandardError.ReadToEnd();
			_ = process6.ExitCode;
			process6.Close();
			Process process7 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf romfs DecryptedManual.bin --romfs-dir ExtractedManual"
			});
			process7.WaitForExit();
			process7.StandardError.ReadToEnd();
			_ = process7.ExitCode;
			process7.Close();
			Process process8 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf romfs DecryptedDownloadPlay.bin --romfs-dir ExtractedDownloadPlay"
			});
			process8.WaitForExit();
			process8.StandardError.ReadToEnd();
			_ = process8.ExitCode;
			process8.Close();
			File.Copy(destFolder + "\\extracted\\ExtractedExeFS\\banner.bnr", destFolder + "\\extracted\\banner.bin");
			Process process9 = Process.Start(new ProcessStartInfo(destFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = destFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-x -t banner -f banner.bin --banner-dir ExtractedBanner"
			});
			process9.WaitForExit();
			process9.StandardError.ReadToEnd();
			_ = process9.ExitCode;
			process9.Close();
			File.Move(destFolder + "\\extracted\\ExtractedBanner\\banner0.bcmdl", destFolder + "\\extracted\\ExtractedBanner\\banner.cgfx");
			File.Delete(destFolder + "\\extracted\\banner.bin");
			File.Delete(destFolder + "\\ctrtool.exe");
			File.Delete(destFolder + "\\3dstool.exe");
		}

		public static void RecompileCIA(string sourceFolder, string destCIA)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(sourceFolder + "\\extracted");
			if (GetPlatform() == Platform.X64)
			{
				File.WriteAllBytes(sourceFolder + "\\makerom.exe", Resources.tool_makerom);
			}
			else
			{
				File.WriteAllBytes(sourceFolder + "\\makerom.exe", Resources.tool_makerom32);
			}
			File.WriteAllBytes(sourceFolder + "\\3dstool.exe", Resources.tool_3dstool);
			File.Move(sourceFolder + "\\extracted\\ExtractedBanner\\banner.cgfx", sourceFolder + "\\extracted\\ExtractedBanner\\banner0.bcmdl");
			Process process = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-c -t banner -f banner.bin --banner-dir ExtractedBanner"
			});
			process.WaitForExit();
			process.StandardError.ReadToEnd();
			_ = process.ExitCode;
			process.Close();
			File.Move(sourceFolder + "\\extracted\\ExtractedBanner\\banner0.bcmdl", sourceFolder + "\\extracted\\ExtractedBanner\\banner.cgfx");
			File.Delete(sourceFolder + "\\extracted\\ExtractedExeFS\\banner.bnr");
			File.Move(sourceFolder + "\\extracted\\banner.bin", sourceFolder + "\\extracted\\ExtractedExeFS\\banner.bnr");
			Process process2 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf romfs CustomRomFS.bin --romfs-dir ExtractedRomFS"
			});
			process2.WaitForExit();
			process2.StandardError.ReadToEnd();
			_ = process2.ExitCode;
			process2.Close();
			Process process3 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf exefs CustomExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin"
			});
			process3.WaitForExit();
			process3.StandardError.ReadToEnd();
			_ = process3.ExitCode;
			process3.Close();
			Process process4 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf romfs CustomManual.bin --romfs-dir ExtractedManual"
			});
			process4.WaitForExit();
			process4.StandardError.ReadToEnd();
			_ = process4.ExitCode;
			process4.Close();
			Process process5 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf romfs CustomDownloadPlay.bin --romfs-dir ExtractedDownloadPlay"
			});
			process5.WaitForExit();
			process5.StandardError.ReadToEnd();
			_ = process5.ExitCode;
			process5.Close();
			Process process6 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf cxi CustomPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs CustomExeFS.bin --romfs CustomRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin"
			});
			process6.WaitForExit();
			process6.StandardError.ReadToEnd();
			_ = process6.ExitCode;
			process6.Close();
			Process process7 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf cfa CustomPartition1.bin --header HeaderNCCH1.bin --romfs CustomManual.bin"
			});
			process7.WaitForExit();
			process7.StandardError.ReadToEnd();
			_ = process7.ExitCode;
			process7.Close();
			Process process8 = Process.Start(new ProcessStartInfo(sourceFolder + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = sourceFolder + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf cfa CustomPartition2.bin --header HeaderNCCH2.bin --romfs CustomDownloadPlay.bin"
			});
			process8.WaitForExit();
			process8.StandardError.ReadToEnd();
			_ = process8.ExitCode;
			process8.Close();
			if (File.Exists(destCIA))
			{
				File.Delete(destCIA);
			}
			FileInfo[] files = directoryInfo.GetFiles("Custom*.bin");
			foreach (FileInfo fileInfo in files)
			{
				if (fileInfo.Length <= 20000)
				{
					File.Delete(fileInfo.FullName);
				}
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo(sourceFolder + "\\makerom.exe");
			processStartInfo.CreateNoWindow = true;
			processStartInfo.WorkingDirectory = sourceFolder + "\\extracted";
			processStartInfo.UseShellExecute = false;
			processStartInfo.RedirectStandardError = true;
			processStartInfo.Arguments = "-f cia " + (File.Exists(sourceFolder + "\\extracted\\CustomPartition0.bin") ? "-content CustomPartition0.bin:0:0x00 " : "") + (File.Exists(sourceFolder + "\\extracted\\CustomPartition1.bin") ? "-content CustomPartition1.bin:1:0x01 " : "") + (File.Exists(sourceFolder + "\\extracted\\CustomPartition2.bin") ? "-content CustomPartition2.bin:2:0x02 " : "") + "-o \"" + destCIA + "\"";
			Process process9 = Process.Start(processStartInfo);
			process9.WaitForExit();
			process9.StandardError.ReadToEnd();
			_ = process9.ExitCode;
			process9.Close();
			File.Delete(sourceFolder + "\\3dstool.exe");
		}
	}
}
