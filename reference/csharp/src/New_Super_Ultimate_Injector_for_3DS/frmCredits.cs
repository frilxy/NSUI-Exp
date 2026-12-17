using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmCredits : Form
	{
		private IContainer components;

		private Button btnOk;

		public WebBrowser webCredits;

		public frmCredits()
		{
			InitializeComponent();
			Text = strings.credits_form_title;
			btnOk.Text = strings.dialog_close;
			Color backColor = BackColor;
			string text = $"<style> body {{ margin:0; padding:0; background-color: rgb({backColor.R},{backColor.G},{backColor.B}); font-family: sans-serif; font-size:8pt;}}</style>";
			text += constants.injector_credits;
			webCredits.Navigate("about:blank");
			webCredits.Document.Write(string.Empty);
			webCredits.DocumentText = text;
		}

		private void webCredits_Navigating(object sender, WebBrowserNavigatingEventArgs e)
		{
			if (e.Url.AbsoluteUri != "about:blank")
			{
				e.Cancel = true;
				Process.Start(e.Url.ToString());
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
			this.btnOk = new System.Windows.Forms.Button();
			this.webCredits = new System.Windows.Forms.WebBrowser();
			base.SuspendLayout();
			this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold);
			this.btnOk.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.btnOk.Location = new System.Drawing.Point(321, 235);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new System.Drawing.Size(112, 23);
			this.btnOk.TabIndex = 26;
			this.btnOk.UseMnemonic = false;
			this.webCredits.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
			this.webCredits.IsWebBrowserContextMenuEnabled = false;
			this.webCredits.Location = new System.Drawing.Point(12, 12);
			this.webCredits.MinimumSize = new System.Drawing.Size(20, 20);
			this.webCredits.Name = "webCredits";
			this.webCredits.Size = new System.Drawing.Size(421, 212);
			this.webCredits.TabIndex = 37;
			this.webCredits.WebBrowserShortcutsEnabled = false;
			this.webCredits.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(webCredits_Navigating);
			base.AcceptButton = this.btnOk;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnOk;
			base.ClientSize = new System.Drawing.Size(445, 270);
			base.Controls.Add(this.webCredits);
			base.Controls.Add(this.btnOk);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new System.Drawing.Size(453, 301);
			base.Name = "frmCredits";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			base.ResumeLayout(false);
		}
	}
}
