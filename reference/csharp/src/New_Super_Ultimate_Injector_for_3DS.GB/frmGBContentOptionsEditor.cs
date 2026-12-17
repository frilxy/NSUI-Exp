using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS.GB
{
	public class frmGBContentOptionsEditor : Form
	{
		private GBInjectionMethod InjectionMethod;

		private bool DoRefresh = true;

		private byte[] RomFile;

		private IContainer components;

		private GroupBox groupScreenSize;

		private CheckBox chkEnableBilinearFilter;

		private RadioButton radFullScreenResolution;

		private TextBox txtCustomResolutionHeight;

		private Label lblCustomWidth;

		private TextBox txtCustomResolutionWidth;

		private RadioButton radPixelPerfectResolution;

		private PictureBox pic3DSBackground;

		private Label lblCustomHeight;

		private RadioButton radCustomResolution;

		private PictureBoxWithInterpolationMode picScreenPreview;

		private GroupBox groupEmulatorSettings;

		private Button btnEditButtonsLayout;

		private Button btnOk;

		private Button btnCancel;

		private Button btnEditCoreOptions;

		private CheckBox chkDisableDarkFilter;

		private RadioButton radRecommendedResolution;

		private Label lblSoundMultiSample;

		private Panel panelAlternativePalette;

		private PictureBox picAlternativePaletteColor0;

		private Button btnEditAlternativePalette;

		private PictureBox picAlternativePaletteColor1;

		private PictureBox picAlternativePaletteColor2;

		private PictureBox picAlternativePaletteColor3;

		private PictureBox picAlternativePaletteColorLCD;

		private Panel panelDefaultPalette;

		private PictureBox picDefaultPaletteColor0;

		private Button btnEditDefaultPalette;

		private PictureBox picDefaultPaletteColor1;

		private PictureBox picDefaultPaletteColor2;

		private PictureBox picDefaultPaletteColor3;

		private PictureBox picDefaultPaletteColorLCD;

		private Panel panelOBJ1Palette;

		private PictureBox picOBJ1PaletteColor0;

		private Button btnEditOBJ1Palette;

		private PictureBox picOBJ1PaletteColor1;

		private PictureBox picOBJ1PaletteColor2;

		private PictureBox picOBJ1PaletteColor3;

		private Panel panelOBJ0Palette;

		private PictureBox picOBJ0PaletteColor0;

		private Button btnEditOBJ0Palette;

		private PictureBox picOBJ0PaletteColor1;

		private PictureBox picOBJ0PaletteColor2;

		private PictureBox picOBJ0PaletteColor3;

		private Panel panelBGPalette;

		private PictureBox picBGPaletteColor0;

		private Button btnEditBGPalette;

		private PictureBox picBGPaletteColor1;

		private PictureBox picBGPaletteColor2;

		private PictureBox picBGPaletteColor3;

		private Button btnLoadScheme;

		private Button btnSaveScheme;

		private CheckBox chkDisablePowerLED;

		private Button btnTestBootstrap;

		private Button btnSwapGlobalPalettes;

		public ComboBox comboSoundMultiSample;

		private PictureBox picBorderPreview;

		private Label lblBorderImage;

		public ComboBox comboBorderImage;

		public ComboBox comboBottomScreen;

		private Label lblBottomScreen;

		private PictureBox picBottomScreenPreview;

		private Label lblWarningRewind;

		private CheckBox chkAutoSaveLoadState;

		private CheckBox chkEnableRewind;

		private Panel panelColorizationModes;

		private RadioButton radBootstrap2ColorizationMode;

		private RadioButton radBootstrap1ColorizationMode;

		private RadioButton radOldColorizationMode;

		private Label lblPalettes;

		public ContentOptions FinalContentOptions { get; set; }

		public frmGBContentOptionsEditor(frmGBInject parentForm, GBInjectionMethod injectionMethod, ContentOptions contentOptions, byte[] romFile)
		{
			InitializeComponent();
			RomFile = romFile;
			bool flag = injectionMethod == GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER || injectionMethod == GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER;
			Text = strings.content_options_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnEditAlternativePalette.Text = strings.content_options_gb_edit_alternative_palette_button;
			btnEditBGPalette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "BG");
			btnEditButtonsLayout.Text = strings.content_options_edit_buttons_layout_button;
			btnEditCoreOptions.Text = strings.content_options_edit_core_options_button;
			btnEditDefaultPalette.Text = strings.content_options_gb_edit_default_palette_button;
			btnEditOBJ0Palette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "OBJ0");
			btnEditOBJ1Palette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "OBJ1");
			btnLoadScheme.Text = strings.content_options_gb_load_palettes_scheme_button;
			btnOk.Text = strings.dialog_ok;
			btnSaveScheme.Text = strings.content_options_gb_save_palettes_scheme_button;
			btnSwapGlobalPalettes.Text = strings.content_options_gb_swap_palettes_button;
			btnTestBootstrap.Text = strings.content_options_gb_test_game_button;
			PlatformCommonUtils.RegisterTooltip(chkAutoSaveLoadState, strings.tooltip_content_options_auto_save_load_checkbox).Text = strings.content_options_auto_save_load_checkbox;
			chkDisableDarkFilter.Text = strings.content_options_disable_dark_filter_checkbox;
			chkDisablePowerLED.Text = strings.content_options_gb_disable_power_led_checkbox;
			chkEnableBilinearFilter.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableRewind.Text = strings.content_options_enable_rewind_checkbox;
			comboBorderImage.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_gb_original_gb_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_gb_pokemon_red_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_gb_pokemon_blue_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_gb_kirby_border_listitem);
			comboBorderImage.Items.Add(strings.content_options_gb_custom_border_listitem);
			PlatformCommonUtils.RegisterTooltip(comboBorderImage, strings.tooltip_content_options_gb_border_listbox);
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
			comboSoundMultiSample.Items.Add("0");
			comboSoundMultiSample.Items.Add("1");
			comboSoundMultiSample.Items.Add("2");
			comboSoundMultiSample.Items.Add("3");
			comboSoundMultiSample.Items.Add("4");
			GroupBox groupBox = groupEmulatorSettings;
			string text;
			if (!flag)
			{
				if (injectionMethod != GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING && injectionMethod != 0 && injectionMethod != GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE)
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
			lblBorderImage.Text = strings.content_options_border_image_label;
			lblBottomScreen.Text = strings.content_options_bottom_screen_label;
			lblCustomHeight.Text = strings.content_options_height_label;
			lblCustomWidth.Text = strings.content_options_width_label;
			lblPalettes.Text = strings.content_options_gb_palettes_label;
			lblSoundMultiSample.Text = "SoundMultiSample:";
			lblWarningRewind.Text = strings.content_options_warning_rewind_lag_label;
			radBootstrap1ColorizationMode.Text = strings.content_options_gb_colorization_mode_2_radiobutton;
			radBootstrap2ColorizationMode.Text = strings.content_options_gb_colorization_mode_3_radiobutton;
			radCustomResolution.Text = strings.content_options_screen_custom_size_radiobutton;
			radFullScreenResolution.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radOldColorizationMode.Text = strings.content_options_gb_colorization_mode_1_radiobutton;
			radPixelPerfectResolution.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolution.Text = string.Format("{0} (" + frmGBInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGBInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			txtCustomResolutionWidth.Text = "400";
			txtCustomResolutionHeight.Text = "240";
			InjectionMethod = injectionMethod;
			FinalContentOptions = new ContentOptions(contentOptions);
			switch (injectionMethod)
			{
			case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
			case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
				base.ClientSize = new Size(898, 412);
				chkDisableDarkFilter.Visible = false;
				chkEnableBilinearFilter.Visible = true;
				lblSoundMultiSample.Visible = false;
				comboSoundMultiSample.Visible = false;
				lblBorderImage.Visible = false;
				comboBorderImage.Visible = false;
				picBorderPreview.Visible = false;
				chkDisablePowerLED.Visible = false;
				lblSoundMultiSample.Visible = false;
				comboSoundMultiSample.Visible = false;
				panelColorizationModes.Visible = false;
				chkEnableBilinearFilter.Checked = contentOptions.BilinearFilter;
				SelectAppropriateBottomScreen();
				chkAutoSaveLoadState.Checked = contentOptions.AutomaticSaveAndLoad;
				chkEnableRewind.Checked = contentOptions.RewindFeature;
				break;
			case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
				base.ClientSize = new Size(898, 516);
				chkDisableDarkFilter.Visible = true;
				chkEnableBilinearFilter.Visible = false;
				lblSoundMultiSample.Visible = true;
				comboSoundMultiSample.Visible = true;
				lblBottomScreen.Visible = false;
				comboBottomScreen.Visible = false;
				picBottomScreenPreview.Visible = false;
				lblBorderImage.Location = lblBottomScreen.Location;
				comboBorderImage.Location = comboBottomScreen.Location;
				picBorderPreview.Location = picBottomScreenPreview.Location;
				chkAutoSaveLoadState.Enabled = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				btnEditButtonsLayout.Visible = false;
				btnEditCoreOptions.Visible = false;
				chkDisableDarkFilter.Checked = !contentOptions.DarkFilter;
				SelectAppropriateBorderImage();
				chkDisablePowerLED.Checked = !contentOptions.ShowPowerLED;
				comboSoundMultiSample.SelectedIndex = contentOptions.SoundMultiSample;
				radOldColorizationMode.Checked = false;
				radBootstrap1ColorizationMode.Checked = false;
				radBootstrap2ColorizationMode.Checked = false;
				switch (contentOptions.PaletteColorizationMode)
				{
				case ContentOptions.ColorizationMode.MODE_OLD:
					radOldColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP1:
					radBootstrap1ColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP2:
					radBootstrap2ColorizationMode.Checked = true;
					break;
				}
				RefreshPalettesPreview();
				break;
			case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				base.ClientSize = new Size(898, 516);
				chkDisableDarkFilter.Visible = true;
				chkEnableBilinearFilter.Visible = false;
				lblSoundMultiSample.Visible = false;
				comboSoundMultiSample.Visible = false;
				lblBottomScreen.Visible = false;
				comboBottomScreen.Visible = false;
				picBottomScreenPreview.Visible = false;
				lblBorderImage.Location = lblBottomScreen.Location;
				comboBorderImage.Location = comboBottomScreen.Location;
				picBorderPreview.Location = picBottomScreenPreview.Location;
				chkAutoSaveLoadState.Enabled = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				btnEditButtonsLayout.Visible = false;
				btnEditCoreOptions.Visible = false;
				chkDisableDarkFilter.Checked = !contentOptions.DarkFilter;
				SelectAppropriateBorderImage();
				chkDisablePowerLED.Checked = !contentOptions.ShowPowerLED;
				radOldColorizationMode.Checked = false;
				radBootstrap1ColorizationMode.Checked = false;
				radBootstrap2ColorizationMode.Checked = false;
				switch (contentOptions.PaletteColorizationMode)
				{
				case ContentOptions.ColorizationMode.MODE_OLD:
					radOldColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP1:
					radBootstrap1ColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP2:
					radBootstrap2ColorizationMode.Checked = true;
					break;
				}
				RefreshPalettesPreview();
				break;
			case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
				base.ClientSize = new Size(898, 516);
				chkDisableDarkFilter.Visible = true;
				chkEnableBilinearFilter.Visible = false;
				lblSoundMultiSample.Visible = false;
				comboSoundMultiSample.Visible = false;
				lblBottomScreen.Visible = false;
				comboBottomScreen.Visible = false;
				picBottomScreenPreview.Visible = false;
				lblBorderImage.Location = lblBottomScreen.Location;
				comboBorderImage.Location = comboBottomScreen.Location;
				picBorderPreview.Location = picBottomScreenPreview.Location;
				chkAutoSaveLoadState.Enabled = false;
				chkEnableRewind.Visible = false;
				lblWarningRewind.Visible = false;
				btnEditButtonsLayout.Visible = false;
				btnEditCoreOptions.Visible = false;
				chkDisableDarkFilter.Checked = !contentOptions.DarkFilter;
				SelectAppropriateBorderImage();
				chkDisablePowerLED.Checked = !contentOptions.ShowPowerLED;
				radOldColorizationMode.Checked = false;
				radBootstrap1ColorizationMode.Checked = false;
				radBootstrap2ColorizationMode.Checked = false;
				switch (contentOptions.PaletteColorizationMode)
				{
				case ContentOptions.ColorizationMode.MODE_OLD:
					radOldColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP1:
					radBootstrap1ColorizationMode.Checked = true;
					break;
				case ContentOptions.ColorizationMode.MODE_BOOTSTRAP2:
					radBootstrap2ColorizationMode.Checked = true;
					break;
				}
				RefreshPalettesPreview();
				break;
			}
			int width = contentOptions.ScreenSize.Width;
			int height = contentOptions.ScreenSize.Height;
			if (width == frmGBInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGBInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolution.Checked = true;
				return;
			}
			if (width == frmGBInject.RECOMMENDED_RESOLUTION.Width && height == frmGBInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolution.Checked = true;
				return;
			}
			if (width == 400 && height == 240)
			{
				radFullScreenResolution.Checked = true;
				return;
			}
			radCustomResolution.Checked = true;
			txtCustomResolutionWidth.Text = width.ToString();
			txtCustomResolutionHeight.Text = height.ToString();
		}

		private void RefreshPalettesPreview()
		{
			picDefaultPaletteColorLCD.BackColor = FinalContentOptions.DefaultPalette.ColorLCD;
			picDefaultPaletteColor0.BackColor = FinalContentOptions.DefaultPalette.Color0;
			picDefaultPaletteColor1.BackColor = FinalContentOptions.DefaultPalette.Color1;
			picDefaultPaletteColor2.BackColor = FinalContentOptions.DefaultPalette.Color2;
			picDefaultPaletteColor3.BackColor = FinalContentOptions.DefaultPalette.Color3;
			picAlternativePaletteColorLCD.BackColor = FinalContentOptions.AlternativePalette.ColorLCD;
			picAlternativePaletteColor0.BackColor = FinalContentOptions.AlternativePalette.Color0;
			picAlternativePaletteColor1.BackColor = FinalContentOptions.AlternativePalette.Color1;
			picAlternativePaletteColor2.BackColor = FinalContentOptions.AlternativePalette.Color2;
			picAlternativePaletteColor3.BackColor = FinalContentOptions.AlternativePalette.Color3;
			picBGPaletteColor0.BackColor = FinalContentOptions.BGPalette.Color0;
			picBGPaletteColor1.BackColor = FinalContentOptions.BGPalette.Color1;
			picBGPaletteColor2.BackColor = FinalContentOptions.BGPalette.Color2;
			picBGPaletteColor3.BackColor = FinalContentOptions.BGPalette.Color3;
			picOBJ0PaletteColor0.BackColor = FinalContentOptions.OBJ0Palette.Color0;
			picOBJ0PaletteColor1.BackColor = FinalContentOptions.OBJ0Palette.Color1;
			picOBJ0PaletteColor2.BackColor = FinalContentOptions.OBJ0Palette.Color2;
			picOBJ0PaletteColor3.BackColor = FinalContentOptions.OBJ0Palette.Color3;
			picOBJ1PaletteColor0.BackColor = FinalContentOptions.OBJ1Palette.Color0;
			picOBJ1PaletteColor1.BackColor = FinalContentOptions.OBJ1Palette.Color1;
			picOBJ1PaletteColor2.BackColor = FinalContentOptions.OBJ1Palette.Color2;
			picOBJ1PaletteColor3.BackColor = FinalContentOptions.OBJ1Palette.Color3;
			picBorderPreview.Image = GetBorderPreview();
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

		private void SelectAppropriateBorderImage()
		{
			DoRefresh = false;
			Bitmap borderImage = FinalContentOptions.BorderImage;
			if (borderImage == null)
			{
				comboBorderImage.SelectedIndex = 0;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_gb))
			{
				comboBorderImage.SelectedIndex = 1;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_poke_red))
			{
				comboBorderImage.SelectedIndex = 2;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_poke_blue))
			{
				comboBorderImage.SelectedIndex = 3;
			}
			else if (Utils.CompareBitmaps(borderImage, Resources.border_kirby))
			{
				comboBorderImage.SelectedIndex = 4;
			}
			else
			{
				comboBorderImage.SelectedIndex = 5;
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
			if (FinalContentOptions.BorderImage != null)
			{
				graphics.DrawImage(Utils.FillColor(new Bitmap(164, 148), (FinalContentOptions.PaletteColorizationMode == ContentOptions.ColorizationMode.MODE_OLD) ? FinalContentOptions.DefaultPalette.ColorLCD : Color.Black, new Rectangle(0, 0, 164, 148)), 118, 46);
			}
			Bitmap screen_preview_image_gb = Resources.screen_preview_image_gb;
			screen_preview_image_gb = Utils.ApplyPalette(screen_preview_image_gb, new Palette(Color.FromArgb(255, 255, 255), Color.FromArgb(181, 181, 181), Color.FromArgb(107, 107, 107), Color.FromArgb(0, 0, 0)), (FinalContentOptions.PaletteColorizationMode == ContentOptions.ColorizationMode.MODE_OLD) ? FinalContentOptions.DefaultPalette : FinalContentOptions.BGPalette);
			graphics.DrawImage(screen_preview_image_gb, 120, 48);
			return bitmap;
		}

		private void radPixelPerfectResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radPixelPerfectResolution.Checked)
			{
				picScreenPreview.Width = frmGBInject.PIXEL_PERFECT_RESOLUTION.Width;
				picScreenPreview.Height = frmGBInject.PIXEL_PERFECT_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
		}

		private void radRecommendedResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radRecommendedResolution.Checked)
			{
				picScreenPreview.Width = frmGBInject.RECOMMENDED_RESOLUTION.Width;
				picScreenPreview.Height = frmGBInject.RECOMMENDED_RESOLUTION.Height;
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
			frmButtonRemapper frmButtonRemapper = new frmButtonRemapper(FinalContentOptions.ButtonsLayout, Platform.PLATFORM_GB);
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
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB;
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
					PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB = Path.GetDirectoryName(openFileDialog.FileName);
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

		private void frmGBContentOptionsEditor_Load(object sender, EventArgs e)
		{
			picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
			picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
		}

		private void btnEditCoreOptions_Click(object sender, EventArgs e)
		{
			List<string> theImportantOnes = new List<string>();
			switch (InjectionMethod)
			{
			case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				theImportantOnes = frmGBInject.CoreOptionsGambatte.ToList();
				break;
			case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
				theImportantOnes = frmGBInject.CoreOptionsTGBDual.ToList();
				break;
			}
			frmCoreOptionsEditor frmCoreOptionsEditor = new frmCoreOptionsEditor(FinalContentOptions.CoreOptions, theImportantOnes);
			if (frmCoreOptionsEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.CoreOptions = frmCoreOptionsEditor.FinalCoreOptions;
			}
			frmCoreOptionsEditor.Dispose();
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
				bitmap = Resources.border_gb;
				break;
			case 2:
				bitmap = Resources.border_poke_red;
				break;
			case 3:
				bitmap = Resources.border_poke_blue;
				break;
			case 4:
				bitmap = Resources.border_kirby;
				break;
			case 5:
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderGB))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderGB;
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
					PlatformCommonUtils.ApplicationSettings.LastPathBorderGB = Path.GetDirectoryName(openFileDialog.FileName);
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
			PictureBox pictureBox = picBorderPreview;
			Image image = (picBorderPreview.Image = GetBorderPreview());
			pictureBox.Image = image;
		}

		private void radOldColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (radOldColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = true;
				panelAlternativePalette.Visible = true;
				panelBGPalette.Visible = false;
				panelOBJ0Palette.Visible = false;
				panelOBJ1Palette.Visible = false;
				btnTestBootstrap.Visible = false;
				btnSwapGlobalPalettes.Visible = true;
				FinalContentOptions.PaletteColorizationMode = ContentOptions.ColorizationMode.MODE_OLD;
				picBorderPreview.Image = GetBorderPreview();
			}
		}

		private void radBootstrap1ColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (radBootstrap1ColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = false;
				panelAlternativePalette.Visible = false;
				panelBGPalette.Visible = true;
				panelOBJ0Palette.Visible = true;
				panelOBJ1Palette.Visible = true;
				btnTestBootstrap.Visible = true;
				btnSwapGlobalPalettes.Visible = false;
				FinalContentOptions.PaletteColorizationMode = ContentOptions.ColorizationMode.MODE_BOOTSTRAP1;
				picBorderPreview.Image = GetBorderPreview();
			}
		}

		private void radBootstrap2ColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (radBootstrap2ColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = false;
				panelAlternativePalette.Visible = false;
				panelBGPalette.Visible = true;
				panelOBJ0Palette.Visible = true;
				panelOBJ1Palette.Visible = false;
				btnTestBootstrap.Visible = true;
				btnSwapGlobalPalettes.Visible = false;
				FinalContentOptions.PaletteColorizationMode = ContentOptions.ColorizationMode.MODE_BOOTSTRAP2;
				picBorderPreview.Image = GetBorderPreview();
			}
		}

		private void btnEditDefaultPalette_Click(object sender, EventArgs e)
		{
			frmPaletteEditor frmPaletteEditor = new frmPaletteEditor(FinalContentOptions.DefaultPalette, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultDefaultPaletteGB), editLCDColor: true);
			if (frmPaletteEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.DefaultPalette = frmPaletteEditor.FinalPalette;
				RefreshPalettesPreview();
			}
			frmPaletteEditor.Dispose();
		}

		private void btnEditAlternativePalette_Click(object sender, EventArgs e)
		{
			frmPaletteEditor frmPaletteEditor = new frmPaletteEditor(FinalContentOptions.AlternativePalette, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultAlternativePaletteGB), editLCDColor: true);
			if (frmPaletteEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.AlternativePalette = frmPaletteEditor.FinalPalette;
				RefreshPalettesPreview();
			}
			frmPaletteEditor.Dispose();
		}

		private void btnEditBGPalette_Click(object sender, EventArgs e)
		{
			frmPaletteEditor frmPaletteEditor = new frmPaletteEditor(FinalContentOptions.BGPalette, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultBGPaletteGB), editLCDColor: false);
			if (frmPaletteEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.BGPalette = frmPaletteEditor.FinalPalette;
				RefreshPalettesPreview();
			}
			frmPaletteEditor.Dispose();
		}

		private void btnEditOBJ0Palette_Click(object sender, EventArgs e)
		{
			frmPaletteEditor frmPaletteEditor = new frmPaletteEditor(FinalContentOptions.OBJ0Palette, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultOBJ0PaletteGB), editLCDColor: false);
			if (frmPaletteEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.OBJ0Palette = frmPaletteEditor.FinalPalette;
				RefreshPalettesPreview();
			}
			frmPaletteEditor.Dispose();
		}

		private void btnEditOBJ1Palette_Click(object sender, EventArgs e)
		{
			frmPaletteEditor frmPaletteEditor = new frmPaletteEditor(FinalContentOptions.OBJ1Palette, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultOBJ1PaletteGB), editLCDColor: false);
			if (frmPaletteEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.OBJ1Palette = frmPaletteEditor.FinalPalette;
				RefreshPalettesPreview();
			}
			frmPaletteEditor.Dispose();
		}

		private void btnSaveScheme_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = strings.dialog_filter_palettes_scheme;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathSavePaletteSchemeGB))
			{
				saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathSavePaletteSchemeGB;
			}
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				new FileInfo(saveFileDialog.FileName);
				if (SaveScheme(saveFileDialog.FileName, FinalContentOptions.DefaultPalette, FinalContentOptions.AlternativePalette, FinalContentOptions.BGPalette, FinalContentOptions.OBJ0Palette, FinalContentOptions.OBJ1Palette) == 1)
				{
					PlatformCommonUtils.ApplicationSettings.LastPathSavePaletteSchemeGB = Path.GetDirectoryName(saveFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
		}

		public static int SaveScheme(string path, Palette defaultPalette, Palette alternativePalette, Palette bgPalette, Palette obj0Palette, Palette obj1Palette)
		{
			if (path == "")
			{
				return -1;
			}
			try
			{
				new FileInfo(path);
				ResourceWriter resourceWriter = new ResourceWriter(path);
				((IResourceWriter)resourceWriter).AddResource("DefaultPalette", (object)defaultPalette);
				((IResourceWriter)resourceWriter).AddResource("AlternativePalette", (object)alternativePalette);
				((IResourceWriter)resourceWriter).AddResource("BGPalette", (object)bgPalette);
				((IResourceWriter)resourceWriter).AddResource("OBJ0Palette", (object)obj0Palette);
				((IResourceWriter)resourceWriter).AddResource("OBJ1Palette", (object)obj1Palette);
				((IResourceWriter)resourceWriter).Generate();
				((IResourceWriter)resourceWriter).Close();
				return 1;
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return -1;
			}
		}

		private void btnLoadScheme_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_palettes_scheme;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadPaletteSchemeGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadPaletteSchemeGB;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					ResourceReader resourceReader = new ResourceReader(openFileDialog.FileName);
					resourceReader.GetResourceData("DefaultPalette", out var resourceType, out var resourceData);
					Palette original = Utils.FromByteArray<Palette>(resourceData);
					FinalContentOptions.DefaultPalette = new Palette(original);
					resourceReader.GetResourceData("AlternativePalette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalContentOptions.AlternativePalette = new Palette(original);
					resourceReader.GetResourceData("BGPalette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalContentOptions.BGPalette = new Palette(original);
					resourceReader.GetResourceData("OBJ0Palette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalContentOptions.OBJ0Palette = new Palette(original);
					resourceReader.GetResourceData("OBJ1Palette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalContentOptions.OBJ1Palette = new Palette(original);
					PlatformCommonUtils.ApplicationSettings.LastPathLoadPaletteSchemeGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
				catch
				{
				}
				RefreshPalettesPreview();
			}
		}

		private void chkDisablePowerLED_CheckedChanged(object sender, EventArgs e)
		{
			FinalContentOptions.ShowPowerLED = !chkDisablePowerLED.Checked;
		}

		private void chkDisableDarkFilter_CheckedChanged(object sender, EventArgs e)
		{
			if (chkDisableDarkFilter.Checked)
			{
				picScreenPreview.Image = Utils.AdjustBrightness(Resources.screen_preview_image_gb, 0);
			}
			else
			{
				picScreenPreview.Image = Utils.AdjustBrightness(Resources.screen_preview_image_gb, -25);
			}
			FinalContentOptions.DarkFilter = !chkDisableDarkFilter.Checked;
			picScreenPreview.Refresh();
		}

		private void btnTestBootstrap_Click(object sender, EventArgs e)
		{
			string workPath = Utils.PrepareAndGetTempFolder();
			byte[] bootstrapedROM = frmGBInject.GetBootstrapedROM(RomFile, FinalContentOptions.PaletteColorizationMode, FinalContentOptions.BGPalette, FinalContentOptions.OBJ0Palette, FinalContentOptions.OBJ1Palette);
			File.WriteAllBytes(workPath + "\\bgb.exe", Resources.bgb);
			File.WriteAllBytes(workPath + "\\rom.gb", bootstrapedROM);
			Process process = Process.Start(new ProcessStartInfo(workPath + "\\bgb.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = workPath,
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-nobatt -nowarn rom.gb"
			});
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
		}

		private void btnSwapGlobalPalettes_Click(object sender, EventArgs e)
		{
			Palette defaultPalette = FinalContentOptions.DefaultPalette;
			FinalContentOptions.DefaultPalette = FinalContentOptions.AlternativePalette;
			FinalContentOptions.AlternativePalette = defaultPalette;
			RefreshPalettesPreview();
		}

		private void comboSoundMultiSample_SelectedIndexChanged(object sender, EventArgs e)
		{
			FinalContentOptions.SoundMultiSample = comboSoundMultiSample.SelectedIndex;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.GB.frmGBContentOptionsEditor));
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
			this.chkDisableDarkFilter = new System.Windows.Forms.CheckBox();
			this.groupEmulatorSettings = new System.Windows.Forms.GroupBox();
			this.comboSoundMultiSample = new System.Windows.Forms.ComboBox();
			this.lblSoundMultiSample = new System.Windows.Forms.Label();
			this.chkAutoSaveLoadState = new System.Windows.Forms.CheckBox();
			this.chkEnableRewind = new System.Windows.Forms.CheckBox();
			this.picBorderPreview = new System.Windows.Forms.PictureBox();
			this.comboBorderImage = new System.Windows.Forms.ComboBox();
			this.comboBottomScreen = new System.Windows.Forms.ComboBox();
			this.lblBottomScreen = new System.Windows.Forms.Label();
			this.picBottomScreenPreview = new System.Windows.Forms.PictureBox();
			this.btnEditCoreOptions = new System.Windows.Forms.Button();
			this.btnEditButtonsLayout = new System.Windows.Forms.Button();
			this.lblWarningRewind = new System.Windows.Forms.Label();
			this.chkDisablePowerLED = new System.Windows.Forms.CheckBox();
			this.lblBorderImage = new System.Windows.Forms.Label();
			this.panelColorizationModes = new System.Windows.Forms.Panel();
			this.lblPalettes = new System.Windows.Forms.Label();
			this.btnSwapGlobalPalettes = new System.Windows.Forms.Button();
			this.radBootstrap2ColorizationMode = new System.Windows.Forms.RadioButton();
			this.btnTestBootstrap = new System.Windows.Forms.Button();
			this.radBootstrap1ColorizationMode = new System.Windows.Forms.RadioButton();
			this.btnLoadScheme = new System.Windows.Forms.Button();
			this.radOldColorizationMode = new System.Windows.Forms.RadioButton();
			this.btnSaveScheme = new System.Windows.Forms.Button();
			this.panelBGPalette = new System.Windows.Forms.Panel();
			this.picBGPaletteColor0 = new System.Windows.Forms.PictureBox();
			this.btnEditBGPalette = new System.Windows.Forms.Button();
			this.picBGPaletteColor1 = new System.Windows.Forms.PictureBox();
			this.picBGPaletteColor2 = new System.Windows.Forms.PictureBox();
			this.picBGPaletteColor3 = new System.Windows.Forms.PictureBox();
			this.panelOBJ1Palette = new System.Windows.Forms.Panel();
			this.picOBJ1PaletteColor0 = new System.Windows.Forms.PictureBox();
			this.btnEditOBJ1Palette = new System.Windows.Forms.Button();
			this.picOBJ1PaletteColor1 = new System.Windows.Forms.PictureBox();
			this.picOBJ1PaletteColor2 = new System.Windows.Forms.PictureBox();
			this.picOBJ1PaletteColor3 = new System.Windows.Forms.PictureBox();
			this.panelAlternativePalette = new System.Windows.Forms.Panel();
			this.picAlternativePaletteColor0 = new System.Windows.Forms.PictureBox();
			this.btnEditAlternativePalette = new System.Windows.Forms.Button();
			this.picAlternativePaletteColor1 = new System.Windows.Forms.PictureBox();
			this.picAlternativePaletteColor2 = new System.Windows.Forms.PictureBox();
			this.picAlternativePaletteColor3 = new System.Windows.Forms.PictureBox();
			this.picAlternativePaletteColorLCD = new System.Windows.Forms.PictureBox();
			this.panelOBJ0Palette = new System.Windows.Forms.Panel();
			this.picOBJ0PaletteColor0 = new System.Windows.Forms.PictureBox();
			this.btnEditOBJ0Palette = new System.Windows.Forms.Button();
			this.picOBJ0PaletteColor1 = new System.Windows.Forms.PictureBox();
			this.picOBJ0PaletteColor2 = new System.Windows.Forms.PictureBox();
			this.picOBJ0PaletteColor3 = new System.Windows.Forms.PictureBox();
			this.panelDefaultPalette = new System.Windows.Forms.Panel();
			this.picDefaultPaletteColor0 = new System.Windows.Forms.PictureBox();
			this.btnEditDefaultPalette = new System.Windows.Forms.Button();
			this.picDefaultPaletteColor1 = new System.Windows.Forms.PictureBox();
			this.picDefaultPaletteColor2 = new System.Windows.Forms.PictureBox();
			this.picDefaultPaletteColor3 = new System.Windows.Forms.PictureBox();
			this.picDefaultPaletteColorLCD = new System.Windows.Forms.PictureBox();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.groupScreenSize.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).BeginInit();
			this.groupEmulatorSettings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).BeginInit();
			this.panelColorizationModes.SuspendLayout();
			this.panelBGPalette.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor3).BeginInit();
			this.panelOBJ1Palette.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor3).BeginInit();
			this.panelAlternativePalette.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColorLCD).BeginInit();
			this.panelOBJ0Palette.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor3).BeginInit();
			this.panelDefaultPalette.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor0).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColorLCD).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.groupScreenSize, "groupScreenSize");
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
			this.picScreenPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.screen_preview_image_gb;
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
			componentResourceManager.ApplyResources(this.chkDisableDarkFilter, "chkDisableDarkFilter");
			this.chkDisableDarkFilter.Checked = true;
			this.chkDisableDarkFilter.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkDisableDarkFilter.Name = "chkDisableDarkFilter";
			this.chkDisableDarkFilter.UseMnemonic = false;
			this.chkDisableDarkFilter.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilter.CheckedChanged += new System.EventHandler(chkDisableDarkFilter_CheckedChanged);
			componentResourceManager.ApplyResources(this.groupEmulatorSettings, "groupEmulatorSettings");
			this.groupEmulatorSettings.Controls.Add(this.comboSoundMultiSample);
			this.groupEmulatorSettings.Controls.Add(this.lblSoundMultiSample);
			this.groupEmulatorSettings.Controls.Add(this.chkAutoSaveLoadState);
			this.groupEmulatorSettings.Controls.Add(this.chkEnableRewind);
			this.groupEmulatorSettings.Controls.Add(this.picBorderPreview);
			this.groupEmulatorSettings.Controls.Add(this.comboBorderImage);
			this.groupEmulatorSettings.Controls.Add(this.comboBottomScreen);
			this.groupEmulatorSettings.Controls.Add(this.lblBottomScreen);
			this.groupEmulatorSettings.Controls.Add(this.picBottomScreenPreview);
			this.groupEmulatorSettings.Controls.Add(this.btnEditCoreOptions);
			this.groupEmulatorSettings.Controls.Add(this.btnEditButtonsLayout);
			this.groupEmulatorSettings.Controls.Add(this.lblWarningRewind);
			this.groupEmulatorSettings.Controls.Add(this.chkDisablePowerLED);
			this.groupEmulatorSettings.Controls.Add(this.lblBorderImage);
			this.groupEmulatorSettings.Controls.Add(this.panelColorizationModes);
			this.groupEmulatorSettings.Name = "groupEmulatorSettings";
			this.groupEmulatorSettings.TabStop = false;
			this.comboSoundMultiSample.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboSoundMultiSample.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboSoundMultiSample, "comboSoundMultiSample");
			this.comboSoundMultiSample.Name = "comboSoundMultiSample";
			this.comboSoundMultiSample.SelectedIndexChanged += new System.EventHandler(comboSoundMultiSample_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.lblSoundMultiSample, "lblSoundMultiSample");
			this.lblSoundMultiSample.Name = "lblSoundMultiSample";
			this.lblSoundMultiSample.UseMnemonic = false;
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
			this.picBorderPreview.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreview, "picBorderPreview");
			this.picBorderPreview.Name = "picBorderPreview";
			this.picBorderPreview.TabStop = false;
			this.comboBorderImage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImage.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImage, "comboBorderImage");
			this.comboBorderImage.Name = "comboBorderImage";
			this.comboBorderImage.SelectedIndexChanged += new System.EventHandler(comboBorderImage_SelectedIndexChanged);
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
			componentResourceManager.ApplyResources(this.chkDisablePowerLED, "chkDisablePowerLED");
			this.chkDisablePowerLED.Name = "chkDisablePowerLED";
			this.chkDisablePowerLED.UseMnemonic = false;
			this.chkDisablePowerLED.UseVisualStyleBackColor = false;
			this.chkDisablePowerLED.CheckedChanged += new System.EventHandler(chkDisablePowerLED_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblBorderImage, "lblBorderImage");
			this.lblBorderImage.Name = "lblBorderImage";
			this.lblBorderImage.UseMnemonic = false;
			this.panelColorizationModes.Controls.Add(this.lblPalettes);
			this.panelColorizationModes.Controls.Add(this.btnSwapGlobalPalettes);
			this.panelColorizationModes.Controls.Add(this.radBootstrap2ColorizationMode);
			this.panelColorizationModes.Controls.Add(this.btnTestBootstrap);
			this.panelColorizationModes.Controls.Add(this.radBootstrap1ColorizationMode);
			this.panelColorizationModes.Controls.Add(this.btnLoadScheme);
			this.panelColorizationModes.Controls.Add(this.radOldColorizationMode);
			this.panelColorizationModes.Controls.Add(this.btnSaveScheme);
			this.panelColorizationModes.Controls.Add(this.panelBGPalette);
			this.panelColorizationModes.Controls.Add(this.panelOBJ1Palette);
			this.panelColorizationModes.Controls.Add(this.panelAlternativePalette);
			this.panelColorizationModes.Controls.Add(this.panelOBJ0Palette);
			this.panelColorizationModes.Controls.Add(this.panelDefaultPalette);
			componentResourceManager.ApplyResources(this.panelColorizationModes, "panelColorizationModes");
			this.panelColorizationModes.Name = "panelColorizationModes";
			componentResourceManager.ApplyResources(this.lblPalettes, "lblPalettes");
			this.lblPalettes.ForeColor = System.Drawing.SystemColors.ControlText;
			this.lblPalettes.Name = "lblPalettes";
			this.lblPalettes.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnSwapGlobalPalettes, "btnSwapGlobalPalettes");
			this.btnSwapGlobalPalettes.Name = "btnSwapGlobalPalettes";
			this.btnSwapGlobalPalettes.UseMnemonic = false;
			this.btnSwapGlobalPalettes.UseVisualStyleBackColor = true;
			this.btnSwapGlobalPalettes.Click += new System.EventHandler(btnSwapGlobalPalettes_Click);
			componentResourceManager.ApplyResources(this.radBootstrap2ColorizationMode, "radBootstrap2ColorizationMode");
			this.radBootstrap2ColorizationMode.Name = "radBootstrap2ColorizationMode";
			this.radBootstrap2ColorizationMode.UseMnemonic = false;
			this.radBootstrap2ColorizationMode.UseVisualStyleBackColor = false;
			this.radBootstrap2ColorizationMode.CheckedChanged += new System.EventHandler(radBootstrap2ColorizationMode_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnTestBootstrap, "btnTestBootstrap");
			this.btnTestBootstrap.Name = "btnTestBootstrap";
			this.btnTestBootstrap.UseMnemonic = false;
			this.btnTestBootstrap.UseVisualStyleBackColor = true;
			this.btnTestBootstrap.Click += new System.EventHandler(btnTestBootstrap_Click);
			componentResourceManager.ApplyResources(this.radBootstrap1ColorizationMode, "radBootstrap1ColorizationMode");
			this.radBootstrap1ColorizationMode.Name = "radBootstrap1ColorizationMode";
			this.radBootstrap1ColorizationMode.UseMnemonic = false;
			this.radBootstrap1ColorizationMode.UseVisualStyleBackColor = false;
			this.radBootstrap1ColorizationMode.CheckedChanged += new System.EventHandler(radBootstrap1ColorizationMode_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnLoadScheme, "btnLoadScheme");
			this.btnLoadScheme.Name = "btnLoadScheme";
			this.btnLoadScheme.UseMnemonic = false;
			this.btnLoadScheme.UseVisualStyleBackColor = true;
			this.btnLoadScheme.Click += new System.EventHandler(btnLoadScheme_Click);
			componentResourceManager.ApplyResources(this.radOldColorizationMode, "radOldColorizationMode");
			this.radOldColorizationMode.Name = "radOldColorizationMode";
			this.radOldColorizationMode.UseMnemonic = false;
			this.radOldColorizationMode.UseVisualStyleBackColor = false;
			this.radOldColorizationMode.CheckedChanged += new System.EventHandler(radOldColorizationMode_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnSaveScheme, "btnSaveScheme");
			this.btnSaveScheme.Name = "btnSaveScheme";
			this.btnSaveScheme.UseMnemonic = false;
			this.btnSaveScheme.UseVisualStyleBackColor = true;
			this.btnSaveScheme.Click += new System.EventHandler(btnSaveScheme_Click);
			this.panelBGPalette.Controls.Add(this.picBGPaletteColor0);
			this.panelBGPalette.Controls.Add(this.btnEditBGPalette);
			this.panelBGPalette.Controls.Add(this.picBGPaletteColor1);
			this.panelBGPalette.Controls.Add(this.picBGPaletteColor2);
			this.panelBGPalette.Controls.Add(this.picBGPaletteColor3);
			componentResourceManager.ApplyResources(this.panelBGPalette, "panelBGPalette");
			this.panelBGPalette.Name = "panelBGPalette";
			this.picBGPaletteColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picBGPaletteColor0, "picBGPaletteColor0");
			this.picBGPaletteColor0.Name = "picBGPaletteColor0";
			this.picBGPaletteColor0.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditBGPalette, "btnEditBGPalette");
			this.btnEditBGPalette.Name = "btnEditBGPalette";
			this.btnEditBGPalette.UseMnemonic = false;
			this.btnEditBGPalette.UseVisualStyleBackColor = true;
			this.btnEditBGPalette.Click += new System.EventHandler(btnEditBGPalette_Click);
			this.picBGPaletteColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picBGPaletteColor1, "picBGPaletteColor1");
			this.picBGPaletteColor1.Name = "picBGPaletteColor1";
			this.picBGPaletteColor1.TabStop = false;
			this.picBGPaletteColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picBGPaletteColor2, "picBGPaletteColor2");
			this.picBGPaletteColor2.Name = "picBGPaletteColor2";
			this.picBGPaletteColor2.TabStop = false;
			this.picBGPaletteColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picBGPaletteColor3, "picBGPaletteColor3");
			this.picBGPaletteColor3.Name = "picBGPaletteColor3";
			this.picBGPaletteColor3.TabStop = false;
			this.panelOBJ1Palette.Controls.Add(this.picOBJ1PaletteColor0);
			this.panelOBJ1Palette.Controls.Add(this.btnEditOBJ1Palette);
			this.panelOBJ1Palette.Controls.Add(this.picOBJ1PaletteColor1);
			this.panelOBJ1Palette.Controls.Add(this.picOBJ1PaletteColor2);
			this.panelOBJ1Palette.Controls.Add(this.picOBJ1PaletteColor3);
			componentResourceManager.ApplyResources(this.panelOBJ1Palette, "panelOBJ1Palette");
			this.panelOBJ1Palette.Name = "panelOBJ1Palette";
			this.picOBJ1PaletteColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ1PaletteColor0, "picOBJ1PaletteColor0");
			this.picOBJ1PaletteColor0.Name = "picOBJ1PaletteColor0";
			this.picOBJ1PaletteColor0.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditOBJ1Palette, "btnEditOBJ1Palette");
			this.btnEditOBJ1Palette.Name = "btnEditOBJ1Palette";
			this.btnEditOBJ1Palette.UseMnemonic = false;
			this.btnEditOBJ1Palette.UseVisualStyleBackColor = true;
			this.btnEditOBJ1Palette.Click += new System.EventHandler(btnEditOBJ1Palette_Click);
			this.picOBJ1PaletteColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ1PaletteColor1, "picOBJ1PaletteColor1");
			this.picOBJ1PaletteColor1.Name = "picOBJ1PaletteColor1";
			this.picOBJ1PaletteColor1.TabStop = false;
			this.picOBJ1PaletteColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ1PaletteColor2, "picOBJ1PaletteColor2");
			this.picOBJ1PaletteColor2.Name = "picOBJ1PaletteColor2";
			this.picOBJ1PaletteColor2.TabStop = false;
			this.picOBJ1PaletteColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ1PaletteColor3, "picOBJ1PaletteColor3");
			this.picOBJ1PaletteColor3.Name = "picOBJ1PaletteColor3";
			this.picOBJ1PaletteColor3.TabStop = false;
			this.panelAlternativePalette.Controls.Add(this.picAlternativePaletteColor0);
			this.panelAlternativePalette.Controls.Add(this.btnEditAlternativePalette);
			this.panelAlternativePalette.Controls.Add(this.picAlternativePaletteColor1);
			this.panelAlternativePalette.Controls.Add(this.picAlternativePaletteColor2);
			this.panelAlternativePalette.Controls.Add(this.picAlternativePaletteColor3);
			this.panelAlternativePalette.Controls.Add(this.picAlternativePaletteColorLCD);
			componentResourceManager.ApplyResources(this.panelAlternativePalette, "panelAlternativePalette");
			this.panelAlternativePalette.Name = "panelAlternativePalette";
			this.picAlternativePaletteColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picAlternativePaletteColor0, "picAlternativePaletteColor0");
			this.picAlternativePaletteColor0.Name = "picAlternativePaletteColor0";
			this.picAlternativePaletteColor0.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditAlternativePalette, "btnEditAlternativePalette");
			this.btnEditAlternativePalette.Name = "btnEditAlternativePalette";
			this.btnEditAlternativePalette.UseMnemonic = false;
			this.btnEditAlternativePalette.UseVisualStyleBackColor = true;
			this.btnEditAlternativePalette.Click += new System.EventHandler(btnEditAlternativePalette_Click);
			this.picAlternativePaletteColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picAlternativePaletteColor1, "picAlternativePaletteColor1");
			this.picAlternativePaletteColor1.Name = "picAlternativePaletteColor1";
			this.picAlternativePaletteColor1.TabStop = false;
			this.picAlternativePaletteColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picAlternativePaletteColor2, "picAlternativePaletteColor2");
			this.picAlternativePaletteColor2.Name = "picAlternativePaletteColor2";
			this.picAlternativePaletteColor2.TabStop = false;
			this.picAlternativePaletteColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picAlternativePaletteColor3, "picAlternativePaletteColor3");
			this.picAlternativePaletteColor3.Name = "picAlternativePaletteColor3";
			this.picAlternativePaletteColor3.TabStop = false;
			this.picAlternativePaletteColorLCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picAlternativePaletteColorLCD, "picAlternativePaletteColorLCD");
			this.picAlternativePaletteColorLCD.Name = "picAlternativePaletteColorLCD";
			this.picAlternativePaletteColorLCD.TabStop = false;
			this.panelOBJ0Palette.Controls.Add(this.picOBJ0PaletteColor0);
			this.panelOBJ0Palette.Controls.Add(this.btnEditOBJ0Palette);
			this.panelOBJ0Palette.Controls.Add(this.picOBJ0PaletteColor1);
			this.panelOBJ0Palette.Controls.Add(this.picOBJ0PaletteColor2);
			this.panelOBJ0Palette.Controls.Add(this.picOBJ0PaletteColor3);
			componentResourceManager.ApplyResources(this.panelOBJ0Palette, "panelOBJ0Palette");
			this.panelOBJ0Palette.Name = "panelOBJ0Palette";
			this.picOBJ0PaletteColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ0PaletteColor0, "picOBJ0PaletteColor0");
			this.picOBJ0PaletteColor0.Name = "picOBJ0PaletteColor0";
			this.picOBJ0PaletteColor0.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditOBJ0Palette, "btnEditOBJ0Palette");
			this.btnEditOBJ0Palette.Name = "btnEditOBJ0Palette";
			this.btnEditOBJ0Palette.UseMnemonic = false;
			this.btnEditOBJ0Palette.UseVisualStyleBackColor = true;
			this.btnEditOBJ0Palette.Click += new System.EventHandler(btnEditOBJ0Palette_Click);
			this.picOBJ0PaletteColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ0PaletteColor1, "picOBJ0PaletteColor1");
			this.picOBJ0PaletteColor1.Name = "picOBJ0PaletteColor1";
			this.picOBJ0PaletteColor1.TabStop = false;
			this.picOBJ0PaletteColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ0PaletteColor2, "picOBJ0PaletteColor2");
			this.picOBJ0PaletteColor2.Name = "picOBJ0PaletteColor2";
			this.picOBJ0PaletteColor2.TabStop = false;
			this.picOBJ0PaletteColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picOBJ0PaletteColor3, "picOBJ0PaletteColor3");
			this.picOBJ0PaletteColor3.Name = "picOBJ0PaletteColor3";
			this.picOBJ0PaletteColor3.TabStop = false;
			this.panelDefaultPalette.Controls.Add(this.picDefaultPaletteColor0);
			this.panelDefaultPalette.Controls.Add(this.btnEditDefaultPalette);
			this.panelDefaultPalette.Controls.Add(this.picDefaultPaletteColor1);
			this.panelDefaultPalette.Controls.Add(this.picDefaultPaletteColor2);
			this.panelDefaultPalette.Controls.Add(this.picDefaultPaletteColor3);
			this.panelDefaultPalette.Controls.Add(this.picDefaultPaletteColorLCD);
			componentResourceManager.ApplyResources(this.panelDefaultPalette, "panelDefaultPalette");
			this.panelDefaultPalette.Name = "panelDefaultPalette";
			this.picDefaultPaletteColor0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picDefaultPaletteColor0, "picDefaultPaletteColor0");
			this.picDefaultPaletteColor0.Name = "picDefaultPaletteColor0";
			this.picDefaultPaletteColor0.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditDefaultPalette, "btnEditDefaultPalette");
			this.btnEditDefaultPalette.Name = "btnEditDefaultPalette";
			this.btnEditDefaultPalette.UseMnemonic = false;
			this.btnEditDefaultPalette.UseVisualStyleBackColor = true;
			this.btnEditDefaultPalette.Click += new System.EventHandler(btnEditDefaultPalette_Click);
			this.picDefaultPaletteColor1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picDefaultPaletteColor1, "picDefaultPaletteColor1");
			this.picDefaultPaletteColor1.Name = "picDefaultPaletteColor1";
			this.picDefaultPaletteColor1.TabStop = false;
			this.picDefaultPaletteColor2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picDefaultPaletteColor2, "picDefaultPaletteColor2");
			this.picDefaultPaletteColor2.Name = "picDefaultPaletteColor2";
			this.picDefaultPaletteColor2.TabStop = false;
			this.picDefaultPaletteColor3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picDefaultPaletteColor3, "picDefaultPaletteColor3");
			this.picDefaultPaletteColor3.Name = "picDefaultPaletteColor3";
			this.picDefaultPaletteColor3.TabStop = false;
			this.picDefaultPaletteColorLCD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			componentResourceManager.ApplyResources(this.picDefaultPaletteColorLCD, "picDefaultPaletteColorLCD");
			this.picDefaultPaletteColorLCD.Name = "picDefaultPaletteColorLCD";
			this.picDefaultPaletteColorLCD.TabStop = false;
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
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.groupScreenSize);
			base.Controls.Add(this.groupEmulatorSettings);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmGBContentOptionsEditor";
			base.Load += new System.EventHandler(frmGBContentOptionsEditor_Load);
			this.groupScreenSize.ResumeLayout(false);
			this.groupScreenSize.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).EndInit();
			this.groupEmulatorSettings.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picBorderPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).EndInit();
			this.panelColorizationModes.ResumeLayout(false);
			this.panelBGPalette.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBGPaletteColor3).EndInit();
			this.panelOBJ1Palette.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ1PaletteColor3).EndInit();
			this.panelAlternativePalette.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColor3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picAlternativePaletteColorLCD).EndInit();
			this.panelOBJ0Palette.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picOBJ0PaletteColor3).EndInit();
			this.panelDefaultPalette.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor0).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColor3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultPaletteColorLCD).EndInit();
			base.ResumeLayout(false);
		}
	}
}
