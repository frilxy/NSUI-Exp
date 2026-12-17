using System;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public struct Matrix34
	{
		public static readonly Matrix34 Identity = new Matrix34(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f);

		private Vector4 row0;

		private Vector4 row1;

		private Vector4 row2;

		public Vector4 Row0
		{
			get
			{
				return row0;
			}
			set
			{
				row0 = value;
			}
		}

		public Vector4 Row1
		{
			get
			{
				return row1;
			}
			set
			{
				row1 = value;
			}
		}

		public Vector4 Row2
		{
			get
			{
				return row2;
			}
			set
			{
				row2 = value;
			}
		}

		public float this[int index]
		{
			get
			{
				return this[index / 4, index % 4];
			}
			set
			{
				this[index / 4, index % 4] = value;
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

		public Matrix34(params float[] Matrix)
		{
			if (Matrix == null || Matrix.Length != 12)
			{
				throw new ArgumentException();
			}
			row0 = default(Vector4);
			row1 = default(Vector4);
			row2 = default(Vector4);
			for (int i = 0; i < 12; i++)
			{
				this[i / 4, i % 4] = Matrix[i];
			}
		}

		public static Matrix34 operator *(Matrix34 Left, Matrix34 Right)
		{
			Matrix44 matrix = new Matrix44(Left, new Vector4(0f, 0f, 0f, 1f));
			Matrix44 matrix2 = new Matrix44(Right, new Vector4(0f, 0f, 0f, 1f));
			Matrix44 matrix3 = matrix * matrix2;
			Matrix34 result = default(Matrix34);
			for (int i = 0; i < 12; i++)
			{
				result[i] = matrix3[i];
			}
			return result;
		}

		public static Vector3 operator *(Vector3 Vector, Matrix34 Matrix)
		{
			return new Vector3(Matrix.Row0.X * Vector.X + Matrix.Row0.Y * Vector.Y + Matrix.Row0.Z * Vector.Z, Matrix.Row1.X * Vector.X + Matrix.Row1.Y * Vector.Y + Matrix.Row1.Z * Vector.Z, Matrix.Row2.X * Vector.X + Matrix.Row2.Y * Vector.Y + Matrix.Row2.Z * Vector.Z) + new Vector3(Matrix.Row0.W, Matrix.Row1.W, Matrix.Row2.W);
		}

		public static Vector3 operator *(Matrix34 Matrix, Vector3 Vector)
		{
			return Vector * Matrix;
		}

		public static Vector2 operator *(Vector2 Vector, Matrix34 Matrix)
		{
			return new Vector2(Matrix.Row0.X * Vector.X + Matrix.Row0.Y * Vector.Y + Matrix.Row0.Z, Matrix.Row1.X * Vector.X + Matrix.Row1.Y * Vector.Y + Matrix.Row1.Z) + new Vector2(Matrix.Row0.W, Matrix.Row1.W);
		}

		public static Vector2 operator *(Matrix34 Matrix, Vector2 Vector)
		{
			return Vector * Matrix;
		}

		public static Matrix34 operator *(Matrix34 Left, float Right)
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					Left[i, j] *= Right;
				}
			}
			return Left;
		}

		public static Matrix34 operator *(float Left, Matrix34 Right)
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					Right[i, j] *= Left;
				}
			}
			return Right;
		}
	}
}
