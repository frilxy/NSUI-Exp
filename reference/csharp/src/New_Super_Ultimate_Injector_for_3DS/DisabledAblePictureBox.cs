using System.Drawing;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class DisabledAblePictureBox : PictureBox
	{
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (!base.Enabled)
			{
				Pen pen = new Pen(Color.Black);
				e.Graphics.DrawLine(pen, 5, 0, 0, 5);
				e.Graphics.DrawLine(pen, 10, 0, 0, 10);
				e.Graphics.DrawLine(pen, 15, 0, 0, 15);
				e.Graphics.DrawLine(pen, 20, 0, 0, 20);
				e.Graphics.DrawLine(pen, 25, 0, 0, 25);
				e.Graphics.DrawLine(pen, 30, 0, 0, 30);
				e.Graphics.DrawLine(pen, 35, 0, 0, 35);
				e.Graphics.DrawLine(pen, 40, 0, 0, 40);
			}
		}
	}
}
