using System;
using System.Drawing;
using New_Super_Ultimate_Injector_for_3DS.YLScsDrawing.Geometry;

namespace New_Super_Ultimate_Injector_for_3DS.YLScsDrawing.Imaging.Filters
{
	public class FreeTransform
	{
		private PointF[] vertex = new PointF[4];

		private Vector AB;

		private Vector BC;

		private Vector CD;

		private Vector DA;

		private Rectangle rect;

		private ImageData srcCB = new ImageData();

		private int srcW;

		private int srcH;

		private bool isBilinear;

		public Bitmap Bitmap
		{
			get
			{
				return getTransformedBitmap();
			}
			set
			{
				try
				{
					srcCB.FromBitmap(value);
					srcH = value.Height;
					srcW = value.Width;
				}
				catch
				{
					srcW = 0;
					srcH = 0;
				}
			}
		}

		public Point ImageLocation
		{
			get
			{
				return rect.Location;
			}
			set
			{
				rect.Location = value;
			}
		}

		public bool IsBilinearInterpolation
		{
			get
			{
				return isBilinear;
			}
			set
			{
				isBilinear = value;
			}
		}

		public int ImageWidth => rect.Width;

		public int ImageHeight => rect.Height;

		public PointF VertexLeftTop
		{
			get
			{
				return vertex[0];
			}
			set
			{
				vertex[0] = value;
				setVertex();
			}
		}

		public PointF VertexTopRight
		{
			get
			{
				return vertex[1];
			}
			set
			{
				vertex[1] = value;
				setVertex();
			}
		}

		public PointF VertexRightBottom
		{
			get
			{
				return vertex[2];
			}
			set
			{
				vertex[2] = value;
				setVertex();
			}
		}

		public PointF VertexBottomLeft
		{
			get
			{
				return vertex[3];
			}
			set
			{
				vertex[3] = value;
				setVertex();
			}
		}

		public PointF[] FourCorners
		{
			get
			{
				return vertex;
			}
			set
			{
				vertex = value;
				setVertex();
			}
		}

		private void setVertex()
		{
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			for (int i = 0; i < 4; i++)
			{
				num3 = Math.Max(num3, vertex[i].X);
				num4 = Math.Max(num4, vertex[i].Y);
				num = Math.Min(num, vertex[i].X);
				num2 = Math.Min(num2, vertex[i].Y);
			}
			rect = new Rectangle((int)num, (int)num2, (int)(num3 - num), (int)(num4 - num2));
			AB = new Vector(vertex[0], vertex[1]);
			BC = new Vector(vertex[1], vertex[2]);
			CD = new Vector(vertex[2], vertex[3]);
			DA = new Vector(vertex[3], vertex[0]);
			AB /= AB.Magnitude;
			BC /= BC.Magnitude;
			CD /= CD.Magnitude;
			DA /= DA.Magnitude;
		}

		private bool isOnPlaneABCD(PointF pt)
		{
			if (!Vector.IsCCW(pt, vertex[0], vertex[1]) && !Vector.IsCCW(pt, vertex[1], vertex[2]) && !Vector.IsCCW(pt, vertex[2], vertex[3]) && !Vector.IsCCW(pt, vertex[3], vertex[0]))
			{
				return true;
			}
			return false;
		}

		private Bitmap getTransformedBitmap()
		{
			if (srcH == 0 || srcW == 0)
			{
				return null;
			}
			ImageData imageData = new ImageData();
			imageData.A = new byte[rect.Width, rect.Height];
			imageData.B = new byte[rect.Width, rect.Height];
			imageData.G = new byte[rect.Width, rect.Height];
			imageData.R = new byte[rect.Width, rect.Height];
			PointF pointF = default(PointF);
			for (int i = 0; i < rect.Height; i++)
			{
				for (int j = 0; j < rect.Width; j++)
				{
					Point point = new Point(j, i);
					point.Offset(rect.Location);
					if (!isOnPlaneABCD(point))
					{
						continue;
					}
					double num = Math.Abs(new Vector(vertex[0], point).CrossProduct(AB));
					double num2 = Math.Abs(new Vector(vertex[1], point).CrossProduct(BC));
					double num3 = Math.Abs(new Vector(vertex[2], point).CrossProduct(CD));
					double num4 = Math.Abs(new Vector(vertex[3], point).CrossProduct(DA));
					pointF.X = (float)((double)srcW * (num4 / (num4 + num2)));
					pointF.Y = (float)((double)srcH * (num / (num + num3)));
					int num5 = (int)pointF.X;
					int num6 = (int)pointF.Y;
					if (num5 < 0 || num5 >= srcW || num6 < 0 || num6 >= srcH)
					{
						continue;
					}
					if (isBilinear)
					{
						int num7 = ((num5 == srcW - 1) ? num5 : (num5 + 1));
						int num8 = ((num6 == srcH - 1) ? num6 : (num6 + 1));
						float num9 = pointF.X - (float)num5;
						if (num9 < 0f)
						{
							num9 = 0f;
						}
						num9 = 1f - num9;
						float num10 = 1f - num9;
						float num11 = pointF.Y - (float)num6;
						if (num11 < 0f)
						{
							num11 = 0f;
						}
						num11 = 1f - num11;
						float num12 = 1f - num11;
						float num13 = num9 * num11;
						float num14 = num9 * num12;
						float num15 = num10 * num11;
						float num16 = num10 * num12;
						float num17 = (float)(int)srcCB.A[num5, num6] * num13 + (float)(int)srcCB.A[num7, num6] * num15 + (float)(int)srcCB.A[num5, num8] * num14 + (float)(int)srcCB.A[num7, num8] * num16;
						imageData.A[j, i] = (byte)num17;
						num17 = (float)(int)srcCB.B[num5, num6] * num13 + (float)(int)srcCB.B[num7, num6] * num15 + (float)(int)srcCB.B[num5, num8] * num14 + (float)(int)srcCB.B[num7, num8] * num16;
						imageData.B[j, i] = (byte)num17;
						num17 = (float)(int)srcCB.G[num5, num6] * num13 + (float)(int)srcCB.G[num7, num6] * num15 + (float)(int)srcCB.G[num5, num8] * num14 + (float)(int)srcCB.G[num7, num8] * num16;
						imageData.G[j, i] = (byte)num17;
						num17 = (float)(int)srcCB.R[num5, num6] * num13 + (float)(int)srcCB.R[num7, num6] * num15 + (float)(int)srcCB.R[num5, num8] * num14 + (float)(int)srcCB.R[num7, num8] * num16;
						imageData.R[j, i] = (byte)num17;
					}
					else
					{
						imageData.A[j, i] = srcCB.A[num5, num6];
						imageData.B[j, i] = srcCB.B[num5, num6];
						imageData.G[j, i] = srcCB.G[num5, num6];
						imageData.R[j, i] = srcCB.R[num5, num6];
					}
				}
			}
			return imageData.ToBitmap();
		}
	}
}
