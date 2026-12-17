using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class TXOB
	{
		public uint Type;

		public string Signature;

		public uint Revision;

		public uint NameOffset;

		public uint Unknown2;

		public uint Unknown3;

		public string Name;

		public TXOB()
		{
			Signature = "TXOB";
			Revision = 83886080u;
			Name = "";
		}

		public TXOB(EndianBinaryReader er)
		{
			Type = er.ReadUInt32();
			Signature = er.ReadString(Encoding.ASCII, 4);
			if (Signature != "TXOB")
			{
				throw new SignatureNotCorrectException(Signature, "TXOB", er.BaseStream.Position);
			}
			Revision = er.ReadUInt32();
			NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			Unknown2 = er.ReadUInt32();
			Unknown3 = er.ReadUInt32();
			long position = er.BaseStream.Position;
			er.BaseStream.Position = NameOffset;
			Name = er.ReadStringNT(Encoding.ASCII);
			er.BaseStream.Position = position;
		}

		public virtual void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			er.Write(Type);
			er.Write(Signature, Encoding.ASCII, nullTerminated: false);
			er.Write(Revision);
			c.WriteStringReference(Name, er);
			er.Write(Unknown2);
			er.Write(Unknown3);
		}

		public static TXOB FromStream(EndianBinaryReader er)
		{
			uint num = er.ReadUInt32();
			er.BaseStream.Position -= 4L;
			switch (num)
			{
			case 536870916u:
				return new ReferenceTexture(er);
			case 536870929u:
				return new ImageTextureCtr(er);
			default:
				return new TXOB(er);
			}
		}

		public override string ToString()
		{
			return Name;
		}
	}
}
