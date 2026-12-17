using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmBaseButtonPicker : Form
	{
		private IContainer components;

		public string PickedFunction { get; set; }

		public frmBaseButtonPicker()
		{
			InitializeComponent();
		}

		private void frmBaseButtonPicker_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				Close();
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(284, 261);
			base.KeyPreview = true;
			base.Name = "frmBaseButtonPicker";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "frmBaseButtonPicker";
			base.KeyDown += new System.Windows.Forms.KeyEventHandler(frmBaseButtonPicker_KeyDown);
			base.ResumeLayout(false);
		}
	}
}
