using System;
using System.IO;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class EndianBinaryReader : IDisposable
	{
		private bool disposed;

		private byte[] buffer;

		public Stream BaseStream { get; private set; }

		public Endianness Endianness { get; set; }

		public Endianness SystemEndianness
		{
			get
			{
				if (!BitConverter.IsLittleEndian)
				{
					return Endianness.BigEndian;
				}
				return Endianness.LittleEndian;
			}
		}

		private bool Reverse => SystemEndianness != Endianness;

		public EndianBinaryReader(Stream baseStream)
			: this(baseStream, Endianness.BigEndian)
		{
		}

		public EndianBinaryReader(Stream baseStream, Endianness endianness)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (!baseStream.CanRead)
			{
				throw new ArgumentException("baseStream");
			}
			BaseStream = baseStream;
			Endianness = endianness;
		}

		~EndianBinaryReader()
		{
			Dispose(disposing: false);
		}

		private void FillBuffer(int bytes, int stride)
		{
			if (buffer == null || buffer.Length < bytes)
			{
				buffer = new byte[bytes];
			}
			BaseStream.Read(buffer, 0, bytes);
			if (Reverse)
			{
				for (int i = 0; i < bytes; i += stride)
				{
					Array.Reverse(buffer, i, stride);
				}
			}
		}

		public byte ReadByte()
		{
			FillBuffer(1, 1);
			return buffer[0];
		}

		public byte[] ReadBytes(int count)
		{
			FillBuffer(count, 1);
			byte[] array = new byte[count];
			Array.Copy(buffer, 0, array, 0, count);
			return array;
		}

		public sbyte ReadSByte()
		{
			FillBuffer(1, 1);
			return (sbyte)buffer[0];
		}

		public sbyte[] ReadSBytes(int count)
		{
			sbyte[] array = new sbyte[count];
			FillBuffer(count, 1);
			for (int i = 0; i < count; i++)
			{
				array[i] = (sbyte)buffer[i];
			}
			return array;
		}

		public char ReadChar(Encoding encoding)
		{
			int encodingSize = GetEncodingSize(encoding);
			FillBuffer(encodingSize, encodingSize);
			return encoding.GetChars(buffer, 0, encodingSize)[0];
		}

		public char[] ReadChars(Encoding encoding, int count)
		{
			int encodingSize = GetEncodingSize(encoding);
			FillBuffer(encodingSize * count, encodingSize);
			return encoding.GetChars(buffer, 0, encodingSize * count);
		}

		private static int GetEncodingSize(Encoding encoding)
		{
			if (encoding == Encoding.UTF8 || encoding == Encoding.ASCII)
			{
				return 1;
			}
			if (encoding == Encoding.Unicode || encoding == Encoding.BigEndianUnicode)
			{
				return 2;
			}
			return 1;
		}

		public string ReadStringNT(Encoding encoding)
		{
			string text = "";
			do
			{
				text += ReadChar(encoding);
			}
			while (!text.EndsWith("\0", StringComparison.Ordinal));
			return text.Remove(text.Length - 1);
		}

		public string ReadString(Encoding encoding, int count)
		{
			return new string(ReadChars(encoding, count));
		}

		public double ReadDouble()
		{
			FillBuffer(8, 8);
			return BitConverter.ToDouble(buffer, 0);
		}

		public double[] ReadDoubles(int count)
		{
			double[] array = new double[count];
			FillBuffer(8 * count, 8);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToDouble(buffer, 8 * i);
			}
			return array;
		}

		public float ReadSingle()
		{
			FillBuffer(4, 4);
			return BitConverter.ToSingle(buffer, 0);
		}

		public float[] ReadSingles(int count)
		{
			float[] array = new float[count];
			FillBuffer(4 * count, 4);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToSingle(buffer, 4 * i);
			}
			return array;
		}

		public Vector2 ReadVector2()
		{
			return new Vector2(ReadSingle(), ReadSingle());
		}

		public Vector3 ReadVector3()
		{
			return new Vector3(ReadSingle(), ReadSingle(), ReadSingle());
		}

		public Vector4 ReadVector4()
		{
			return new Vector4(ReadSingle(), ReadSingle(), ReadSingle(), ReadSingle());
		}

		public float ReadFx16()
		{
			return (float)ReadInt16() / 4096f;
		}

		public Vector3 ReadVecFx16()
		{
			return new Vector3(ReadFx16(), ReadFx16(), ReadFx16());
		}

		public float ReadFx32()
		{
			return (float)ReadInt32() / 4096f;
		}

		public float[] ReadFx32s(int count)
		{
			float[] array = new float[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = (float)ReadInt32() / 4096f;
			}
			return array;
		}

		public Vector3 ReadVecFx32()
		{
			return new Vector3(ReadFx32(), ReadFx32(), ReadFx32());
		}

		public int ReadInt32()
		{
			FillBuffer(4, 4);
			return BitConverter.ToInt32(buffer, 0);
		}

		public int[] ReadInt32s(int count)
		{
			int[] array = new int[count];
			FillBuffer(4 * count, 4);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToInt32(buffer, 4 * i);
			}
			return array;
		}

		public long ReadInt64()
		{
			FillBuffer(8, 8);
			return BitConverter.ToInt64(buffer, 0);
		}

		public long[] ReadInt64s(int count)
		{
			long[] array = new long[count];
			FillBuffer(8 * count, 8);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToInt64(buffer, 8 * i);
			}
			return array;
		}

		public short ReadInt16()
		{
			FillBuffer(2, 2);
			return BitConverter.ToInt16(buffer, 0);
		}

		public short[] ReadInt16s(int count)
		{
			short[] array = new short[count];
			FillBuffer(2 * count, 2);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToInt16(buffer, 2 * i);
			}
			return array;
		}

		public ushort ReadUInt16()
		{
			FillBuffer(2, 2);
			return BitConverter.ToUInt16(buffer, 0);
		}

		public ushort[] ReadUInt16s(int count)
		{
			ushort[] array = new ushort[count];
			FillBuffer(2 * count, 2);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToUInt16(buffer, 2 * i);
			}
			return array;
		}

		public uint ReadUInt32()
		{
			FillBuffer(4, 4);
			return BitConverter.ToUInt32(buffer, 0);
		}

		public uint[] ReadUInt32s(int count)
		{
			uint[] array = new uint[count];
			FillBuffer(4 * count, 4);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToUInt32(buffer, 4 * i);
			}
			return array;
		}

		public ulong ReadUInt64()
		{
			FillBuffer(8, 8);
			return BitConverter.ToUInt64(buffer, 0);
		}

		public ulong[] ReadUInt64s(int count)
		{
			ulong[] array = new ulong[count];
			FillBuffer(8 * count, 8);
			for (int i = 0; i < count; i++)
			{
				array[i] = BitConverter.ToUInt64(buffer, 8 * i);
			}
			return array;
		}

		public void Close()
		{
			Dispose();
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!disposed)
			{
				if (disposing && BaseStream != null)
				{
					BaseStream.Close();
				}
				buffer = null;
				disposed = true;
			}
		}
	}
}
