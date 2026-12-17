using System;
using System.IO;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class EndianBinaryWriter : IDisposable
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

		public EndianBinaryWriter(Stream baseStream)
			: this(baseStream, Endianness.BigEndian)
		{
		}

		public EndianBinaryWriter(Stream baseStream, Endianness endianness)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (!baseStream.CanWrite)
			{
				throw new ArgumentException("baseStream");
			}
			BaseStream = baseStream;
			Endianness = endianness;
		}

		~EndianBinaryWriter()
		{
			Dispose(disposing: false);
		}

		private void WriteBuffer(int bytes, int stride)
		{
			if (Reverse)
			{
				for (int i = 0; i < bytes; i += stride)
				{
					Array.Reverse(buffer, i, stride);
				}
			}
			BaseStream.Write(buffer, 0, bytes);
		}

		private void CreateBuffer(int size)
		{
			if (buffer == null || buffer.Length < size)
			{
				buffer = new byte[size];
			}
		}

		public void Write(byte value)
		{
			CreateBuffer(1);
			buffer[0] = value;
			WriteBuffer(1, 1);
		}

		public void Write(byte[] value, int offset, int count)
		{
			CreateBuffer(count);
			Array.Copy(value, offset, buffer, 0, count);
			WriteBuffer(count, 1);
		}

		public void Write(sbyte value)
		{
			CreateBuffer(1);
			buffer[0] = (byte)value;
			WriteBuffer(1, 1);
		}

		public void Write(sbyte[] value, int offset, int count)
		{
			CreateBuffer(count);
			for (int i = 0; i < count; i++)
			{
				buffer[i] = (byte)value[i + offset];
			}
			WriteBuffer(count, 1);
		}

		public void Write(char value, Encoding encoding)
		{
			int encodingSize = GetEncodingSize(encoding);
			CreateBuffer(encodingSize);
			Array.Copy(encoding.GetBytes(new string(value, 1)), 0, buffer, 0, encodingSize);
			WriteBuffer(encodingSize, encodingSize);
		}

		public void Write(char[] value, int offset, int count, Encoding encoding)
		{
			int encodingSize = GetEncodingSize(encoding);
			CreateBuffer(encodingSize * count);
			Array.Copy(encoding.GetBytes(value, offset, count), 0, buffer, 0, count * encodingSize);
			WriteBuffer(encodingSize * count, encodingSize);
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

		public void Write(string value, Encoding encoding, bool nullTerminated)
		{
			Write(value.ToCharArray(), 0, value.Length, encoding);
			if (nullTerminated)
			{
				Write('\0', encoding);
			}
		}

		public void Write(double value)
		{
			CreateBuffer(8);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 8);
			WriteBuffer(8, 8);
		}

		public void Write(double[] value, int offset, int count)
		{
			CreateBuffer(8 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 8, 8);
			}
			WriteBuffer(8 * count, 8);
		}

		public void Write(float value)
		{
			CreateBuffer(4);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 4);
			WriteBuffer(4, 4);
		}

		public void Write(float[] value, int offset, int count)
		{
			CreateBuffer(4 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 4, 4);
			}
			WriteBuffer(4 * count, 4);
		}

		public void Write(int value)
		{
			CreateBuffer(4);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 4);
			WriteBuffer(4, 4);
		}

		public void Write(int[] value, int offset, int count)
		{
			CreateBuffer(4 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 4, 4);
			}
			WriteBuffer(4 * count, 4);
		}

		public void Write(long value)
		{
			CreateBuffer(8);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 8);
			WriteBuffer(8, 8);
		}

		public void Write(long[] value, int offset, int count)
		{
			CreateBuffer(8 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 8, 8);
			}
			WriteBuffer(8 * count, 8);
		}

		public void Write(short value)
		{
			CreateBuffer(2);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 2);
			WriteBuffer(2, 2);
		}

		public void Write(short[] value, int offset, int count)
		{
			CreateBuffer(2 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 2, 2);
			}
			WriteBuffer(2 * count, 2);
		}

		public void Write(ushort value)
		{
			CreateBuffer(2);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 2);
			WriteBuffer(2, 2);
		}

		public void Write(ushort[] value, int offset, int count)
		{
			CreateBuffer(2 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 2, 2);
			}
			WriteBuffer(2 * count, 2);
		}

		public void Write(uint value)
		{
			CreateBuffer(4);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 4);
			WriteBuffer(4, 4);
		}

		public void Write(uint[] value, int offset, int count)
		{
			CreateBuffer(4 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 4, 4);
			}
			WriteBuffer(4 * count, 4);
		}

		public void Write(ulong value)
		{
			CreateBuffer(8);
			Array.Copy(BitConverter.GetBytes(value), 0, buffer, 0, 8);
			WriteBuffer(8, 8);
		}

		public void Write(ulong[] value, int offset, int count)
		{
			CreateBuffer(8 * count);
			for (int i = 0; i < count; i++)
			{
				Array.Copy(BitConverter.GetBytes(value[i + offset]), 0, buffer, i * 8, 8);
			}
			WriteBuffer(8 * count, 8);
		}

		public void WriteVector2(Vector2 Vector)
		{
			Write(Vector.X);
			Write(Vector.Y);
		}

		public void WriteVector3(Vector3 Vector)
		{
			Write(Vector.X);
			Write(Vector.Y);
			Write(Vector.Z);
		}

		public void WriteVector4(Vector4 Vector)
		{
			Write(Vector.X);
			Write(Vector.Y);
			Write(Vector.Z);
			Write(Vector.W);
		}

		public void WriteFx16(float Value)
		{
			Write((short)(Value * 4096f));
		}

		public void WriteFx32(float Value)
		{
			Write((int)(Value * 4096f));
		}

		public void WriteVecFx32(Vector3 Value)
		{
			WriteFx32(Value.X);
			WriteFx32(Value.Y);
			WriteFx32(Value.Z);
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
