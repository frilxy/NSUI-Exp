using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class ReferenceTexture : TXOB
	{
		public uint LinkedTextureNameOffset;

		public uint LinkedTextureOffset;

		public string LinkedTextureName;

		public ReferenceTexture(string RefTex)
		{
			Type = 536870916u;
			LinkedTextureName = RefTex;
		}

		public ReferenceTexture(EndianBinaryReader er)
			: base(er)
		{
			LinkedTextureNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			LinkedTextureOffset = er.ReadUInt32();
			if (LinkedTextureOffset != 0)
			{
				LinkedTextureOffset += (uint)((int)er.BaseStream.Position - 4);
			}
			long position = er.BaseStream.Position;
			er.BaseStream.Position = LinkedTextureNameOffset;
			LinkedTextureName = er.ReadStringNT(Encoding.ASCII);
			er.BaseStream.Position = position;
		}

		public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			base.Write(er, c);
			c.WriteStringReference(LinkedTextureName, er);
			if (LinkedTextureOffset == 0)
			{
				er.Write(0u);
			}
			else
			{
				er.Write(0u);
			}
		}
	}
}
