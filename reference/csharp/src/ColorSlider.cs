using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

public class ColorSlider : UserControl
{
	private Bitmap srcImage;

	private bool pickerDrag;

	private int pickerSize = 5;

	private float pickerPos = 0.5f;

	private Color min = Color.Transparent;

	private Color max = Color.Transparent;

	private Color valTemp = Color.Transparent;

	private bool innerPicker = true;

	private Timer pickerDragTimer;

	private bool designSerializeColor;

	public Rectangle ColorAreaRectangle => new Rectangle(base.ClientRectangle.X + pickerSize + 2, base.ClientRectangle.Y + pickerSize + 2, base.ClientRectangle.Width - pickerSize * 2 - 4, base.ClientRectangle.Height - pickerSize * 2 - 4);

	[DefaultValue(5)]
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

	[DefaultValue(true)]
	public bool ShowInnerPicker
	{
		get
		{
			return innerPicker;
		}
		set
		{
			innerPicker = value;
		}
	}

	[DefaultValue(0.5f)]
	public float ValuePercentual
	{
		get
		{
			return pickerPos;
		}
		set
		{
			float num = pickerPos;
			pickerPos = Math.Min(1f, Math.Max(0f, value));
			if (pickerPos != num)
			{
				OnPercentualValueChanged();
				UpdateColorValue();
				Invalidate();
			}
		}
	}

	public Color Value => valTemp;

	public Color Minimum
	{
		get
		{
			return min;
		}
		set
		{
			if (min != value)
			{
				SetupGradient(value, max);
				designSerializeColor = true;
			}
		}
	}

	public Color Maximum
	{
		get
		{
			return max;
		}
		set
		{
			if (max != value)
			{
				SetupGradient(min, value);
				designSerializeColor = true;
			}
		}
	}

	public event EventHandler ValueChanged;

	public event EventHandler PercentualValueChanged;

