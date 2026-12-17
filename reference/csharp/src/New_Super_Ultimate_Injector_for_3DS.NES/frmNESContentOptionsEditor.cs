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

namespace New_Super_Ultimate_Injector_for_3DS.NES
{
	public class frmNESContentOptionsEditor : Form
	{
		private NESInjectionMethod InjectionMethod;

		private bool DoRefresh = true;

		private byte[] RomFile;

		private IContainer components;

		private Button btnOk;

		private Button btnCancel;

		private GroupBox groupEmulatorSettings;

		private CheckBox chkAutoSaveLoadState;

		private CheckBox chkEnableRewind;

		public ComboBox comboBottomScreen;

		private Label lblBottomScreen;

		private PictureBox picBottomScreenPreview;

		private Button btnEditCoreOptions;

		private Button btnEditButtonsLayout;

		private Label lblWarningRewind;

		private PictureBoxWithInterpolationMode picBorderPreview;

		public ComboBox comboBorderImage;

		private Label lblBorderImage;

		private CheckBox chkDisableDarkFilter;

		private CheckBox chkEnableBilinearFilter;

		private RadioButton radCustomResolution;

		private RadioButton radPixelPerfectResolution;

		private Label lblCustomWidth;

		private PictureBox pic3DSBackground;

		private PictureBoxWithInterpolationMode picScreenPreview;

		private TextBox txtCustomResolutionWidth;

		private RadioButton radFullScreenResolution;

		private TextBox txtCustomResolutionHeight;

		private Label lblCustomHeight;

		private RadioButton radRecommendedResolution;

		private CheckBox chkCropOverscan;

		private Button btnCustomizeOverscanCrop;

		private GroupBox groupScreenSize;

		private CheckBox chkStretchToFill;

		public ContentOptions FinalContentOptions { get; set; }

