using System;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class IOUtil
	{
		public static short ReadS16LE(byte[] Data, int Offset)
		{
			return (short)(Data[Offset] | (Data[Offset + 1] << 8));
		}

		public static short[] ReadS16sLE(byte[] Data, int Offset, int Count)
		{
			short[] array = new short[Count];
			for (int i = 0; i < Count; i++)
			{
				array[i] = ReadS16LE(Data, Offset + i * 2);
			}
			return array;
		}

		public static short ReadS16BE(byte[] Data, int Offset)
		{
			return (short)((Data[Offset] << 8) | Data[Offset + 1]);
		}

		public static void WriteS16LE(byte[] Data, int Offset, short Value)
		{
			Data[Offset] = (byte)((uint)Value & 0xFFu);
			Data[Offset + 1] = (byte)((uint)(Value >> 8) & 0xFFu);
		}

		public static void WriteS16sLE(byte[] Data, int Offset, short[] Values)
		{
			for (int i = 0; i < Values.Length; i++)
			{
				WriteS16LE(Data, Offset + i * 2, Values[i]);
			}
		}

		public static ushort ReadU16LE(byte[] Data, int Offset)
		{
			return (ushort)(Data[Offset] | (Data[Offset + 1] << 8));
		}

		public static ushort ReadU16BE(byte[] Data, int Offset)
		{
			return (ushort)((Data[Offset] << 8) | Data[Offset + 1]);
		}

		public static void WriteU16LE(byte[] Data, int Offset, ushort Value)
		{
			Data[Offset] = (byte)(Value & 0xFFu);
			Data[Offset + 1] = (byte)((uint)(Value >> 8) & 0xFFu);
		}

		public static uint ReadU24LE(byte[] Data, int Offset)
		{
			return (uint)(Data[Offset] | (Data[Offset + 1] << 8) | (Data[Offset + 2] << 16));
		}

		public static uint ReadU32LE(byte[] Data, int Offset)
		{
			return (uint)(Data[Offset] | (Data[Offset + 1] << 8) | (Data[Offset + 2] << 16) | (Data[Offset + 3] << 24));
		}

		public static uint ReadU32BE(byte[] Data, int Offset)
		{
			return (uint)((Data[Offset] << 24) | (Data[Offset + 1] << 16) | (Data[Offset + 2] << 8) | Data[Offset + 3]);
		}

		public static void WriteU32LE(byte[] Data, int Offset, uint Value)
		{
			Data[Offset] = (byte)(Value & 0xFFu);
			Data[Offset + 1] = (byte)((Value >> 8) & 0xFFu);
			Data[Offset + 2] = (byte)((Value >> 16) & 0xFFu);
			Data[Offset + 3] = (byte)((Value >> 24) & 0xFFu);
		}

		public static ulong ReadU64LE(byte[] Data, int Offset)
		{
			return Data[Offset] | ((ulong)Data[Offset + 1] << 8) | ((ulong)Data[Offset + 2] << 16) | ((ulong)Data[Offset + 3] << 24) | ((ulong)Data[Offset + 4] << 32) | ((ulong)Data[Offset + 5] << 40) | ((ulong)Data[Offset + 6] << 48) | ((ulong)Data[Offset + 7] << 56);
		}

		public static ulong ReadU64BE(byte[] Data, int Offset)
		{
			return ((ulong)Data[Offset] << 56) | ((ulong)Data[Offset + 1] << 48) | ((ulong)Data[Offset + 2] << 40) | ((ulong)Data[Offset + 3] << 32) | ((ulong)Data[Offset + 4] << 24) | ((ulong)Data[Offset + 5] << 16) | ((ulong)Data[Offset + 6] << 8) | Data[Offset + 7];
		}

		public static void WriteU64LE(byte[] Data, int Offset, ulong Value)
		{
			Data[Offset] = (byte)(Value & 0xFF);
			Data[Offset + 1] = (byte)((Value >> 8) & 0xFF);
			Data[Offset + 2] = (byte)((Value >> 16) & 0xFF);
			Data[Offset + 3] = (byte)((Value >> 24) & 0xFF);
			Data[Offset + 4] = (byte)((Value >> 32) & 0xFF);
			Data[Offset + 5] = (byte)((Value >> 40) & 0xFF);
			Data[Offset + 6] = (byte)((Value >> 48) & 0xFF);
			Data[Offset + 7] = (byte)((Value >> 56) & 0xFF);
		}

		public static void WriteSingleLE(byte[] Data, int Offset, float Value)
		{
			byte[] bytes = BitConverter.GetBytes(Value);
			Data[Offset] = bytes[0];
			Data[1 + Offset] = bytes[1];
			Data[2 + Offset] = bytes[2];
			Data[3 + Offset] = bytes[3];
		}
	}
}
