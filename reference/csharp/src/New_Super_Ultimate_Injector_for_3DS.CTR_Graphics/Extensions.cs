using System.Drawing;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public static class Extensions
	{
		public static Color ReadColor8(this EndianBinaryReader er)
		{
			int red = er.ReadByte();
			int green = er.ReadByte();
			int blue = er.ReadByte();
			return Color.FromArgb(er.ReadByte(), red, green, blue);
		}

		public static Color ReadColor4Singles(this EndianBinaryReader er)
		{
			float num = er.ReadSingle();
			float num2 = er.ReadSingle();
			float num3 = er.ReadSingle();
			float num4 = er.ReadSingle();
			int red = (int)(0.5f + num * 255f);
			int green = (int)(0.5f + num2 * 255f);
			int blue = (int)(0.5f + num3 * 255f);
			return Color.FromArgb((int)(0.5f + num4 * 255f), red, green, blue);
		}

		public static void WriteColor8(this EndianBinaryWriter er, Color Value)
		{
			er.Write(Value.R);
			er.Write(Value.G);
			er.Write(Value.B);
			er.Write(Value.A);
		}

		public static void WriteColor4Singles(this EndianBinaryWriter er, Color Value)
		{
			er.Write((float)(int)Value.R / 255f);
			er.Write((float)(int)Value.G / 255f);
			er.Write((float)(int)Value.B / 255f);
			er.Write((float)(int)Value.A / 255f);
		}
	}
}