		public frmNESContentOptionsEditor(NESInjectionMethod injectionMethod, ContentOptions contentOptions, byte[] romFile)
		{
			InitializeComponent();
			RomFile = romFile;
			bool flag = injectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER;
			Text = strings.content_options_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnEditButtonsLayout.Text = strings.content_options_edit_buttons_layout_button;
			btnEditCoreOptions.Text = strings.content_options_edit_core_options_button;
			btnOk.Text = strings.dialog_ok;
			btnCustomizeOverscanCrop.Text = strings.content_options_customize_button;
			PlatformCommonUtils.RegisterTooltip(chkAutoSaveLoadState, strings.tooltip_content_options_auto_save_load_checkbox).Text = strings.content_options_auto_save_load_checkbox;
			chkCropOverscan.Text = strings.content_options_crop_overscan_checkbox;
			chkStretchToFill.Text = strings.content_options_stretch_to_fill_checkbox;
			chkDisableDarkFilter.Text = strings.content_options_disable_dark_filter_checkbox;
			chkEnableBilinearFilter.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableRewind.Text = strings.content_options_enable_rewind_checkbox;
			comboBorderImage.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_border_nes_super_mario_bros);
			comboBorderImage.Items.Add(strings.content_options_border_nes_metroid);
			comboBorderImage.Items.Add(strings.content_options_border_nes_zelda);
			comboBorderImage.Items.Add(strings.content_options_border_nes_blocks);
			comboBorderImage.Items.Add(strings.content_options_border_nes_bricks);
			comboBorderImage.Items.Add(strings.content_options_gb_custom_border_listitem);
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
			GroupBox groupBox = groupEmulatorSettings;
			string text;
			if (!flag)
			{
				switch (injectionMethod)
				{
				default:
					throw new Exception("Not implemented.");
				case NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
					text = strings.content_options_virtuanes_settings_groupbox;
					break;
				case NESInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				case NESInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					text = strings.content_options_vc_options_groupbox;
					break;
				}
			}
			else
			{
				text = strings.content_options_retroarch_settings_groupbox;
			}
			groupBox.Text = text;
			groupScreenSize.Text = strings.content_options_screen_size_groupbox;
			lblBorderImage.Text = strings.content_options_border_image_label;
			lblBottomScreen.Text = strings.content_options_bottom_screen_label;
			lblCustomHeight.Text = strings.content_options_height_label;
			lblCustomWidth.Text = strings.content_options_width_label;
			lblWarningRewind.Text = strings.content_options_warning_rewind_lag_label;
			picBorderPreview.InterpolationMode = InterpolationMode.HighQualityBicubic;
			radCustomResolution.Text = strings.content_options_screen_custom_size_radiobutton;
			radFullScreenResolution.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radPixelPerfectResolution.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolution.Text = string.Format("{0} (" + frmNESInject.RECOMMENDED_RESOLUTION.Width + "x" + frmNESInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			txtCustomResolutionHeight.Text = "240";
			txtCustomResolutionWidth.Text = "400";
			InjectionMethod = injectionMethod;
			FinalContentOptions = new ContentOptions(contentOptions);
			switch (injectionMethod)
			{
			case NESInjectionMethod.METHOD_VIRTUAL_CONSOLE:
			case NESInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
				base.ClientSize = new Size(446, 433);
				groupEmulatorSettings.Visible = false;
				chkCropOverscan.Visible = true;
				chkStretchToFill.Visible = false;
				chkDisableDarkFilter.Visible = true;
				chkEnableBilinearFilter.Visible = false;
				lblBottomScreen.Visible = false;
				comboBottomScreen.Visible = false;
				picBottomScreenPreview.Visible = false;
				lblBorderImage.Visible = false;
				comboBorderImage.Visible = false;
				picBorderPreview.Visible = false;
				chkAutoSaveLoadState.Enabled = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				chkAutoSaveLoadState.Top -= 174;
				chkEnableRewind.Top -= 174;
				lblWarningRewind.Top -= 174;
				btnEditButtonsLayout.Visible = false;
				btnEditCoreOptions.Visible = false;
				chkCropOverscan.Checked = contentOptions.OverscanCropInfo.Enable;
				btnCustomizeOverscanCrop.Visible = contentOptions.OverscanCropInfo.Enable;
				chkDisableDarkFilter.Checked = !contentOptions.DarkFilter;
				break;
			case NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
			case NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER:
			case NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
				base.ClientSize = new Size(898, 433);
				lblBorderImage.Visible = false;
				comboBorderImage.Visible = false;
				picBorderPreview.Visible = false;
				chkCropOverscan.Visible = true;
				chkStretchToFill.Visible = true;
				chkDisableDarkFilter.Visible = false;
				chkEnableBilinearFilter.Visible = true;
				chkCropOverscan.Checked = contentOptions.OverscanCropInfo.Enable;
				chkStretchToFill.Enabled = contentOptions.OverscanCropInfo.Enable;
				chkStretchToFill.Checked = contentOptions.OverscanCropInfo.StretchToFill;
				btnCustomizeOverscanCrop.Visible = contentOptions.OverscanCropInfo.Enable;
				chkEnableBilinearFilter.Checked = contentOptions.BilinearFilter;
				SelectAppropriateBottomScreen();
				chkAutoSaveLoadState.Checked = contentOptions.AutomaticSaveAndLoad;
				chkEnableRewind.Checked = contentOptions.RewindFeature;
				break;
			case NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
				base.ClientSize = new Size(898, 433);
				radCustomResolution.Visible = false;
				lblCustomWidth.Visible = false;
				lblCustomHeight.Visible = false;
				txtCustomResolutionWidth.Visible = false;
				txtCustomResolutionHeight.Visible = false;
				chkCropOverscan.Visible = true;
				chkStretchToFill.Enabled = contentOptions.OverscanCropInfo.Enable;
				chkStretchToFill.Visible = true;
				chkDisableDarkFilter.Visible = false;
				chkEnableBilinearFilter.Visible = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				chkCropOverscan.Checked = contentOptions.OverscanCropInfo.Enable;
				chkStretchToFill.Checked = contentOptions.OverscanCropInfo.StretchToFill;
				btnCustomizeOverscanCrop.Visible = contentOptions.OverscanCropInfo.Enable;
				SelectAppropriateBottomScreen();
				SelectAppropriateBorderImage();
				chkAutoSaveLoadState.Checked = contentOptions.AutomaticSaveAndLoad;
				break;
			}
			picScreenPreview.Image = GetScreenPreview();
			int width = contentOptions.ScreenSize.Width;
			int height = contentOptions.ScreenSize.Height;
			if (width == frmNESInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmNESInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolution.Checked = true;
				return;
			}
			if (width == frmNESInject.RECOMMENDED_RESOLUTION.Width && height == frmNESInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolution.Checked = true;
				return;
			}
			if (width == 400 && height == 240)
			{
				radFullScreenResolution.Checked = true;
				return;
			}
			if (injectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
			{
				radRecommendedResolution.Checked = true;
				return;
			}
			radCustomResolution.Checked = true;
			txtCustomResolutionWidth.Text = width.ToString();
			txtCustomResolutionHeight.Text = height.ToString();
		}

		private void SelectAppropriateBottomScreen()
		{
			DoRefresh = false;
			bool num = InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER;
			picBottomScreenPreview.Image = FinalContentOptions.BottomScreenImage;
			Bitmap bottomScreenImage = FinalContentOptions.BottomScreenImage;
			if (num)
			{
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
			}
			else if (bottomScreenImage == null)
			{
				comboBottomScreen.SelectedIndex = 0;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_en))
			{
				comboBottomScreen.SelectedIndex = 1;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_de))
			{
				comboBottomScreen.SelectedIndex = 2;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_es))
			{
				comboBottomScreen.SelectedIndex = 3;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_fr))
			{
				comboBottomScreen.SelectedIndex = 4;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_it))
			{
				comboBottomScreen.SelectedIndex = 5;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_ja))
			{
				comboBottomScreen.SelectedIndex = 6;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_nl))
			{
				comboBottomScreen.SelectedIndex = 7;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_pt))
			{
				comboBottomScreen.SelectedIndex = 8;
			}
			else if (Utils.CompareBitmaps(bottomScreenImage, Resources.virtuanes_bottom_ru))
			{
				comboBottomScreen.SelectedIndex = 9;
			}
			else
			{
				comboBottomScreen.SelectedIndex = 10;
			}
			DoRefresh = true;
		}

		private void SelectAppropriateBorderImage()
		{
			DoRefresh = false;
			Bitmap borderImage = FinalContentOptions.BorderImage;
			if (borderImage == null)
			{
				comboBorderImage.SelectedIndex = 0;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario))
			{
				comboBorderImage.SelectedIndex = 1;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_nes_metroid))
			{
				comboBorderImage.SelectedIndex = 2;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_nes_zelda))
			{
				comboBorderImage.SelectedIndex = 3;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_blocks))
			{
				comboBorderImage.SelectedIndex = 4;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_bricks))
			{
				comboBorderImage.SelectedIndex = 5;
			}
			else
			{
				comboBorderImage.SelectedIndex = 6;
			}
			picBorderPreview.Image = GetBorderPreview();
			DoRefresh = true;
		}

		private Image GetBorderPreview()
		{
			Bitmap bitmap = new Bitmap(400, 240);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (FinalContentOptions.BorderImage != null)
			{
				graphics.DrawImage(FinalContentOptions.BorderImage, 0, 0, FinalContentOptions.BorderImage.Width, FinalContentOptions.BorderImage.Height);
			}
			Bitmap image = (Bitmap)GetScreenPreview();
			graphics.DrawImage(image, (400 - FinalContentOptions.ScreenSize.Width) / 2, (240 - FinalContentOptions.ScreenSize.Height) / 2, FinalContentOptions.ScreenSize.Width, FinalContentOptions.ScreenSize.Height);
			return bitmap;
		}

		private Image GetScreenPreview()
		{
			Bitmap bitmap;
			if (((InjectionMethod != NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER && InjectionMethod != NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER && InjectionMethod != NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER && InjectionMethod != NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER) ? 1 : 0) == 1)
			{
				bitmap = new Bitmap(Resources.screen_preview_image_nes);
				if (FinalContentOptions.OverscanCropInfo.Enable)
				{
					Graphics graphics = Graphics.FromImage(bitmap);
					graphics.FillRectangle(Brushes.Black, 0, 0, bitmap.Width, FinalContentOptions.OverscanCropInfo.ClipUp);
					graphics.FillRectangle(Brushes.Black, 0, bitmap.Height - FinalContentOptions.OverscanCropInfo.ClipDown, bitmap.Width, FinalContentOptions.OverscanCropInfo.ClipDown);
					graphics.FillRectangle(Brushes.Black, 0, 0, FinalContentOptions.OverscanCropInfo.ClipLeft, bitmap.Height);
					graphics.FillRectangle(Brushes.Black, bitmap.Width - FinalContentOptions.OverscanCropInfo.ClipRight, 0, FinalContentOptions.OverscanCropInfo.ClipRight, bitmap.Height);
				}
			}
			else if (FinalContentOptions.OverscanCropInfo.Enable)
			{
				int width = FinalContentOptions.ScreenSize.Width;
				int height = FinalContentOptions.ScreenSize.Height;
				bool flag = (width != frmNESInject.PIXEL_PERFECT_RESOLUTION.Width || height != frmNESInject.PIXEL_PERFECT_RESOLUTION.Height) && ((width == frmNESInject.RECOMMENDED_RESOLUTION.Width && height == frmNESInject.RECOMMENDED_RESOLUTION.Height) || (width == 400 && height == 240) || InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER);
				if (FinalContentOptions.OverscanCropInfo.StretchToFill && flag)
				{
					bitmap = new Bitmap(Resources.screen_preview_image_nes.Width - (FinalContentOptions.OverscanCropInfo.OverscanH ? 16 : 0), Resources.screen_preview_image_nes.Height - (FinalContentOptions.OverscanCropInfo.OverscanV ? 16 : 0));
					Graphics.FromImage(bitmap).DrawImage(Resources.screen_preview_image_nes, (bitmap.Width - Resources.screen_preview_image_nes.Width) / 2, (bitmap.Height - Resources.screen_preview_image_nes.Height) / 2, Resources.screen_preview_image_nes.Width, Resources.screen_preview_image_nes.Height);
				}
				else
				{
					bitmap = new Bitmap(Resources.screen_preview_image_nes);
					Graphics graphics2 = Graphics.FromImage(bitmap);
					graphics2.FillRectangle(Brushes.Black, 0, 0, bitmap.Width, FinalContentOptions.OverscanCropInfo.OverscanV ? 8 : 0);
					graphics2.FillRectangle(Brushes.Black, 0, bitmap.Height - (FinalContentOptions.OverscanCropInfo.OverscanV ? 8 : 0), bitmap.Width, FinalContentOptions.OverscanCropInfo.OverscanV ? 8 : 0);
					graphics2.FillRectangle(Brushes.Black, 0, 0, FinalContentOptions.OverscanCropInfo.OverscanH ? 8 : 0, bitmap.Height);
					graphics2.FillRectangle(Brushes.Black, bitmap.Width - (FinalContentOptions.OverscanCropInfo.OverscanH ? 8 : 0), 0, FinalContentOptions.OverscanCropInfo.OverscanH ? 8 : 0, bitmap.Height);
				}
			}
			else
			{
				bitmap = new Bitmap(Resources.screen_preview_image_nes);
			}
			return bitmap;
		}

		private void radPixelPerfectResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radPixelPerfectResolution.Checked)
			{
				picScreenPreview.Width = frmNESInject.PIXEL_PERFECT_RESOLUTION.Width;
				picScreenPreview.Height = frmNESInject.PIXEL_PERFECT_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
				if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					picBorderPreview.Image = GetBorderPreview();
				}
				if (InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER || 1 == 0)
				{
					chkStretchToFill.Visible = false;
				}
				picScreenPreview.Image = GetScreenPreview();
			}
		}

		private void radRecommendedResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radRecommendedResolution.Checked)
			{
				picScreenPreview.Width = frmNESInject.RECOMMENDED_RESOLUTION.Width;
				picScreenPreview.Height = frmNESInject.RECOMMENDED_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
				if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					picBorderPreview.Image = GetBorderPreview();
				}
				if (InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER || 1 == 0)
				{
					chkStretchToFill.Visible = true;
				}
				picScreenPreview.Image = GetScreenPreview();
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
				if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					picBorderPreview.Image = GetBorderPreview();
				}
				if (InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER || 1 == 0)
				{
					chkStretchToFill.Visible = true;
				}
				picScreenPreview.Image = GetScreenPreview();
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
				if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					picBorderPreview.Image = GetBorderPreview();
				}
				if (InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER || 1 == 0)
				{
					chkStretchToFill.Visible = false;
				}
				picScreenPreview.Image = GetScreenPreview();
			}
			else
			{
				txtCustomResolutionWidth.Enabled = false;
				txtCustomResolutionHeight.Enabled = false;
				picScreenPreview.Image = GetScreenPreview();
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
				}
				else
				{
					picScreenPreview.Width = num;
					picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
					FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
					if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
					{
						picBorderPreview.Image = GetBorderPreview();
					}
				}
			}
			catch
			{
				txtCustomResolutionWidth.Text = "0";
			}
			picScreenPreview.Image = GetScreenPreview();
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
				}
				else
				{
					picScreenPreview.Height = num;
					picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
					FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
					if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
					{
						picBorderPreview.Image = GetBorderPreview();
					}
				}
			}
			catch
			{
				txtCustomResolutionHeight.Text = "0";
			}
			picScreenPreview.Image = GetScreenPreview();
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

		private void chkDisableDarkFilter_CheckedChanged(object sender, EventArgs e)
		{
			if (chkDisableDarkFilter.Checked)
			{
				picScreenPreview.Image = Utils.AdjustBrightness((Bitmap)GetScreenPreview(), 0);
			}
			else
			{
				picScreenPreview.Image = Utils.AdjustBrightness((Bitmap)GetScreenPreview(), -25);
			}
			FinalContentOptions.DarkFilter = !chkDisableDarkFilter.Checked;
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
			frmButtonRemapper frmButtonRemapper = new frmButtonRemapper(FinalContentOptions.ButtonsLayout, Platform.PLATFORM_NES, InjectionMethod);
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
			bool flag = InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || InjectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER;
			Bitmap bitmap = null;
			switch (comboBottomScreen.SelectedIndex)
			{
			case 0:
				bitmap = null;
				break;
			case 1:
				bitmap = (flag ? Resources.bottom_en : Resources.virtuanes_bottom_en);
				break;
			case 2:
				bitmap = (flag ? Resources.bottom_de : Resources.virtuanes_bottom_de);
				break;
			case 3:
				bitmap = (flag ? Resources.bottom_es : Resources.virtuanes_bottom_es);
				break;
			case 4:
				bitmap = (flag ? Resources.bottom_fr : Resources.virtuanes_bottom_fr);
				break;
			case 5:
				bitmap = (flag ? Resources.bottom_it : Resources.virtuanes_bottom_it);
				break;
			case 6:
				bitmap = (flag ? Resources.bottom_ja : Resources.virtuanes_bottom_ja);
				break;
			case 7:
				bitmap = (flag ? Resources.bottom_nl : Resources.virtuanes_bottom_nl);
				break;
			case 8:
				bitmap = (flag ? Resources.bottom_pt : Resources.virtuanes_bottom_pt);
				break;
			case 9:
				bitmap = (flag ? Resources.bottom_ru : Resources.virtuanes_bottom_ru);
				break;
			case 10:
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES;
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
					PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES = Path.GetDirectoryName(openFileDialog.FileName);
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

		private void comboBorderImage_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			Bitmap bitmap = null;
			switch (comboBorderImage.SelectedIndex)
			{
			case 0:
				bitmap = null;
				break;
			case 1:
				bitmap = Resources.border_nes_mario;
				break;
			case 2:
				bitmap = Resources.border_nes_metroid;
				break;
			case 3:
				bitmap = Resources.border_nes_zelda;
				break;
			case 4:
				bitmap = Resources.border_nes_mario_blocks;
				break;
			case 5:
				bitmap = Resources.border_nes_mario_bricks;
				break;
			case 6:
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderNES;
				}
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						bitmap = new Bitmap(openFileDialog.FileName);
						if (bitmap.Width != 400 || bitmap.Height != 240)
						{
							NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
							SelectAppropriateBorderImage();
							return;
						}
					}
					catch (Exception ex)
					{
						NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						SelectAppropriateBorderImage();
						return;
					}
					PlatformCommonUtils.ApplicationSettings.LastPathBorderNES = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
					break;
				}
				SelectAppropriateBorderImage();
				return;
			}
			}
			if (FinalContentOptions.BorderImage != null)
			{
				FinalContentOptions.BorderImage.Dispose();
			}
			if (bitmap != null)
			{
				FinalContentOptions.BorderImage = (Bitmap)bitmap.Clone();
				bitmap.Dispose();
			}
			else
			{
				FinalContentOptions.BorderImage = null;
			}
			picBorderPreview.Image = GetBorderPreview();
		}

		private void chkEnableRewind_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.RewindFeature = chkEnableRewind.Checked;
		}

		private void chkAutoSaveLoadState_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.AutomaticSaveAndLoad = chkAutoSaveLoadState.Checked;
		}

		private void frmNESContentOptionsEditor_Load(object sender, EventArgs e)
		{
			picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
			picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
		}

		private void btnEditCoreOptions_Click(object sender, EventArgs e)
		{
			List<string> theImportantOnes = new List<string>();
			switch (InjectionMethod)
			{
			case NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				theImportantOnes = frmNESInject.CoreOptionsFCEUMM.ToList();
				break;
			case NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
				theImportantOnes = frmNESInject.CoreOptionsNestopia.ToList();
				break;
			case NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
				theImportantOnes = frmNESInject.CoreOptionsVirtuaNES3DS.ToList();
				break;
			}
			frmCoreOptionsEditor frmCoreOptionsEditor = new frmCoreOptionsEditor(FinalContentOptions.CoreOptions, theImportantOnes);
			if (frmCoreOptionsEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.CoreOptions = frmCoreOptionsEditor.FinalCoreOptions;
			}
			frmCoreOptionsEditor.Dispose();
		}

		private void chkCropOverscan_CheckedChanged(object sender, EventArgs e)
		{
			btnCustomizeOverscanCrop.Visible = chkCropOverscan.Checked;
			FinalContentOptions.OverscanCropInfo.Enable = chkCropOverscan.Checked;
			picScreenPreview.Image = GetScreenPreview();
			if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
			{
				picBorderPreview.Image = GetBorderPreview();
			}
			chkStretchToFill.Enabled = FinalContentOptions.OverscanCropInfo.Enable;
		}

		private void btnCustomizeOverscanCrop_Click(object sender, EventArgs e)
		{
			frmOverscanCropEditor frmOverscanCropEditor = new frmOverscanCropEditor(FinalContentOptions.OverscanCropInfo, PlatformCommonUtils.ApplicationSettings.DefaultOverscanCropInfoNES, InjectionMethod, RomFile);
			if (frmOverscanCropEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.OverscanCropInfo = new OverscanCropInfo(frmOverscanCropEditor.FinalOverscanCropInfo);
				picScreenPreview.Image = GetScreenPreview();
				if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					picBorderPreview.Image = GetBorderPreview();
				}
			}
			frmOverscanCropEditor.Dispose();
		}

		private void chkStretchToFill_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.OverscanCropInfo.StretchToFill = chkStretchToFill.Checked;
			picScreenPreview.Image = GetScreenPreview();
			if (InjectionMethod == NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
			{
				picBorderPreview.Image = GetBorderPreview();
			}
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.NES.frmNESContentOptionsEditor));
			this.btnOk = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.groupEmulatorSettings = new System.Windows.Forms.GroupBox();
			this.lblBorderImage = new System.Windows.Forms.Label();
			this.picBorderPreview = new PictureBoxWithInterpolationMode();
			this.comboBorderImage = new System.Windows.Forms.ComboBox();
			this.chkAutoSaveLoadState = new System.Windows.Forms.CheckBox();
			this.chkEnableRewind = new System.Windows.Forms.CheckBox();
			this.comboBottomScreen = new System.Windows.Forms.ComboBox();
			this.lblBottomScreen = new System.Windows.Forms.Label();
			this.picBottomScreenPreview = new System.Windows.Forms.PictureBox();
			this.btnEditCoreOptions = new System.Windows.Forms.Button();
			this.btnEditButtonsLayout = new System.Windows.Forms.Button();
			this.lblWarningRewind = new System.Windows.Forms.Label();
			this.chkDisableDarkFilter = new System.Windows.Forms.CheckBox();
			this.chkEnableBilinearFilter = new System.Windows.Forms.CheckBox();
			this.radCustomResolution = new System.Windows.Forms.RadioButton();
			this.radPixelPerfectResolution = new System.Windows.Forms.RadioButton();
			this.lblCustomWidth = new System.Windows.Forms.Label();
			this.pic3DSBackground = new System.Windows.Forms.PictureBox();
			this.picScreenPreview = new PictureBoxWithInterpolationMode();
			this.txtCustomResolutionWidth = new System.Windows.Forms.TextBox();
			this.radFullScreenResolution = new System.Windows.Forms.RadioButton();
			this.txtCustomResolutionHeight = new System.Windows.Forms.TextBox();
			this.lblCustomHeight = new System.Windows.Forms.Label();
			this.radRecommendedResolution = new System.Windows.Forms.RadioButton();
			this.chkCropOverscan = new System.Windows.Forms.CheckBox();
			this.btnCustomizeOverscanCrop = new System.Windows.Forms.Button();
			this.groupScreenSize = new System.Windows.Forms.GroupBox();
			this.chkStretchToFill = new System.Windows.Forms.CheckBox();
			this.groupEmulatorSettings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).BeginInit();
			this.groupScreenSize.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			componentResourceManager.ApplyResources(this.groupEmulatorSettings, "groupEmulatorSettings");
			this.groupEmulatorSettings.Controls.Add(this.lblBorderImage);
			this.groupEmulatorSettings.Controls.Add(this.picBorderPreview);
			this.groupEmulatorSettings.Controls.Add(this.comboBorderImage);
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
			componentResourceManager.ApplyResources(this.lblBorderImage, "lblBorderImage");
			this.lblBorderImage.Name = "lblBorderImage";
			this.lblBorderImage.UseMnemonic = false;
			this.picBorderPreview.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreview, "picBorderPreview");
			this.picBorderPreview.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picBorderPreview.Name = "picBorderPreview";
			this.picBorderPreview.TabStop = false;
			this.comboBorderImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImage.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImage, "comboBorderImage");
			this.comboBorderImage.Name = "comboBorderImage";
			this.comboBorderImage.SelectedIndexChanged += new System.EventHandler(comboBorderImage_SelectedIndexChanged);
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
			this.lblWarningRewind.ForeColor = System.Drawing.Color.Red;
			this.lblWarningRewind.Name = "lblWarningRewind";
			this.lblWarningRewind.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.chkDisableDarkFilter, "chkDisableDarkFilter");
			this.chkDisableDarkFilter.Name = "chkDisableDarkFilter";
			this.chkDisableDarkFilter.UseMnemonic = false;
			this.chkDisableDarkFilter.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilter.CheckedChanged += new System.EventHandler(chkDisableDarkFilter_CheckedChanged);
			this.chkEnableBilinearFilter.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilter, "chkEnableBilinearFilter");
			this.chkEnableBilinearFilter.Name = "chkEnableBilinearFilter";
			this.chkEnableBilinearFilter.UseMnemonic = false;
			this.chkEnableBilinearFilter.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilter.CheckedChanged += new System.EventHandler(chkEnableBilinearFilter_CheckedChanged);
			componentResourceManager.ApplyResources(this.radCustomResolution, "radCustomResolution");
			this.radCustomResolution.Name = "radCustomResolution";
			this.radCustomResolution.UseMnemonic = false;
			this.radCustomResolution.UseVisualStyleBackColor = false;
			this.radCustomResolution.CheckedChanged += new System.EventHandler(radCustomResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.radPixelPerfectResolution, "radPixelPerfectResolution");
			this.radPixelPerfectResolution.Name = "radPixelPerfectResolution";
			this.radPixelPerfectResolution.UseMnemonic = false;
			this.radPixelPerfectResolution.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolution.CheckedChanged += new System.EventHandler(radPixelPerfectResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblCustomWidth, "lblCustomWidth");
			this.lblCustomWidth.Name = "lblCustomWidth";
			this.lblCustomWidth.UseMnemonic = false;
			this.pic3DSBackground.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.pic3DSBackground, "pic3DSBackground");
			this.pic3DSBackground.Name = "pic3DSBackground";
			this.pic3DSBackground.TabStop = false;
			this.picScreenPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.screen_preview_image_nes;
			componentResourceManager.ApplyResources(this.picScreenPreview, "picScreenPreview");
			this.picScreenPreview.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Bilinear;
			this.picScreenPreview.Name = "picScreenPreview";
			this.picScreenPreview.TabStop = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidth, "txtCustomResolutionWidth");
			this.txtCustomResolutionWidth.Name = "txtCustomResolutionWidth";
			this.txtCustomResolutionWidth.TextChanged += new System.EventHandler(txtCustomResolutionWidth_TextChanged);
			componentResourceManager.ApplyResources(this.radFullScreenResolution, "radFullScreenResolution");
			this.radFullScreenResolution.Name = "radFullScreenResolution";
			this.radFullScreenResolution.UseMnemonic = false;
			this.radFullScreenResolution.UseVisualStyleBackColor = false;
			this.radFullScreenResolution.CheckedChanged += new System.EventHandler(radFullScreenResolution_CheckedChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeight, "txtCustomResolutionHeight");
			this.txtCustomResolutionHeight.Name = "txtCustomResolutionHeight";
			this.txtCustomResolutionHeight.TextChanged += new System.EventHandler(txtCustomResolutionHeight_TextChanged);
			componentResourceManager.ApplyResources(this.lblCustomHeight, "lblCustomHeight");
			this.lblCustomHeight.Name = "lblCustomHeight";
			this.lblCustomHeight.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.radRecommendedResolution, "radRecommendedResolution");
			this.radRecommendedResolution.Name = "radRecommendedResolution";
			this.radRecommendedResolution.UseMnemonic = false;
			this.radRecommendedResolution.UseVisualStyleBackColor = false;
			this.radRecommendedResolution.CheckedChanged += new System.EventHandler(radRecommendedResolution_CheckedChanged);
			this.chkCropOverscan.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkCropOverscan, "chkCropOverscan");
			this.chkCropOverscan.Name = "chkCropOverscan";
			this.chkCropOverscan.UseMnemonic = false;
			this.chkCropOverscan.UseVisualStyleBackColor = false;
			this.chkCropOverscan.CheckedChanged += new System.EventHandler(chkCropOverscan_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnCustomizeOverscanCrop, "btnCustomizeOverscanCrop");
			this.btnCustomizeOverscanCrop.Name = "btnCustomizeOverscanCrop";
			this.btnCustomizeOverscanCrop.UseMnemonic = false;
			this.btnCustomizeOverscanCrop.UseVisualStyleBackColor = true;
			this.btnCustomizeOverscanCrop.Click += new System.EventHandler(btnCustomizeOverscanCrop_Click);
			componentResourceManager.ApplyResources(this.groupScreenSize, "groupScreenSize");
			this.groupScreenSize.Controls.Add(this.chkStretchToFill);
			this.groupScreenSize.Controls.Add(this.btnCustomizeOverscanCrop);
			this.groupScreenSize.Controls.Add(this.chkCropOverscan);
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
			this.groupScreenSize.Controls.Add(this.chkDisableDarkFilter);
			this.groupScreenSize.Name = "groupScreenSize";
			this.groupScreenSize.TabStop = false;
			this.chkStretchToFill.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkStretchToFill, "chkStretchToFill");
			this.chkStretchToFill.Name = "chkStretchToFill";
			this.chkStretchToFill.UseMnemonic = false;
			this.chkStretchToFill.UseVisualStyleBackColor = false;
			this.chkStretchToFill.CheckedChanged += new System.EventHandler(chkStretchToFill_CheckedChanged);
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.groupScreenSize);
			base.Controls.Add(this.groupEmulatorSettings);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmNESContentOptionsEditor";
			base.Load += new System.EventHandler(frmNESContentOptionsEditor_Load);
			this.groupEmulatorSettings.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picBorderPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).EndInit();
			this.groupScreenSize.ResumeLayout(false);
			this.groupScreenSize.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
