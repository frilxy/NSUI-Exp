using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class PictureBoxWithInterpolationMode : PictureBox
{
	public InterpolationMode InterpolationMode { get; set; }

	protected override void OnPaint(PaintEventArgs paintEventArgs)
	{
		if (InterpolationMode == InterpolationMode.NearestNeighbor)
		{
			paintEventArgs.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
		}
		paintEventArgs.Graphics.InterpolationMode = InterpolationMode;
		base.OnPaint(paintEventArgs);
	}
}
