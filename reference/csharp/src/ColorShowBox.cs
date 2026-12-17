using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class ColorShowBox : UserControl
{
	private Color firstColor = Color.Transparent;

	private Color secondColor = Color.Transparent;

	private Orientation orientation;

	public Color Color
	{
		get
		{
			return firstColor;
		}
		set
		{
			firstColor = (secondColor = value);
			Invalidate();
		}
	}

	public Color UpperColor
	{
		get
		{
			return firstColor;
		}
		set
		{
			firstColor = value;
			Invalidate();
		}
	}

	public Color LowerColor
	{
		get
		{
			return secondColor;
		}
		set
		{
			secondColor = value;
			Invalidate();
		}
	}

	public Orientation Orientation
	{
		get
		{
			return orientation;
		}
		set
		{
			orientation = value;
			Invalidate();
		}
	}

	public event EventHandler UpperClick;

	public event EventHandler LowerClick;

	public ColorShowBox()
	{
		DoubleBuffered = true;
		SetStyle(ControlStyles.ResizeRedraw, value: true);
		base.BorderStyle = BorderStyle.FixedSingle;
		Orientation = Orientation.Vertical;
	}

	protected void OnUpperClick()
	{
		if (this.UpperClick != null)
		{
			this.UpperClick(this, null);
		}
	}

	protected void OnLowerClick()
	{
		if (this.LowerClick != null)
		{
			this.LowerClick(this, null);
		}
	}

	protected override void OnMouseClick(MouseEventArgs e)
	{
		base.OnMouseClick(e);
		if (orientation == Orientation.Vertical)
		{
			if (e.Y > (base.ClientRectangle.Top + base.ClientRectangle.Bottom) / 2)
			{
				OnLowerClick();
			}
			else
			{
				OnUpperClick();
			}
		}
		else if (e.X > (base.ClientRectangle.Left + base.ClientRectangle.Right) / 2)
		{
			OnLowerClick();
		}
		else
		{
			OnUpperClick();
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		e.Graphics.FillRectangle(new HatchBrush(HatchStyle.LargeCheckerBoard, Color.LightGray, Color.Gray), base.ClientRectangle);
		e.Graphics.FillRectangle(new SolidBrush(firstColor), base.ClientRectangle.X, base.ClientRectangle.Y, (orientation == Orientation.Vertical) ? base.ClientRectangle.Width : (base.ClientRectangle.Width / 2 + 1), (orientation == Orientation.Vertical) ? (base.ClientRectangle.Height / 2 + 1) : base.ClientRectangle.Height);
		e.Graphics.FillRectangle(new SolidBrush(secondColor), base.ClientRectangle.X + ((orientation != Orientation.Vertical) ? (base.ClientRectangle.Width - base.ClientRectangle.Width / 2) : 0), base.ClientRectangle.Y + ((orientation == Orientation.Vertical) ? (base.ClientRectangle.Height - base.ClientRectangle.Height / 2) : 0), (orientation == Orientation.Vertical) ? base.ClientRectangle.Width : (base.ClientRectangle.Width / 2), (orientation == Orientation.Vertical) ? (base.ClientRectangle.Height / 2) : base.ClientRectangle.Height);
	}
}
