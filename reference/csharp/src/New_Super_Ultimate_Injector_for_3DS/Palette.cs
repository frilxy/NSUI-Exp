using System;
using System.Collections.Generic;
using System.Drawing;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class Palette
	{
		private Color _Color0;

		private Color _Color1;

		private Color _Color2;

		private Color _Color3;

		private Color _ColorLCD;

		public Color Color0
		{
			get
			{
				return _Color0;
			}
			set
			{
				_Color0 = value;
			}
		}

		public Color Color1
		{
			get
			{
				return _Color1;
			}
			set
			{
				_Color1 = value;
			}
		}

		public Color Color2
		{
			get
			{
				return _Color2;
			}
			set
			{
				_Color2 = value;
			}
		}

		public Color Color3
		{
			get
			{
				return _Color3;
			}
			set
			{
				_Color3 = value;
			}
		}

		public Color ColorLCD
		{
			get
			{
				return _ColorLCD;
			}
			set
			{
				_ColorLCD = value;
			}
		}

		public Palette(Palette original)
		{
			_Color0 = original.Color0;
			_Color1 = original.Color1;
			_Color2 = original.Color2;
			_Color3 = original.Color3;
			_ColorLCD = original.ColorLCD;
		}

		public Palette()
		{
			_Color0 = Color.FromArgb(0, 0, 0);
			_Color1 = Color.FromArgb(0, 0, 0);
			_Color2 = Color.FromArgb(0, 0, 0);
			_Color3 = Color.FromArgb(0, 0, 0);
			_ColorLCD = Color.FromArgb(0, 0, 0);
		}

		public Palette(Color colorLCD, Color color0, Color color1, Color color2, Color color3)
		{
			_Color0 = color0;
			_Color1 = color1;
			_Color2 = color2;
			_Color3 = color3;
			_ColorLCD = colorLCD;
		}

		public Palette(Color color0, Color color1, Color color2, Color color3)
		{
			_Color0 = color0;
			_Color1 = color1;
			_Color2 = color2;
			_Color3 = color3;
		}

		public static byte To5BitColor(byte value)
		{
			return (byte)(value >> 3);
		}

		public static byte From5BitColor(byte value)
		{
			return (byte)Math.Round((double)(int)value * 255.0 / 31.0);
		}

		public static byte[] GetHexPalette(Palette palette)
		{
			List<byte> list = new List<byte>();
			ushort value = (ushort)Convert.ToInt16(string.Concat(string.Concat("0" + Convert.ToString(To5BitColor(palette.Color0.B), 2).PadLeft(5, '0'), Convert.ToString(To5BitColor(palette.Color0.G), 2).PadLeft(5, '0')), Convert.ToString(To5BitColor(palette.Color0.R), 2).PadLeft(5, '0')), 2);
			list.AddRange(BitConverter.GetBytes(value));
			value = (ushort)Convert.ToInt16(string.Concat(string.Concat("0" + Convert.ToString(To5BitColor(palette.Color1.B), 2).PadLeft(5, '0'), Convert.ToString(To5BitColor(palette.Color1.G), 2).PadLeft(5, '0')), Convert.ToString(To5BitColor(palette.Color1.R), 2).PadLeft(5, '0')), 2);
			list.AddRange(BitConverter.GetBytes(value));
			value = (ushort)Convert.ToInt16(string.Concat(string.Concat("0" + Convert.ToString(To5BitColor(palette.Color2.B), 2).PadLeft(5, '0'), Convert.ToString(To5BitColor(palette.Color2.G), 2).PadLeft(5, '0')), Convert.ToString(To5BitColor(palette.Color2.R), 2).PadLeft(5, '0')), 2);
			list.AddRange(BitConverter.GetBytes(value));
			value = (ushort)Convert.ToInt16(string.Concat(string.Concat("0" + Convert.ToString(To5BitColor(palette.Color3.B), 2).PadLeft(5, '0'), Convert.ToString(To5BitColor(palette.Color3.G), 2).PadLeft(5, '0')), Convert.ToString(To5BitColor(palette.Color3.R), 2).PadLeft(5, '0')), 2);
			list.AddRange(BitConverter.GetBytes(value));
			return list.ToArray();
		}
	}
}