	public ColorSlider()
	{
		pickerDragTimer = new Timer();
		pickerDragTimer.Interval = 10;
		pickerDragTimer.Tick += pickerDragTimer_Tick;
		SetStyle(ControlStyles.UserPaint, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.Selectable, value: true);
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.ResizeRedraw, value: true);
		SetupHueGradient();
	}

	public void SetupGradient(Color min, Color max, int accuracy = 256)
	{
		accuracy = Math.Max(1, accuracy);
		this.min = min;
		this.max = max;
		srcImage = new Bitmap(1, accuracy);
		using (Graphics graphics = Graphics.FromImage(srcImage))
		{
			LinearGradientBrush brush = new LinearGradientBrush(new Point(0, srcImage.Height - 1), new Point(0, 0), min, max);
			graphics.FillRectangle(brush, graphics.ClipBounds);
		}
		UpdateColorValue();
		Invalidate();
	}

	public void SetupGradient(ColorBlend blend, int accuracy = 256)
	{
		accuracy = Math.Max(1, accuracy);
		srcImage = new Bitmap(1, accuracy);
		using (Graphics graphics = Graphics.FromImage(srcImage))
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(0, srcImage.Height - 1), new Point(0, 0), Color.Transparent, Color.Transparent);
			linearGradientBrush.InterpolationColors = blend;
			graphics.FillRectangle(linearGradientBrush, graphics.ClipBounds);
		}
		min = srcImage.GetPixel(0, srcImage.Height - 1);
		max = srcImage.GetPixel(0, 0);
		UpdateColorValue();
		Invalidate();
	}

	public void SetupHueGradient(float saturation = 1f, float brightness = 1f, int accuracy = 256)
	{
		ColorBlend colorBlend = new ColorBlend();
		colorBlend.Colors = new Color[7]
		{
			ExtMethodsSystemDrawingColor.ColorFromHSV(0f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 6f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f / 3f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(0.5f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(2f / 3f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(5f / 6f, saturation, brightness),
			ExtMethodsSystemDrawingColor.ColorFromHSV(1f, saturation, brightness)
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
		SetupGradient(colorBlend, accuracy);
	}

	protected void UpdateColorValue()
	{
		Color color = valTemp;
		valTemp = srcImage.GetPixel(0, (int)Math.Round((float)(srcImage.Height - 1) * (1f - pickerPos)));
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

	protected override void OnEnabledChanged(EventArgs e)
	{
		base.OnEnabledChanged(e);
		pickerDrag = false;
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		Rectangle rect = new Rectangle(base.ClientRectangle.X + pickerSize, base.ClientRectangle.Y + pickerSize, base.ClientRectangle.Width - pickerSize * 2 - 1, base.ClientRectangle.Height - pickerSize * 2 - 1);
		Rectangle rect2 = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2);
		Rectangle colorAreaRectangle = ColorAreaRectangle;
		int num = colorAreaRectangle.Y + (int)Math.Round((1f - pickerPos) * (float)colorAreaRectangle.Height);
		if (min.A < byte.MaxValue || max.A < byte.MaxValue)
		{
			e.Graphics.FillRectangle(new HatchBrush(HatchStyle.LargeCheckerBoard, Color.LightGray, Color.Gray), colorAreaRectangle);
		}
		ImageAttributes imageAttributes = new ImageAttributes();
		imageAttributes.SetWrapMode(WrapMode.TileFlipXY);
		e.Graphics.DrawImage(srcImage, colorAreaRectangle, 0, 0, srcImage.Width, srcImage.Height - 1, GraphicsUnit.Pixel, imageAttributes);
		e.Graphics.DrawRectangle(SystemPens.ControlDark, rect);
		e.Graphics.DrawRectangle(SystemPens.ControlLightLight, rect2);
		e.Graphics.DrawLines(base.Enabled ? Pens.Black : SystemPens.ControlDark, new Point[4]
		{
			new Point(0, num - pickerSize),
			new Point(pickerSize, num),
			new Point(0, num + pickerSize),
			new Point(0, num - pickerSize)
		});
		e.Graphics.DrawLines(base.Enabled ? Pens.Black : SystemPens.ControlDark, new Point[4]
		{
			new Point(rect.Right + pickerSize, num - pickerSize),
			new Point(rect.Right, num),
			new Point(rect.Right + pickerSize, num + pickerSize),
			new Point(rect.Right + pickerSize, num - pickerSize)
		});
		if (innerPicker)
		{
			Pen pen = ((valTemp.GetLuminance() > 0.5f) ? Pens.Black : Pens.White);
			e.Graphics.DrawLine(pen, new Point(colorAreaRectangle.Left, num), new Point(colorAreaRectangle.Left + 2, num));
			e.Graphics.DrawLine(pen, new Point(colorAreaRectangle.Right - 1, num), new Point(colorAreaRectangle.Right - 1 - 2, num));
		}
		if (!base.Enabled)
		{
			e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(128, SystemColors.Control)), colorAreaRectangle);
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button == MouseButtons.Left)
		{
			Focus();
			ValuePercentual = 1f - (float)(e.Y - ColorAreaRectangle.Y) / (float)ColorAreaRectangle.Height;
			pickerDrag = true;
			pickerDragTimer.Enabled = true;
		}
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		pickerDrag = false;
		pickerDragTimer.Enabled = false;
	}

	private void pickerDragTimer_Tick(object sender, EventArgs e)
	{
		ValuePercentual = 1f - (float)(PointToClient(Cursor.Position).Y - ColorAreaRectangle.Y) / (float)ColorAreaRectangle.Height;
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

	private void ResetMinimum()
	{
		SetupHueGradient();
		designSerializeColor = false;
	}

	private void ResetMaximum()
	{
		SetupHueGradient();
		designSerializeColor = false;
	}

	private bool ShouldSerializeMinimum()
	{
		return designSerializeColor;
	}

	private bool ShouldSerializeMaximum()
	{
		return designSerializeColor;
	}
}
