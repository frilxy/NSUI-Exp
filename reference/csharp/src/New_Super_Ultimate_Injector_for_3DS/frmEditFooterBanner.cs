using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmEditFooterBanner : Form
	{
		private bool _usingImportedFooterBanner;

		private Bitmap _importedFooterBanner;

		private bool DoRefresh = true;

		private IContainer components;

		public PictureBox picFooterBanner;

		private Label lblBannerText2;

		public TextBox txtFooterBannerText2;

		private Label lblBannerText1;

		public TextBox txtFooterBannerText1;

		private Button btnSelectFont2;

		private Button btnSelectFont1;

		public TextBox txtBrightness;

		private Label lblBrightness;

		private TrackBar trkBrightness;

		public RadioButton radImportFooterBanner;

		private RadioButton radCreateFooterBanner;

		private PictureBox pictureBox1;

		private Button btnCancel;

		private Button btnOk;

		public Font Font1 { get; set; }

		public Font Font2 { get; set; }

		public bool UsingImportedFooterBanner
		{
			get
			{
				return _usingImportedFooterBanner;
			}
			set
			{
				_usingImportedFooterBanner = value;
				if (_usingImportedFooterBanner)
				{
					lblBannerText1.Enabled = false;
					lblBannerText2.Enabled = false;
					lblBrightness.Enabled = false;
					txtFooterBannerText1.Enabled = false;
					txtFooterBannerText2.Enabled = false;
					txtBrightness.Enabled = false;
					picFooterBanner.Enabled = false;
					btnSelectFont1.Enabled = false;
					btnSelectFont2.Enabled = false;
					trkBrightness.Enabled = false;
					picFooterBanner.Image = ImportedFooterBanner;
					DoRefresh = false;
					radImportFooterBanner.Checked = true;
					DoRefresh = true;
				}
				else
				{
					ImportedFooterBanner = null;
					lblBannerText1.Enabled = true;
					lblBannerText2.Enabled = true;
					lblBrightness.Enabled = true;
					txtFooterBannerText1.Enabled = true;
					txtFooterBannerText2.Enabled = true;
					txtBrightness.Enabled = true;
					picFooterBanner.Enabled = true;
					btnSelectFont1.Enabled = true;
					btnSelectFont2.Enabled = true;
					trkBrightness.Enabled = true;
					picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
					DoRefresh = false;
					radCreateFooterBanner.Checked = true;
					DoRefresh = true;
				}
			}
		}

		public Bitmap ImportedFooterBanner
		{
			get
			{
				return _importedFooterBanner;
			}
			set
			{
				if (_importedFooterBanner != null)
				{
					_importedFooterBanner.Dispose();
				}
				_importedFooterBanner = ((value != null) ? new Bitmap(value) : null);
				picFooterBanner.Image = ImportedFooterBanner;
			}
		}

		public frmEditFooterBanner()
		{
			InitializeComponent();
			Text = strings.footer_banner_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnOk.Text = strings.dialog_ok;
			btnSelectFont1.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			btnSelectFont2.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblBannerText1.Text = string.Format(strings.footer_banner_editor_banner_text_label, 1);
			lblBannerText2.Text = string.Format(strings.footer_banner_editor_banner_text_label, 2);
			lblBrightness.Text = strings.footer_banner_editor_brightness_label;
			radCreateFooterBanner.Text = strings.footer_banner_editor_create_banner_radiobutton;
			radImportFooterBanner.Text = strings.footer_banner_editor_import_banner_radiobutton;
			txtBrightness.Text = "32";
		}

		public static void FindGoodFont(Graphics Graf, string sStringToFit, Size TextRoomAvail, ref Font FontToUse, GraphicsUnit FontUnit)
		{
			SizeF sizeF = Graf.MeasureString(sStringToFit, FontToUse);
			if (!(sizeF.Width <= (float)TextRoomAvail.Width) || !(sizeF.Height <= (float)TextRoomAvail.Height))
			{
				float num = (float)TextRoomAvail.Height / sizeF.Height;
				float num2 = (float)TextRoomAvail.Width / sizeF.Width;
				float num3 = ((!(num < num2)) ? (num3 = num2) : (num3 = num));
				float emSize = FontToUse.Size * num3;
				FontStyle style = FontToUse.Style;
				FontToUse.Dispose();
				FontToUse = new Font(FontToUse.FontFamily, emSize, style, FontUnit);
			}
		}

		private void txtFooterBannerText1_TextChanged(object sender, EventArgs e)
		{
			if (!UsingImportedFooterBanner)
			{
				picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
			}
		}

		private void txtFooterBannerText2_TextChanged(object sender, EventArgs e)
		{
			if (!UsingImportedFooterBanner)
			{
				picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
			}
		}

		private void btnSelectFont1_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = Font1;
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				Font1 = fontDialog.Font;
			}
			if (!UsingImportedFooterBanner)
			{
				picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
			}
		}

		private void btnSelectFont2_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = Font2;
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				Font2 = fontDialog.Font;
			}
			if (!UsingImportedFooterBanner)
			{
				picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
			}
		}

		internal static Image GetBanner(Font font1, Font font2, string text1, string text2, byte brightness)
		{
			Image footer_banner_preview = Resources.footer_banner_preview;
			if (font1 != null && font2 != null && text1 != null && text2 != null)
			{
				using (Graphics graphics = Graphics.FromImage(footer_banner_preview))
				{
					Font FontToUse = new Font(font1, font1.Style);
					Font FontToUse2 = new Font(font2, font2.Style);
					StringFormat stringFormat = new StringFormat();
					stringFormat.Alignment = StringAlignment.Center;
					stringFormat.LineAlignment = StringAlignment.Center;
					StringFormat stringFormat2 = new StringFormat();
					stringFormat2.Alignment = StringAlignment.Center;
					stringFormat2.LineAlignment = StringAlignment.Center;
					graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
					SolidBrush brush = new SolidBrush(Color.FromArgb(brightness, brightness, brightness));
					if (text2.Trim() == "")
					{
						Rectangle rectangle = new Rectangle(93, 4, 159, 56);
						Rectangle rectangle2 = new Rectangle(93, 56, 159, 0);
						FindGoodFont(graphics, text1, rectangle.Size, ref FontToUse, GraphicsUnit.Pixel);
						graphics.DrawString(text1, FontToUse, brush, rectangle, stringFormat);
					}
					else
					{
						Rectangle rectangle2 = new Rectangle(93, 44, 159, 18);
						Rectangle rectangle = new Rectangle(93, 4, 159, 40);
						FindGoodFont(graphics, text1, rectangle.Size, ref FontToUse, GraphicsUnit.Pixel);
						FindGoodFont(graphics, text2, rectangle2.Size, ref FontToUse2, GraphicsUnit.Pixel);
						graphics.DrawString(text1, FontToUse, brush, rectangle, stringFormat);
						graphics.DrawString(text2, FontToUse2, brush, rectangle2, stringFormat2);
					}
				}
			}
			return footer_banner_preview;
		}

		private void txtBrightness_TextChanged(object sender, EventArgs e)
		{
			try
			{
				int num = Convert.ToInt32(txtBrightness.Text);
				if (num < 0)
				{
					num = 0;
					txtBrightness.Text = "0";
				}
				else if (num > 255)
				{
					num = 255;
					txtBrightness.Text = "255";
				}
				trkBrightness.Value = num;
			}
			catch
			{
				txtBrightness.Text = "0";
			}
			if (!UsingImportedFooterBanner)
			{
				picFooterBanner.Image = GetBanner(Font1, Font2, txtFooterBannerText1.Text, txtFooterBannerText2.Text, (byte)trkBrightness.Value);
			}
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void radCreateFooterBanner_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radCreateFooterBanner.Checked)
			{
				UsingImportedFooterBanner = false;
			}
		}

		private void radImportFooterBanner_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radImportFooterBanner.Checked)
			{
				if (ImportFooterBanner() == 0)
				{
					UsingImportedFooterBanner = true;
				}
				else
				{
					UsingImportedFooterBanner = false;
				}
			}
		}

		private int ImportFooterBanner()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_images;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathImportFooterBanner))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathImportFooterBanner;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 256 || bitmap.Height != 64)
					{
						NsuiMessageBox.Show(strings.error_footer_banner_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						return -1;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					return -1;
				}
				ImportedFooterBanner = new Bitmap(bitmap);
				PlatformCommonUtils.ApplicationSettings.LastPathImportFooterBanner = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			return -1;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void frmEditFooterBanner_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				Close();
			}
		}

		private void trkBrightness_ValueChanged(object sender, EventArgs e)
		{
			int value = trkBrightness.Value;
			txtBrightness.Text = value.ToString();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmEditFooterBanner));
			this.picFooterBanner = new System.Windows.Forms.PictureBox();
			this.lblBannerText2 = new System.Windows.Forms.Label();
			this.txtFooterBannerText2 = new System.Windows.Forms.TextBox();
			this.lblBannerText1 = new System.Windows.Forms.Label();
			this.txtFooterBannerText1 = new System.Windows.Forms.TextBox();
			this.btnSelectFont2 = new System.Windows.Forms.Button();
			this.btnSelectFont1 = new System.Windows.Forms.Button();
			this.txtBrightness = new System.Windows.Forms.TextBox();
			this.lblBrightness = new System.Windows.Forms.Label();
			this.trkBrightness = new System.Windows.Forms.TrackBar();
			this.radImportFooterBanner = new System.Windows.Forms.RadioButton();
			this.radCreateFooterBanner = new System.Windows.Forms.RadioButton();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.picFooterBanner).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.trkBrightness).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.picFooterBanner.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.picFooterBanner, "picFooterBanner");
			this.picFooterBanner.Name = "picFooterBanner";
			this.picFooterBanner.TabStop = false;
			componentResourceManager.ApplyResources(this.lblBannerText2, "lblBannerText2");
			this.lblBannerText2.Name = "lblBannerText2";
			this.lblBannerText2.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtFooterBannerText2, "txtFooterBannerText2");
			this.txtFooterBannerText2.Name = "txtFooterBannerText2";
			this.txtFooterBannerText2.TextChanged += new System.EventHandler(txtFooterBannerText1_TextChanged);
			componentResourceManager.ApplyResources(this.lblBannerText1, "lblBannerText1");
			this.lblBannerText1.Name = "lblBannerText1";
			this.lblBannerText1.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtFooterBannerText1, "txtFooterBannerText1");
			this.txtFooterBannerText1.Name = "txtFooterBannerText1";
			this.txtFooterBannerText1.TextChanged += new System.EventHandler(txtFooterBannerText1_TextChanged);
			componentResourceManager.ApplyResources(this.btnSelectFont2, "btnSelectFont2");
			this.btnSelectFont2.Name = "btnSelectFont2";
			this.btnSelectFont2.UseMnemonic = false;
			this.btnSelectFont2.UseVisualStyleBackColor = true;
			this.btnSelectFont2.Click += new System.EventHandler(btnSelectFont2_Click);
			componentResourceManager.ApplyResources(this.btnSelectFont1, "btnSelectFont1");
			this.btnSelectFont1.Name = "btnSelectFont1";
			this.btnSelectFont1.UseMnemonic = false;
			this.btnSelectFont1.UseVisualStyleBackColor = true;
			this.btnSelectFont1.Click += new System.EventHandler(btnSelectFont1_Click);
			componentResourceManager.ApplyResources(this.txtBrightness, "txtBrightness");
			this.txtBrightness.Name = "txtBrightness";
			this.txtBrightness.TextChanged += new System.EventHandler(txtBrightness_TextChanged);
			componentResourceManager.ApplyResources(this.lblBrightness, "lblBrightness");
			this.lblBrightness.Name = "lblBrightness";
			this.lblBrightness.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.trkBrightness, "trkBrightness");
			this.trkBrightness.Maximum = 255;
			this.trkBrightness.Name = "trkBrightness";
			this.trkBrightness.Value = 64;
			this.trkBrightness.ValueChanged += new System.EventHandler(trkBrightness_ValueChanged);
			componentResourceManager.ApplyResources(this.radImportFooterBanner, "radImportFooterBanner");
			this.radImportFooterBanner.Name = "radImportFooterBanner";
			this.radImportFooterBanner.TabStop = true;
			this.radImportFooterBanner.UseMnemonic = false;
			this.radImportFooterBanner.UseVisualStyleBackColor = true;
			this.radImportFooterBanner.CheckedChanged += new System.EventHandler(radImportFooterBanner_CheckedChanged);
			componentResourceManager.ApplyResources(this.radCreateFooterBanner, "radCreateFooterBanner");
			this.radCreateFooterBanner.Checked = true;
			this.radCreateFooterBanner.Name = "radCreateFooterBanner";
			this.radCreateFooterBanner.TabStop = true;
			this.radCreateFooterBanner.UseMnemonic = false;
			this.radCreateFooterBanner.UseVisualStyleBackColor = true;
			this.radCreateFooterBanner.CheckedChanged += new System.EventHandler(radCreateFooterBanner_CheckedChanged);
			componentResourceManager.ApplyResources(this.pictureBox1, "pictureBox1");
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.TabStop = false;
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.radImportFooterBanner);
			base.Controls.Add(this.radCreateFooterBanner);
			base.Controls.Add(this.txtBrightness);
			base.Controls.Add(this.lblBrightness);
			base.Controls.Add(this.trkBrightness);
			base.Controls.Add(this.btnSelectFont2);
			base.Controls.Add(this.btnSelectFont1);
			base.Controls.Add(this.lblBannerText2);
			base.Controls.Add(this.txtFooterBannerText2);
			base.Controls.Add(this.lblBannerText1);
			base.Controls.Add(this.txtFooterBannerText1);
			base.Controls.Add(this.picFooterBanner);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmEditFooterBanner";
			base.KeyDown += new System.Windows.Forms.KeyEventHandler(frmEditFooterBanner_KeyDown);
			((System.ComponentModel.ISupportInitialize)this.picFooterBanner).EndInit();
			((System.ComponentModel.ISupportInitialize)this.trkBrightness).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
