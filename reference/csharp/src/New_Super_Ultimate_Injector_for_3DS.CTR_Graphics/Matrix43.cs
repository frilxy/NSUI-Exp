using System;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public struct Matrix43
	{
		public static readonly Matrix43 Identity = new Matrix43(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);

		private Vector3 row0;

		private Vector3 row1;

		private Vector3 row2;

		private Vector3 row3;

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
				case 3:
					return row3[column];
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
				case 3:
					row3[column] = value;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		public Matrix43(params float[] Matrix)
		{
			if (Matrix == null || Matrix.Length != 12)
			{
				throw new ArgumentException();
			}
			row0 = default(Vector3);
			row1 = default(Vector3);
			row2 = default(Vector3);
			row3 = default(Vector3);
			for (int i = 0; i < 12; i++)
			{
				this[i / 3, i % 3] = Matrix[i];
			}
		}

		public static Matrix43 operator *(Matrix43 Left, Matrix43 Right)
		{
			Matrix44 matrix = new Matrix44(Left, new Vector4(0f, 0f, 0f, 1f));
			Matrix44 matrix2 = new Matrix44(Right, new Vector4(0f, 0f, 0f, 1f));
			Matrix44 matrix3 = matrix * matrix2;
			Matrix43 result = default(Matrix43);
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					result[i, j] = matrix3[i, j];
				}
			}
			return result;
		}

		public static Matrix43 operator *(Matrix43 Left, float Right)
		{
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					Left[i, j] *= Right;
				}
			}
			return Left;
		}

		public static Matrix43 operator *(float Left, Matrix43 Right)
		{
			for (int i = 0; i < 4; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					Right[i, j] *= Left;
				}
			}
			return Right;
		}
	}
}
