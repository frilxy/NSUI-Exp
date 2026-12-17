using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class ColorPanel : UserControl
{
	private Bitmap srcImage;

	private bool pickerDrag;

	private int pickerSize = 8;

	private PointF pickerPos = new PointF(0.5f, 0.5f);

	private Color clrTopLeft = Color.Transparent;

	private Color clrTopRight = Color.Transparent;

	private Color clrBottomLeft = Color.Transparent;

	private Color clrBottomRight = Color.Transparent;

	private Color valTemp = Color.Transparent;

	private Timer pickerDragTimer;

	private bool designSerializeColor;

	public Rectangle ColorAreaRectangle => new Rectangle(base.ClientRectangle.X + 2, base.ClientRectangle.Y + 2, base.ClientRectangle.Width - 4, base.ClientRectangle.Height - 4);

	[DefaultValue(8)]
	public int PickerSize
	{
		get
		{
			return pickerSize;
		}
		set
		{
			pickerSize = value;
			Invalidate();
		}
	}

	[DefaultValue(0.5f)]
	public PointF ValuePercentual
	{
		get
		{
			return pickerPos;
		}
		set
		{
			PointF pointF = pickerPos;
			pickerPos = new PointF(Math.Min(1f, Math.Max(0f, value.X)), Math.Min(1f, Math.Max(0f, value.Y)));
			if (pickerPos != pointF)
			{
				OnPercentualValueChanged();
				UpdateColorValue();
				Invalidate();
			}
		}
	}

	public Color Value => valTemp;

	public Color TopLeftColor
	{
		get
		{
			return clrTopLeft;
		}
		set
		{
			if (clrTopLeft != value)
			{
				SetupGradient(value, clrTopRight, clrBottomLeft, clrBottomRight);
				designSerializeColor = true;
			}
		}
	}

	public Color TopRightColor
	{
		get
		{
			return clrTopRight;
		}
		set
		{
			if (clrTopRight != value)
			{
				SetupGradient(clrTopLeft, value, clrBottomLeft, clrBottomRight);
				designSerializeColor = true;
			}
		}
	}

	public Color BottomLeftColor
	{
		get
		{
			return clrBottomLeft;
		}
		set
		{
			if (clrBottomLeft != value)
			{
				SetupGradient(clrTopLeft, clrTopRight, value, clrBottomRight);
				designSerializeColor = true;
			}
		}
	}

	public Color BottomRightColor
	{
		get
		{
			return clrBottomRight;
		}
		set
		{
			if (clrBottomRight != value)
			{
				SetupGradient(clrTopLeft, clrTopRight, clrBottomLeft, value);
				designSerializeColor = true;
			}
		}
	}

	public event EventHandler ValueChanged;

	public event EventHandler PercentualValueChanged;

	public ColorPanel()
	{
		pickerDragTimer = new Timer();
		pickerDragTimer.Interval = 10;
		pickerDragTimer.Tick += pickerDragTimer_Tick;
		SetStyle(ControlStyles.UserPaint, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.Opaque, value: true);
		SetStyle(ControlStyles.Selectable, value: true);
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.ResizeRedraw, value: true);
		SetupHueBrightnessGradient();
	}

	public void SetupGradient(Color tl, Color tr, Color bl, Color br, int accuracy = 256)
	{
		accuracy = Math.Max(1, accuracy);
		clrTopLeft = tl;
		clrTopRight = tr;
		clrBottomLeft = bl;
		clrBottomRight = br;
		srcImage = new Bitmap(accuracy, accuracy);
		Bitmap bitmap = new Bitmap(2, 2);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.DrawRectangle(new Pen(tl), 0, 0, 1, 1);
			graphics.DrawRectangle(new Pen(tr), 1, 0, 1, 1);
			graphics.DrawRectangle(new Pen(bl), 0, 1, 1, 1);
			graphics.DrawRectangle(new Pen(br), 1, 1, 1, 1);
		}
		using (Graphics graphics2 = Graphics.FromImage(srcImage))
		{
			graphics2.DrawImage(bitmap, new Rectangle(0, 0, srcImage.Width, srcImage.Height), 0, 0, bitmap.Width - 1, bitmap.Height - 1, GraphicsUnit.Pixel);
		}
		UpdateColorValue();
		Invalidate();
	}

	public void SetupXYGradient(Color left, Color right, Color bottom, Color top, int accuracy = 256)
	{
		accuracy = Math.Max(1, accuracy);
		srcImage = new Bitmap(accuracy, accuracy);
		using (Graphics graphics = Graphics.FromImage(srcImage))
		{
			LinearGradientBrush brush = new LinearGradientBrush(new Point(0, 0), new Point(srcImage.Width - 1, 0), left, right);
			graphics.FillRectangle(brush, graphics.ClipBounds);
			brush = new LinearGradientBrush(new Point(0, srcImage.Height - 1), new Point(0, 0), bottom, top);
			graphics.FillRectangle(brush, graphics.ClipBounds);
		}
		clrTopLeft = srcImage.GetPixel(0, 0);
		clrTopRight = srcImage.GetPixel(srcImage.Width - 1, 0);
		clrBottomLeft = srcImage.GetPixel(0, srcImage.Height - 1);
		clrBottomRight = srcImage.GetPixel(srcImage.Width - 1, srcImage.Height - 1);
		UpdateColorValue();
		Invalidate();
	}

	public void SetupXYGradient(ColorBlend blendX, ColorBlend blendY, int accuracy = 256)
	{
		accuracy = Math.Max(1, accuracy);
		srcImage = new Bitmap(accuracy, accuracy);
		using (Graphics graphics = Graphics.FromImage(srcImage))
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(0, 0), new Point(srcImage.Width - 1, 0), Color.Transparent, Color.Transparent);
			linearGradientBrush.InterpolationColors = blendX;
			graphics.FillRectangle(linearGradientBrush, graphics.ClipBounds);
			linearGradientBrush = new LinearGradientBrush(new Point(0, srcImage.Height - 1), new Point(0, 0), Color.Transparent, Color.Transparent);
			linearGradientBrush.InterpolationColors = blendY;
			graphics.FillRectangle(linearGradientBrush, graphics.ClipBounds);
		}
		clrTopLeft = srcImage.GetPixel(0, 0);
		clrTopRight = srcImage.GetPixel(srcImage.Width - 1, 0);
		clrBottomLeft = srcImage.GetPixel(0, srcImage.Height - 1);
		clrBottomRight = srcImage.GetPixel(srcImage.Width - 1, srcImage.Height - 1);
		UpdateColorValue();
		Invalidate();
	}

	public void SetupHueBrightnessGradient(float saturation = 1f, int accuracy = 256)
	{
		ColorBlend colorBlend = new ColorBlend();
		colorBlend.Colors = new Color[7]
		{
			ExtMethodsSystemDrawingColor.ColorFromHSV(0f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 6f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 3f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(0.5f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(2f / 3f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(5f / 6f, saturation, 1f),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f, saturation, 1f)
		};
		colorBlend.Positions = new float[7]
		{
			0f,
			1f / 6f,
			1f / 3f,
			0.5f,
			2f / 3f,
			5f / 6f,
			1f
		};
		ColorBlend colorBlend2 = new ColorBlend();
		colorBlend2.Colors = new Color[2]
		{
			Color.FromArgb(0, 0, 0),
			Color.Transparent
		};
		colorBlend2.Positions = new float[2] { 0f, 1f };
		SetupXYGradient(colorBlend, colorBlend2, accuracy);
	}

	public void SetupHueSaturationGradient(float brightness = 1f, int accuracy = 256)
	{
		ColorBlend colorBlend = new ColorBlend();
		colorBlend.Colors = new Color[7]
		{
			ExtMethodsSystemDrawingColor.ColorFromHSV(0f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 6f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 3f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(0.5f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(2f / 3f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(5f / 6f, 1f, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f, 1f, brightness)
		};
		colorBlend.Positions = new float[7]
		{
			0f,
			1f / 6f,
			1f / 3f,
			0.5f,
			2f / 3f,
			5f / 6f,
			1f
		};
		ColorBlend colorBlend2 = new ColorBlend();
		colorBlend2.Colors = new Color[2]
		{
			Color.FromArgb((int)Math.Round(255f * brightness), (int)Math.Round(255f * brightness), (int)Math.Round(255f * brightness)),
			Color.Transparent
		};
		colorBlend2.Positions = new float[2] { 0f, 1f };
		SetupXYGradient(colorBlend, colorBlend2, accuracy);
	}

	protected void UpdateColorValue()
	{
		Color color = valTemp;
		valTemp = srcImage.GetPixel((int)Math.Round((float)(srcImage.Width - 1) * pickerPos.X), (int)Math.Round((float)(srcImage.Height - 1) * (1f - pickerPos.Y)));
		if (color != valTemp)
		{
			OnValueChanged();
		}
	}

	protected void OnValueChanged()
	{
		if (this.ValueChanged != null)
		{
			this.ValueChanged(this, null);
		}
	}

	protected void OnPercentualValueChanged()
	{
		if (this.PercentualValueChanged != null)
		{
			this.PercentualValueChanged(this, null);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Rectangle rect = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Y, base.ClientRectangle.Width - 1, base.ClientRectangle.Height - 1);
		Rectangle rect2 = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2);
		Rectangle colorAreaRectangle = ColorAreaRectangle;
		Point point = new Point(colorAreaRectangle.X + (int)Math.Round(pickerPos.X * (float)colorAreaRectangle.Width), colorAreaRectangle.Y + (int)Math.Round((1f - pickerPos.Y) * (float)colorAreaRectangle.Height));
		if (clrBottomLeft.A < byte.MaxValue || clrBottomRight.A < byte.MaxValue || clrTopLeft.A < byte.MaxValue || clrTopRight.A < byte.MaxValue)
		{
			e.Graphics.FillRectangle(new HatchBrush(HatchStyle.LargeCheckerBoard, Color.LightGray, Color.Gray), colorAreaRectangle);
		}
		e.Graphics.DrawImage(srcImage, colorAreaRectangle, 0, 0, srcImage.Width - 1, srcImage.Height - 1, GraphicsUnit.Pixel);
		Pen pen = ((valTemp.GetLuminance() > 0.5f) ? Pens.Black : Pens.White);
		if (base.Enabled)
		{
			e.Graphics.DrawEllipse(pen, point.X - pickerSize / 2, point.Y - pickerSize / 2, pickerSize, pickerSize);
		}
		else
		{
			e.Graphics.DrawRectangle(pen, point.X - pickerSize / 4, point.Y - pickerSize / 4, pickerSize / 2, pickerSize / 2);
		}
		if (!base.Enabled)
		{
			e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(128, SystemColors.Control)), colorAreaRectangle);
		}
		e.Graphics.DrawRectangle(SystemPens.ControlDark, rect);
		e.Graphics.DrawRectangle(SystemPens.ControlLightLight, rect2);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButtons.Left)
		{
			Focus();
			ValuePercentual = new PointF((float)(e.X - ColorAreaRectangle.X) / (float)ColorAreaRectangle.Width, 1f - (float)(e.Y - ColorAreaRectangle.Y) / (float)ColorAreaRectangle.Height);
			pickerDragTimer.Start();
			pickerDrag = true;
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		pickerDrag = false;
		pickerDragTimer.Stop();
	}

	private void pickerDragTimer_Tick(object sender, EventArgs e)
	{
		Point point = PointToClient(Cursor.Position);
		ValuePercentual = new PointF((float)(point.X - ColorAreaRectangle.X) / (float)ColorAreaRectangle.Width, 1f - (float)(point.Y - ColorAreaRectangle.Y) / (float)ColorAreaRectangle.Height);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		pickerDrag = false;
	}

	protected override void OnLostFocus(EventArgs e)
	{
		base.OnLostFocus(e);
		Invalidate();
	}

	protected override void OnGotFocus(EventArgs e)
	{
		base.OnGotFocus(e);
		Invalidate();
	}

	private void ResetTopLeftColor()
	{
		SetupHueBrightnessGradient();
		designSerializeColor = false;
	}

	private void ResetTopRightColor()
	{
		SetupHueBrightnessGradient();
		designSerializeColor = false;
	}

	private void ResetBottomLeftColor()
	{
		SetupHueBrightnessGradient();
		designSerializeColor = false;
	}

	private void ResetBottomRightColor()
	{
		SetupHueBrightnessGradient();
		designSerializeColor = false;
	}

	private bool ShouldSerializeTopLeftColor()
	{
		return designSerializeColor;
	}

	private bool ShouldSerializeTopRightColor()
	{
		return designSerializeColor;
	}

	private bool ShouldSerializeBottomLeftColor()
	{
		return designSerializeColor;
	}

	private bool ShouldSerializeBottomRightColor()
	{
		return designSerializeColor;
	}
}
