using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS.GBA
{
	public class frmGBAContentOptionsEditor : Form
	{
		private GBAInjectionMethod InjectionMethod;

		private bool DoRefresh = true;

		private IContainer components;

		private Label lblGhosting;

		private Panel panelVCScreenSettings;

		private Label lblColorConfig;

		private Label lblActualGhosting;

		private TrackBar trkGhosting;

		private CheckBox chkApplySleepPatch;

		private CheckBox chkSleepButtonA;

		private CheckBox chkSleepButtonB;

		private CheckBox chkSleepButtonSelect;

		private CheckBox chkSleepButtonStart;

		private CheckBox chkSleepButtonRight;

		private CheckBox chkSleepButtonLeft;

		private CheckBox chkSleepButtonUp;

		private CheckBox chkSleepButtonDown;

		private CheckBox chkSleepButtonR;

		private CheckBox chkSleepButtonL;

		private Panel panelRebootPatchButtonCombo;

		private Label lblRebootButtonCombo;

		private CheckBox chkRebootButtonA;

		private CheckBox chkRebootButtonB;

		private CheckBox chkRebootButtonSelect;

		private CheckBox chkRebootButtonStart;

		private CheckBox chkRebootButtonRight;

		private CheckBox chkRebootButtonLeft;

		private CheckBox chkRebootButtonUp;

		private CheckBox chkRebootButtonDown;

		private CheckBox chkRebootButtonL;

		private CheckBox chkRebootButtonR;

		private CheckBox chkApplyRebootPatch;

		private Panel panelSleepPatchButtonCombo;

		private CheckBox chkWakeUpButtonL;

		private Label lblWakeUpButtonCombo;

		private CheckBox chkWakeUpButtonR;

		private Label lblSleepButtonCombo;

		private CheckBox chkWakeUpButtonDown;

		private CheckBox chkWakeUpButtonUp;

		private CheckBox chkWakeUpButtonLeft;

		private CheckBox chkWakeUpButtonRight;

		private CheckBox chkWakeUpButtonStart;

		private CheckBox chkWakeUpButtonSelect;

		private CheckBox chkWakeUpButtonB;

		private CheckBox chkWakeUpButtonA;

		private GroupBox groupScreenSize;

		private RadioButton radRecommendedResolution;

		private Label lblCustomHeight;

		private TextBox txtCustomResolutionHeight;

		private RadioButton radFullScreenResolution;

		private TextBox txtCustomResolutionWidth;

		private PictureBoxWithInterpolationMode picScreenPreview;

		private PictureBox pic3DSBackground;

		private Label lblCustomWidth;

		private RadioButton radPixelPerfectResolution;

		private RadioButton radCustomResolution;

		private CheckBox chkEnableBilinearFilter;

		private GroupBox groupEmulatorSettings;

		private CheckBox chkAutoSaveLoadState;

		private CheckBox chkEnableRewind;

		public ComboBox comboBottomScreen;

		private Label lblBottomScreen;

		private PictureBox picBottomScreenPreview;

		private Button btnEditCoreOptions;

		private Button btnEditButtonsLayout;

		private Label lblWarningRewind;

		private Panel panelSleepAndResetPatch;

		private Button btnCancel;

		private Button btnOk;

		public ComboBox comboColorConfig;

		public ContentOptions FinalContentOptions { get; set; }

		public frmGBAContentOptionsEditor(GBAInjectionMethod injectionMethod, ContentOptions contentOptions)
		{
			InitializeComponent();
			bool flag = injectionMethod == GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER || injectionMethod == GBAInjectionMethod.METHOD_RETROARCH_MGBA_FORWARDER;
			Text = strings.content_options_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnEditButtonsLayout.Text = strings.content_options_edit_buttons_layout_button;
			btnEditCoreOptions.Text = strings.content_options_edit_core_options_button;
			btnOk.Text = strings.dialog_ok;
			chkApplyRebootPatch.Text = strings.injector_apply_reboot_patch_checkbox;
			chkApplySleepPatch.Text = strings.injector_apply_sleep_patch_checkbox;
			PlatformCommonUtils.RegisterTooltip(chkAutoSaveLoadState, strings.tooltip_content_options_auto_save_load_checkbox).Text = strings.content_options_auto_save_load_checkbox;
			chkEnableBilinearFilter.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableRewind.Text = strings.content_options_enable_rewind_checkbox;
			chkRebootButtonA.Text = "A";
			chkRebootButtonB.Text = "B";
			chkRebootButtonDown.Text = "Down";
			chkRebootButtonL.Text = "L";
			chkRebootButtonLeft.Text = "Left";
			chkRebootButtonR.Text = "R";
			chkRebootButtonRight.Text = "Right";
			chkRebootButtonSelect.Text = "SELECT";
			chkRebootButtonStart.Text = "START";
			chkRebootButtonUp.Text = "Up";
			chkSleepButtonA.Text = "A";
			chkSleepButtonB.Text = "B";
			chkSleepButtonDown.Text = "Down";
			chkSleepButtonL.Text = "L";
			chkSleepButtonLeft.Text = "Left";
			chkSleepButtonR.Text = "R";
			chkSleepButtonRight.Text = "Right";
			chkSleepButtonSelect.Text = "SELECT";
			chkSleepButtonStart.Text = "START";
			chkSleepButtonUp.Text = "Up";
			chkWakeUpButtonA.Text = "A";
			chkWakeUpButtonB.Text = "B";
			chkWakeUpButtonDown.Text = "Down";
			chkWakeUpButtonL.Text = "L";
			chkWakeUpButtonLeft.Text = "Left";
			chkWakeUpButtonR.Text = "R";
			chkWakeUpButtonRight.Text = "Right";
			chkWakeUpButtonSelect.Text = "SELECT";
			chkWakeUpButtonStart.Text = "START";
			chkWakeUpButtonUp.Text = "Up";
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreen.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			comboColorConfig.Items.Add(strings.content_options_gba_color_config_original_radiobutton);
			comboColorConfig.Items.Add(strings.content_options_gba_color_config_dark1_radiobutton);
			comboColorConfig.Items.Add(strings.content_options_gba_color_config_dark2_radiobutton);
			GroupBox groupBox = groupEmulatorSettings;
			string text;
			if (!flag)
			{
				if (injectionMethod != 0)
				{
					throw new Exception("Not implemented.");
				}
				text = strings.content_options_vc_options_groupbox;
			}
			else
			{
				text = strings.content_options_retroarch_settings_groupbox;
			}
			groupBox.Text = text;
			groupScreenSize.Text = strings.content_options_screen_size_groupbox;
			lblBottomScreen.Text = strings.content_options_bottom_screen_label;
			lblColorConfig.Text = strings.content_options_gba_color_config_label;
			lblCustomHeight.Text = strings.content_options_height_label;
			lblCustomWidth.Text = strings.content_options_width_label;
			lblGhosting.Text = strings.content_options_gba_ghosting_label;
			lblRebootButtonCombo.Text = strings.content_options_gba_reset_button_combo_label;
			lblSleepButtonCombo.Text = strings.content_options_gba_sleep_button_combo_label;
			lblWakeUpButtonCombo.Text = strings.content_options_gba_wake_up_button_combo_label;
			lblWarningRewind.Text = strings.content_options_warning_rewind_lag_label;
			radCustomResolution.Text = strings.content_options_screen_custom_size_radiobutton;
			radFullScreenResolution.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radPixelPerfectResolution.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolution.Text = string.Format("{0} (" + frmGBAInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGBAInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			txtCustomResolutionWidth.Text = "400";
			txtCustomResolutionHeight.Text = "240";
			InjectionMethod = injectionMethod;
			FinalContentOptions = new ContentOptions(contentOptions);
			switch (injectionMethod)
			{
			case GBAInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				base.ClientSize = new Size(898, 503);
				chkEnableBilinearFilter.Visible = false;
				lblBottomScreen.Visible = false;
				comboBottomScreen.Visible = false;
				picBottomScreenPreview.Visible = false;
				chkAutoSaveLoadState.Visible = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				btnEditButtonsLayout.Visible = false;
				btnEditCoreOptions.Visible = false;
				radPixelPerfectResolution.Visible = false;
				radRecommendedResolution.Visible = false;
				radFullScreenResolution.Visible = false;
				radCustomResolution.Visible = false;
				lblCustomWidth.Visible = false;
				lblCustomHeight.Visible = false;
				txtCustomResolutionWidth.Visible = false;
				txtCustomResolutionHeight.Visible = false;
				comboColorConfig.SelectedIndex = (int)contentOptions.ScreenColorConfig;
				trkGhosting.Value = contentOptions.ScreenGhostingMode;
				lblActualGhosting.Text = contentOptions.ScreenGhostingMode.ToString();
				chkApplySleepPatch.Checked = contentOptions.ApplySleepPatch;
				chkApplyRebootPatch.Checked = contentOptions.ApplyRebootPatch;
				chkSleepButtonA.Checked = contentOptions.SleepButtonCombo.UsingA;
				chkSleepButtonB.Checked = contentOptions.SleepButtonCombo.UsingB;
				chkSleepButtonSelect.Checked = contentOptions.SleepButtonCombo.UsingSelect;
				chkSleepButtonStart.Checked = contentOptions.SleepButtonCombo.UsingStart;
				chkSleepButtonUp.Checked = contentOptions.SleepButtonCombo.UsingUp;
				chkSleepButtonDown.Checked = contentOptions.SleepButtonCombo.UsingDown;
				chkSleepButtonLeft.Checked = contentOptions.SleepButtonCombo.UsingLeft;
				chkSleepButtonRight.Checked = contentOptions.SleepButtonCombo.UsingRight;
				chkSleepButtonL.Checked = contentOptions.SleepButtonCombo.UsingL;
				chkSleepButtonR.Checked = contentOptions.SleepButtonCombo.UsingR;
				chkWakeUpButtonA.Checked = contentOptions.WakeUpButtonCombo.UsingA;
				chkWakeUpButtonB.Checked = contentOptions.WakeUpButtonCombo.UsingB;
				chkWakeUpButtonSelect.Checked = contentOptions.WakeUpButtonCombo.UsingSelect;
				chkWakeUpButtonStart.Checked = contentOptions.WakeUpButtonCombo.UsingStart;
				chkWakeUpButtonUp.Checked = contentOptions.WakeUpButtonCombo.UsingUp;
				chkWakeUpButtonDown.Checked = contentOptions.WakeUpButtonCombo.UsingDown;
				chkWakeUpButtonLeft.Checked = contentOptions.WakeUpButtonCombo.UsingLeft;
				chkWakeUpButtonRight.Checked = contentOptions.WakeUpButtonCombo.UsingRight;
				chkWakeUpButtonL.Checked = contentOptions.WakeUpButtonCombo.UsingL;
				chkWakeUpButtonR.Checked = contentOptions.WakeUpButtonCombo.UsingR;
				chkRebootButtonA.Checked = contentOptions.RebootButtonCombo.UsingA;
				chkRebootButtonB.Checked = contentOptions.RebootButtonCombo.UsingB;
				chkRebootButtonSelect.Checked = contentOptions.RebootButtonCombo.UsingSelect;
				chkRebootButtonStart.Checked = contentOptions.RebootButtonCombo.UsingStart;
				chkRebootButtonUp.Checked = contentOptions.RebootButtonCombo.UsingUp;
				chkRebootButtonDown.Checked = contentOptions.RebootButtonCombo.UsingDown;
				chkRebootButtonLeft.Checked = contentOptions.RebootButtonCombo.UsingLeft;
				chkRebootButtonRight.Checked = contentOptions.RebootButtonCombo.UsingRight;
				chkRebootButtonL.Checked = contentOptions.RebootButtonCombo.UsingL;
				chkRebootButtonR.Checked = contentOptions.RebootButtonCombo.UsingR;
				break;
			case GBAInjectionMethod.METHOD_RETROARCH_MGBA_FORWARDER:
			case GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER:
			{
				base.ClientSize = new Size(898, 412);
				panelVCScreenSettings.Visible = false;
				panelSleepAndResetPatch.Visible = false;
				chkEnableBilinearFilter.Checked = contentOptions.BilinearFilter;
				SelectAppropriateBottomScreen();
				chkAutoSaveLoadState.Checked = contentOptions.AutomaticSaveAndLoad;
				chkEnableRewind.Checked = contentOptions.RewindFeature;
				int width = contentOptions.ScreenSize.Width;
				int height = contentOptions.ScreenSize.Height;
				if (width == frmGBAInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGBAInject.PIXEL_PERFECT_RESOLUTION.Height)
				{
					radPixelPerfectResolution.Checked = true;
					break;
				}
				if (width == frmGBAInject.RECOMMENDED_RESOLUTION.Width && height == frmGBAInject.RECOMMENDED_RESOLUTION.Height)
				{
					radRecommendedResolution.Checked = true;
					break;
				}
				if (width == 400 && height == 240)
				{
					radFullScreenResolution.Checked = true;
					break;
				}
				radCustomResolution.Checked = true;
				txtCustomResolutionWidth.Text = width.ToString();
				txtCustomResolutionHeight.Text = height.ToString();
				break;
			}
			}
		}

		private void SelectAppropriateBottomScreen()
		{
			DoRefresh = false;
			picBottomScreenPreview.Image = FinalContentOptions.BottomScreenImage;
			Bitmap bottomScreenImage = FinalContentOptions.BottomScreenImage;
			if (bottomScreenImage == null)
			{
				comboBottomScreen.SelectedIndex = 0;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_en))
			{
				comboBottomScreen.SelectedIndex = 1;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_de))
			{
				comboBottomScreen.SelectedIndex = 2;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_es))
			{
				comboBottomScreen.SelectedIndex = 3;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_fr))
			{
				comboBottomScreen.SelectedIndex = 4;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_it))
			{
				comboBottomScreen.SelectedIndex = 5;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_ja))
			{
				comboBottomScreen.SelectedIndex = 6;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_nl))
			{
				comboBottomScreen.SelectedIndex = 7;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_pt))
			{
				comboBottomScreen.SelectedIndex = 8;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.bottom_ru))
			{
				comboBottomScreen.SelectedIndex = 9;
			}
			else
			{
				comboBottomScreen.SelectedIndex = 10;
			}
			DoRefresh = true;
		}

		private void radPixelPerfectResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radPixelPerfectResolution.Checked)
			{
				picScreenPreview.Width = frmGBAInject.PIXEL_PERFECT_RESOLUTION.Width;
				picScreenPreview.Height = frmGBAInject.PIXEL_PERFECT_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
		}

		private void radRecommendedResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radRecommendedResolution.Checked)
			{
				picScreenPreview.Width = frmGBAInject.RECOMMENDED_RESOLUTION.Width;
				picScreenPreview.Height = frmGBAInject.RECOMMENDED_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
		}

		private void radFullScreenResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radFullScreenResolution.Checked)
			{
				picScreenPreview.Width = 400;
				picScreenPreview.Height = 240;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
		}

		private void radCustomResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radCustomResolution.Checked)
			{
				txtCustomResolutionWidth.Enabled = true;
				txtCustomResolutionHeight.Enabled = true;
				picScreenPreview.Width = Convert.ToInt32(txtCustomResolutionWidth.Text);
				picScreenPreview.Height = Convert.ToInt32(txtCustomResolutionHeight.Text);
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
			else
			{
				txtCustomResolutionWidth.Enabled = false;
				txtCustomResolutionHeight.Enabled = false;
			}
		}

		private void txtCustomResolutionWidth_TextChanged(object sender, EventArgs e)
		{
			if (!radCustomResolution.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidth.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidth.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidth.Text = 400.ToString();
					return;
				}
				picScreenPreview.Width = num;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
			catch
			{
				txtCustomResolutionWidth.Text = "0";
			}
		}

		private void txtCustomResolutionHeight_TextChanged(object sender, EventArgs e)
		{
			if (!radCustomResolution.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeight.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeight.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 240)
				{
					txtCustomResolutionHeight.Text = 240.ToString();
					return;
				}
				picScreenPreview.Height = num;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
			catch
			{
				txtCustomResolutionHeight.Text = "0";
			}
		}

		private void chkEnableBilinearFilter_CheckedChanged(object sender, EventArgs e)
		{
			if (chkEnableBilinearFilter.Checked)
			{
				picScreenPreview.InterpolationMode = InterpolationMode.Bilinear;
			}
			else
			{
				picScreenPreview.InterpolationMode = InterpolationMode.NearestNeighbor;
			}
			FinalContentOptions.BilinearFilter = chkEnableBilinearFilter.Checked;
			picScreenPreview.Refresh();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnEditButtonsLayout_Click(object sender, EventArgs e)
		{
			frmButtonRemapper frmButtonRemapper = new frmButtonRemapper(FinalContentOptions.ButtonsLayout, Platform.PLATFORM_GBA);
			if (frmButtonRemapper.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.ButtonsLayout = frmButtonRemapper.FinalMapping;
			}
			frmButtonRemapper.Dispose();
		}

		private void comboBottomScreen_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			Bitmap bitmap = null;
			switch (comboBottomScreen.SelectedIndex)
			{
			case 0:
				bitmap = null;
				break;
			case 1:
				bitmap = Resources.bottom_en;
				break;
			case 2:
				bitmap = Resources.bottom_de;
				break;
			case 3:
				bitmap = Resources.bottom_es;
				break;
			case 4:
				bitmap = Resources.bottom_fr;
				break;
			case 5:
				bitmap = Resources.bottom_it;
				break;
			case 6:
				bitmap = Resources.bottom_ja;
				break;
			case 7:
				bitmap = Resources.bottom_nl;
				break;
			case 8:
				bitmap = Resources.bottom_pt;
				break;
			case 9:
				bitmap = Resources.bottom_ru;
				break;
			case 10:
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA;
				}
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						bitmap = new Bitmap(openFileDialog.FileName);
						if (bitmap.Width != 320 || bitmap.Height != 240)
						{
							NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
							SelectAppropriateBottomScreen();
							return;
						}
					}
					catch (Exception ex)
					{
						NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						SelectAppropriateBottomScreen();
						return;
					}
					PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
					break;
				}
				SelectAppropriateBottomScreen();
				return;
			}
			}
			if (FinalContentOptions.BottomScreenImage != null)
			{
				FinalContentOptions.BottomScreenImage.Dispose();
			}
			if (bitmap != null)
			{
				FinalContentOptions.BottomScreenImage = new Bitmap(320, 240, PixelFormat.Format24bppRgb);
				using (Graphics graphics = Graphics.FromImage(FinalContentOptions.BottomScreenImage))
				{
					graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalContentOptions.BottomScreenImage.Width, FinalContentOptions.BottomScreenImage.Height));
				}
				bitmap.Dispose();
			}
			else
			{
				FinalContentOptions.BottomScreenImage = null;
			}
			picBottomScreenPreview.Image = FinalContentOptions.BottomScreenImage;
		}

		private void chkEnableRewind_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RewindFeature = chkEnableRewind.Checked;
		}

		private void chkAutoSaveLoadState_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.AutomaticSaveAndLoad = chkAutoSaveLoadState.Checked;
		}

		private void frmGBAContentOptionsEditor_Load(object sender, EventArgs e)
		{
			picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
			picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
		}

		private void btnEditCoreOptions_Click(object sender, EventArgs e)
		{
			List<string> theImportantOnes = new List<string>();
			switch (InjectionMethod)
			{
			case GBAInjectionMethod.METHOD_RETROARCH_MGBA_FORWARDER:
				theImportantOnes = frmGBAInject.CoreOptionsMGBA.ToList();
				break;
			case GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER:
				theImportantOnes = frmGBAInject.CoreOptionsGPSP.ToList();
				break;
			}
			frmCoreOptionsEditor frmCoreOptionsEditor = new frmCoreOptionsEditor(FinalContentOptions.CoreOptions, theImportantOnes);
			if (frmCoreOptionsEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.CoreOptions = frmCoreOptionsEditor.FinalCoreOptions;
			}
			frmCoreOptionsEditor.Dispose();
		}

		private void trkGhosting_ValueChanged(object sender, EventArgs e)
		{
			FinalContentOptions.ScreenGhostingMode = (byte)trkGhosting.Value;
			lblActualGhosting.Text = trkGhosting.Value.ToString();
		}

		private void chkSleepPatch_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.ApplySleepPatch = chkApplySleepPatch.Checked;
			panelSleepPatchButtonCombo.Enabled = chkApplySleepPatch.Checked;
		}

		private void chkApplyRebootPatch_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.ApplyRebootPatch = chkApplyRebootPatch.Checked;
			panelRebootPatchButtonCombo.Enabled = chkApplyRebootPatch.Checked;
		}

		private void chkSleepButtonA_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingA = chkSleepButtonA.Checked;
		}

		private void chkSleepButtonB_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingB = chkSleepButtonB.Checked;
		}

		private void chkSleepButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingSelect = chkSleepButtonSelect.Checked;
		}

		private void chkSleepButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingStart = chkSleepButtonStart.Checked;
		}

		private void chkSleepButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingRight = chkSleepButtonRight.Checked;
		}

		private void chkSleepButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingLeft = chkSleepButtonLeft.Checked;
		}

		private void chkSleepButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingUp = chkSleepButtonUp.Checked;
		}

		private void chkSleepButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingDown = chkSleepButtonDown.Checked;
		}

		private void chkSleepButtonL_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingL = chkSleepButtonL.Checked;
		}

		private void chkSleepButtonR_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SleepButtonCombo.UsingR = chkSleepButtonR.Checked;
		}

		private void chkWakeUpButtonA_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingA = chkWakeUpButtonA.Checked;
		}

		private void chkWakeUpButtonB_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingB = chkWakeUpButtonB.Checked;
		}

		private void chkWakeUpButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingSelect = chkWakeUpButtonSelect.Checked;
		}

		private void chkWakeUpButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingStart = chkWakeUpButtonStart.Checked;
		}

		private void chkWakeUpButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingRight = chkWakeUpButtonRight.Checked;
		}

		private void chkWakeUpButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingLeft = chkWakeUpButtonLeft.Checked;
		}

		private void chkWakeUpButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingUp = chkWakeUpButtonUp.Checked;
		}

		private void chkWakeUpButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingDown = chkWakeUpButtonDown.Checked;
		}

		private void chkWakeUpButtonL_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingL = chkWakeUpButtonL.Checked;
		}

		private void chkWakeUpButtonR_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.WakeUpButtonCombo.UsingR = chkWakeUpButtonR.Checked;
		}

		private void chkRebootButtonA_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingA = chkRebootButtonA.Checked;
		}

		private void chkRebootButtonB_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingB = chkRebootButtonB.Checked;
		}

		private void chkRebootButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingSelect = chkRebootButtonSelect.Checked;
		}

		private void chkRebootButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingStart = chkRebootButtonStart.Checked;
		}

		private void chkRebootButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingRight = chkRebootButtonRight.Checked;
		}

		private void chkRebootButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingLeft = chkRebootButtonLeft.Checked;
		}

		private void chkRebootButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingUp = chkRebootButtonUp.Checked;
		}

		private void chkRebootButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingDown = chkRebootButtonDown.Checked;
		}

		private void chkRebootButtonL_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingL = chkRebootButtonL.Checked;
		}

		private void chkRebootButtonR_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RebootButtonCombo.UsingR = chkRebootButtonR.Checked;
		}

		private void comboColorConfig_SelectedIndexChanged(object sender, EventArgs e)
		{
			FinalContentOptions.ScreenColorConfig = (ContentOptions.ColorConfig)comboColorConfig.SelectedIndex;
			picScreenPreview.Image = Utils.AdjustBrightness(Resources.screen_preview_image_gba, comboColorConfig.SelectedIndex * -25);
			picScreenPreview.Refresh();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			FinalContentOptions.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.GBA.frmGBAContentOptionsEditor));
			this.panelVCScreenSettings = new System.Windows.Forms.Panel();
			this.comboColorConfig = new System.Windows.Forms.ComboBox();
			this.lblActualGhosting = new System.Windows.Forms.Label();
			this.trkGhosting = new System.Windows.Forms.TrackBar();
			this.lblColorConfig = new System.Windows.Forms.Label();
			this.lblGhosting = new System.Windows.Forms.Label();
			this.chkApplySleepPatch = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonA = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonB = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonSelect = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonStart = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonRight = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonLeft = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonUp = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonDown = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonR = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonL = new System.Windows.Forms.CheckBox();
			this.panelRebootPatchButtonCombo = new System.Windows.Forms.Panel();
			this.chkRebootButtonR = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonL = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonDown = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonUp = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonLeft = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonRight = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonStart = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonSelect = new System.Windows.Forms.CheckBox();
			this.chkRebootButtonB = new System.Windows.Forms.CheckBox();
			this.lblRebootButtonCombo = new System.Windows.Forms.Label();
			this.chkRebootButtonA = new System.Windows.Forms.CheckBox();
			this.chkApplyRebootPatch = new System.Windows.Forms.CheckBox();
			this.panelSleepPatchButtonCombo = new System.Windows.Forms.Panel();
			this.chkWakeUpButtonL = new System.Windows.Forms.CheckBox();
			this.lblWakeUpButtonCombo = new System.Windows.Forms.Label();
			this.chkWakeUpButtonR = new System.Windows.Forms.CheckBox();
			this.lblSleepButtonCombo = new System.Windows.Forms.Label();
			this.chkWakeUpButtonDown = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonUp = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonLeft = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonRight = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonStart = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonSelect = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonB = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonA = new System.Windows.Forms.CheckBox();
			this.groupScreenSize = new System.Windows.Forms.GroupBox();
			this.radRecommendedResolution = new System.Windows.Forms.RadioButton();
			this.lblCustomHeight = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeight = new System.Windows.Forms.TextBox();
			this.radFullScreenResolution = new System.Windows.Forms.RadioButton();
			this.txtCustomResolutionWidth = new System.Windows.Forms.TextBox();
			this.picScreenPreview = new PictureBoxWithInterpolationMode();
			this.pic3DSBackground = new System.Windows.Forms.PictureBox();
			this.lblCustomWidth = new System.Windows.Forms.Label();
			this.radPixelPerfectResolution = new System.Windows.Forms.RadioButton();
			this.radCustomResolution = new System.Windows.Forms.RadioButton();
			this.chkEnableBilinearFilter = new System.Windows.Forms.CheckBox();
			this.groupEmulatorSettings = new System.Windows.Forms.GroupBox();
			this.panelSleepAndResetPatch = new System.Windows.Forms.Panel();
			this.chkAutoSaveLoadState = new System.Windows.Forms.CheckBox();
			this.chkEnableRewind = new System.Windows.Forms.CheckBox();
			this.comboBottomScreen = new System.Windows.Forms.ComboBox();
			this.lblBottomScreen = new System.Windows.Forms.Label();
			this.picBottomScreenPreview = new System.Windows.Forms.PictureBox();
			this.btnEditCoreOptions = new System.Windows.Forms.Button();
			this.btnEditButtonsLayout = new System.Windows.Forms.Button();
			this.lblWarningRewind = new System.Windows.Forms.Label();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.panelVCScreenSettings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkGhosting).BeginInit();
			this.panelRebootPatchButtonCombo.SuspendLayout();
			this.panelSleepPatchButtonCombo.SuspendLayout();
			this.groupScreenSize.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).BeginInit();
			this.groupEmulatorSettings.SuspendLayout();
			this.panelSleepAndResetPatch.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).BeginInit();
			base.SuspendLayout();
			this.panelVCScreenSettings.Controls.Add(this.comboColorConfig);
			this.panelVCScreenSettings.Controls.Add(this.lblActualGhosting);
			this.panelVCScreenSettings.Controls.Add(this.trkGhosting);
			this.panelVCScreenSettings.Controls.Add(this.lblColorConfig);
			this.panelVCScreenSettings.Controls.Add(this.lblGhosting);
			componentResourceManager.ApplyResources(this.panelVCScreenSettings, "panelVCScreenSettings");
			this.panelVCScreenSettings.Name = "panelVCScreenSettings";
			this.comboColorConfig.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboColorConfig.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboColorConfig, "comboColorConfig");
			this.comboColorConfig.Name = "comboColorConfig";
			this.comboColorConfig.SelectedIndexChanged += new System.EventHandler(comboColorConfig_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.lblActualGhosting, "lblActualGhosting");
			this.lblActualGhosting.Name = "lblActualGhosting";
			componentResourceManager.ApplyResources(this.trkGhosting, "trkGhosting");
			this.trkGhosting.LargeChange = 1;
			this.trkGhosting.Maximum = 254;
			this.trkGhosting.Name = "trkGhosting";
			this.trkGhosting.ValueChanged += new System.EventHandler(trkGhosting_ValueChanged);
			componentResourceManager.ApplyResources(this.lblColorConfig, "lblColorConfig");
			this.lblColorConfig.Name = "lblColorConfig";
			componentResourceManager.ApplyResources(this.lblGhosting, "lblGhosting");
			this.lblGhosting.Name = "lblGhosting";
			componentResourceManager.ApplyResources(this.chkApplySleepPatch, "chkApplySleepPatch");
			this.chkApplySleepPatch.Name = "chkApplySleepPatch";
			this.chkApplySleepPatch.UseMnemonic = false;
			this.chkApplySleepPatch.UseVisualStyleBackColor = false;
			this.chkApplySleepPatch.CheckedChanged += new System.EventHandler(chkSleepPatch_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonA, "chkSleepButtonA");
			this.chkSleepButtonA.Name = "chkSleepButtonA";
			this.chkSleepButtonA.UseMnemonic = false;
			this.chkSleepButtonA.UseVisualStyleBackColor = false;
			this.chkSleepButtonA.CheckedChanged += new System.EventHandler(chkSleepButtonA_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonB, "chkSleepButtonB");
			this.chkSleepButtonB.Name = "chkSleepButtonB";
			this.chkSleepButtonB.UseMnemonic = false;
			this.chkSleepButtonB.UseVisualStyleBackColor = false;
			this.chkSleepButtonB.CheckedChanged += new System.EventHandler(chkSleepButtonB_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonSelect, "chkSleepButtonSelect");
			this.chkSleepButtonSelect.Name = "chkSleepButtonSelect";
			this.chkSleepButtonSelect.UseMnemonic = false;
			this.chkSleepButtonSelect.UseVisualStyleBackColor = false;
			this.chkSleepButtonSelect.CheckedChanged += new System.EventHandler(chkSleepButtonSelect_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonStart, "chkSleepButtonStart");
			this.chkSleepButtonStart.Name = "chkSleepButtonStart";
			this.chkSleepButtonStart.UseMnemonic = false;
			this.chkSleepButtonStart.UseVisualStyleBackColor = false;
			this.chkSleepButtonStart.CheckedChanged += new System.EventHandler(chkSleepButtonStart_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonRight, "chkSleepButtonRight");
			this.chkSleepButtonRight.Name = "chkSleepButtonRight";
			this.chkSleepButtonRight.UseMnemonic = false;
			this.chkSleepButtonRight.UseVisualStyleBackColor = false;
			this.chkSleepButtonRight.CheckedChanged += new System.EventHandler(chkSleepButtonRight_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonLeft, "chkSleepButtonLeft");
			this.chkSleepButtonLeft.Name = "chkSleepButtonLeft";
			this.chkSleepButtonLeft.UseMnemonic = false;
			this.chkSleepButtonLeft.UseVisualStyleBackColor = false;
			this.chkSleepButtonLeft.CheckedChanged += new System.EventHandler(chkSleepButtonLeft_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonUp, "chkSleepButtonUp");
			this.chkSleepButtonUp.Name = "chkSleepButtonUp";
			this.chkSleepButtonUp.UseMnemonic = false;
			this.chkSleepButtonUp.UseVisualStyleBackColor = false;
			this.chkSleepButtonUp.CheckedChanged += new System.EventHandler(chkSleepButtonUp_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonDown, "chkSleepButtonDown");
			this.chkSleepButtonDown.Name = "chkSleepButtonDown";
			this.chkSleepButtonDown.UseMnemonic = false;
			this.chkSleepButtonDown.UseVisualStyleBackColor = false;
			this.chkSleepButtonDown.CheckedChanged += new System.EventHandler(chkSleepButtonDown_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonR, "chkSleepButtonR");
			this.chkSleepButtonR.Name = "chkSleepButtonR";
			this.chkSleepButtonR.UseMnemonic = false;
			this.chkSleepButtonR.UseVisualStyleBackColor = false;
			this.chkSleepButtonR.CheckedChanged += new System.EventHandler(chkSleepButtonR_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonL, "chkSleepButtonL");
			this.chkSleepButtonL.Name = "chkSleepButtonL";
			this.chkSleepButtonL.UseMnemonic = false;
			this.chkSleepButtonL.UseVisualStyleBackColor = false;
			this.chkSleepButtonL.CheckedChanged += new System.EventHandler(chkSleepButtonL_CheckedChanged);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonR);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonL);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonDown);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonUp);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonLeft);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonRight);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonStart);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonSelect);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonB);
			this.panelRebootPatchButtonCombo.Controls.Add(this.lblRebootButtonCombo);
			this.panelRebootPatchButtonCombo.Controls.Add(this.chkRebootButtonA);
			componentResourceManager.ApplyResources(this.panelRebootPatchButtonCombo, "panelRebootPatchButtonCombo");
			this.panelRebootPatchButtonCombo.Name = "panelRebootPatchButtonCombo";
			componentResourceManager.ApplyResources(this.chkRebootButtonR, "chkRebootButtonR");
			this.chkRebootButtonR.Name = "chkRebootButtonR";
			this.chkRebootButtonR.UseMnemonic = false;
			this.chkRebootButtonR.UseVisualStyleBackColor = false;
			this.chkRebootButtonR.CheckedChanged += new System.EventHandler(chkRebootButtonR_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonL, "chkRebootButtonL");
			this.chkRebootButtonL.Name = "chkRebootButtonL";
			this.chkRebootButtonL.UseMnemonic = false;
			this.chkRebootButtonL.UseVisualStyleBackColor = false;
			this.chkRebootButtonL.CheckedChanged += new System.EventHandler(chkRebootButtonL_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonDown, "chkRebootButtonDown");
			this.chkRebootButtonDown.Name = "chkRebootButtonDown";
			this.chkRebootButtonDown.UseMnemonic = false;
			this.chkRebootButtonDown.UseVisualStyleBackColor = false;
			this.chkRebootButtonDown.CheckedChanged += new System.EventHandler(chkRebootButtonDown_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonUp, "chkRebootButtonUp");
			this.chkRebootButtonUp.Name = "chkRebootButtonUp";
			this.chkRebootButtonUp.UseMnemonic = false;
			this.chkRebootButtonUp.UseVisualStyleBackColor = false;
			this.chkRebootButtonUp.CheckedChanged += new System.EventHandler(chkRebootButtonUp_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonLeft, "chkRebootButtonLeft");
			this.chkRebootButtonLeft.Name = "chkRebootButtonLeft";
			this.chkRebootButtonLeft.UseMnemonic = false;
			this.chkRebootButtonLeft.UseVisualStyleBackColor = false;
			this.chkRebootButtonLeft.CheckedChanged += new System.EventHandler(chkRebootButtonLeft_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonRight, "chkRebootButtonRight");
			this.chkRebootButtonRight.Name = "chkRebootButtonRight";
			this.chkRebootButtonRight.UseMnemonic = false;
			this.chkRebootButtonRight.UseVisualStyleBackColor = false;
			this.chkRebootButtonRight.CheckedChanged += new System.EventHandler(chkRebootButtonRight_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonStart, "chkRebootButtonStart");
			this.chkRebootButtonStart.Name = "chkRebootButtonStart";
			this.chkRebootButtonStart.UseMnemonic = false;
			this.chkRebootButtonStart.UseVisualStyleBackColor = false;
			this.chkRebootButtonStart.CheckedChanged += new System.EventHandler(chkRebootButtonStart_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonSelect, "chkRebootButtonSelect");
			this.chkRebootButtonSelect.Name = "chkRebootButtonSelect";
			this.chkRebootButtonSelect.UseMnemonic = false;
			this.chkRebootButtonSelect.UseVisualStyleBackColor = false;
			this.chkRebootButtonSelect.CheckedChanged += new System.EventHandler(chkRebootButtonSelect_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkRebootButtonB, "chkRebootButtonB");
			this.chkRebootButtonB.Name = "chkRebootButtonB";
			this.chkRebootButtonB.UseMnemonic = false;
			this.chkRebootButtonB.UseVisualStyleBackColor = false;
			this.chkRebootButtonB.CheckedChanged += new System.EventHandler(chkRebootButtonB_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblRebootButtonCombo, "lblRebootButtonCombo");
			this.lblRebootButtonCombo.Name = "lblRebootButtonCombo";
			componentResourceManager.ApplyResources(this.chkRebootButtonA, "chkRebootButtonA");
			this.chkRebootButtonA.Name = "chkRebootButtonA";
			this.chkRebootButtonA.UseMnemonic = false;
			this.chkRebootButtonA.UseVisualStyleBackColor = false;
			this.chkRebootButtonA.CheckedChanged += new System.EventHandler(chkRebootButtonA_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkApplyRebootPatch, "chkApplyRebootPatch");
			this.chkApplyRebootPatch.Name = "chkApplyRebootPatch";
			this.chkApplyRebootPatch.UseMnemonic = false;
			this.chkApplyRebootPatch.UseVisualStyleBackColor = false;
			this.chkApplyRebootPatch.CheckedChanged += new System.EventHandler(chkApplyRebootPatch_CheckedChanged);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonR);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonL);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonDown);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonUp);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonLeft);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonRight);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonStart);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonSelect);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonB);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonL);
			this.panelSleepPatchButtonCombo.Controls.Add(this.lblWakeUpButtonCombo);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonR);
			this.panelSleepPatchButtonCombo.Controls.Add(this.lblSleepButtonCombo);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonDown);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkSleepButtonA);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonUp);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonLeft);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonRight);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonStart);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonSelect);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonB);
			this.panelSleepPatchButtonCombo.Controls.Add(this.chkWakeUpButtonA);
			componentResourceManager.ApplyResources(this.panelSleepPatchButtonCombo, "panelSleepPatchButtonCombo");
			this.panelSleepPatchButtonCombo.Name = "panelSleepPatchButtonCombo";
			componentResourceManager.ApplyResources(this.chkWakeUpButtonL, "chkWakeUpButtonL");
			this.chkWakeUpButtonL.Name = "chkWakeUpButtonL";
			this.chkWakeUpButtonL.UseMnemonic = false;
			this.chkWakeUpButtonL.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonL.CheckedChanged += new System.EventHandler(chkWakeUpButtonL_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblWakeUpButtonCombo, "lblWakeUpButtonCombo");
			this.lblWakeUpButtonCombo.Name = "lblWakeUpButtonCombo";
			componentResourceManager.ApplyResources(this.chkWakeUpButtonR, "chkWakeUpButtonR");
			this.chkWakeUpButtonR.Name = "chkWakeUpButtonR";
			this.chkWakeUpButtonR.UseMnemonic = false;
			this.chkWakeUpButtonR.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonR.CheckedChanged += new System.EventHandler(chkWakeUpButtonR_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblSleepButtonCombo, "lblSleepButtonCombo");
			this.lblSleepButtonCombo.Name = "lblSleepButtonCombo";
			componentResourceManager.ApplyResources(this.chkWakeUpButtonDown, "chkWakeUpButtonDown");
			this.chkWakeUpButtonDown.Name = "chkWakeUpButtonDown";
			this.chkWakeUpButtonDown.UseMnemonic = false;
			this.chkWakeUpButtonDown.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonDown.CheckedChanged += new System.EventHandler(chkWakeUpButtonDown_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonUp, "chkWakeUpButtonUp");
			this.chkWakeUpButtonUp.Name = "chkWakeUpButtonUp";
			this.chkWakeUpButtonUp.UseMnemonic = false;
			this.chkWakeUpButtonUp.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonUp.CheckedChanged += new System.EventHandler(chkWakeUpButtonUp_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonLeft, "chkWakeUpButtonLeft");
			this.chkWakeUpButtonLeft.Name = "chkWakeUpButtonLeft";
			this.chkWakeUpButtonLeft.UseMnemonic = false;
			this.chkWakeUpButtonLeft.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonLeft.CheckedChanged += new System.EventHandler(chkWakeUpButtonLeft_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonRight, "chkWakeUpButtonRight");
			this.chkWakeUpButtonRight.Name = "chkWakeUpButtonRight";
			this.chkWakeUpButtonRight.UseMnemonic = false;
			this.chkWakeUpButtonRight.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonRight.CheckedChanged += new System.EventHandler(chkWakeUpButtonRight_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonStart, "chkWakeUpButtonStart");
			this.chkWakeUpButtonStart.Name = "chkWakeUpButtonStart";
			this.chkWakeUpButtonStart.UseMnemonic = false;
			this.chkWakeUpButtonStart.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonStart.CheckedChanged += new System.EventHandler(chkWakeUpButtonStart_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonSelect, "chkWakeUpButtonSelect");
			this.chkWakeUpButtonSelect.Name = "chkWakeUpButtonSelect";
			this.chkWakeUpButtonSelect.UseMnemonic = false;
			this.chkWakeUpButtonSelect.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonSelect.CheckedChanged += new System.EventHandler(chkWakeUpButtonSelect_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonB, "chkWakeUpButtonB");
			this.chkWakeUpButtonB.Name = "chkWakeUpButtonB";
			this.chkWakeUpButtonB.UseMnemonic = false;
			this.chkWakeUpButtonB.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonB.CheckedChanged += new System.EventHandler(chkWakeUpButtonB_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonA, "chkWakeUpButtonA");
			this.chkWakeUpButtonA.Name = "chkWakeUpButtonA";
			this.chkWakeUpButtonA.UseMnemonic = false;
			this.chkWakeUpButtonA.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonA.CheckedChanged += new System.EventHandler(chkWakeUpButtonA_CheckedChanged);
			componentResourceManager.ApplyResources(this.groupScreenSize, "groupScreenSize");
			this.groupScreenSize.Controls.Add(this.panelVCScreenSettings);
			this.groupScreenSize.Controls.Add(this.radRecommendedResolution);
			this.groupScreenSize.Controls.Add(this.lblCustomHeight);
			this.groupScreenSize.Controls.Add(this.txtCustomResolutionHeight);
			this.groupScreenSize.Controls.Add(this.radFullScreenResolution);
			this.groupScreenSize.Controls.Add(this.txtCustomResolutionWidth);
			this.groupScreenSize.Controls.Add(this.picScreenPreview);
			this.groupScreenSize.Controls.Add(this.pic3DSBackground);
			this.groupScreenSize.Controls.Add(this.lblCustomWidth);
			this.groupScreenSize.Controls.Add(this.radPixelPerfectResolution);
			this.groupScreenSize.Controls.Add(this.radCustomResolution);
			this.groupScreenSize.Controls.Add(this.chkEnableBilinearFilter);
			this.groupScreenSize.Name = "groupScreenSize";
			this.groupScreenSize.TabStop = false;
			componentResourceManager.ApplyResources(this.radRecommendedResolution, "radRecommendedResolution");
			this.radRecommendedResolution.Name = "radRecommendedResolution";
			this.radRecommendedResolution.UseMnemonic = false;
			this.radRecommendedResolution.UseVisualStyleBackColor = false;
			this.radRecommendedResolution.CheckedChanged += new System.EventHandler(radRecommendedResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblCustomHeight, "lblCustomHeight");
			this.lblCustomHeight.Name = "lblCustomHeight";
			this.lblCustomHeight.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeight, "txtCustomResolutionHeight");
			this.txtCustomResolutionHeight.Name = "txtCustomResolutionHeight";
			this.txtCustomResolutionHeight.TextChanged += new System.EventHandler(txtCustomResolutionHeight_TextChanged);
			componentResourceManager.ApplyResources(this.radFullScreenResolution, "radFullScreenResolution");
			this.radFullScreenResolution.Name = "radFullScreenResolution";
			this.radFullScreenResolution.UseMnemonic = false;
			this.radFullScreenResolution.UseVisualStyleBackColor = false;
			this.radFullScreenResolution.CheckedChanged += new System.EventHandler(radFullScreenResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidth, "txtCustomResolutionWidth");
			this.txtCustomResolutionWidth.Name = "txtCustomResolutionWidth";
			this.txtCustomResolutionWidth.TextChanged += new System.EventHandler(txtCustomResolutionWidth_TextChanged);
			this.picScreenPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.screen_preview_image_gba;
			componentResourceManager.ApplyResources(this.picScreenPreview, "picScreenPreview");
			this.picScreenPreview.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
			this.picScreenPreview.Name = "picScreenPreview";
			this.picScreenPreview.TabStop = false;
			this.pic3DSBackground.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.pic3DSBackground, "pic3DSBackground");
			this.pic3DSBackground.Name = "pic3DSBackground";
			this.pic3DSBackground.TabStop = false;
			componentResourceManager.ApplyResources(this.lblCustomWidth, "lblCustomWidth");
			this.lblCustomWidth.Name = "lblCustomWidth";
			this.lblCustomWidth.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolution, "radPixelPerfectResolution");
			this.radPixelPerfectResolution.Name = "radPixelPerfectResolution";
			this.radPixelPerfectResolution.UseMnemonic = false;
			this.radPixelPerfectResolution.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolution.CheckedChanged += new System.EventHandler(radPixelPerfectResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.radCustomResolution, "radCustomResolution");
			this.radCustomResolution.Name = "radCustomResolution";
			this.radCustomResolution.UseMnemonic = false;
			this.radCustomResolution.UseVisualStyleBackColor = false;
			this.radCustomResolution.CheckedChanged += new System.EventHandler(radCustomResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilter, "chkEnableBilinearFilter");
			this.chkEnableBilinearFilter.Checked = true;
			this.chkEnableBilinearFilter.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkEnableBilinearFilter.Name = "chkEnableBilinearFilter";
			this.chkEnableBilinearFilter.UseMnemonic = false;
			this.chkEnableBilinearFilter.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilter.CheckedChanged += new System.EventHandler(chkEnableBilinearFilter_CheckedChanged);
			componentResourceManager.ApplyResources(this.groupEmulatorSettings, "groupEmulatorSettings");
			this.groupEmulatorSettings.Controls.Add(this.panelSleepAndResetPatch);
			this.groupEmulatorSettings.Controls.Add(this.chkAutoSaveLoadState);
			this.groupEmulatorSettings.Controls.Add(this.chkEnableRewind);
			this.groupEmulatorSettings.Controls.Add(this.comboBottomScreen);
			this.groupEmulatorSettings.Controls.Add(this.lblBottomScreen);
			this.groupEmulatorSettings.Controls.Add(this.picBottomScreenPreview);
			this.groupEmulatorSettings.Controls.Add(this.btnEditCoreOptions);
			this.groupEmulatorSettings.Controls.Add(this.btnEditButtonsLayout);
			this.groupEmulatorSettings.Controls.Add(this.lblWarningRewind);
			this.groupEmulatorSettings.Name = "groupEmulatorSettings";
			this.groupEmulatorSettings.TabStop = false;
			this.panelSleepAndResetPatch.Controls.Add(this.panelSleepPatchButtonCombo);
			this.panelSleepAndResetPatch.Controls.Add(this.panelRebootPatchButtonCombo);
			this.panelSleepAndResetPatch.Controls.Add(this.chkApplySleepPatch);
			this.panelSleepAndResetPatch.Controls.Add(this.chkApplyRebootPatch);
			componentResourceManager.ApplyResources(this.panelSleepAndResetPatch, "panelSleepAndResetPatch");
			this.panelSleepAndResetPatch.Name = "panelSleepAndResetPatch";
			componentResourceManager.ApplyResources(this.chkAutoSaveLoadState, "chkAutoSaveLoadState");
			this.chkAutoSaveLoadState.Name = "chkAutoSaveLoadState";
			this.chkAutoSaveLoadState.UseMnemonic = false;
			this.chkAutoSaveLoadState.UseVisualStyleBackColor = false;
			this.chkAutoSaveLoadState.CheckedChanged += new System.EventHandler(chkAutoSaveLoadState_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkEnableRewind, "chkEnableRewind");
			this.chkEnableRewind.Name = "chkEnableRewind";
			this.chkEnableRewind.UseMnemonic = false;
			this.chkEnableRewind.UseVisualStyleBackColor = false;
			this.chkEnableRewind.CheckedChanged += new System.EventHandler(chkEnableRewind_CheckedChanged);
			this.comboBottomScreen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreen.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreen, "comboBottomScreen");
			this.comboBottomScreen.Name = "comboBottomScreen";
			this.comboBottomScreen.SelectedIndexChanged += new System.EventHandler(comboBottomScreen_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.lblBottomScreen, "lblBottomScreen");
			this.lblBottomScreen.Name = "lblBottomScreen";
			this.lblBottomScreen.UseMnemonic = false;
			this.picBottomScreenPreview.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreview, "picBottomScreenPreview");
			this.picBottomScreenPreview.Name = "picBottomScreenPreview";
			this.picBottomScreenPreview.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditCoreOptions, "btnEditCoreOptions");
			this.btnEditCoreOptions.Name = "btnEditCoreOptions";
			this.btnEditCoreOptions.UseMnemonic = false;
			this.btnEditCoreOptions.UseVisualStyleBackColor = true;
			this.btnEditCoreOptions.Click += new System.EventHandler(btnEditCoreOptions_Click);
			componentResourceManager.ApplyResources(this.btnEditButtonsLayout, "btnEditButtonsLayout");
			this.btnEditButtonsLayout.Name = "btnEditButtonsLayout";
			this.btnEditButtonsLayout.UseMnemonic = false;
			this.btnEditButtonsLayout.UseVisualStyleBackColor = true;
			this.btnEditButtonsLayout.Click += new System.EventHandler(btnEditButtonsLayout_Click);
			componentResourceManager.ApplyResources(this.lblWarningRewind, "lblWarningRewind");
			this.lblWarningRewind.Name = "lblWarningRewind";
			this.lblWarningRewind.UseMnemonic = false;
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
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.groupScreenSize);
			base.Controls.Add(this.groupEmulatorSettings);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmGBAContentOptionsEditor";
			base.Load += new System.EventHandler(frmGBAContentOptionsEditor_Load);
			this.panelVCScreenSettings.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkGhosting).EndInit();
			this.panelRebootPatchButtonCombo.ResumeLayout(false);
			this.panelSleepPatchButtonCombo.ResumeLayout(false);
			this.groupScreenSize.ResumeLayout(false);
			this.groupScreenSize.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).EndInit();
			this.groupEmulatorSettings.ResumeLayout(false);
			this.panelSleepAndResetPatch.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).EndInit();
			base.ResumeLayout(false);
		}
	}
}
