using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmPaletteEditor : Form
	{
		private enum PossibleEdits
		{
			ColorLCD,
			Color0,
			Color1,
			Color2,
			Color3
		}

		public Palette FinalPalette;

		public Palette OriginalPalete;

		private PossibleEdits _actualEditing;

		private bool DoRefresh = true;

		private IContainer components;

		private Button btnCancel;

		private Button btnOk;

		private Button btnPickColor;

		private Label label1;

		private TextBox txtB;

		private TextBox txtG;

		private Label lblNowEditing;

		private TextBox txtR;

		private PictureBox picPreview;

		private PictureBox picLCD;

		private PictureBox picColor0;

		private PictureBox picColor1;

		private PictureBox picColor2;

		private PictureBox picColor3;

		private PictureBox picColorLCD;

		private PossibleEdits ActualEditing
		{
			get
			{
				return _actualEditing;
			}
			set
			{
				_actualEditing = value;
				picColorLCD.BorderStyle = BorderStyle.FixedSingle;
				picColor0.BorderStyle = BorderStyle.FixedSingle;
				picColor1.BorderStyle = BorderStyle.FixedSingle;
				picColor2.BorderStyle = BorderStyle.FixedSingle;
				picColor3.BorderStyle = BorderStyle.FixedSingle;
				Color color;
				switch (value)
				{
				case PossibleEdits.ColorLCD:
					color = FinalPalette.ColorLCD;
					lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "ColorLCD");
					picColorLCD.BorderStyle = BorderStyle.Fixed3D;
					break;
				case PossibleEdits.Color0:
					color = FinalPalette.Color0;
					lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "Color0");
					picColor0.BorderStyle = BorderStyle.Fixed3D;
					break;
				case PossibleEdits.Color1:
					color = FinalPalette.Color1;
					lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "Color1");
					picColor1.BorderStyle = BorderStyle.Fixed3D;
					break;
				case PossibleEdits.Color2:
					color = FinalPalette.Color2;
					lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "Color2");
					picColor2.BorderStyle = BorderStyle.Fixed3D;
					break;
				case PossibleEdits.Color3:
					color = FinalPalette.Color3;
					lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "Color3");
					picColor3.BorderStyle = BorderStyle.Fixed3D;
					break;
				default:
					color = Color.Red;
					break;
				}
				DoRefresh = false;
				txtR.Text = Convert.ToString(color.R);
				txtG.Text = Convert.ToString(color.G);
				txtB.Text = Convert.ToString(color.B);
				DoRefresh = true;
			}
		}

		public frmPaletteEditor(Palette currentPalette, Palette originalPalette, bool editLCDColor)
		{
			InitializeComponent();
			Text = strings.palette_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnOk.Text = strings.dialog_ok;
			btnPickColor.Text = strings.palette_editor_pick_color_button;
			label1.Text = "RGB (0~255):";
			lblNowEditing.Text = string.Format(strings.palette_editor_now_editing_label, "Color0");
			FinalPalette = new Palette(currentPalette);
			OriginalPalete = new Palette(originalPalette);
			picColorLCD.Visible = editLCDColor;
			picLCD.Visible = editLCDColor;
			picColorLCD.BackColor = currentPalette.ColorLCD;
			picColor0.BackColor = currentPalette.Color0;
			picColor1.BackColor = currentPalette.Color1;
			picColor2.BackColor = currentPalette.Color2;
			picColor3.BackColor = currentPalette.Color3;
			ActualEditing = PossibleEdits.Color0;
			txtR.Text = Convert.ToString(FinalPalette.Color0.R);
			txtG.Text = Convert.ToString(FinalPalette.Color0.G);
			txtB.Text = Convert.ToString(FinalPalette.Color0.B);
			RefreshPalette(currentPalette);
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void picColorLCD_Click(object sender, EventArgs e)
		{
			ActualEditing = PossibleEdits.ColorLCD;
		}

		private void picColor0_Click(object sender, EventArgs e)
		{
			ActualEditing = PossibleEdits.Color0;
		}

		private void picColor1_Click(object sender, EventArgs e)
		{
			ActualEditing = PossibleEdits.Color1;
		}

		private void picColor2_Click(object sender, EventArgs e)
		{
			ActualEditing = PossibleEdits.Color2;
		}

		private void picColor3_Click(object sender, EventArgs e)
		{
			ActualEditing = PossibleEdits.Color3;
		}

		private void txtR_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			try
			{
				byte b = Convert.ToByte(txtR.Text);
				if (b < 0)
				{
					b = 0;
					txtR.Text = "0";
				}
				else if (b > byte.MaxValue)
				{
					b = byte.MaxValue;
					txtR.Text = "255";
				}
				switch (ActualEditing)
				{
				case PossibleEdits.ColorLCD:
					FinalPalette.ColorLCD = Color.FromArgb(b, FinalPalette.ColorLCD.G, FinalPalette.ColorLCD.B);
					break;
				case PossibleEdits.Color0:
					FinalPalette.Color0 = Color.FromArgb(b, FinalPalette.Color0.G, FinalPalette.Color0.B);
					break;
				case PossibleEdits.Color1:
					FinalPalette.Color1 = Color.FromArgb(b, FinalPalette.Color1.G, FinalPalette.Color1.B);
					break;
				case PossibleEdits.Color2:
					FinalPalette.Color2 = Color.FromArgb(b, FinalPalette.Color2.G, FinalPalette.Color2.B);
					break;
				case PossibleEdits.Color3:
					FinalPalette.Color3 = Color.FromArgb(b, FinalPalette.Color3.G, FinalPalette.Color3.B);
					break;
				}
				RefreshPalette(FinalPalette);
			}
			catch
			{
				txtR.Text = "0";
			}
		}

		private void txtG_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			try
			{
				byte b = Convert.ToByte(txtG.Text);
				if (b < 0)
				{
					b = 0;
					txtG.Text = "0";
				}
				else if (b > byte.MaxValue)
				{
					b = byte.MaxValue;
					txtG.Text = "255";
				}
				switch (ActualEditing)
				{
				case PossibleEdits.ColorLCD:
					FinalPalette.ColorLCD = Color.FromArgb(FinalPalette.ColorLCD.R, b, FinalPalette.ColorLCD.B);
					break;
				case PossibleEdits.Color0:
					FinalPalette.Color0 = Color.FromArgb(FinalPalette.Color0.R, b, FinalPalette.Color0.B);
					break;
				case PossibleEdits.Color1:
					FinalPalette.Color1 = Color.FromArgb(FinalPalette.Color1.R, b, FinalPalette.Color1.B);
					break;
				case PossibleEdits.Color2:
					FinalPalette.Color2 = Color.FromArgb(FinalPalette.Color2.R, b, FinalPalette.Color2.B);
					break;
				case PossibleEdits.Color3:
					FinalPalette.Color3 = Color.FromArgb(FinalPalette.Color3.R, b, FinalPalette.Color3.B);
					break;
				}
				RefreshPalette(FinalPalette);
			}
			catch
			{
				txtG.Text = "0";
			}
		}

		private void txtB_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			try
			{
				byte b = Convert.ToByte(txtB.Text);
				if (b < 0)
				{
					b = 0;
					txtB.Text = "0";
				}
				else if (b > byte.MaxValue)
				{
					b = byte.MaxValue;
					txtB.Text = "255";
				}
				switch (ActualEditing)
				{
				case PossibleEdits.ColorLCD:
					FinalPalette.ColorLCD = Color.FromArgb(FinalPalette.ColorLCD.R, FinalPalette.ColorLCD.G, b);
					break;
				case PossibleEdits.Color0:
					FinalPalette.Color0 = Color.FromArgb(FinalPalette.Color0.R, FinalPalette.Color0.G, b);
					break;
				case PossibleEdits.Color1:
					FinalPalette.Color1 = Color.FromArgb(FinalPalette.Color1.R, FinalPalette.Color1.G, b);
					break;
				case PossibleEdits.Color2:
					FinalPalette.Color2 = Color.FromArgb(FinalPalette.Color2.R, FinalPalette.Color2.G, b);
					break;
				case PossibleEdits.Color3:
					FinalPalette.Color3 = Color.FromArgb(FinalPalette.Color3.R, FinalPalette.Color3.G, b);
					break;
				}
				RefreshPalette(FinalPalette);
			}
			catch
			{
				txtB.Text = "0";
			}
		}

		private void RefreshPalette(Palette palette)
		{
			Bitmap palette_preview = Resources.palette_preview;
			palette_preview = Utils.ApplyPalette(palette_preview, new Palette(Color.FromArgb(255, 255, 255), Color.FromArgb(181, 181, 181), Color.FromArgb(107, 107, 107), Color.FromArgb(0, 0, 0)), FinalPalette);
			picLCD.BackColor = palette.ColorLCD;
			picPreview.Image = palette_preview;
			picColorLCD.BackColor = palette.ColorLCD;
			picColor0.BackColor = palette.Color0;
			picColor1.BackColor = palette.Color1;
			picColor2.BackColor = palette.Color2;
			picColor3.BackColor = palette.Color3;
		}

		private void btnPickColor_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			Color oldColor;
			Color originalColor;
			switch (ActualEditing)
			{
			case PossibleEdits.ColorLCD:
				oldColor = FinalPalette.ColorLCD;
				originalColor = OriginalPalete.ColorLCD;
				break;
			case PossibleEdits.Color0:
				oldColor = FinalPalette.Color0;
				originalColor = OriginalPalete.Color0;
				break;
			case PossibleEdits.Color1:
				oldColor = FinalPalette.Color1;
				originalColor = OriginalPalete.Color1;
				break;
			case PossibleEdits.Color2:
				oldColor = FinalPalette.Color2;
				originalColor = OriginalPalete.Color2;
				break;
			case PossibleEdits.Color3:
				oldColor = FinalPalette.Color3;
				originalColor = OriginalPalete.Color3;
				break;
			default:
				oldColor = Color.Empty;
				originalColor = Color.Empty;
				break;
			}
			colorPickerDialog.OldColor = oldColor;
			colorPickerDialog.OriginalColor = originalColor;
			colorPickerDialog.ShowDialog();
			Color selectedColor = colorPickerDialog.SelectedColor;
			selectedColor = colorPickerDialog.SelectedColor;
			txtR.Text = Convert.ToString(selectedColor.R);
			txtG.Text = Convert.ToString(selectedColor.G);
			txtB.Text = Convert.ToString(selectedColor.B);
			RefreshPalette(FinalPalette);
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmPaletteEditor));
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnPickColor = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txtB = new System.Windows.Forms.TextBox();
			this.txtG = new System.Windows.Forms.TextBox();
			this.lblNowEditing = new System.Windows.Forms.Label();
			this.txtR = new System.Windows.Forms.TextBox();
			this.picPreview = new System.Windows.Forms.PictureBox();
			this.picLCD = new System.Windows.Forms.PictureBox();
			this.picColor0 = new System.Windows.Forms.PictureBox();
			this.picColor1 = new System.Windows.Forms.PictureBox();
			this.picColor2 = new System.Windows.Forms.PictureBox();
			this.picColor3 = new System.Windows.Forms.PictureBox();
			this.picColorLCD = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.picPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picLCD).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picColor3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picColorLCD).BeginInit();
			base.SuspendLayout();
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
			componentResourceManager.ApplyResources(this.btnPickColor, "btnPickColor");
			this.btnPickColor.Name = "btnPickColor";
			this.btnPickColor.UseVisualStyleBackColor = true;
			this.btnPickColor.Click += new System.EventHandler(btnPickColor_Click);
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.txtB, "txtB");
			this.txtB.Name = "txtB";
			this.txtB.TextChanged += new System.EventHandler(txtB_TextChanged);
			componentResourceManager.ApplyResources(this.txtG, "txtG");
			this.txtG.Name = "txtG";
			this.txtG.TextChanged += new System.EventHandler(txtG_TextChanged);
			componentResourceManager.ApplyResources(this.lblNowEditing, "lblNowEditing");
			this.lblNowEditing.Name = "lblNowEditing";
			componentResourceManager.ApplyResources(this.txtR, "txtR");
			this.txtR.Name = "txtR";
			this.txtR.TextChanged += new System.EventHandler(txtR_TextChanged);
			componentResourceManager.ApplyResources(this.picPreview, "picPreview");
			this.picPreview.Name = "picPreview";
			this.picPreview.TabStop = false;
			this.picLCD.Cursor = System.Windows.Forms.Cursors.Default;
			componentResourceManager.ApplyResources(this.picLCD, "picLCD");
			this.picLCD.Name = "picLCD";
			this.picLCD.TabStop = false;
			this.picColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picColor0.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picColor0, "picColor0");
			this.picColor0.Name = "picColor0";
			this.picColor0.TabStop = false;
			this.picColor0.Click += new System.EventHandler(picColor0_Click);
			this.picColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picColor1.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picColor1, "picColor1");
			this.picColor1.Name = "picColor1";
			this.picColor1.TabStop = false;
			this.picColor1.Click += new System.EventHandler(picColor1_Click);
			this.picColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picColor2.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picColor2, "picColor2");
			this.picColor2.Name = "picColor2";
			this.picColor2.TabStop = false;
			this.picColor2.Click += new System.EventHandler(picColor2_Click);
			this.picColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picColor3.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picColor3, "picColor3");
			this.picColor3.Name = "picColor3";
			this.picColor3.TabStop = false;
			this.picColor3.Click += new System.EventHandler(picColor3_Click);
			this.picColorLCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picColorLCD.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picColorLCD, "picColorLCD");
			this.picColorLCD.Name = "picColorLCD";
			this.picColorLCD.TabStop = false;
			this.picColorLCD.Click += new System.EventHandler(picColorLCD_Click);
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.picColor0);
			base.Controls.Add(this.picColor1);
			base.Controls.Add(this.picColor2);
			base.Controls.Add(this.picColor3);
			base.Controls.Add(this.picColorLCD);
			base.Controls.Add(this.btnPickColor);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtB);
			base.Controls.Add(this.txtG);
			base.Controls.Add(this.lblNowEditing);
			base.Controls.Add(this.txtR);
			base.Controls.Add(this.picPreview);
			base.Controls.Add(this.picLCD);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmPaletteEditor";
			((System.ComponentModel.ISupportInitialize)this.picPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picLCD).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picColor3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picColorLCD).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
