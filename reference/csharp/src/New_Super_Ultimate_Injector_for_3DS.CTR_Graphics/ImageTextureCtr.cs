using System.Drawing;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class ImageTextureCtr : PixelBasedTexture
	{
		public class PixelBasedImageCtr
		{
			public uint Height;

			public uint Width;

			public uint DataSize;

			public uint DataOffset;

			public uint DynamicAllocator;

			public uint BitsPerPixel;

			public uint LocationAddress;

			public uint MemoryAddress;

			public byte[] Data;

			public PixelBasedImageCtr(Bitmap Tex, Textures.ImageFormat Format)
			{
				Width = (uint)Tex.Width;
				Height = (uint)Tex.Height;
				BitsPerPixel = (uint)Textures.GetBpp(Format);
				Data = Textures.FromBitmap(Tex, Format);
				DataSize = (uint)Data.Length;
			}

			public PixelBasedImageCtr(EndianBinaryReader er)
			{
				Height = er.ReadUInt32();
				Width = er.ReadUInt32();
				DataSize = er.ReadUInt32();
				DataOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				DynamicAllocator = er.ReadUInt32();
				BitsPerPixel = er.ReadUInt32();
				LocationAddress = er.ReadUInt32();
				MemoryAddress = er.ReadUInt32();
				long position = er.BaseStream.Position;
				er.BaseStream.Position = DataOffset;
				Data = er.ReadBytes((int)DataSize);
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				er.Write(Height);
				er.Write(Width);
				er.Write(DataSize);
				c.WriteDataReference(Data, er);
				er.Write(DynamicAllocator);
				er.Write(BitsPerPixel);
				er.Write(LocationAddress);
				er.Write(MemoryAddress);
			}
		}

		public uint TextureImageOffset;

		public PixelBasedImageCtr TextureImage;

		public ImageTextureCtr(string Name, Bitmap Tex, Textures.ImageFormat Format)
		{
			Type = 536870929u;
			base.Name = Name;
			Width = (uint)Tex.Width;
			Height = (uint)Tex.Height;
			HWFormat = Format;
			GLFormat = PixelBasedTexture.GLFormats[(uint)Format];
			GLType = PixelBasedTexture.GLTypes[(uint)Format];
			NrLevels = 1u;
			TextureImage = new PixelBasedImageCtr(Tex, Format);
		}

		public ImageTextureCtr(EndianBinaryReader er)
			: base(er)
		{
			TextureImageOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			long position = er.BaseStream.Position;
			er.BaseStream.Position = TextureImageOffset;
			TextureImage = new PixelBasedImageCtr(er);
			er.BaseStream.Position = position;
		}

		public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			base.Write(er, c);
			if (TextureImage != null)
			{
				er.Write(4u);
			}
			else
			{
				er.Write(0u);
			}
			if (TextureImage != null)
			{
				TextureImage.Write(er, c);
			}
		}

		public Bitmap GetBitmap(int Level = 0)
		{
			int num = Level;
			uint num2 = Width;
			uint num3 = Height;
			int bpp = Textures.GetBpp(HWFormat);
			int num4 = 0;
			while (num > 0)
			{
				num4 += (int)(num2 * num3 * bpp / 8);
				num2 /= 2;
				num3 /= 2;
				num--;
			}
			return Textures.ToBitmap(TextureImage.Data, num4, (int)num2, (int)num3, HWFormat);
		}

		public void SetBitmap(Bitmap bmp)
		{
			TextureImage.Data = Textures.FromBitmap(bmp, HWFormat);
		}
	}
}
