using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmOverscanCropEditor : Form
	{
		public enum OverscanCropMode
		{
			MODE_POOR,
			MODE_FULL
		}

		public OverscanCropInfo FinalOverscanCropInfo;

		public OverscanCropInfo OriginalOverscanCropInfo;

		public int InjectionMethod;

		public byte[] RomFile;

		public OverscanCropMode CropMode;

		public Platform Platform;

		private IContainer components;

		private Button btnCancel;

		private Button btnOk;

		private Button btnRestoreOriginal;

		private Button btnTestOverscanCrop;

		private TextBox txtClipUp;

		private Label lblClipUp;

		private TextBox txtClipDown;

		private Label lblClipDown;

		private TextBox txtClipRight;

		private Label lblClipRight;

		private TextBox txtClipLeft;

		private Label lblClipLeft;

		private Panel panelCustomClip;

		private Panel panelPoorOverscan;

		private CheckBox chkOverScanV;

		private CheckBox chkOverScanH;

		public frmOverscanCropEditor(OverscanCropInfo currentOverscanCropInfo, OverscanCropInfo originalOverscanCropInfo, NESInjectionMethod injectionMethod, byte[] romFile = null)
		{
			InitializeComponent();
			Text = strings.overscan_crop_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnOk.Text = strings.dialog_ok;
			chkOverScanH.Text = strings.overscan_crop_editor_crop_left_and_right_checkbox;
			chkOverScanV.Text = strings.overscan_crop_editor_crop_up_and_down_checkbox;
			lblClipUp.Text = strings.overscan_crop_editor_top_clip_label;
			lblClipDown.Text = strings.overscan_crop_editor_bottom_clip_label;
			lblClipLeft.Text = strings.overscan_crop_editor_left_clip_label;
			lblClipRight.Text = strings.overscan_crop_editor_right_clip_label;
			btnRestoreOriginal.Text = strings.color_picker_restore_original_button;
			btnTestOverscanCrop.Text = strings.content_options_gb_test_game_button;
			bool flag = injectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER;
			FinalOverscanCropInfo = new OverscanCropInfo(currentOverscanCropInfo);
			OriginalOverscanCropInfo = new OverscanCropInfo(originalOverscanCropInfo);
			InjectionMethod = (int)injectionMethod;
			RomFile = romFile;
			CropMode = ((!flag) ? OverscanCropMode.MODE_FULL : OverscanCropMode.MODE_POOR);
			Platform = Platform.PLATFORM_NES;
			btnTestOverscanCrop.Visible = romFile != null;
			ApplyValuesToInterface(FinalOverscanCropInfo);
			switch (CropMode)
			{
			case OverscanCropMode.MODE_FULL:
				panelCustomClip.Visible = true;
				panelPoorOverscan.Visible = false;
				break;
			case OverscanCropMode.MODE_POOR:
				panelCustomClip.Visible = false;
				panelPoorOverscan.Visible = true;
				break;
			}
		}

		public frmOverscanCropEditor(OverscanCropInfo currentOverscanCropInfo, OverscanCropInfo originalOverscanCropInfo, FDSInjectionMethod injectionMethod, byte[] romFile = null)
		{
			InitializeComponent();
			Text = strings.overscan_crop_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnOk.Text = strings.dialog_ok;
			chkOverScanH.Text = strings.overscan_crop_editor_crop_left_and_right_checkbox;
			chkOverScanV.Text = strings.overscan_crop_editor_crop_up_and_down_checkbox;
			lblClipUp.Text = strings.overscan_crop_editor_top_clip_label;
			lblClipDown.Text = strings.overscan_crop_editor_bottom_clip_label;
			lblClipLeft.Text = strings.overscan_crop_editor_left_clip_label;
			lblClipRight.Text = strings.overscan_crop_editor_right_clip_label;
			btnRestoreOriginal.Text = strings.color_picker_restore_original_button;
			btnTestOverscanCrop.Text = strings.content_options_gb_test_game_button;
			bool flag = injectionMethod == FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || injectionMethod == FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || injectionMethod == FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER;
			FinalOverscanCropInfo = new OverscanCropInfo(currentOverscanCropInfo);
			OriginalOverscanCropInfo = new OverscanCropInfo(originalOverscanCropInfo);
			InjectionMethod = (int)injectionMethod;
			RomFile = romFile;
			CropMode = ((!flag) ? OverscanCropMode.MODE_FULL : OverscanCropMode.MODE_POOR);
			Platform = Platform.PLATFORM_FDS;
			btnTestOverscanCrop.Visible = romFile != null;
			ApplyValuesToInterface(FinalOverscanCropInfo);
			switch (CropMode)
			{
			case OverscanCropMode.MODE_FULL:
				panelCustomClip.Visible = true;
				panelPoorOverscan.Visible = false;
				break;
			case OverscanCropMode.MODE_POOR:
				panelCustomClip.Visible = false;
				panelPoorOverscan.Visible = true;
				break;
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void ApplyValuesToInterface(OverscanCropInfo overscanCropInfo)
		{
			chkOverScanH.Checked = overscanCropInfo.OverscanH;
			chkOverScanV.Checked = overscanCropInfo.OverscanV;
			txtClipUp.Text = overscanCropInfo.ClipUp.ToString();
			txtClipDown.Text = overscanCropInfo.ClipDown.ToString();
			txtClipLeft.Text = overscanCropInfo.ClipLeft.ToString();
			txtClipRight.Text = overscanCropInfo.ClipRight.ToString();
		}

		private void btnTestOverscanCrop_Click(object sender, EventArgs e)
		{
			string workPath = Utils.PrepareAndGetTempFolder();
			Platform platform = Platform;
			if ((uint)platform <= 1u)
			{
				File.WriteAllBytes(workPath + "\\nestopia.exe", Resources.tool_nestopia);
				Directory.CreateDirectory(workPath + "\\language");
				File.WriteAllBytes(workPath + "\\language\\english.nlg", Resources.tool_nestopia_language_english);
				File.WriteAllBytes(workPath + "\\rom.nes", RomFile);
				ProcessStartInfo processStartInfo = new ProcessStartInfo(workPath + "\\nestopia.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = workPath;
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				if (CropMode == OverscanCropMode.MODE_POOR)
				{
					processStartInfo.Arguments = "rom.nes -video ntsc left : " + (FinalOverscanCropInfo.OverscanH ? 8 : 0) + " -video ntsc right : " + (255 - (FinalOverscanCropInfo.OverscanH ? 8 : 0)) + " -video ntsc top : " + (FinalOverscanCropInfo.OverscanV ? 8 : 0) + " -video ntsc bottom : " + (239 - (FinalOverscanCropInfo.OverscanV ? 8 : 0)) + " -video pal left : " + (FinalOverscanCropInfo.OverscanH ? 8 : 0) + " -video pal right : " + (255 - (FinalOverscanCropInfo.OverscanH ? 8 : 0)) + " -video pal top : " + (FinalOverscanCropInfo.OverscanV ? 8 : 0) + " -video pal bottom : " + (239 - (FinalOverscanCropInfo.OverscanV ? 8 : 0)) + " -input pad1 a : \"Z\" -input pad1 b : \"X\"";
				}
				else if (CropMode == OverscanCropMode.MODE_FULL)
				{
					processStartInfo.Arguments = "rom.nes -video ntsc left : " + FinalOverscanCropInfo.ClipLeft + " -video ntsc right : " + (255 - FinalOverscanCropInfo.ClipRight) + " -video ntsc top : " + FinalOverscanCropInfo.ClipUp + " -video ntsc bottom : " + (239 - FinalOverscanCropInfo.ClipDown) + " -video pal left : " + FinalOverscanCropInfo.ClipLeft + " -video pal right : " + (255 - FinalOverscanCropInfo.ClipRight) + " -video pal top : " + FinalOverscanCropInfo.ClipUp + " -video pal bottom : " + (239 - FinalOverscanCropInfo.ClipDown) + " -input pad1 a : \"Z\" -input pad1 b : \"X\"";
				}
				Process process = Process.Start(processStartInfo);
				process.EnableRaisingEvents = true;
				process.Exited += delegate
				{
					try
					{
						Directory.Delete(workPath, recursive: true);
					}
					catch
					{
					}
				};
				return;
			}
			throw new Exception("Not implemented.");
		}

		private void btnRestoreOriginal_Click(object sender, EventArgs e)
		{
			ApplyValuesToInterface(OriginalOverscanCropInfo);
		}

		private void txtClipUp_TextChanged(object sender, EventArgs e)
		{
			if (CropMode != OverscanCropMode.MODE_FULL)
			{
				return;
			}
			char[] array = txtClipUp.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtClipUp.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 120)
				{
					txtClipUp.Text = 120.ToString();
				}
				else
				{
					FinalOverscanCropInfo.ClipUp = num;
				}
			}
			catch
			{
				txtClipUp.Text = "0";
			}
		}

		private void txtClipDown_TextChanged(object sender, EventArgs e)
		{
			if (CropMode != OverscanCropMode.MODE_FULL)
			{
				return;
			}
			char[] array = txtClipDown.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtClipDown.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 120)
				{
					txtClipDown.Text = 120.ToString();
				}
				else
				{
					FinalOverscanCropInfo.ClipDown = num;
				}
			}
			catch
			{
				txtClipDown.Text = "0";
			}
		}

		private void txtClipLeft_TextChanged(object sender, EventArgs e)
		{
			if (CropMode != OverscanCropMode.MODE_FULL)
			{
				return;
			}
			char[] array = txtClipLeft.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtClipLeft.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 128)
				{
					txtClipLeft.Text = 128.ToString();
				}
				else
				{
					FinalOverscanCropInfo.ClipLeft = num;
				}
			}
			catch
			{
				txtClipLeft.Text = "0";
			}
		}

		private void txtClipRight_TextChanged(object sender, EventArgs e)
		{
			if (CropMode != OverscanCropMode.MODE_FULL)
			{
				return;
			}
			char[] array = txtClipRight.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtClipRight.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 128)
				{
					txtClipRight.Text = 128.ToString();
				}
				else
				{
					FinalOverscanCropInfo.ClipRight = num;
				}
			}
			catch
			{
				txtClipRight.Text = "0";
			}
		}

		private void chkOverScanH_CheckedChanged(object sender, EventArgs e)
		{
			if (CropMode == OverscanCropMode.MODE_POOR)
			{
				FinalOverscanCropInfo.OverscanH = chkOverScanH.Checked;
			}
		}

		private void chkOverScanV_CheckedChanged(object sender, EventArgs e)
		{
			if (CropMode == OverscanCropMode.MODE_POOR)
			{
				FinalOverscanCropInfo.OverscanV = chkOverScanV.Checked;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmOverscanCropEditor));
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnRestoreOriginal = new System.Windows.Forms.Button();
			this.btnTestOverscanCrop = new System.Windows.Forms.Button();
			this.txtClipUp = new System.Windows.Forms.TextBox();
			this.lblClipUp = new System.Windows.Forms.Label();
			this.txtClipDown = new System.Windows.Forms.TextBox();
			this.lblClipDown = new System.Windows.Forms.Label();
			this.txtClipRight = new System.Windows.Forms.TextBox();
			this.lblClipRight = new System.Windows.Forms.Label();
			this.txtClipLeft = new System.Windows.Forms.TextBox();
			this.lblClipLeft = new System.Windows.Forms.Label();
			this.panelCustomClip = new System.Windows.Forms.Panel();
			this.panelPoorOverscan = new System.Windows.Forms.Panel();
			this.chkOverScanV = new System.Windows.Forms.CheckBox();
			this.chkOverScanH = new System.Windows.Forms.CheckBox();
			this.panelCustomClip.SuspendLayout();
			this.panelPoorOverscan.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			componentResourceManager.ApplyResources(this.btnRestoreOriginal, "btnRestoreOriginal");
			this.btnRestoreOriginal.Name = "btnRestoreOriginal";
			this.btnRestoreOriginal.UseMnemonic = false;
			this.btnRestoreOriginal.UseVisualStyleBackColor = true;
			this.btnRestoreOriginal.Click += new System.EventHandler(btnRestoreOriginal_Click);
			componentResourceManager.ApplyResources(this.btnTestOverscanCrop, "btnTestOverscanCrop");
			this.btnTestOverscanCrop.Name = "btnTestOverscanCrop";
			this.btnTestOverscanCrop.UseMnemonic = false;
			this.btnTestOverscanCrop.UseVisualStyleBackColor = true;
			this.btnTestOverscanCrop.Click += new System.EventHandler(btnTestOverscanCrop_Click);
			componentResourceManager.ApplyResources(this.txtClipUp, "txtClipUp");
			this.txtClipUp.Name = "txtClipUp";
			this.txtClipUp.TextChanged += new System.EventHandler(txtClipUp_TextChanged);
			this.lblClipUp.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblClipUp, "lblClipUp");
			this.lblClipUp.Name = "lblClipUp";
			this.lblClipUp.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtClipDown, "txtClipDown");
			this.txtClipDown.Name = "txtClipDown";
			this.txtClipDown.TextChanged += new System.EventHandler(txtClipDown_TextChanged);
			this.lblClipDown.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblClipDown, "lblClipDown");
			this.lblClipDown.Name = "lblClipDown";
			this.lblClipDown.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtClipRight, "txtClipRight");
			this.txtClipRight.Name = "txtClipRight";
			this.txtClipRight.TextChanged += new System.EventHandler(txtClipRight_TextChanged);
			this.lblClipRight.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblClipRight, "lblClipRight");
			this.lblClipRight.Name = "lblClipRight";
			this.lblClipRight.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtClipLeft, "txtClipLeft");
			this.txtClipLeft.Name = "txtClipLeft";
			this.txtClipLeft.TextChanged += new System.EventHandler(txtClipLeft_TextChanged);
			this.lblClipLeft.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblClipLeft, "lblClipLeft");
			this.lblClipLeft.Name = "lblClipLeft";
			this.lblClipLeft.UseMnemonic = false;
			this.panelCustomClip.Controls.Add(this.txtClipDown);
			this.panelCustomClip.Controls.Add(this.txtClipRight);
			this.panelCustomClip.Controls.Add(this.txtClipUp);
			this.panelCustomClip.Controls.Add(this.txtClipLeft);
			this.panelCustomClip.Controls.Add(this.lblClipLeft);
			this.panelCustomClip.Controls.Add(this.lblClipRight);
			this.panelCustomClip.Controls.Add(this.lblClipUp);
			this.panelCustomClip.Controls.Add(this.lblClipDown);
			componentResourceManager.ApplyResources(this.panelCustomClip, "panelCustomClip");
			this.panelCustomClip.Name = "panelCustomClip";
			this.panelPoorOverscan.Controls.Add(this.chkOverScanV);
			this.panelPoorOverscan.Controls.Add(this.chkOverScanH);
			componentResourceManager.ApplyResources(this.panelPoorOverscan, "panelPoorOverscan");
			this.panelPoorOverscan.Name = "panelPoorOverscan";
			this.chkOverScanV.BackColor = System.Drawing.Color.Transparent;
			this.chkOverScanV.Checked = true;
			this.chkOverScanV.CheckState = System.Windows.Forms.CheckState.Checked;
			componentResourceManager.ApplyResources(this.chkOverScanV, "chkOverScanV");
			this.chkOverScanV.Name = "chkOverScanV";
			this.chkOverScanV.UseMnemonic = false;
			this.chkOverScanV.UseVisualStyleBackColor = false;
			this.chkOverScanV.CheckedChanged += new System.EventHandler(chkOverScanV_CheckedChanged);
			this.chkOverScanH.BackColor = System.Drawing.Color.Transparent;
			this.chkOverScanH.Checked = true;
			this.chkOverScanH.CheckState = System.Windows.Forms.CheckState.Checked;
			componentResourceManager.ApplyResources(this.chkOverScanH, "chkOverScanH");
			this.chkOverScanH.Name = "chkOverScanH";
			this.chkOverScanH.UseMnemonic = false;
			this.chkOverScanH.UseVisualStyleBackColor = false;
			this.chkOverScanH.CheckedChanged += new System.EventHandler(chkOverScanH_CheckedChanged);
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.btnTestOverscanCrop);
			base.Controls.Add(this.btnRestoreOriginal);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.panelCustomClip);
			base.Controls.Add(this.panelPoorOverscan);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmOverscanCropEditor";
			this.panelCustomClip.ResumeLayout(false);
			this.panelCustomClip.PerformLayout();
			this.panelPoorOverscan.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
