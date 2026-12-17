using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmHelpPopup : Form
	{
		private int desiredStartLocationX;

		private int desiredStartLocationY;

		private int desiredWidth;

		private int desiredBorder;

		private string helpHTML;

		public Control AssociatedControl;

		public bool UserClosed;

		private IContainer components;

		private WebBrowser webBrowser1;

		protected override bool ShowWithoutActivation => true;

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		public frmHelpPopup()
		{
			InitializeComponent();
		}

		public frmHelpPopup(Control associatedControl, int x, int y, int width, int border, string help)
			: this()
		{
			AssociatedControl = associatedControl;
			desiredStartLocationX = x;
			desiredStartLocationY = y;
			desiredWidth = width;
			desiredBorder = border;
			helpHTML = help;
			Timer timer = new Timer();
			timer.Interval = 10000;
			timer.Tick += timer_Tick;
			timer.Start();
		}

		private void timer_Tick(object sender, EventArgs e)
		{
			UserClosed = true;
			Close();
		}

		private void frmHelpPopup_Load(object sender, EventArgs e)
		{
			SetDesktopLocation(desiredStartLocationX, desiredStartLocationY);
			base.Width = desiredWidth;
			base.Padding = new Padding(desiredBorder);
			webBrowser1.Navigate("about:blank");
			webBrowser1.Document.Write(string.Empty);
			webBrowser1.Document.OpenNew(replaceInHistory: false);
			string text = helpHTML.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n<ul>", "<ul>")
				.Replace("\n</ul>", "</ul>")
				.Replace("\n<li>", "<li>")
				.Replace("<ul>", "<ul style=\"margin-top:0px;\">")
				.Replace("<hr/>\n", "<hr color=\"black\" size=\"1px\"/>")
				.Replace("\n", "<br/>");
			webBrowser1.Document.Write("<body style=\"" + string.Format(constants.tooltip_style, 255, 255, 255) + "\">" + Environment.NewLine + text + Environment.NewLine + " </body>");
			webBrowser1.Refresh();
			base.Width = webBrowser1.Document.Body.ScrollRectangle.Size.Width + base.Padding.Left + base.Padding.Right;
			base.Height = webBrowser1.Document.Body.ScrollRectangle.Size.Height + base.Padding.Top + base.Padding.Bottom;
			webBrowser1.Document.MouseDown += Body_MouseDown;
			BackColor = Color.Black;
		}

		private void Body_MouseDown(object sender, HtmlElementEventArgs e)
		{
			UserClosed = true;
			Close();
		}

		private void frmHelpPopup_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.X != 0 || e.Y != 0)
			{
				UserClosed = true;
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
			this.webBrowser1 = new System.Windows.Forms.WebBrowser();
			base.SuspendLayout();
			this.webBrowser1.AllowNavigation = false;
			this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.webBrowser1.IsWebBrowserContextMenuEnabled = false;
			this.webBrowser1.Location = new System.Drawing.Point(2, 2);
			this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
			this.webBrowser1.Name = "webBrowser1";
			this.webBrowser1.ScrollBarsEnabled = false;
			this.webBrowser1.Size = new System.Drawing.Size(288, 265);
			this.webBrowser1.TabIndex = 0;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			base.ClientSize = new System.Drawing.Size(292, 269);
			base.Controls.Add(this.webBrowser1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmHelpPopup";
			base.Opacity = 0.95;
			base.Padding = new System.Windows.Forms.Padding(2);
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "frmHelpPopup";
			base.Load += new System.EventHandler(frmHelpPopup_Load);
			base.MouseDown += new System.Windows.Forms.MouseEventHandler(frmHelpPopup_MouseDown);
			base.ResumeLayout(false);
		}
	}
}
