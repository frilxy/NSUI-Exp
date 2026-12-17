using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace New_Super_Ultimate_Injector_for_3DS.YLScsDrawing.Imaging
{
	public class ImageData : IDisposable
	{
		private byte[,] _red;

		private byte[,] _green;

		private byte[,] _blue;

		private byte[,] _alpha;

		private bool _disposed;

		public byte[,] A
		{
			get
			{
				return _alpha;
			}
			set
			{
				_alpha = value;
			}
		}

		public byte[,] B
		{
			get
			{
				return _blue;
			}
			set
			{
				_blue = value;
			}
		}

		public byte[,] G
		{
			get
			{
				return _green;
			}
			set
			{
				_green = value;
			}
		}

		public byte[,] R
		{
			get
			{
				return _red;
			}
			set
			{
				_red = value;
			}
		}

		public ImageData Clone()
		{
			return new ImageData
			{
				A = (byte[,])_alpha.Clone(),
				B = (byte[,])_blue.Clone(),
				G = (byte[,])_green.Clone(),
				R = (byte[,])_red.Clone()
			};
		}

		public void FromBitmap(Bitmap srcBmp)
		{
			int width = srcBmp.Width;
			int height = srcBmp.Height;
			_alpha = new byte[width, height];
			_blue = new byte[width, height];
			_green = new byte[width, height];
			_red = new byte[width, height];
			BitmapData bitmapData = srcBmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
			IntPtr scan = bitmapData.Scan0;
			int num = bitmapData.Stride * srcBmp.Height;
			byte[] array = new byte[num];
			Marshal.Copy(scan, array, 0, num);
			int num2 = bitmapData.Stride - width * 4;
			int num3 = 0;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					_blue[j, i] = array[num3];
					_green[j, i] = array[num3 + 1];
					_red[j, i] = array[num3 + 2];
					_alpha[j, i] = array[num3 + 3];
					num3 += 4;
				}
				num3 += num2;
			}
			srcBmp.UnlockBits(bitmapData);
		}

		public Bitmap ToBitmap()
		{
			int num = 0;
			int num2 = 0;
			if (_alpha != null)
			{
				num = Math.Max(num, _alpha.GetLength(0));
				num2 = Math.Max(num2, _alpha.GetLength(1));
			}
			if (_blue != null)
			{
				num = Math.Max(num, _blue.GetLength(0));
				num2 = Math.Max(num2, _blue.GetLength(1));
			}
			if (_green != null)
			{
				num = Math.Max(num, _green.GetLength(0));
				num2 = Math.Max(num2, _green.GetLength(1));
			}
			if (_red != null)
			{
				num = Math.Max(num, _red.GetLength(0));
				num2 = Math.Max(num2, _red.GetLength(1));
			}
			Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format32bppArgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, num, num2), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
			IntPtr scan = bitmapData.Scan0;
			int num3 = bitmapData.Stride * bitmap.Height;
			byte[] array = new byte[num3];
			int num4 = bitmapData.Stride - num * 4;
			int num5 = 0;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					array[num5] = (byte)(checkArray(_blue, j, i) ? _blue[j, i] : 0);
					array[num5 + 1] = (byte)(checkArray(_green, j, i) ? _green[j, i] : 0);
					array[num5 + 2] = (byte)(checkArray(_red, j, i) ? _red[j, i] : 0);
					array[num5 + 3] = (checkArray(_alpha, j, i) ? _alpha[j, i] : byte.MaxValue);
					num5 += 4;
				}
				num5 += num4;
			}
			Marshal.Copy(array, 0, scan, num3);
			bitmap.UnlockBits(bitmapData);
			return bitmap;
		}

		private static bool checkArray(byte[,] array, int x, int y)
		{
			if (array == null)
			{
				return false;
			}
			if (x < array.GetLength(0) && y < array.GetLength(1))
			{
				return true;
			}
			return false;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				if (disposing)
				{
					_alpha = null;
					_blue = null;
					_green = null;
					_red = null;
				}
				_disposed = true;
			}
		}
	}
}
