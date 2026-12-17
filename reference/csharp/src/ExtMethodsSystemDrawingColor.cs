using System;
using System.Drawing;

public static class ExtMethodsSystemDrawingColor
{
	public static float GetLuminance(this Color color)
	{
		return (0.2126f * (float)(int)color.R + 0.7152f * (float)(int)color.G + 0.0722f * (float)(int)color.B) / 255f;
	}

	public static float GetHSVHue(this Color color)
	{
		return color.GetHue() / 360f;
	}

	public static float GetHSVBrightness(this Color color)
	{
		return (float)(int)Math.Max(Math.Max(color.R, color.G), color.B) / 255f;
	}

	public static float GetHSVSaturation(this Color color)
	{
		int num = Math.Max(color.R, Math.Max(color.G, color.B));
		int num2 = Math.Min(color.R, Math.Min(color.G, color.B));
		if (num != 0)
		{
			return 1f - 1f * (float)num2 / (float)num;
		}
		return 0f;
	}

	public static Color ColorFromHSV(float hue, float saturation, float value)
	{
		hue *= 360f;
		int num = Convert.ToInt32(Math.Floor(hue / 60f)) % 6;
		double num2 = (double)(hue / 60f) - Math.Floor(hue / 60f);
		value *= 255f;
		int num3 = Convert.ToInt32(value);
		int num4 = Convert.ToInt32(value * (1f - saturation));
		int num5 = Convert.ToInt32((double)value * (1.0 - num2 * (double)saturation));
		int num6 = Convert.ToInt32((double)value * (1.0 - (1.0 - num2) * (double)saturation));
		switch (num)
		{
		case 0:
			return Color.FromArgb(255, num3, num6, num4);
		case 1:
			return Color.FromArgb(255, num5, num3, num4);
		case 2:
			return Color.FromArgb(255, num4, num3, num6);
		case 3:
			return Color.FromArgb(255, num4, num5, num3);
		case 4:
			return Color.FromArgb(255, num6, num4, num3);
		default:
			return Color.FromArgb(255, num3, num4, num5);
		}
	}
}
