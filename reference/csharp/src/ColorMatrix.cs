using System.Drawing;
using System.Drawing.Imaging;

public class ColorMatrix
{
	public float[][] Matrix { get; set; }

	public Bitmap Apply(Bitmap OriginalImage)
	{
		Bitmap bitmap = new Bitmap(OriginalImage.Width, OriginalImage.Height);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			System.Drawing.Imaging.ColorMatrix colorMatrix = new System.Drawing.Imaging.ColorMatrix(Matrix);
			using (ImageAttributes imageAttributes = new ImageAttributes())
			{
				imageAttributes.SetColorMatrix(colorMatrix);
				graphics.DrawImage(OriginalImage, new Rectangle(0, 0, OriginalImage.Width, OriginalImage.Height), 0, 0, OriginalImage.Width, OriginalImage.Height, GraphicsUnit.Pixel, imageAttributes);
				return bitmap;
			}
		}
	}
}
