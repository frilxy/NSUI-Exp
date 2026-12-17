namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class PixelBasedTexture : TXOB
	{
		protected static readonly uint[] GLFormats = new uint[14]
		{
			26450u, 26452u, 26450u, 26452u, 26450u, 26456u, 26457u, 26455u, 26454u, 26456u,
			26455u, 26454u, 26458u, 26459u
		};

		protected static readonly uint[] GLTypes = new uint[14]
		{
			5121u, 5121u, 32820u, 33635u, 32819u, 5121u, 5121u, 5121u, 5121u, 26464u,
			26465u, 26465u, 0u, 0u
		};

		public uint Height;

		public uint Width;

		public uint GLFormat;

		public uint GLType;

		public uint NrLevels;

		public uint TextureObject;

		public uint LocationFlag;

		public Textures.ImageFormat HWFormat;

		public PixelBasedTexture()
		{
		}

		public PixelBasedTexture(EndianBinaryReader er)
			: base(er)
		{
			Height = er.ReadUInt32();
			Width = er.ReadUInt32();
			GLFormat = er.ReadUInt32();
			GLType = er.ReadUInt32();
			NrLevels = er.ReadUInt32();
			TextureObject = er.ReadUInt32();
			LocationFlag = er.ReadUInt32();
			HWFormat = (Textures.ImageFormat)er.ReadUInt32();
		}

		public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			base.Write(er, c);
			er.Write(Height);
			er.Write(Width);
			er.Write(GLFormat);
			er.Write(GLType);
			er.Write(NrLevels);
			er.Write(TextureObject);
			er.Write(LocationFlag);
			er.Write((uint)HWFormat);
		}
	}
}
