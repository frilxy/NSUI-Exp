using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class CGFXWriterContext
	{
		private Dictionary<long, byte[]> IMAGBlockEntries = new Dictionary<long, byte[]>();

		private Dictionary<long, string> StringTableEntries = new Dictionary<long, string>();

		public void WriteDataReference(byte[] Data, EndianBinaryWriter er)
		{
			IMAGBlockEntries.Add(er.BaseStream.Position, Data);
			er.Write(0u);
		}

		public void WriteStringReference(string s, EndianBinaryWriter er)
		{
			StringTableEntries.Add(er.BaseStream.Position, s);
			er.Write(0u);
		}

		public void WriteStringTable(EndianBinaryWriter er)
		{
			Dictionary<string, long> dictionary = new Dictionary<string, long>();
			foreach (KeyValuePair<long, string> stringTableEntry in StringTableEntries)
			{
				if (dictionary.ContainsKey(stringTableEntry.Value))
				{
					long position = er.BaseStream.Position;
					er.BaseStream.Position = stringTableEntry.Key;
					er.Write((uint)(dictionary[stringTableEntry.Value] - stringTableEntry.Key));
					er.BaseStream.Position = position;
				}
				else
				{
					long position2 = er.BaseStream.Position;
					er.BaseStream.Position = stringTableEntry.Key;
					er.Write((uint)(position2 - stringTableEntry.Key));
					er.BaseStream.Position = position2;
					dictionary.Add(stringTableEntry.Value, position2);
					er.Write(stringTableEntry.Value, Encoding.ASCII, nullTerminated: true);
				}
			}
		}

		public bool DoWriteIMAGBlock()
		{
			return IMAGBlockEntries.Count > 0;
		}

		public int GetIMAGBlockSize()
		{
			int i = 0;
			foreach (KeyValuePair<long, byte[]> iMAGBlockEntry in IMAGBlockEntries)
			{
				for (i += iMAGBlockEntry.Value.Length; i % 128 != 0; i++)
				{
				}
			}
			for (; i % 8 != 0; i++)
			{
			}
			return i + 8;
		}

		public void WriteIMAGBlock(EndianBinaryWriter er)
		{
			er.Write("IMAG", Encoding.ASCII, nullTerminated: false);
			er.Write((uint)GetIMAGBlockSize());
			foreach (KeyValuePair<long, byte[]> iMAGBlockEntry in IMAGBlockEntries)
			{
				long position = er.BaseStream.Position;
				er.BaseStream.Position = iMAGBlockEntry.Key;
				er.Write((uint)(position - iMAGBlockEntry.Key));
				er.BaseStream.Position = position;
				er.Write(iMAGBlockEntry.Value, 0, iMAGBlockEntry.Value.Length);
				while (er.BaseStream.Position % 128 != 0L)
				{
					er.Write((byte)0);
				}
			}
			while (er.BaseStream.Position % 64 != 0L)
			{
				er.Write((byte)0);
			}
		}

		public static uint CalcHash(byte[] Data)
		{
			uint num = 0u;
			byte[] array = new MD5CryptoServiceProvider().ComputeHash(Data);
			for (int i = 0; i < array.Length; i++)
			{
				num ^= (uint)(array[i] << i % 4 * 8);
			}
			if (num == 0)
			{
				return 1u;
			}
			return num;
		}

		public static void WriteFloatColorRGB(byte[] Data, int Offset, Vector4 Value)
		{
			IOUtil.WriteSingleLE(Data, Offset, Value.X);
			IOUtil.WriteSingleLE(Data, Offset + 4, Value.Y);
			IOUtil.WriteSingleLE(Data, Offset + 8, Value.Z);
		}

		public static void WriteFloatColorRGBA(byte[] Data, int Offset, Vector4 Value)
		{
			IOUtil.WriteSingleLE(Data, Offset, Value.X);
			IOUtil.WriteSingleLE(Data, Offset + 4, Value.Y);
			IOUtil.WriteSingleLE(Data, Offset + 8, Value.Z);
			IOUtil.WriteSingleLE(Data, Offset + 12, Value.W);
		}
	}
}
