using System.IO;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class CGFX
	{
		public class CGFXHeader
		{
			public string Signature;

			public ushort Endianness;

			public ushort HeaderSize;

			public uint Version;

			public uint FileSize;

			public uint NrBlocks;

			public CGFXHeader()
			{
				Signature = "CGFX";
				Endianness = 65279;
				HeaderSize = 20;
				Version = 83886080u;
			}

			public CGFXHeader(EndianBinaryReader er)
			{
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "CGFX")
				{
					throw new SignatureNotCorrectException(Signature, "CGFX", er.BaseStream.Position - 4);
				}
				Endianness = er.ReadUInt16();
				HeaderSize = er.ReadUInt16();
				Version = er.ReadUInt32();
				FileSize = er.ReadUInt32();
				NrBlocks = er.ReadUInt32();
			}

			public void Write(EndianBinaryWriter er)
			{
				er.Write(Signature, Encoding.ASCII, nullTerminated: false);
				er.Write(Endianness);
				er.Write(HeaderSize);
				er.Write(Version);
				er.Write(FileSize);
				er.Write(NrBlocks);
			}
		}

		public class DATA
		{
			public class DictionaryInfo
			{
				public uint NrItems;

				public uint Offset;

				public DictionaryInfo(EndianBinaryReader er)
				{
					NrItems = er.ReadUInt32();
					long position = er.BaseStream.Position;
					Offset = er.ReadUInt32();
					if (Offset != 0)
					{
						Offset += (uint)(int)position;
					}
				}
			}

			public string Signature;

			public uint SectionSize;

			public DictionaryInfo[] DictionaryEntries;

			public DICT[] Dictionaries;

			public CMDL[] Models;

			public ImageTextureCtr[] Textures;

			public CANM[] SkeletonAnimations;

			public CANM[] MaterialAnimations;

			public CANM[] VisibilityAnimations;

			public DATA()
			{
				Signature = "DATA";
				DictionaryEntries = new DictionaryInfo[16];
				Dictionaries = new DICT[16];
			}

			public DATA(EndianBinaryReader er)
			{
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "DATA")
				{
					throw new SignatureNotCorrectException(Signature, "DATA", er.BaseStream.Position - 4);
				}
				SectionSize = er.ReadUInt32();
				DictionaryEntries = new DictionaryInfo[16];
				for (int i = 0; i < 16; i++)
				{
					DictionaryEntries[i] = new DictionaryInfo(er);
				}
				Dictionaries = new DICT[16];
				for (int j = 0; j < 16; j++)
				{
					if (j == 15 && DictionaryEntries[j].NrItems == 1413695812)
					{
						DictionaryEntries[j].NrItems = 0u;
						DictionaryEntries[j].Offset = 0u;
					}
					if (DictionaryEntries[j].Offset != 0)
					{
						long position = er.BaseStream.Position;
						er.BaseStream.Position = DictionaryEntries[j].Offset;
						Dictionaries[j] = new DICT(er);
						er.BaseStream.Position = position;
					}
					else
					{
						Dictionaries[j] = null;
					}
				}
				if (Dictionaries[0] != null)
				{
					Models = new CMDL[Dictionaries[0].Count];
					for (int k = 0; k < Dictionaries[0].Count; k++)
					{
						long position2 = er.BaseStream.Position;
						er.BaseStream.Position = Dictionaries[0][k].DataOffset;
						Models[k] = new CMDL(er);
						er.BaseStream.Position = position2;
					}
				}
				if (Dictionaries[1] != null)
				{
					Textures = new ImageTextureCtr[Dictionaries[1].Count];
					for (int l = 0; l < Dictionaries[1].Count; l++)
					{
						long position3 = er.BaseStream.Position;
						er.BaseStream.Position = Dictionaries[1][l].DataOffset;
						Textures[l] = (ImageTextureCtr)TXOB.FromStream(er);
						er.BaseStream.Position = position3;
					}
				}
				if (Dictionaries[9] != null)
				{
					SkeletonAnimations = new CANM[Dictionaries[9].Count];
					for (int m = 0; m < Dictionaries[9].Count; m++)
					{
						long position4 = er.BaseStream.Position;
						er.BaseStream.Position = Dictionaries[9][m].DataOffset;
						SkeletonAnimations[m] = new CANM(er);
						er.BaseStream.Position = position4;
					}
				}
				if (Dictionaries[10] != null)
				{
					MaterialAnimations = new CANM[Dictionaries[10].Count];
					for (int n = 0; n < Dictionaries[10].Count; n++)
					{
						long position5 = er.BaseStream.Position;
						er.BaseStream.Position = Dictionaries[10][n].DataOffset;
						MaterialAnimations[n] = new CANM(er);
						er.BaseStream.Position = position5;
					}
				}
				if (Dictionaries[11] != null)
				{
					VisibilityAnimations = new CANM[Dictionaries[11].Count];
					for (int num = 0; num < Dictionaries[11].Count; num++)
					{
						long position6 = er.BaseStream.Position;
						er.BaseStream.Position = Dictionaries[11][num].DataOffset;
						VisibilityAnimations[num] = new CANM(er);
						er.BaseStream.Position = position6;
					}
				}
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				long position = er.BaseStream.Position;
				er.Write(Signature, Encoding.ASCII, nullTerminated: false);
				er.Write(SectionSize);
				for (int i = 0; i < 16; i++)
				{
					_ = er.BaseStream.Position;
					_ = 100;
					if (Dictionaries[i] != null && (i == 0 || i == 1))
					{
						_ = er.BaseStream.Position;
						_ = 32;
						er.Write((uint)Dictionaries[i].Count);
						er.Write(0u);
					}
					else if (i == 9)
					{
						er.Write(1u);
					}
					else
					{
						er.Write(0u);
						er.Write(0u);
					}
				}
				long[] array = new long[16];
				for (int j = 0; j < 16; j++)
				{
					if (Dictionaries[j] != null && (j == 0 || j == 1))
					{
						array[j] = er.BaseStream.Position;
						er.BaseStream.Position = position + 8 + j * 8 + 4;
						er.Write((uint)(array[j] - (position + 16 + j * 8 + 4)));
						er.BaseStream.Position = array[j];
						Dictionaries[j].Write(er, c);
					}
				}
				if (Dictionaries[0] != null)
				{
					for (int k = 0; k < Dictionaries[0].Count; k++)
					{
						long position2 = er.BaseStream.Position;
						long num2 = (er.BaseStream.Position = array[0] + 28 + k * 16 + 12);
						long num3 = num2;
						er.Write((uint)(position2 - num3));
						er.BaseStream.Position = position2;
						Models[k].Write(er, c);
					}
				}
				if (Dictionaries[1] != null)
				{
					for (int l = 0; l < Dictionaries[1].Count; l++)
					{
						long position3 = er.BaseStream.Position;
						long num2 = (er.BaseStream.Position = array[1] + 28 + l * 16 + 12);
						long num5 = num2;
						er.Write((uint)(position3 - num5));
						er.BaseStream.Position = position3;
						Textures[l].Write(er, c);
					}
				}
				c.WriteStringTable(er);
				if (c.DoWriteIMAGBlock())
				{
					int iMAGBlockSize = c.GetIMAGBlockSize();
					while ((er.BaseStream.Position + iMAGBlockSize) % 64 != 0L)
					{
						er.Write((byte)0);
					}
				}
				long position4 = er.BaseStream.Position;
				er.BaseStream.Position = position4;
			}
		}

		public CGFXHeader Header;

		public DATA Data;

		public CGFX()
		{
			Header = new CGFXHeader();
			Data = new DATA();
		}

		public CGFX(byte[] Data)
		{
			EndianBinaryReader endianBinaryReader = new EndianBinaryReader(new MemoryStream(Data), Endianness.LittleEndian);
			try
			{
				Header = new CGFXHeader(endianBinaryReader);
				this.Data = new DATA(endianBinaryReader);
			}
			finally
			{
				endianBinaryReader.Close();
			}
		}

		public byte[] Write()
		{
			MemoryStream memoryStream = new MemoryStream();
			EndianBinaryWriter endianBinaryWriter = new EndianBinaryWriter(memoryStream, Endianness.LittleEndian);
			Header.NrBlocks = 1u;
			Header.Write(endianBinaryWriter);
			CGFXWriterContext cGFXWriterContext = new CGFXWriterContext();
			Data.Write(endianBinaryWriter, cGFXWriterContext);
			if (cGFXWriterContext.DoWriteIMAGBlock())
			{
				long position = endianBinaryWriter.BaseStream.Position;
				endianBinaryWriter.BaseStream.Position = 16L;
				endianBinaryWriter.Write(2u);
				endianBinaryWriter.BaseStream.Position = position;
				cGFXWriterContext.WriteIMAGBlock(endianBinaryWriter);
			}
			long position2 = endianBinaryWriter.BaseStream.Position;
			endianBinaryWriter.BaseStream.Position = 12L;
			endianBinaryWriter.BaseStream.Position = position2;
			byte[] result = memoryStream.ToArray();
			endianBinaryWriter.Close();
			return result;
		}
	}
}
