using System;
using System.ComponentModel;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	[TypeConverter(typeof(Vector2TypeConverter))]
	public struct Vector2
	{
		private float x;

		private float y;

		public float X
		{
			get
			{
				return x;
			}
			set
			{
				x = value;
			}
		}

		public float Y
		{
			get
			{
				return y;
			}
			set
			{
				y = value;
			}
		}

		public float this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return X;
				case 1:
					return Y;
				default:
					throw new IndexOutOfRangeException();
				}
			}
			set
			{
				switch (index)
				{
				case 0:
					X = value;
					break;
				case 1:
					Y = value;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		[Browsable(false)]
		public float Length => (float)Math.Sqrt(X * X + Y * Y);

		public Vector2(float Value)
			: this(Value, Value)
		{
		}

		public Vector2(float X, float Y)
		{
			x = X;
			y = Y;
		}

		public void Normalize()
		{
			this /= Length;
		}

		public float Dot(Vector2 Right)
		{
			return X * Right.X + Y * Right.Y;
		}

		public static Vector2 operator +(Vector2 Left, Vector2 Right)
		{
			return new Vector2(Left.X + Right.X, Left.Y + Right.Y);
		}

		public static Vector2 operator +(Vector2 Left, float Right)
		{
			return new Vector2(Left.X + Right, Left.Y + Right);
		}

		public static Vector2 operator -(Vector2 Left, Vector2 Right)
		{
			return new Vector2(Left.X - Right.X, Left.Y - Right.Y);
		}

		public static Vector2 operator -(Vector2 Left, float Right)
		{
			return new Vector2(Left.X - Right, Left.Y - Right);
		}

		public static Vector2 operator -(Vector2 Left)
		{
			return new Vector2(0f - Left.X, 0f - Left.Y);
		}

		public static Vector2 operator *(Vector2 Left, Vector2 Right)
		{
			return new Vector2(Left.X * Right.X, Left.Y * Right.Y);
		}

		public static Vector2 operator *(Vector2 Left, float Right)
		{
			return new Vector2(Left.X * Right, Left.Y * Right);
		}

		public static Vector2 operator *(float Left, Vector2 Right)
		{
			return new Vector2(Left * Right.X, Left * Right.Y);
		}

		public static Vector2 operator /(Vector2 Left, float Right)
		{
			return new Vector2(Left.X / Right, Left.Y / Right);
		}

		public static bool operator ==(Vector2 Left, Vector2 Right)
		{
			return Left.Equals(Right);
		}

		public static bool operator !=(Vector2 Left, Vector2 Right)
		{
			return !Left.Equals(Right);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is Vector2 vector))
			{
				return false;
			}
			if (vector.X == X)
			{
				return vector.Y == Y;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override string ToString()
		{
			return "(" + X + "; " + Y + ")";
		}
	}
}
