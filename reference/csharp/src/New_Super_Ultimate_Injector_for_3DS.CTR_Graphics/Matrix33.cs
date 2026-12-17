using System;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public struct Matrix33
	{
		public static readonly Matrix33 Identity = new Matrix33(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);

		private Vector3 row0;

		private Vector3 row1;

		private Vector3 row2;

		public float this[int index]
		{
			get
			{
				return this[index / 3, index % 3];
			}
			set
			{
				this[index / 3, index % 3] = value;
			}
		}

		public float this[int row, int column]
		{
			get
			{
				switch (row)
				{
				case 0:
					return row0[column];
				case 1:
					return row1[column];
				case 2:
					return row2[column];
				default:
					throw new IndexOutOfRangeException();
				}
			}
			set
			{
				switch (row)
				{
				case 0:
					row0[column] = value;
					break;
				case 1:
					row1[column] = value;
					break;
				case 2:
					row2[column] = value;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		public Matrix33(params float[] Matrix)
		{
			if (Matrix == null || Matrix.Length != 9)
			{
				throw new ArgumentException();
			}
			row0 = default(Vector3);
			row1 = default(Vector3);
			row2 = default(Vector3);
			for (int i = 0; i < 9; i++)
			{
				this[i / 3, i % 3] = Matrix[i];
			}
		}

		public static Matrix33 operator *(Matrix33 Left, Matrix33 Right)
		{
			Matrix33 result = default(Matrix33);
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					for (int k = 0; k < 3; k++)
					{
						result[i, j] += Left[k, j] * Right[i, k];
					}
				}
			}
			return result;
		}

		public static Matrix33 operator *(Matrix33 Left, float Right)
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					Left[i, j] *= Right;
				}
			}
			return Left;
		}

		public static Matrix33 operator *(float Left, Matrix33 Right)
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					Right[i, j] *= Left;
				}
			}
			return Right;
		}

		public static Matrix33 CreateScale(Vector3 Scale)
		{
			Matrix33 identity = Identity;
			identity[0, 0] = Scale.X;
			identity[1, 1] = Scale.Y;
			identity[2, 2] = Scale.Z;
			return identity;
		}

		public static explicit operator float[](Matrix33 Matrix)
		{
			float[] array = new float[9];
			for (int i = 0; i < 9; i++)
			{
				array[i] = Matrix[i];
			}
			return array;
		}
	}
}
