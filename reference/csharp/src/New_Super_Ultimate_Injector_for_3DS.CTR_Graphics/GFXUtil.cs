using System.Drawing;
using System.Drawing.Drawing2D;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class GFXUtil
	{
		public static Bitmap Resize(Bitmap Original, int Width, int Height)
		{
			if (Original.Width == Width && Original.Height == Height)
			{
				return Original;
			}
			Bitmap bitmap = new Bitmap(Width, Height);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.SmoothingMode = SmoothingMode.HighQuality;
				graphics.DrawImage(Original, 0, 0, Width, Height);
				graphics.Flush();
				return bitmap;
			}
		}

		public static uint ConvertColorFormat(uint InColor, ColorFormat InputFormat, ColorFormat OutputFormat)
		{
			if (InputFormat == OutputFormat)
			{
				return InColor;
			}
			uint a;
			uint num;
			if (InputFormat.ASize == 0)
			{
				a = 255u;
			}
			else
			{
				num = (uint)(~(-1 << InputFormat.ASize));
				a = (((InColor >> InputFormat.AShift) & num) * 255 + num / 2) / num;
			}
			num = (uint)(~(-1 << InputFormat.RSize));
			uint r = (((InColor >> InputFormat.RShift) & num) * 255 + num / 2) / num;
			num = (uint)(~(-1 << InputFormat.GSize));
			uint g = (((InColor >> InputFormat.GShift) & num) * 255 + num / 2) / num;
			num = (uint)(~(-1 << InputFormat.BSize));
			uint b = (((InColor >> InputFormat.BShift) & num) * 255 + num / 2) / num;
			return ToColorFormat(a, r, g, b, OutputFormat);
		}

		public static uint ToColorFormat(int R, int G, int B, ColorFormat OutputFormat)
		{
			return ToColorFormat(255u, (uint)R, (uint)G, (uint)B, OutputFormat);
		}

		public static uint ToColorFormat(int A, int R, int G, int B, ColorFormat OutputFormat)
		{
			return ToColorFormat((uint)A, (uint)R, (uint)G, (uint)B, OutputFormat);
		}

		public static uint ToColorFormat(uint R, uint G, uint B, ColorFormat OutputFormat)
		{
			return ToColorFormat(255u, R, G, B, OutputFormat);
		}

		public static uint ToColorFormat(uint A, uint R, uint G, uint B, ColorFormat OutputFormat)
		{
			uint num = 0u;
			uint num2;
			if (OutputFormat.ASize != 0)
			{
				num2 = (uint)(~(-1 << OutputFormat.ASize));
				num |= (A * num2 + 127) / 255 << OutputFormat.AShift;
			}
			num2 = (uint)(~(-1 << OutputFormat.RSize));
			num |= (R * num2 + 127) / 255 << OutputFormat.RShift;
			num2 = (uint)(~(-1 << OutputFormat.GSize));
			num |= (G * num2 + 127) / 255 << OutputFormat.GShift;
			num2 = (uint)(~(-1 << OutputFormat.BSize));
			return num | ((B * num2 + 127) / 255 << OutputFormat.BShift);
		}
	}
}
