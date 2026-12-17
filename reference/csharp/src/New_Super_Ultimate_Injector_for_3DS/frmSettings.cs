using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using Boop.NetUtil;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.SNES;

namespace New_Super_Ultimate_Injector_for_3DS
{
	internal class frmSettings : Form
	{
		public bool NeedRestart;

		private bool DoRefresh = true;

		private bool _madeChanges;

		private IContainer components;

		private Button btnSave;

		private Button btnCancel;

		private TextBox txt3DSIP;

		private Label lbl3DSIP;

		public PictureBox picFind3DSIP;

		private CheckBox chkShowTooltips;

		private CheckBox chkAutoUpdateDatabases;

		private Label lblLanguage;

		private ComboBox comboLanguages;

		private CheckBox chkShowDialog;

		private CheckBox chkInstallCIAToIP;

		private Label lblWhenExportingCIA;

		private CheckBox chkMakeSound;

		private CheckBox chkOpenCIAFolder;

		private TabControl tabSettings;

		private TabPage tabMisc;

		private TabPage tabBios;

		private TabPage tabNES;

		private TabPage tabFDS;

		private TabPage tabSNES;

		private TabPage tabGB;

		private TabPage tabGBC;

		private TabPage tabGBA;

		private TabPage tabGEN;

		private Button btnLoadGBABios;

		private TextBox txtGBABios;

		private Label lblGBABios;

		private Button btnLoadFDSBios;

		private TextBox txtFDSBios;

		private Label lblFDSBios;

		private Label lblDefaultBannerColorNES;

		private DisabledAblePictureBox picDefaultBannerColorNES;

		private Label lblDefaultCartColorNES;

		private DisabledAblePictureBox picDefaultCartColorNES;

		private Label lblDefaultIconFrameStyleNES;

		public ComboBox comboDefaultIconFrameStyleNES;

		private Label lblDefaultBannerFrameStyleNES;

		public ComboBox comboDefaultBannerFrameStyleNES;

		private Panel panelIconFitNES;

		public RadioButton radFitIconByWidthNES;

		public RadioButton radFitIconByHeightNES;

		private Label lblDefaultBannerFitNES;

		private Panel panelBannerFitNES;

		public RadioButton radFitBannerByWidthNES;

		public RadioButton radFitBannerByHeightNES;

		private Label lblDefaultIconFitNES;

		private GroupBox groupDefaultBannerSettingsNES;

		private Button btnChangeDefaultBannerFont1NES;

		private GroupBox groupDefaultIconSettingsNES;

		private Label lblCurrentDefaultBannerFont1NES;

		private Label lblDefaultBannerFont1NES;

		private Label lblCurrentDefaultBannerFont2NES;

		private Label lblDefaultBannerFont2NES;

		private Button btnChangeDefaultBannerFont2NES;

		private GroupBox groupDefaultContentOptionsNES;

		private Label lblDefaultInjectionMethodNES;

		public ComboBox comboInjectionMethodNES;

		private Label lblDefaultBannerTextBrightnessNES;

		private TrackBar trkBannerTextBrightnessNES;

		private Label lblActualTextBrightnessNES;

		private CheckBox chkEnableDownloadPlayNES;

		private Panel panelScreenSizeNES;

		private RadioButton radPixelPerfectResolutionNES;

		private RadioButton radCustomResolutionNES;

		private RadioButton radRecommendedResolutionNES;

		private RadioButton radFullScreenResolutionNES;

		private Label lblDefaultScreenSizeNES;

		private Label lblCustomHeightNES;

		private TextBox txtCustomResolutionHeightNES;

		private TextBox txtCustomResolutionWidthNES;

		private Label lblCustomWidthNES;

		private Button btnChangeDefaultButtonsLayoutNES;

		private Label lblDefaultBottomScreenImageNES;

		private PictureBox picBottomScreenPreviewNES;

		public ComboBox comboBottomScreenNES;

		private CheckBox chkEnableRewindFeatureNES;

		private CheckBox chkEnableSuspendPointNES;

		private CheckBox chkEnableBilinearFilterNES;

		private CheckBox chkDisableDarkFilterNES;

		private Button btnChangeDefaultCoreOptionsNES;

		private Label lblDefaultBannerColorFDS;

		private DisabledAblePictureBox picDefaultBannerColorFDS;

		private Label lblDefaultCartColorFDS;

		private DisabledAblePictureBox picDefaultCartColorFDS;

		private Label lblDefaultIconFrameStyleFDS;

		public ComboBox comboDefaultIconFrameStyleFDS;

		private Label lblDefaultBannerFrameStyleFDS;

		public ComboBox comboDefaultBannerFrameStyleFDS;

		private Panel panelIconFitFDS;

		public RadioButton radFitIconByWidthFDS;

		public RadioButton radFitIconByHeightFDS;

		private Label lblDefaultBannerFitFDS;

		private Panel panelBannerFitFDS;

		public RadioButton radFitBannerByWidthFDS;

		public RadioButton radFitBannerByHeightFDS;

		private Label lblDefaultIconFitFDS;

		private GroupBox groupDefaultBannerSettingsFDS;

		private Button btnChangeDefaultBannerFont1FDS;

		private GroupBox groupDefaultIconSettingsFDS;

		private Label lblCurrentDefaultBannerFont1FDS;

		private Label lblDefaultBannerFont1FDS;

		private Label lblCurrentDefaultBannerFont2FDS;

		private Label lblDefaultBannerFont2FDS;

		private Button btnChangeDefaultBannerFont2FDS;

		private GroupBox groupDefaultContentOptionsFDS;

		private Label lblDefaultInjectionMethodFDS;

		public ComboBox comboInjectionMethodFDS;

		private Label lblDefaultBannerTextBrightnessFDS;

		private TrackBar trkBannerTextBrightnessFDS;

		private Label lblActualTextBrightnessFDS;

		private Panel panelScreenSizeFDS;

		private RadioButton radPixelPerfectResolutionFDS;

		private RadioButton radCustomResolutionFDS;

		private RadioButton radRecommendedResolutionFDS;

		private RadioButton radFullScreenResolutionFDS;

		private Label lblDefaultScreenSizeFDS;

		private Label lblCustomHeightFDS;

		private TextBox txtCustomResolutionHeightFDS;

		private TextBox txtCustomResolutionWidthFDS;

		private Label lblCustomWidthFDS;

		private Button btnChangeDefaultButtonsLayoutFDS;

		private Label lblDefaultBottomScreenImageFDS;

		private PictureBox picBottomScreenPreviewFDS;

		public ComboBox comboBottomScreenFDS;

		private CheckBox chkEnableRewindFeatureFDS;

		private CheckBox chkEnableSuspendPointFDS;

		private CheckBox chkEnableBilinearFilterFDS;

		private CheckBox chkDisableDarkFilterFDS;

		private Button btnChangeDefaultCoreOptionsFDS;

		private Label lblDefaultBannerColorSNES;

		private DisabledAblePictureBox picDefaultBannerColorSNES;

		private Label lblDefaultIconFrameStyleSNES;

		public ComboBox comboDefaultIconFrameStyleSNES;

		private Label lblDefaultBannerFrameStyleSNES;

		public ComboBox comboDefaultBannerFrameStyleSNES;

		private Panel panelIconFitSNES;

		public RadioButton radFitIconByWidthSNES;

		public RadioButton radFitIconByHeightSNES;

		private Label lblDefaultBannerFitSNES;

		private Panel panelBannerFitSNES;

		public RadioButton radFitBannerByWidthSNES;

		public RadioButton radFitBannerByHeightSNES;

		private Label lblDefaultIconFitSNES;

		private GroupBox groupDefaultBannerSettingsSNES;

		private Button btnChangeDefaultBannerFont1SNES;

		private GroupBox groupDefaultIconSettingsSNES;

		private Label lblCurrentDefaultBannerFont1SNES;

		private Label lblDefaultBannerFont1SNES;

		private Label lblCurrentDefaultBannerFont2SNES;

		private Label lblDefaultBannerFont2SNES;

		private Button btnChangeDefaultBannerFont2SNES;

		private GroupBox groupDefaultContentOptionsSNES;

		private Label lblDefaultInjectionMethodSNES;

		public ComboBox comboInjectionMethodSNES;

		private Label lblDefaultBannerTextBrightnessSNES;

		private TrackBar trkBannerTextBrightnessSNES;

		private Label lblActualTextBrightnessSNES;

		private Panel panelScreenSizeSNES;

		private RadioButton radPixelPerfectResolutionSNES;

		private RadioButton radCustomResolutionSNES;

		private RadioButton radRecommendedResolutionSNES;

		private RadioButton radFullScreenResolutionSNES;

		private Label lblDefaultScreenSizeSNES;

		private Label lblCustomHeightSNES;

		private TextBox txtCustomResolutionHeightSNES;

		private TextBox txtCustomResolutionWidthSNES;

		private Label lblCustomWidthSNES;

		private Button btnChangeDefaultButtonsLayoutSNES;

		private Label lblDefaultBottomScreenImageSNES;

		private PictureBox picBottomScreenPreviewSNES;

		public ComboBox comboBottomScreenSNES;

		private CheckBox chkEnableRewindFeatureSNES;

		private CheckBox chkEnableSuspendPointSNES;

		private CheckBox chkEnableBilinearFilterSNES;

		private Button btnChangeDefaultCoreOptionsSNES;

		public ComboBox comboBorderImageSNES;

		private Label lblDefaultBorderImageSNES;

		private PictureBox picBorderPreviewSNES;

		private TrackBar trkDefaultVolumeSNES;

		private Label lblActualVolumeSNES;

		private Label lblDefaultVolumeSNES;

		private Label lblDefaultBannerColorGB;

		private DisabledAblePictureBox picDefaultBannerColorGB;

		private Label lblDefaultCartColorGB;

		private DisabledAblePictureBox picDefaultCartColorGB;

		private Label lblDefaultIconFrameStyleGB;

		public ComboBox comboDefaultIconFrameStyleGB;

		private Label lblDefaultBannerFrameStyleGB;

		public ComboBox comboDefaultBannerFrameStyleGB;

		private Panel panelIconFitGB;

		public RadioButton radFitIconByWidthGB;

		public RadioButton radFitIconByHeightGB;

		private Label lblDefaultBannerFitGB;

		private Panel panelBannerFitGB;

		public RadioButton radFitBannerByWidthGB;

		public RadioButton radFitBannerByHeightGB;

		private Label lblDefaultIconFitGB;

		private GroupBox groupDefaultBannerSettingsGB;

		private Button btnChangeDefaultBannerFont1GB;

		private GroupBox groupDefaultIconSettingsGB;

		private Label lblCurrentDefaultBannerFont1GB;

		private Label lblDefaultBannerFont1GB;

		private Label lblCurrentDefaultBannerFont2GB;

		private Label lblDefaultBannerFont2GB;

		private Button btnChangeDefaultBannerFont2GB;

		private GroupBox groupDefaultContentOptionsGB;

		private Label lblDefaultInjectionMethodGB;

		public ComboBox comboInjectionMethodGB;

		private Label lblDefaultBannerTextBrightnessGB;

		private TrackBar trkBannerTextBrightnessGB;

		private Label lblActualTextBrightnessGB;

		private Panel panelScreenSizeGB;

		private RadioButton radPixelPerfectResolutionGB;

		private RadioButton radCustomResolutionGB;

		private RadioButton radRecommendedResolutionGB;

		private RadioButton radFullScreenResolutionGB;

		private Label lblDefaultScreenSizeGB;

		private Label lblCustomHeightGB;

		private TextBox txtCustomResolutionHeightGB;

		private TextBox txtCustomResolutionWidthGB;

		private Label lblCustomWidthGB;

		private Button btnChangeDefaultButtonsLayoutGB;

		private Label lblDefaultBottomScreenImageGB;

		private PictureBox picBottomScreenPreviewGB;

		public ComboBox comboBottomScreenGB;

		private CheckBox chkEnableRewindFeatureGB;

		private CheckBox chkEnableSuspendPointGB;

		private CheckBox chkEnableBilinearFilterGB;

		private CheckBox chkDisableDarkFilterGB;

		private Button btnChangeDefaultCoreOptionsGB;

		private PictureBox picBorderPreviewGB;

		public ComboBox comboBorderImageGB;

		private Label lblDefaultBorderImageGB;

		private CheckBox chkDisablePowerLEDGB;

		private Label lblDefaultSoundMultiSampleGB;

		public ComboBox comboSoundMultiSampleGB;

		private Panel panelDefaultColorizationModesGB;

		private Button btnSwapGlobalPalettesGB;

		private RadioButton radBootstrap2ColorizationMode;

		private RadioButton radBootstrap1ColorizationMode;

		private Button btnLoadSchemeGB;

		private RadioButton radOldColorizationMode;

		private Button btnSaveSchemeGB;

		private Panel panelBGPalette;

		private PictureBox picBGPaletteColor0;

		private Button btnEditBGPalette;

		private PictureBox picBGPaletteColor1;

		private PictureBox picBGPaletteColor2;

		private PictureBox picBGPaletteColor3;

		private Panel panelOBJ1Palette;

		private PictureBox picOBJ1PaletteColor0;

		private Button btnEditOBJ1Palette;

		private PictureBox picOBJ1PaletteColor1;

		private PictureBox picOBJ1PaletteColor2;

		private PictureBox picOBJ1PaletteColor3;

		private Panel panelAlternativePalette;

		private PictureBox picAlternativePaletteColor0;

		private Button btnEditAlternativePalette;

		private PictureBox picAlternativePaletteColor1;

		private PictureBox picAlternativePaletteColor2;

		private PictureBox picAlternativePaletteColor3;

		private PictureBox picAlternativePaletteColorLCD;

		private Panel panelOBJ0Palette;

		private PictureBox picOBJ0PaletteColor0;

		private Button btnEditOBJ0Palette;

		private PictureBox picOBJ0PaletteColor1;

		private PictureBox picOBJ0PaletteColor2;

		private PictureBox picOBJ0PaletteColor3;

		private Panel panelDefaultPalette;

		private PictureBox picDefaultPaletteColor0;

		private Button btnEditDefaultPalette;

		private PictureBox picDefaultPaletteColor1;

		private PictureBox picDefaultPaletteColor2;

		private PictureBox picDefaultPaletteColor3;

		private PictureBox picDefaultPaletteColorLCD;

		private Label lblDefaultPalettesGB;

		private Label lblDefaultBannerColorGBC;

		private DisabledAblePictureBox picDefaultBannerColorGBC;

		private Label lblDefaultIconFrameStyleGBC;

		public ComboBox comboDefaultIconFrameStyleGBC;

		private Label lblDefaultBannerFrameStyleGBC;

		public ComboBox comboDefaultBannerFrameStyleGBC;

		private Panel panelIconFitGBC;

		public RadioButton radFitIconByWidthGBC;

		public RadioButton radFitIconByHeightGBC;

		private Label lblDefaultBannerFitGBC;

		private Panel panelBannerFitGBC;

		public RadioButton radFitBannerByWidthGBC;

		public RadioButton radFitBannerByHeightGBC;

		private Label lblDefaultIconFitGBC;

		private GroupBox groupDefaultBannerSettingsGBC;

		private Button btnChangeDefaultBannerFont1GBC;

		private GroupBox groupDefaultIconSettingsGBC;

		private Label lblCurrentDefaultBannerFont1GBC;

		private Label lblDefaultBannerFont1GBC;

		private Label lblCurrentDefaultBannerFont2GBC;

		private Label lblDefaultBannerFont2GBC;

		private Button btnChangeDefaultBannerFont2GBC;

		private GroupBox groupDefaultContentOptionsGBC;

		private Label lblDefaultInjectionMethodGBC;

		public ComboBox comboInjectionMethodGBC;

		private Label lblDefaultBannerTextBrightnessGBC;

		private TrackBar trkBannerTextBrightnessGBC;

		private Label lblActualTextBrightnessGBC;

		private Panel panelScreenSizeGBC;

		private RadioButton radPixelPerfectResolutionGBC;

		private RadioButton radCustomResolutionGBC;

		private RadioButton radRecommendedResolutionGBC;

		private RadioButton radFullScreenResolutionGBC;

		private Label lblDefaultScreenSizeGBC;

		private Label lblCustomHeightGBC;

		private TextBox txtCustomResolutionHeightGBC;

		private TextBox txtCustomResolutionWidthGBC;

		private Label lblCustomWidthGBC;

		private Button btnChangeDefaultButtonsLayoutGBC;

		private Label lblDefaultBottomScreenImageGBC;

		private PictureBox picBottomScreenPreviewGBC;

		public ComboBox comboBottomScreenGBC;

		private CheckBox chkEnableRewindFeatureGBC;

		private CheckBox chkEnableSuspendPointGBC;

		private CheckBox chkEnableBilinearFilterGBC;

		private CheckBox chkDisableDarkFilterGBC;

		private Button btnChangeDefaultCoreOptionsGBC;

		private CheckBox chkDisablePowerLEDGBC;

		public ComboBox comboSoundMultiSampleGBC;

		private Label lblDefaultSoundMultiSampleGBC;

		private PictureBox picBorderPreviewGBC;

		public ComboBox comboBorderImageGBC;

		private Label lblDefaultBorderImageGBC;

		private Label lblDefaultBannerColorGBA;

		private DisabledAblePictureBox picDefaultBannerColorGBA;

		private Label lblDefaultIconFrameStyleGBA;

		public ComboBox comboDefaultIconFrameStyleGBA;

		private Label lblDefaultBannerFrameStyleGBA;

		public ComboBox comboDefaultBannerFrameStyleGBA;

		private Panel panelIconFitGBA;

		public RadioButton radFitIconByWidthGBA;

		public RadioButton radFitIconByHeightGBA;

		private Label lblDefaultBannerFitGBA;

		private Panel panelBannerFitGBA;

		public RadioButton radFitBannerByWidthGBA;

		public RadioButton radFitBannerByHeightGBA;

		private Label lblDefaultIconFitGBA;

		private GroupBox groupDefaultBannerSettingsGBA;

		private Button btnChangeDefaultBannerFont1GBA;

		private GroupBox groupDefaultIconSettingsGBA;

		private Label lblCurrentDefaultBannerFont1GBA;

		private Label lblDefaultBannerFont1GBA;

		private Label lblCurrentDefaultBannerFont2GBA;

		private Label lblDefaultBannerFont2GBA;

		private Button btnChangeDefaultBannerFont2GBA;

		private GroupBox groupDefaultContentOptionsGBA;

		private Label lblDefaultInjectionMethodGBA;

		public ComboBox comboInjectionMethodGBA;

		private Label lblDefaultBannerTextBrightnessGBA;

		private TrackBar trkBannerTextBrightnessGBA;

		private Label lblActualTextBrightnessGBA;

		private Panel panelScreenSizeGBA;

		private RadioButton radPixelPerfectResolutionGBA;

		private RadioButton radCustomResolutionGBA;

		private RadioButton radRecommendedResolutionGBA;

		private RadioButton radFullScreenResolutionGBA;

		private Label lblDefaultScreenSizeGBA;

		private Label lblCustomHeightGBA;

		private TextBox txtCustomResolutionHeightGBA;

		private TextBox txtCustomResolutionWidthGBA;

		private Label lblCustomWidthGBA;

		private Button btnChangeDefaultButtonsLayoutGBA;

		private Label lblDefaultBottomScreenImageGBA;

		private PictureBox picBottomScreenPreviewGBA;

		public ComboBox comboBottomScreenGBA;

		private CheckBox chkEnableRewindFeatureGBA;

		private CheckBox chkEnableSuspendPointGBA;

		private CheckBox chkEnableBilinearFilterGBA;

		private Button btnChangeDefaultCoreOptionsGBA;

		private Label lblDefaultColorConfigGBA;

		public ComboBox comboDefaultColorConfigGBA;

		private TrackBar trkDefaultGhostingGBA;

		private Label lblActualGhostingGBA;

		private Label lblDefaultGhostingGBA;

		private Panel panelDefaultSleepAndResetPatchGBA;

		private Panel panelSleepPatchButtonCombo;

		private CheckBox chkSleepButtonR;

		private CheckBox chkSleepButtonL;

		private CheckBox chkSleepButtonDown;

		private CheckBox chkSleepButtonUp;

		private CheckBox chkSleepButtonLeft;

		private CheckBox chkSleepButtonRight;

		private CheckBox chkSleepButtonStart;

		private CheckBox chkSleepButtonSelect;

		private CheckBox chkSleepButtonB;

		private CheckBox chkWakeUpButtonL;

		private Label lblWakeUpButtonCombo;

		private CheckBox chkWakeUpButtonR;

		private Label lblSleepButtonCombo;

		private CheckBox chkWakeUpButtonDown;

		private CheckBox chkSleepButtonA;

		private CheckBox chkWakeUpButtonUp;

		private CheckBox chkWakeUpButtonLeft;

		private CheckBox chkWakeUpButtonRight;

		private CheckBox chkWakeUpButtonStart;

		private CheckBox chkWakeUpButtonSelect;

		private CheckBox chkWakeUpButtonB;

		private CheckBox chkWakeUpButtonA;

		private Panel panelRebootPatchButtonCombo;

		private CheckBox chkRebootButtonR;

		private CheckBox chkRebootButtonL;

		private CheckBox chkRebootButtonDown;

		private CheckBox chkRebootButtonUp;

		private CheckBox chkRebootButtonLeft;

		private CheckBox chkRebootButtonRight;

		private CheckBox chkRebootButtonStart;

		private CheckBox chkRebootButtonSelect;

		private CheckBox chkRebootButtonB;

		private Label lblRebootButtonCombo;

		private CheckBox chkRebootButtonA;

		private CheckBox chkApplySleepPatch;

		private CheckBox chkApplyRebootPatch;

		private Label lblDefaultBannerColorGEN;

		private DisabledAblePictureBox picDefaultBannerColorGEN;

		private Label lblDefaultIconFrameStyleGEN;

		public ComboBox comboDefaultIconFrameStyleGEN;

		private Label lblDefaultBannerFrameStyleGEN;

		public ComboBox comboDefaultBannerFrameStyleGEN;

		private Panel panelIconFitGEN;

		public RadioButton radFitIconByWidthGEN;

		public RadioButton radFitIconByHeightGEN;

		private Label lblDefaultBannerFitGEN;

		private Panel panelBannerFitGEN;

		public RadioButton radFitBannerByWidthGEN;

		public RadioButton radFitBannerByHeightGEN;

		private Label lblDefaultIconFitGEN;

		private GroupBox groupDefaultBannerSettingsGEN;

		private Button btnChangeDefaultBannerFont1GEN;

		private GroupBox groupDefaultIconSettingsGEN;

		private Label lblCurrentDefaultBannerFont1GEN;

		private Label lblDefaultBannerFont1GEN;

		private Label lblCurrentDefaultBannerFont2GEN;

		private Label lblDefaultBannerFont2GEN;

		private Button btnChangeDefaultBannerFont2GEN;

		private GroupBox groupDefaultContentOptionsGEN;

		private Label lblDefaultInjectionMethodGEN;

		public ComboBox comboInjectionMethodGEN;

		private Label lblDefaultBannerTextBrightnessGEN;

		private TrackBar trkBannerTextBrightnessGEN;

		private Label lblActualTextBrightnessGEN;

		private Panel panelScreenSizeGEN;

		private RadioButton radPixelPerfectResolutionGEN;

		private RadioButton radCustomResolutionGEN;

		private RadioButton radRecommendedResolutionGEN;

		private RadioButton radFullScreenResolutionGEN;

		private Label lblDefaultScreenSizeGEN;

		private Label lblCustomHeightGEN;

		private TextBox txtCustomResolutionHeightGEN;

		private TextBox txtCustomResolutionWidthGEN;

		private Label lblCustomWidthGEN;

		private Button btnChangeDefaultButtonsLayoutGEN;

		private Label lblDefaultBottomScreenImageGEN;

		private PictureBox picBottomScreenPreviewGEN;

		public ComboBox comboBottomScreenGEN;

		private CheckBox chkEnableRewindFeatureGEN;

		private CheckBox chkEnableSuspendPointGEN;

		private CheckBox chkEnableBilinearFilterGEN;

		private Button btnChangeDefaultCoreOptionsGEN;

		private PictureBoxWithInterpolationMode picBorderPreviewNES;

		public ComboBox comboBorderImageNES;

		private Label lblDefaultBorderImageNES;

		private PictureBoxWithInterpolationMode picBorderPreviewFDS;

		public ComboBox comboBorderImageFDS;

		private Label lblDefaultBorderImageFDS;

		private CheckBox chkEnableDownloadPlayFDS;

		private CheckBox chkStretchToFillNES;

		private Button btnCustomizeOverscanCropNES;

		private CheckBox chkCropOverscanNES;

		private CheckBox chkStretchToFillFDS;

		private Button btnCustomizeOverscanCropFDS;

		private CheckBox chkCropOverscanFDS;

		public ApplicationSettings FinalApplicationSettings { get; set; }

		private bool MadeChanges
		{
			get
			{
				return _madeChanges;
			}
			set
			{
				_madeChanges = value;
				btnSave.Enabled = true;
			}
		}

		public frmSettings(ApplicationSettings applicationSettings, List<CultureInfo> possibleLanguages)
		{
			InitializeComponent();
			Text = strings.settings_form_title;
			btnCancel.Text = strings.dialog_cancel;
			btnSave.Text = strings.main_menu_save;
			ImageList imageList = new ImageList
			{
				Images = 
				{
					(Image)Resources.menu_nintendo_nes_image,
					(Image)Resources.menu_nintendo_fds_image,
					(Image)Resources.menu_nintendo_snes_image,
					(Image)Resources.menu_nintendo_game_boy_image,
					(Image)Resources.menu_nintendo_game_boy_color_image,
					(Image)Resources.menu_nintendo_game_boy_advance_image,
					(Image)Resources.menu_sega_genesis_image,
					(Image)Resources.menu_sega_game_gear_image
				}
			};
			tabSettings.ImageList = imageList;
			tabNES.ImageIndex = 0;
			tabFDS.ImageIndex = 1;
			tabSNES.ImageIndex = 2;
			tabGB.ImageIndex = 3;
			tabGBC.ImageIndex = 4;
			tabGBA.ImageIndex = 5;
			tabGEN.ImageIndex = 6;
			tabMisc.Text = "Misc.";
			tabBios.Text = "Bios";
			tabNES.Text = strings.settings_form_nes_default_settings;
			tabFDS.Text = strings.settings_form_fds_default_settings;
			tabSNES.Text = strings.settings_form_snes_default_settings;
			tabGB.Text = strings.settings_form_gb_default_settings;
			tabGBC.Text = strings.settings_form_gbc_default_settings;
			tabGBA.Text = strings.settings_form_gba_default_settings;
			tabGEN.Text = strings.settings_form_gen_default_settings;
			lblLanguage.Text = strings.settings_form_language_label;
			lblWhenExportingCIA.Text = strings.settings_form_after_exporting_cia_label;
			chkShowDialog.Text = strings.settings_form_show_dialog_checkbox;
			chkMakeSound.Text = strings.settings_form_make_sound_checkbox;
			chkOpenCIAFolder.Text = strings.settings_form_open_cia_folder_checkbox;
			chkInstallCIAToIP.Text = strings.settings_form_install_cia_to_ip_checkbox;
			lbl3DSIP.Text = strings.settings_form_3ds_ip_label;
			chkShowTooltips.Text = strings.settings_form_show_tooltips;
			chkAutoUpdateDatabases.Text = strings.settings_auto_update_databases_tooltips;
			btnLoadGBABios.Text = "...";
			lblGBABios.Text = string.Format(strings.settings_form_platform_bios_label, PlatformCommonUtils.GetConsoleNameFromPlatform(Platform.PLATFORM_GBA)) + " (md5: " + constants.md5_bios_gba + "):";
			lblGBABios.Cursor = Cursors.Hand;
			lblGBABios.Click += delegate
			{
				Clipboard.SetText(constants.md5_bios_gba);
				NsuiMessageBox.Show(strings.message_md5_copied_to_clipboard, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			};
			PlatformCommonUtils.RegisterTooltip(lblGBABios, strings.tooltip_copy_md5_to_clipboard);
			btnLoadFDSBios.Text = "...";
			lblFDSBios.Text = string.Format(strings.settings_form_platform_bios_label, PlatformCommonUtils.GetConsoleNameFromPlatform(Platform.PLATFORM_FDS)) + " (md5: " + constants.md5_bios_fds + "):";
			lblFDSBios.Cursor = Cursors.Hand;
			lblFDSBios.Click += delegate
			{
				Clipboard.SetText(constants.md5_bios_fds);
				NsuiMessageBox.Show(strings.message_md5_copied_to_clipboard, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			};
			PlatformCommonUtils.RegisterTooltip(lblFDSBios, strings.tooltip_copy_md5_to_clipboard);
			int num = applicationSettings.DefaultInjectionMethod[0];
			groupDefaultBannerSettingsNES.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsNES.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleNES.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleNES.Items.Add(strings.banner_style_usa_nes_listitem);
			comboDefaultBannerFrameStyleNES.Items.Add(strings.banner_style_famicom_listitem);
			comboDefaultBannerFrameStyleNES.Items.Add(strings.banner_style_famicom_disk_system_listitem);
			comboDefaultBannerFrameStyleNES.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleNES.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitNES.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthNES.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightNES.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorNES.Text = strings.settings_default_banner_color_label;
			lblDefaultCartColorNES.Text = strings.settings_default_cart_color_label;
			lblDefaultBannerFont1NES.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1NES.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2NES.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2NES.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessNES.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleNES.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleNES.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleNES.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleNES.Items.Add(strings.none);
			lblDefaultIconFitNES.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthNES.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightNES.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsNES.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodNES.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_vc_listitem);
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_vc_alternative_listitem);
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_virtuanes_for_3ds_forwarder);
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_retroarch_fceumm_forwarder_listitem);
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_retroarch_quicknes_forwarder_listitem);
			comboInjectionMethodNES.Items.Add(strings.injection_method_nes_retroarch_nestopia_forwarder_listitem);
			chkEnableDownloadPlayNES.Text = strings.injector_enable_download_play_checkbox;
			lblDefaultScreenSizeNES.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionNES.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionNES.Text = string.Format("{0} (" + frmNESInject.RECOMMENDED_RESOLUTION.Width + "x" + frmNESInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionNES.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionNES.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthNES.Text = strings.content_options_width_label;
			lblCustomHeightNES.Text = strings.content_options_height_label;
			txtCustomResolutionWidthNES.Text = "400";
			txtCustomResolutionHeightNES.Text = "240";
			chkEnableBilinearFilterNES.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkDisableDarkFilterNES.Text = strings.content_options_disable_dark_filter_checkbox;
			chkEnableSuspendPointNES.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureNES.Text = strings.content_options_enable_rewind_checkbox;
			chkCropOverscanNES.Text = strings.content_options_crop_overscan_checkbox;
			chkStretchToFillNES.Text = strings.content_options_stretch_to_fill_checkbox;
			btnCustomizeOverscanCropNES.Text = strings.content_options_customize_button;
			lblDefaultBottomScreenImageNES.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenNES.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			lblDefaultBorderImageNES.Text = strings.settings_default_border_image_label;
			comboBorderImageNES.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImageNES.Items.Add(strings.content_options_border_nes_super_mario_bros);
			comboBorderImageNES.Items.Add(strings.content_options_border_nes_metroid);
			comboBorderImageNES.Items.Add(strings.content_options_border_nes_zelda);
			comboBorderImageNES.Items.Add(strings.content_options_border_nes_blocks);
			comboBorderImageNES.Items.Add(strings.content_options_border_nes_bricks);
			comboBorderImageNES.Items.Add(strings.content_options_gb_custom_border_listitem);
			picBorderPreviewNES.InterpolationMode = InterpolationMode.HighQualityBicubic;
			btnChangeDefaultButtonsLayoutNES.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsNES.Text = strings.settings_change_default_core_options_button;
			num = applicationSettings.DefaultInjectionMethod[1];
			groupDefaultBannerSettingsFDS.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsFDS.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleFDS.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleFDS.Items.Add(strings.banner_style_famicom_disk_system_listitem);
			comboDefaultBannerFrameStyleFDS.Items.Add(strings.banner_style_famicom_listitem);
			comboDefaultBannerFrameStyleFDS.Items.Add(strings.banner_style_usa_nes_listitem);
			comboDefaultBannerFrameStyleFDS.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleFDS.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitFDS.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthFDS.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightFDS.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorFDS.Text = strings.settings_default_banner_color_label;
			lblDefaultCartColorFDS.Text = strings.settings_default_cart_color_label;
			lblDefaultBannerFont1FDS.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1FDS.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2FDS.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2FDS.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessFDS.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleFDS.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleFDS.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleFDS.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleFDS.Items.Add(strings.none);
			lblDefaultIconFitFDS.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthFDS.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightFDS.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsFDS.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodFDS.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodFDS.Items.Add(strings.injection_method_fds_vc_listitem);
			comboInjectionMethodFDS.Items.Add(strings.injection_method_nes_virtuanes_for_3ds_forwarder);
			comboInjectionMethodFDS.Items.Add(strings.injection_method_nes_retroarch_fceumm_forwarder_listitem);
			comboInjectionMethodFDS.Items.Add(strings.injection_method_nes_retroarch_nestopia_forwarder_listitem);
			chkEnableDownloadPlayFDS.Text = strings.injector_enable_download_play_checkbox;
			lblDefaultScreenSizeFDS.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionFDS.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionFDS.Text = string.Format("{0} (" + frmFDSInject.RECOMMENDED_RESOLUTION.Width + "x" + frmFDSInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionFDS.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionFDS.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthFDS.Text = strings.content_options_width_label;
			lblCustomHeightFDS.Text = strings.content_options_height_label;
			txtCustomResolutionWidthFDS.Text = "400";
			txtCustomResolutionHeightFDS.Text = "240";
			chkEnableBilinearFilterFDS.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkDisableDarkFilterFDS.Text = strings.content_options_disable_dark_filter_checkbox;
			chkEnableSuspendPointFDS.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureFDS.Text = strings.content_options_enable_rewind_checkbox;
			chkCropOverscanFDS.Text = strings.content_options_crop_overscan_checkbox;
			chkStretchToFillFDS.Text = strings.content_options_stretch_to_fill_checkbox;
			btnCustomizeOverscanCropFDS.Text = strings.content_options_customize_button;
			lblDefaultBottomScreenImageFDS.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenFDS.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			lblDefaultBorderImageFDS.Text = strings.settings_default_border_image_label;
			comboBorderImageFDS.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImageFDS.Items.Add(strings.content_options_border_nes_super_mario_bros);
			comboBorderImageFDS.Items.Add(strings.content_options_border_nes_metroid);
			comboBorderImageFDS.Items.Add(strings.content_options_border_nes_zelda);
			comboBorderImageFDS.Items.Add(strings.content_options_border_nes_blocks);
			comboBorderImageFDS.Items.Add(strings.content_options_border_nes_bricks);
			comboBorderImageFDS.Items.Add(strings.content_options_gb_custom_border_listitem);
			picBorderPreviewFDS.InterpolationMode = InterpolationMode.HighQualityBicubic;
			btnChangeDefaultButtonsLayoutFDS.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsFDS.Text = strings.settings_change_default_core_options_button;
			num = applicationSettings.DefaultInjectionMethod[2];
			groupDefaultBannerSettingsSNES.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsSNES.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleSNES.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleSNES.Items.Add(strings.banner_style_usa_snes_listitem);
			comboDefaultBannerFrameStyleSNES.Items.Add(strings.banner_style_jap_snes_listitem);
			comboDefaultBannerFrameStyleSNES.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleSNES.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitSNES.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthSNES.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightSNES.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorSNES.Text = strings.settings_default_banner_color_label;
			lblDefaultBannerFont1SNES.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1SNES.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2SNES.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2SNES.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessSNES.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleSNES.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleSNES.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleSNES.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleSNES.Items.Add(strings.none);
			lblDefaultIconFitSNES.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthSNES.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightSNES.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsSNES.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodSNES.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodSNES.Items.Add(strings.injection_method_snes_vc_listitem);
			comboInjectionMethodSNES.Items.Add(strings.injection_method_snes_retroarch_pocketsnes_forwarder_listitem);
			comboInjectionMethodSNES.Items.Add(strings.injection_method_snes_retroarch_catsfc_forwarder_listitem);
			comboInjectionMethodSNES.Items.Add(strings.injection_method_snes_retroarch_catsfc_plus_forwarder_listitem);
			comboInjectionMethodSNES.Items.Add(strings.injection_method_snes_snes9x_for_old_3ds_forwarder_listitem);
			lblDefaultVolumeSNES.Text = strings.settings_default_volume_label;
			lblDefaultScreenSizeSNES.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionSNES.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionSNES.Text = string.Format("{0} (" + ((num == 4) ? (frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Width + "x" + frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Height) : (frmSNESInject.RECOMMENDED_RESOLUTION_VC.Width + "x" + frmSNESInject.RECOMMENDED_RESOLUTION_VC.Height)) + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionSNES.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionSNES.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthSNES.Text = strings.content_options_width_label;
			lblCustomHeightSNES.Text = strings.content_options_height_label;
			txtCustomResolutionWidthSNES.Text = "400";
			txtCustomResolutionHeightSNES.Text = "240";
			chkEnableBilinearFilterSNES.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableSuspendPointSNES.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureSNES.Text = strings.content_options_enable_rewind_checkbox;
			lblDefaultBottomScreenImageSNES.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenSNES.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			lblDefaultBorderImageSNES.Text = strings.settings_default_border_image_label;
			comboBorderImageSNES.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImageSNES.Items.Add(strings.content_options_border_snes_gray);
			comboBorderImageSNES.Items.Add(strings.content_options_border_snes_sfc_flat);
			comboBorderImageSNES.Items.Add(strings.content_options_border_snes_old_tv);
			comboBorderImageSNES.Items.Add(strings.content_options_gb_custom_border_listitem);
			btnChangeDefaultButtonsLayoutSNES.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsSNES.Text = strings.settings_change_default_core_options_button;
			num = applicationSettings.DefaultInjectionMethod[3];
			groupDefaultBannerSettingsGB.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsGB.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleGB.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleGB.Items.Add(strings.banner_style_game_boy_listitem);
			comboDefaultBannerFrameStyleGB.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleGB.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitGB.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthGB.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightGB.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorGB.Text = strings.settings_default_banner_color_label;
			lblDefaultCartColorGB.Text = strings.settings_default_cart_color_label;
			lblDefaultBannerFont1GB.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1GB.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2GB.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2GB.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessGB.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleGB.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleGB.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleGB.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleGB.Items.Add(strings.none);
			lblDefaultIconFitGB.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthGB.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightGB.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsGB.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodGB.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodGB.Items.Add(strings.injection_method_gb_vc_listitem);
			comboInjectionMethodGB.Items.Add(strings.injection_method_gb_vc_linking_listitem);
			comboInjectionMethodGB.Items.Add(strings.injection_method_gb_vc_alternative_listitem);
			comboInjectionMethodGB.Items.Add(strings.injection_method_gb_retroarch_gambatte_forwarder_listitem);
			comboInjectionMethodGB.Items.Add(strings.injection_method_gb_retroarch_tgb_dual_forwarder_listitem);
			lblDefaultScreenSizeGB.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionGB.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionGB.Text = string.Format("{0} (" + frmGBInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGBInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionGB.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionGB.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthGB.Text = strings.content_options_width_label;
			lblCustomHeightGB.Text = strings.content_options_height_label;
			txtCustomResolutionWidthGB.Text = "400";
			txtCustomResolutionHeightGB.Text = "240";
			chkEnableBilinearFilterGB.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkDisableDarkFilterGB.Text = strings.content_options_disable_dark_filter_checkbox;
			chkEnableSuspendPointGB.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureGB.Text = strings.content_options_enable_rewind_checkbox;
			chkDisablePowerLEDGB.Text = strings.content_options_gb_disable_power_led_checkbox;
			lblDefaultSoundMultiSampleGB.Text = strings.settings_default_sound_multi_sample_label;
			comboSoundMultiSampleGB.Items.Add("0");
			comboSoundMultiSampleGB.Items.Add("1");
			comboSoundMultiSampleGB.Items.Add("2");
			comboSoundMultiSampleGB.Items.Add("3");
			comboSoundMultiSampleGB.Items.Add("4");
			lblDefaultPalettesGB.Text = strings.settings_default_palettes_label;
			radOldColorizationMode.Text = strings.content_options_gb_colorization_mode_1_radiobutton;
			radBootstrap1ColorizationMode.Text = strings.content_options_gb_colorization_mode_2_radiobutton;
			radBootstrap2ColorizationMode.Text = strings.content_options_gb_colorization_mode_3_radiobutton;
			btnEditDefaultPalette.Text = strings.content_options_gb_edit_default_palette_button;
			btnEditAlternativePalette.Text = strings.content_options_gb_edit_alternative_palette_button;
			btnEditBGPalette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "BG");
			btnEditOBJ0Palette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "OBJ0");
			btnEditOBJ1Palette.Text = string.Format(strings.content_options_gb_edit_x_palette_button, "OBJ1");
			lblDefaultBottomScreenImageGB.Text = strings.settings_default_bottom_screen_image_label;
			btnSwapGlobalPalettesGB.Text = strings.content_options_gb_swap_palettes_button;
			btnLoadSchemeGB.Text = strings.content_options_gb_load_palettes_scheme_button;
			btnSaveSchemeGB.Text = strings.content_options_gb_save_palettes_scheme_button;
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenGB.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			lblDefaultBorderImageGB.Text = strings.settings_default_border_image_label;
			comboBorderImageGB.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImageGB.Items.Add(strings.content_options_gb_original_gb_border_listitem);
			comboBorderImageGB.Items.Add(strings.content_options_gb_pokemon_red_border_listitem);
			comboBorderImageGB.Items.Add(strings.content_options_gb_pokemon_blue_border_listitem);
			comboBorderImageGB.Items.Add(strings.content_options_gb_kirby_border_listitem);
			comboBorderImageGB.Items.Add(strings.content_options_gb_custom_border_listitem);
			btnChangeDefaultButtonsLayoutGB.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsGB.Text = strings.settings_change_default_core_options_button;
			num = applicationSettings.DefaultInjectionMethod[4];
			groupDefaultBannerSettingsGBC.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsGBC.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleGBC.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleGBC.Items.Add(strings.banner_style_game_boy_color_listitem);
			comboDefaultBannerFrameStyleGBC.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleGBC.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitGBC.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthGBC.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightGBC.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorGBC.Text = strings.settings_default_banner_color_label;
			lblDefaultBannerFont1GBC.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1GBC.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2GBC.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2GBC.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessGBC.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleGBC.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleGBC.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleGBC.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleGBC.Items.Add(strings.none);
			lblDefaultIconFitGBC.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthGBC.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightGBC.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsGBC.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodGBC.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodGBC.Items.Add(strings.injection_method_gbc_vc_listitem);
			comboInjectionMethodGBC.Items.Add(strings.injection_method_gbc_vc_linking_listitem);
			comboInjectionMethodGBC.Items.Add(strings.injection_method_gbc_vc_alternative_listitem);
			comboInjectionMethodGBC.Items.Add(strings.injection_method_gbc_retroarch_gambatte_forwarder_listitem);
			comboInjectionMethodGBC.Items.Add(strings.injection_method_gbc_retroarch_tgb_dual_forwarder_listitem);
			lblDefaultScreenSizeGBC.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionGBC.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionGBC.Text = string.Format("{0} (" + frmGBCInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGBCInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionGBC.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionGBC.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthGBC.Text = strings.content_options_width_label;
			lblCustomHeightGBC.Text = strings.content_options_height_label;
			txtCustomResolutionWidthGBC.Text = "400";
			txtCustomResolutionHeightGBC.Text = "240";
			chkEnableBilinearFilterGBC.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkDisableDarkFilterGBC.Text = strings.content_options_disable_dark_filter_checkbox;
			chkEnableSuspendPointGBC.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureGBC.Text = strings.content_options_enable_rewind_checkbox;
			chkDisablePowerLEDGBC.Text = strings.content_options_gb_disable_power_led_checkbox;
			lblDefaultSoundMultiSampleGBC.Text = strings.settings_default_sound_multi_sample_label;
			comboSoundMultiSampleGBC.Items.Add("0");
			comboSoundMultiSampleGBC.Items.Add("1");
			comboSoundMultiSampleGBC.Items.Add("2");
			comboSoundMultiSampleGBC.Items.Add("3");
			comboSoundMultiSampleGBC.Items.Add("4");
			lblDefaultBottomScreenImageGBC.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenGBC.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			lblDefaultBorderImageGBC.Text = strings.settings_default_border_image_label;
			comboBorderImageGBC.Items.Add(strings.content_options_gb_no_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_original_gbc_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_transparent_gbc_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_custom_color_gbc_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_pokemon_gold_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_pokemon_silver_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gbc_pokemon_tcg_border_listitem);
			comboBorderImageGBC.Items.Add(strings.content_options_gb_custom_border_listitem);
			btnChangeDefaultButtonsLayoutGBC.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsGBC.Text = strings.settings_change_default_core_options_button;
			num = applicationSettings.DefaultInjectionMethod[5];
			groupDefaultBannerSettingsGBA.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsGBA.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleGBA.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleGBA.Items.Add(strings.banner_style_game_boy_advance_listitem);
			comboDefaultBannerFrameStyleGBA.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitGBA.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthGBA.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightGBA.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorGBA.Text = strings.settings_default_banner_color_label;
			lblDefaultBannerFont1GBA.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1GBA.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2GBA.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2GBA.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessGBA.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleGBA.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleGBA.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleGBA.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleGBA.Items.Add(strings.none);
			lblDefaultIconFitGBA.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthGBA.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightGBA.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsGBA.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodGBA.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodGBA.Items.Add(strings.injection_method_gba_vc);
			comboInjectionMethodGBA.Items.Add(strings.injection_method_gba_retroarch_mgba_forwarder_listitem);
			comboInjectionMethodGBA.Items.Add(strings.injection_method_gba_retroarch_gpsp_forwarder_listitem);
			lblDefaultScreenSizeGBA.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionGBA.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionGBA.Text = string.Format("{0} (" + frmGBAInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGBAInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionGBA.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionGBA.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthGBA.Text = strings.content_options_width_label;
			lblCustomHeightGBA.Text = strings.content_options_height_label;
			txtCustomResolutionWidthGBA.Text = "400";
			txtCustomResolutionHeightGBA.Text = "240";
			chkEnableBilinearFilterGBA.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableSuspendPointGBA.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureGBA.Text = strings.content_options_enable_rewind_checkbox;
			lblDefaultBottomScreenImageGBA.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenGBA.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			btnChangeDefaultButtonsLayoutGBA.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsGBA.Text = strings.settings_change_default_core_options_button;
			lblDefaultGhostingGBA.Text = strings.settings_default_ghosting_adjustment_label;
			lblDefaultColorConfigGBA.Text = strings.settings_default_color_config_label;
			comboDefaultColorConfigGBA.Items.Add(strings.content_options_gba_color_config_original_radiobutton);
			comboDefaultColorConfigGBA.Items.Add(strings.content_options_gba_color_config_dark1_radiobutton);
			comboDefaultColorConfigGBA.Items.Add(strings.content_options_gba_color_config_dark2_radiobutton);
			chkApplySleepPatch.Text = strings.injector_apply_sleep_patch_checkbox;
			chkApplyRebootPatch.Text = strings.injector_apply_reboot_patch_checkbox;
			lblSleepButtonCombo.Text = strings.content_options_gba_sleep_button_combo_label;
			lblWakeUpButtonCombo.Text = strings.content_options_gba_wake_up_button_combo_label;
			lblRebootButtonCombo.Text = strings.content_options_gba_reset_button_combo_label;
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
			num = applicationSettings.DefaultInjectionMethod[6];
			groupDefaultBannerSettingsGEN.Text = strings.settings_default_banner_settings_groupbox;
			groupDefaultIconSettingsGEN.Text = strings.settings_default_icon_settings_groupbox;
			lblDefaultBannerFrameStyleGEN.Text = strings.settings_default_banner_frame_style_label;
			comboDefaultBannerFrameStyleGEN.Items.Add(strings.banner_style_mega_drive_listitem);
			comboDefaultBannerFrameStyleGEN.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboDefaultBannerFrameStyleGEN.Items.Add(strings.banner_style_flat_image_listitem);
			lblDefaultBannerFitGEN.Text = strings.settings_default_banner_fit_label;
			radFitBannerByWidthGEN.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitBannerByHeightGEN.Text = strings.injector_fit_image_by_height_radiobutton;
			lblDefaultBannerColorGEN.Text = strings.settings_default_banner_color_label;
			lblDefaultBannerFont1GEN.Text = string.Format(strings.settings_default_banner_font_label, 1);
			btnChangeDefaultBannerFont1GEN.Text = string.Format(strings.footer_banner_editor_select_font_button, 1);
			lblDefaultBannerFont2GEN.Text = string.Format(strings.settings_default_banner_font_label, 2);
			btnChangeDefaultBannerFont2GEN.Text = string.Format(strings.footer_banner_editor_select_font_button, 2);
			lblDefaultBannerTextBrightnessGEN.Text = strings.settings_default_banner_text_brightness_label;
			lblDefaultIconFrameStyleGEN.Text = strings.settings_default_icon_frame_style_label;
			comboDefaultIconFrameStyleGEN.Items.Add(strings.icon_style_nintendo_listitem);
			comboDefaultIconFrameStyleGEN.Items.Add(strings.icon_style_sega_listitem);
			comboDefaultIconFrameStyleGEN.Items.Add(strings.none);
			lblDefaultIconFitGEN.Text = strings.settings_default_icon_fit_label;
			radFitIconByWidthGEN.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeightGEN.Text = strings.injector_fit_image_by_height_radiobutton;
			groupDefaultContentOptionsGEN.Text = strings.settings_default_content_options_groupbox;
			lblDefaultInjectionMethodGEN.Text = strings.injector_default_injection_method_label;
			comboInjectionMethodGEN.Items.Add(strings.injection_method_gen_retroarch_picodrive_forwarder_listitem);
			comboInjectionMethodGEN.Items.Add(strings.injection_method_gen_retroarch_genesis_plus_gx_forwarder_listitem);
			lblDefaultScreenSizeGEN.Text = strings.settings_default_screen_size_label;
			radPixelPerfectResolutionGEN.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolutionGEN.Text = string.Format("{0} (" + frmGENInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGENInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			radFullScreenResolutionGEN.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radCustomResolutionGEN.Text = strings.content_options_screen_custom_size_radiobutton;
			lblCustomWidthGEN.Text = strings.content_options_width_label;
			lblCustomHeightGEN.Text = strings.content_options_height_label;
			txtCustomResolutionWidthGEN.Text = "400";
			txtCustomResolutionHeightGEN.Text = "240";
			chkEnableBilinearFilterGEN.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableSuspendPointGEN.Text = strings.content_options_auto_save_load_checkbox;
			chkEnableRewindFeatureGEN.Text = strings.content_options_enable_rewind_checkbox;
			lblDefaultBottomScreenImageGEN.Text = strings.settings_default_bottom_screen_image_label;
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_no_picture_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_english_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_german_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_spanish_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_french_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_italian_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_japanese_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_dutch_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_portuguese_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_russian_listitem);
			comboBottomScreenGEN.Items.Add(strings.content_options_bottom_screen_custom_listitem);
			btnChangeDefaultButtonsLayoutGEN.Text = strings.settings_change_default_buttons_layout_button;
			btnChangeDefaultCoreOptionsGEN.Text = strings.settings_change_default_core_options_button;
			DoRefresh = false;
			FinalApplicationSettings = new ApplicationSettings(applicationSettings);
			comboLanguages.Format += delegate(object s, ListControlConvertEventArgs e)
			{
				e.Value = Utils.UppercaseFirst(e.Value.ToString());
			};
			comboLanguages.DataSource = possibleLanguages;
			comboLanguages.DisplayMember = "NativeName";
			comboLanguages.ValueMember = "Name";
			comboLanguages.SelectedItem = ((applicationSettings.Language.Parent.Name != "") ? applicationSettings.Language.Parent : applicationSettings.Language);
			chkShowDialog.Checked = applicationSettings.ShowPopupDialogWhenFinishingCIA;
			chkMakeSound.Checked = applicationSettings.MakeSoundWhenFinishingCIA;
			chkOpenCIAFolder.Checked = applicationSettings.OpenCIAFolderWhenFinishingCIA;
			chkInstallCIAToIP.Checked = applicationSettings.InstallCIAWhenFinishingCIA;
			txt3DSIP.Text = applicationSettings.IP3DS;
			chkShowTooltips.Checked = applicationSettings.ShowTooltips;
			chkAutoUpdateDatabases.Checked = applicationSettings.AutoUpdateDatabases;
			txtGBABios.Text = Utils.GetRelativePath(applicationSettings.GBABios, Path.GetDirectoryName(Application.ExecutablePath));
			txtFDSBios.Text = Utils.GetRelativePath(applicationSettings.FDSBios, Path.GetDirectoryName(Application.ExecutablePath));
			num = applicationSettings.DefaultInjectionMethod[0];
			DoRefresh = true;
			comboDefaultBannerFrameStyleNES.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[0];
			DoRefresh = false;
			radFitBannerByWidthNES.Checked = applicationSettings.DefaultBannerFit[0] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightNES.Checked = applicationSettings.DefaultBannerFit[0] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorNES.BackColor = applicationSettings.DefaultBannerColor[0];
			picDefaultCartColorNES.BackColor = applicationSettings.DefaultCartColorNES;
			lblCurrentDefaultBannerFont1NES.Text = applicationSettings.DefaultBannerFont1[0].Name;
			lblCurrentDefaultBannerFont2NES.Text = applicationSettings.DefaultBannerFont2[0].Name;
			trkBannerTextBrightnessNES.Value = applicationSettings.DefaultBannerTextBrightness[0];
			lblActualTextBrightnessNES.Text = applicationSettings.DefaultBannerTextBrightness[0].ToString();
			comboDefaultIconFrameStyleNES.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[0];
			radFitIconByWidthNES.Checked = applicationSettings.DefaultIconFit[0] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightNES.Checked = applicationSettings.DefaultIconFit[0] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodNES.SelectedIndex = applicationSettings.DefaultInjectionMethod[0];
			DoRefresh = false;
			chkEnableDownloadPlayNES.Checked = applicationSettings.DefaultEnableDownloadPlayNES;
			int width = applicationSettings.DefaultScreenSize[0].Width;
			int height = applicationSettings.DefaultScreenSize[0].Height;
			if (width == frmNESInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmNESInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionNES.Checked = true;
			}
			else if (width == frmNESInject.RECOMMENDED_RESOLUTION.Width && height == frmNESInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionNES.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionNES.Checked = true;
			}
			else if (num == 2)
			{
				radRecommendedResolutionNES.Checked = true;
			}
			else
			{
				radCustomResolutionNES.Checked = true;
				txtCustomResolutionWidthNES.Text = width.ToString();
				txtCustomResolutionHeightNES.Text = height.ToString();
			}
			chkEnableBilinearFilterNES.Checked = applicationSettings.DefaultEnableBilinearFilter[0];
			chkDisableDarkFilterNES.Checked = applicationSettings.DefaultDisableDarkFilter[0];
			chkEnableSuspendPointNES.Checked = applicationSettings.DefaultEnableSuspendPoint[0];
			chkEnableRewindFeatureNES.Checked = applicationSettings.DefaultEnableRewindFeature[0];
			chkCropOverscanNES.Checked = applicationSettings.DefaultOverscanCropInfoNES.Enable;
			chkStretchToFillNES.Checked = applicationSettings.DefaultOverscanCropInfoNES.StretchToFill;
			int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[0].Item1, Platform.PLATFORM_NES, num);
			comboBottomScreenNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenNES.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewNES.Image = FinalApplicationSettings.DefaultBottomScreenImage[0].Item1;
			appropriateBottomScreenIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[0].Item1, Color.Empty, Platform.PLATFORM_NES, num);
			comboBorderImageNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBorderImageNES.Items.Count - 1) : appropriateBottomScreenIndex);
			picBorderPreviewNES.Image = FinalApplicationSettings.DefaultBorderImage[0].Item1;
			num = applicationSettings.DefaultInjectionMethod[1];
			DoRefresh = true;
			comboDefaultBannerFrameStyleFDS.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[1];
			DoRefresh = false;
			radFitBannerByWidthFDS.Checked = applicationSettings.DefaultBannerFit[1] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightFDS.Checked = applicationSettings.DefaultBannerFit[1] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorFDS.BackColor = applicationSettings.DefaultBannerColor[1];
			picDefaultCartColorFDS.BackColor = applicationSettings.DefaultCartColorFDS;
			lblCurrentDefaultBannerFont1FDS.Text = applicationSettings.DefaultBannerFont1[1].Name;
			lblCurrentDefaultBannerFont2FDS.Text = applicationSettings.DefaultBannerFont2[1].Name;
			trkBannerTextBrightnessFDS.Value = applicationSettings.DefaultBannerTextBrightness[1];
			lblActualTextBrightnessFDS.Text = applicationSettings.DefaultBannerTextBrightness[1].ToString();
			comboDefaultIconFrameStyleFDS.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[1];
			radFitIconByWidthFDS.Checked = applicationSettings.DefaultIconFit[1] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightFDS.Checked = applicationSettings.DefaultIconFit[1] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodFDS.SelectedIndex = applicationSettings.DefaultInjectionMethod[1];
			DoRefresh = false;
			chkEnableDownloadPlayFDS.Checked = applicationSettings.DefaultEnableDownloadPlayFDS;
			width = applicationSettings.DefaultScreenSize[1].Width;
			height = applicationSettings.DefaultScreenSize[1].Height;
			if (width == frmFDSInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmFDSInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionFDS.Checked = true;
			}
			else if (width == frmFDSInject.RECOMMENDED_RESOLUTION.Width && height == frmFDSInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionFDS.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionFDS.Checked = true;
			}
			else if (num == 1)
			{
				radRecommendedResolutionFDS.Checked = true;
			}
			else
			{
				radCustomResolutionFDS.Checked = true;
				txtCustomResolutionWidthFDS.Text = width.ToString();
				txtCustomResolutionHeightFDS.Text = height.ToString();
			}
			chkEnableBilinearFilterFDS.Checked = applicationSettings.DefaultEnableBilinearFilter[1];
			chkDisableDarkFilterFDS.Checked = applicationSettings.DefaultDisableDarkFilter[1];
			chkEnableSuspendPointFDS.Checked = applicationSettings.DefaultEnableSuspendPoint[1];
			chkEnableRewindFeatureFDS.Checked = applicationSettings.DefaultEnableRewindFeature[1];
			chkCropOverscanFDS.Checked = applicationSettings.DefaultOverscanCropInfoFDS.Enable;
			chkStretchToFillFDS.Checked = applicationSettings.DefaultOverscanCropInfoFDS.StretchToFill;
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[1].Item1, Platform.PLATFORM_FDS, num);
			comboBottomScreenFDS.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenFDS.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewFDS.Image = FinalApplicationSettings.DefaultBottomScreenImage[1].Item1;
			appropriateBottomScreenIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[1].Item1, Color.Empty, Platform.PLATFORM_FDS, num);
			comboBorderImageFDS.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBorderImageFDS.Items.Count - 1) : appropriateBottomScreenIndex);
			picBorderPreviewFDS.Image = FinalApplicationSettings.DefaultBorderImage[1].Item1;
			num = applicationSettings.DefaultInjectionMethod[2];
			DoRefresh = true;
			comboDefaultBannerFrameStyleSNES.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[2];
			DoRefresh = false;
			radFitBannerByWidthSNES.Checked = applicationSettings.DefaultBannerFit[2] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightSNES.Checked = applicationSettings.DefaultBannerFit[2] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorSNES.BackColor = applicationSettings.DefaultBannerColor[2];
			lblCurrentDefaultBannerFont1SNES.Text = applicationSettings.DefaultBannerFont1[2].Name;
			lblCurrentDefaultBannerFont2SNES.Text = applicationSettings.DefaultBannerFont2[2].Name;
			trkBannerTextBrightnessSNES.Value = applicationSettings.DefaultBannerTextBrightness[2];
			lblActualTextBrightnessSNES.Text = applicationSettings.DefaultBannerTextBrightness[2].ToString();
			comboDefaultIconFrameStyleSNES.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[2];
			radFitIconByWidthSNES.Checked = applicationSettings.DefaultIconFit[2] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightSNES.Checked = applicationSettings.DefaultIconFit[2] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodSNES.SelectedIndex = applicationSettings.DefaultInjectionMethod[2];
			DoRefresh = false;
			trkDefaultVolumeSNES.Value = applicationSettings.DefaultSoundVolumeSNES;
			lblActualVolumeSNES.Text = applicationSettings.DefaultSoundVolumeSNES.ToString();
			width = applicationSettings.DefaultScreenSize[2].Width;
			height = applicationSettings.DefaultScreenSize[2].Height;
			if (width == frmSNESInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmSNESInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionSNES.Checked = true;
			}
			else if ((num != 4 && width == frmSNESInject.RECOMMENDED_RESOLUTION_VC.Width && height == frmSNESInject.RECOMMENDED_RESOLUTION_VC.Height) || (num == 4 && width == frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Width && height == frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Height))
			{
				radRecommendedResolutionSNES.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionSNES.Checked = true;
			}
			else if (num == 4)
			{
				radRecommendedResolutionSNES.Checked = true;
			}
			else
			{
				radCustomResolutionSNES.Checked = true;
				txtCustomResolutionWidthSNES.Text = width.ToString();
				txtCustomResolutionHeightSNES.Text = height.ToString();
			}
			chkEnableBilinearFilterSNES.Checked = applicationSettings.DefaultEnableBilinearFilter[2];
			chkEnableSuspendPointSNES.Checked = applicationSettings.DefaultEnableSuspendPoint[2];
			chkEnableRewindFeatureSNES.Checked = applicationSettings.DefaultEnableRewindFeature[2];
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[2].Item1, Platform.PLATFORM_SNES, num);
			comboBottomScreenSNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenSNES.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewSNES.Image = FinalApplicationSettings.DefaultBottomScreenImage[2].Item1;
			appropriateBottomScreenIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[2].Item1, Color.Empty, Platform.PLATFORM_SNES, num);
			comboBorderImageSNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBorderImageSNES.Items.Count - 1) : appropriateBottomScreenIndex);
			picBorderPreviewSNES.Image = FinalApplicationSettings.DefaultBorderImage[2].Item1;
			num = applicationSettings.DefaultInjectionMethod[3];
			DoRefresh = true;
			comboDefaultBannerFrameStyleGB.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[3];
			DoRefresh = false;
			radFitBannerByWidthGB.Checked = applicationSettings.DefaultBannerFit[3] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightGB.Checked = applicationSettings.DefaultBannerFit[3] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorGB.BackColor = applicationSettings.DefaultBannerColor[3];
			picDefaultCartColorGB.BackColor = applicationSettings.DefaultCartColorGB;
			lblCurrentDefaultBannerFont1GB.Text = applicationSettings.DefaultBannerFont1[3].Name;
			lblCurrentDefaultBannerFont2GB.Text = applicationSettings.DefaultBannerFont2[3].Name;
			trkBannerTextBrightnessGB.Value = applicationSettings.DefaultBannerTextBrightness[3];
			lblActualTextBrightnessGB.Text = applicationSettings.DefaultBannerTextBrightness[3].ToString();
			comboDefaultIconFrameStyleGB.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[3];
			radFitIconByWidthGB.Checked = applicationSettings.DefaultIconFit[3] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightGB.Checked = applicationSettings.DefaultIconFit[3] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodGB.SelectedIndex = applicationSettings.DefaultInjectionMethod[3];
			DoRefresh = false;
			width = applicationSettings.DefaultScreenSize[3].Width;
			height = applicationSettings.DefaultScreenSize[3].Height;
			if (width == frmGBInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGBInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionGB.Checked = true;
			}
			else if (width == frmGBInject.RECOMMENDED_RESOLUTION.Width && height == frmGBInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionGB.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionGB.Checked = true;
			}
			else
			{
				radCustomResolutionGB.Checked = true;
				txtCustomResolutionWidthGB.Text = width.ToString();
				txtCustomResolutionHeightGB.Text = height.ToString();
			}
			chkEnableBilinearFilterGB.Checked = applicationSettings.DefaultEnableBilinearFilter[3];
			chkDisableDarkFilterGB.Checked = applicationSettings.DefaultDisableDarkFilter[3];
			chkEnableSuspendPointGB.Checked = applicationSettings.DefaultEnableSuspendPoint[3];
			chkEnableRewindFeatureGB.Checked = applicationSettings.DefaultEnableRewindFeature[3];
			chkDisablePowerLEDGB.Checked = applicationSettings.DefaultDisablePowerLedGB;
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[3].Item1, Platform.PLATFORM_GB, num);
			comboBottomScreenGB.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGB.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewGB.Image = FinalApplicationSettings.DefaultBottomScreenImage[3].Item1;
			appropriateBottomScreenIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[3].Item1, Color.Empty, Platform.PLATFORM_GB, num);
			comboBorderImageGB.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBorderImageGB.Items.Count - 1) : appropriateBottomScreenIndex);
			picBorderPreviewGB.Image = FinalApplicationSettings.DefaultBorderImage[3].Item1;
			comboSoundMultiSampleGB.SelectedIndex = FinalApplicationSettings.DefaultSoundMultiSampleGB;
			switch (FinalApplicationSettings.DefaultPaletteColorizationModeGB)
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
			RefreshPalettesPreviewGB();
			num = applicationSettings.DefaultInjectionMethod[4];
			DoRefresh = true;
			comboDefaultBannerFrameStyleGBC.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[4];
			DoRefresh = false;
			radFitBannerByWidthGBC.Checked = applicationSettings.DefaultBannerFit[4] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightGBC.Checked = applicationSettings.DefaultBannerFit[4] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorGBC.BackColor = applicationSettings.DefaultBannerColor[4];
			lblCurrentDefaultBannerFont1GBC.Text = applicationSettings.DefaultBannerFont1[4].Name;
			lblCurrentDefaultBannerFont2GBC.Text = applicationSettings.DefaultBannerFont2[4].Name;
			trkBannerTextBrightnessGBC.Value = applicationSettings.DefaultBannerTextBrightness[4];
			lblActualTextBrightnessGBC.Text = applicationSettings.DefaultBannerTextBrightness[4].ToString();
			comboDefaultIconFrameStyleGBC.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[4];
			radFitIconByWidthGBC.Checked = applicationSettings.DefaultIconFit[4] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightGBC.Checked = applicationSettings.DefaultIconFit[4] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodGBC.SelectedIndex = applicationSettings.DefaultInjectionMethod[4];
			DoRefresh = false;
			width = applicationSettings.DefaultScreenSize[4].Width;
			height = applicationSettings.DefaultScreenSize[4].Height;
			if (width == frmGBCInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGBCInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionGBC.Checked = true;
			}
			else if (width == frmGBCInject.RECOMMENDED_RESOLUTION.Width && height == frmGBCInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionGBC.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionGBC.Checked = true;
			}
			else
			{
				radCustomResolutionGBC.Checked = true;
				txtCustomResolutionWidthGBC.Text = width.ToString();
				txtCustomResolutionHeightGBC.Text = height.ToString();
			}
			chkEnableBilinearFilterGBC.Checked = applicationSettings.DefaultEnableBilinearFilter[4];
			chkDisableDarkFilterGBC.Checked = applicationSettings.DefaultDisableDarkFilter[4];
			chkEnableSuspendPointGBC.Checked = applicationSettings.DefaultEnableSuspendPoint[4];
			chkEnableRewindFeatureGBC.Checked = applicationSettings.DefaultEnableRewindFeature[4];
			chkDisablePowerLEDGBC.Checked = applicationSettings.DefaultDisablePowerLedGBC;
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[4].Item1, Platform.PLATFORM_GBC, num);
			comboBottomScreenGBC.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGBC.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewGBC.Image = FinalApplicationSettings.DefaultBottomScreenImage[4].Item1;
			appropriateBottomScreenIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[4].Item1, FinalApplicationSettings.DefaultBorderColorGBC, Platform.PLATFORM_GBC, num);
			comboBorderImageGBC.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBorderImageGBC.Items.Count - 1) : appropriateBottomScreenIndex);
			picBorderPreviewGBC.Image = FinalApplicationSettings.DefaultBorderImage[4].Item1;
			comboSoundMultiSampleGBC.SelectedIndex = FinalApplicationSettings.DefaultSoundMultiSampleGBC;
			num = applicationSettings.DefaultInjectionMethod[5];
			DoRefresh = true;
			comboDefaultBannerFrameStyleGBA.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[5];
			DoRefresh = false;
			radFitBannerByWidthGBA.Checked = applicationSettings.DefaultBannerFit[5] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightGBA.Checked = applicationSettings.DefaultBannerFit[5] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorGBA.BackColor = applicationSettings.DefaultBannerColor[5];
			lblCurrentDefaultBannerFont1GBA.Text = applicationSettings.DefaultBannerFont1[5].Name;
			lblCurrentDefaultBannerFont2GBA.Text = applicationSettings.DefaultBannerFont2[5].Name;
			trkBannerTextBrightnessGBA.Value = applicationSettings.DefaultBannerTextBrightness[5];
			lblActualTextBrightnessGBA.Text = applicationSettings.DefaultBannerTextBrightness[5].ToString();
			comboDefaultIconFrameStyleGBA.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[5];
			radFitIconByWidthGBA.Checked = applicationSettings.DefaultIconFit[5] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightGBA.Checked = applicationSettings.DefaultIconFit[5] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodGBA.SelectedIndex = applicationSettings.DefaultInjectionMethod[5];
			DoRefresh = false;
			width = applicationSettings.DefaultScreenSize[5].Width;
			height = applicationSettings.DefaultScreenSize[5].Height;
			if (width == frmGBAInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGBAInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionGBA.Checked = true;
			}
			else if (width == frmGBAInject.RECOMMENDED_RESOLUTION.Width && height == frmGBAInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionGBA.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionGBA.Checked = true;
			}
			else
			{
				radCustomResolutionGBA.Checked = true;
				txtCustomResolutionWidthGBA.Text = width.ToString();
				txtCustomResolutionHeightGBA.Text = height.ToString();
			}
			chkEnableBilinearFilterGBA.Checked = applicationSettings.DefaultEnableBilinearFilter[5];
			chkEnableSuspendPointGBA.Checked = applicationSettings.DefaultEnableSuspendPoint[5];
			chkEnableRewindFeatureGBA.Checked = applicationSettings.DefaultEnableRewindFeature[5];
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[5].Item1, Platform.PLATFORM_GBA, num);
			comboBottomScreenGBA.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGBA.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewGBA.Image = FinalApplicationSettings.DefaultBottomScreenImage[5].Item1;
			trkDefaultGhostingGBA.Value = FinalApplicationSettings.DefaultGhostingAdjustmentGBA;
			lblActualGhostingGBA.Text = FinalApplicationSettings.DefaultGhostingAdjustmentGBA.ToString();
			comboDefaultColorConfigGBA.SelectedIndex = (int)FinalApplicationSettings.DefaultScreenColorConfigGBA;
			DoRefresh = true;
			chkApplySleepPatch.Checked = FinalApplicationSettings.DefaultApplySleepPatchGBA;
			chkApplyRebootPatch.Checked = FinalApplicationSettings.DefaultApplyRebootPatchGBA;
			DoRefresh = false;
			chkSleepButtonA.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingA;
			chkSleepButtonB.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingB;
			chkSleepButtonSelect.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingSelect;
			chkSleepButtonStart.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingStart;
			chkSleepButtonUp.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingUp;
			chkSleepButtonDown.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingDown;
			chkSleepButtonLeft.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingLeft;
			chkSleepButtonRight.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingRight;
			chkSleepButtonL.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingL;
			chkSleepButtonR.Checked = FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingR;
			chkWakeUpButtonA.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingA;
			chkWakeUpButtonB.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingB;
			chkWakeUpButtonSelect.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingSelect;
			chkWakeUpButtonStart.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingStart;
			chkWakeUpButtonUp.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingUp;
			chkWakeUpButtonDown.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingDown;
			chkWakeUpButtonLeft.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingLeft;
			chkWakeUpButtonRight.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingRight;
			chkWakeUpButtonL.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingL;
			chkWakeUpButtonR.Checked = FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingR;
			chkRebootButtonA.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingA;
			chkRebootButtonB.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingB;
			chkRebootButtonSelect.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingSelect;
			chkRebootButtonStart.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingStart;
			chkRebootButtonUp.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingUp;
			chkRebootButtonDown.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingDown;
			chkRebootButtonLeft.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingLeft;
			chkRebootButtonRight.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingRight;
			chkRebootButtonL.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingL;
			chkRebootButtonR.Checked = FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingR;
			num = applicationSettings.DefaultInjectionMethod[6];
			DoRefresh = true;
			comboDefaultBannerFrameStyleGEN.SelectedIndex = applicationSettings.DefaultBannerFrameStyle[6];
			DoRefresh = false;
			radFitBannerByWidthGEN.Checked = applicationSettings.DefaultBannerFit[6] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitBannerByHeightGEN.Checked = applicationSettings.DefaultBannerFit[6] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			picDefaultBannerColorGEN.BackColor = applicationSettings.DefaultBannerColor[6];
			lblCurrentDefaultBannerFont1GEN.Text = applicationSettings.DefaultBannerFont1[6].Name;
			lblCurrentDefaultBannerFont2GEN.Text = applicationSettings.DefaultBannerFont2[6].Name;
			trkBannerTextBrightnessGEN.Value = applicationSettings.DefaultBannerTextBrightness[6];
			lblActualTextBrightnessGEN.Text = applicationSettings.DefaultBannerTextBrightness[6].ToString();
			comboDefaultIconFrameStyleGEN.SelectedIndex = (int)applicationSettings.DefaultIconFrameStyle[6];
			radFitIconByWidthGEN.Checked = applicationSettings.DefaultIconFit[6] == ApplicationSettings.FitStyle.FIT_WIDTH;
			radFitIconByHeightGEN.Checked = applicationSettings.DefaultIconFit[6] == ApplicationSettings.FitStyle.FIT_HEIGHT;
			DoRefresh = true;
			comboInjectionMethodGEN.SelectedIndex = applicationSettings.DefaultInjectionMethod[6];
			DoRefresh = false;
			width = applicationSettings.DefaultScreenSize[6].Width;
			height = applicationSettings.DefaultScreenSize[6].Height;
			if (width == frmGENInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGENInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolutionGEN.Checked = true;
			}
			else if (width == frmGENInject.RECOMMENDED_RESOLUTION.Width && height == frmGENInject.RECOMMENDED_RESOLUTION.Height)
			{
				radRecommendedResolutionGEN.Checked = true;
			}
			else if (width == 400 && height == 240)
			{
				radFullScreenResolutionGEN.Checked = true;
			}
			else
			{
				radCustomResolutionGEN.Checked = true;
				txtCustomResolutionWidthGEN.Text = width.ToString();
				txtCustomResolutionHeightGEN.Text = height.ToString();
			}
			chkEnableBilinearFilterGEN.Checked = applicationSettings.DefaultEnableBilinearFilter[6];
			chkEnableSuspendPointGEN.Checked = applicationSettings.DefaultEnableSuspendPoint[6];
			chkEnableRewindFeatureGEN.Checked = applicationSettings.DefaultEnableRewindFeature[6];
			appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[6].Item1, Platform.PLATFORM_GEN, num);
			comboBottomScreenGEN.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGEN.Items.Count - 1) : appropriateBottomScreenIndex);
			picBottomScreenPreviewGEN.Image = FinalApplicationSettings.DefaultBottomScreenImage[6].Item1;
			DoRefresh = true;
		}

		public static int GetAppropriateBottomScreenIndex(Bitmap bottomScreen, Platform platform, int injectionMethod)
		{
			if (platform == Platform.PLATFORM_NES && injectionMethod == 2)
			{
				if (bottomScreen == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_en))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_de))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_es))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_fr))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_it))
				{
					return 5;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_ja))
				{
					return 6;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_nl))
				{
					return 7;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_pt))
				{
					return 8;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_ru))
				{
					return 9;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_FDS && injectionMethod == 1)
			{
				if (bottomScreen == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_en))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_de))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_es))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_fr))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_it))
				{
					return 5;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_ja))
				{
					return 6;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_nl))
				{
					return 7;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_pt))
				{
					return 8;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.virtuanes_bottom_ru))
				{
					return 9;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_SNES && injectionMethod == 4)
			{
				if (bottomScreen == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_en))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_de))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_es))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_fr))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_it))
				{
					return 5;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_ja))
				{
					return 6;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_nl))
				{
					return 7;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_pt))
				{
					return 8;
				}
				if (Utils.CompareBitmaps(bottomScreen, Resources.snes9x_bottom_ru))
				{
					return 9;
				}
				return -1;
			}
			if (bottomScreen == null)
			{
				return 0;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_en))
			{
				return 1;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_de))
			{
				return 2;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_es))
			{
				return 3;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_fr))
			{
				return 4;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_it))
			{
				return 5;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_ja))
			{
				return 6;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_nl))
			{
				return 7;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_pt))
			{
				return 8;
			}
			if (Utils.CompareBitmaps(bottomScreen, Resources.bottom_ru))
			{
				return 9;
			}
			return -1;
		}

		public static int GetAppropriateBorderIndex(Bitmap borderImage, Color borderColor, Platform platform, int InjectionMethod)
		{
			if (platform == Platform.PLATFORM_NES && InjectionMethod == 2)
			{
				if (borderImage == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_metroid))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_zelda))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_blocks))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_bricks))
				{
					return 5;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_FDS && InjectionMethod == 1)
			{
				if (borderImage == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_metroid))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_zelda))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_blocks))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_nes_mario_bricks))
				{
					return 5;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_SNES && InjectionMethod == 4)
			{
				if (borderImage == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_snes_gray))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_snes_sfc_flat))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_snes_old_tv))
				{
					return 3;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_GB && (InjectionMethod == 1 || InjectionMethod == 0 || InjectionMethod == 2))
			{
				if (borderImage == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_gb))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_poke_red))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_poke_blue))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_kirby))
				{
					return 4;
				}
				return -1;
			}
			if (platform == Platform.PLATFORM_GBC && (InjectionMethod == 1 || InjectionMethod == 0 || InjectionMethod == 2))
			{
				if (borderImage == null)
				{
					return 0;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_gbc))
				{
					return 1;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_transparent_gbc))
				{
					return 2;
				}
				if (Utils.CompareBitmaps(borderImage, (Bitmap)frmGBCContentOptionsEditor.CreateColorizedBorder(borderColor)))
				{
					return 3;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_poke_gold))
				{
					return 4;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_poke_silver))
				{
					return 5;
				}
				if (Utils.CompareBitmaps(borderImage, Resources.border_poke_tcg))
				{
					return 6;
				}
				return -1;
			}
			return 0;
		}

		public static Bitmap GetAppropriateBottomScreenBitmap(int bottomImageIndex, Platform platform, int injectionMethod)
		{
			Bitmap result = null;
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				switch ((NESInjectionMethod)injectionMethod)
				{
				case NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				case NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER:
				case NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
					break;
				case NESInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.virtuanes_bottom_en;
						break;
					case 2:
						result = Resources.virtuanes_bottom_de;
						break;
					case 3:
						result = Resources.virtuanes_bottom_es;
						break;
					case 4:
						result = Resources.virtuanes_bottom_fr;
						break;
					case 5:
						result = Resources.virtuanes_bottom_it;
						break;
					case 6:
						result = Resources.virtuanes_bottom_ja;
						break;
					case 7:
						result = Resources.virtuanes_bottom_nl;
						break;
					case 8:
						result = Resources.virtuanes_bottom_pt;
						break;
					case 9:
						result = Resources.virtuanes_bottom_ru;
						break;
					}
					break;
				}
				break;
			case Platform.PLATFORM_FDS:
				switch ((FDSInjectionMethod)injectionMethod)
				{
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
					break;
				case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.virtuanes_bottom_en;
						break;
					case 2:
						result = Resources.virtuanes_bottom_de;
						break;
					case 3:
						result = Resources.virtuanes_bottom_es;
						break;
					case 4:
						result = Resources.virtuanes_bottom_fr;
						break;
					case 5:
						result = Resources.virtuanes_bottom_it;
						break;
					case 6:
						result = Resources.virtuanes_bottom_ja;
						break;
					case 7:
						result = Resources.virtuanes_bottom_nl;
						break;
					case 8:
						result = Resources.virtuanes_bottom_pt;
						break;
					case 9:
						result = Resources.virtuanes_bottom_ru;
						break;
					}
					break;
				}
				break;
			case Platform.PLATFORM_SNES:
				switch ((SNESInjectionMethod)injectionMethod)
				{
				case SNESInjectionMethod.METHOD_RETROARCH_POCKETSNES_FORWARDER:
				case SNESInjectionMethod.METHOD_RETROARCH_CATSFC_FORWARDER:
				case SNESInjectionMethod.METHOD_RETROARCH_CATSFC_PLUS_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
					break;
				case SNESInjectionMethod.METHOD_SNES9X_FOR_OLD_3DS_FORWARDER:
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.snes9x_bottom_en;
						break;
					case 2:
						result = Resources.snes9x_bottom_de;
						break;
					case 3:
						result = Resources.snes9x_bottom_es;
						break;
					case 4:
						result = Resources.snes9x_bottom_fr;
						break;
					case 5:
						result = Resources.snes9x_bottom_it;
						break;
					case 6:
						result = Resources.snes9x_bottom_ja;
						break;
					case 7:
						result = Resources.snes9x_bottom_nl;
						break;
					case 8:
						result = Resources.snes9x_bottom_pt;
						break;
					case 9:
						result = Resources.snes9x_bottom_ru;
						break;
					}
					break;
				}
				break;
			case Platform.PLATFORM_GB:
				if ((uint)(injectionMethod - 3) <= 1u)
				{
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
				}
				break;
			case Platform.PLATFORM_GBC:
				if ((uint)(injectionMethod - 3) <= 1u)
				{
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
				}
				break;
			case Platform.PLATFORM_GBA:
				if ((uint)(injectionMethod - 1) <= 1u)
				{
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
				}
				break;
			case Platform.PLATFORM_GEN:
				if ((uint)injectionMethod <= 1u)
				{
					switch (bottomImageIndex)
					{
					case 0:
						result = null;
						break;
					case 1:
						result = Resources.bottom_en;
						break;
					case 2:
						result = Resources.bottom_de;
						break;
					case 3:
						result = Resources.bottom_es;
						break;
					case 4:
						result = Resources.bottom_fr;
						break;
					case 5:
						result = Resources.bottom_it;
						break;
					case 6:
						result = Resources.bottom_ja;
						break;
					case 7:
						result = Resources.bottom_nl;
						break;
					case 8:
						result = Resources.bottom_pt;
						break;
					case 9:
						result = Resources.bottom_ru;
						break;
					}
				}
				break;
			default:
				throw new Exception("Not implemented.");
			}
			return result;
		}

		public static Bitmap GetAppropriateBorderBitmap(int bottomImageIndex, Color borderColor, Platform platform, int injectionMethod)
		{
			Bitmap result = null;
			if (platform == Platform.PLATFORM_NES && injectionMethod == 2)
			{
				switch (bottomImageIndex)
				{
				case 0:
					result = null;
					break;
				case 1:
					result = Resources.border_nes_mario;
					break;
				case 2:
					result = Resources.border_nes_metroid;
					break;
				case 3:
					result = Resources.border_nes_zelda;
					break;
				case 4:
					result = Resources.border_nes_mario_blocks;
					break;
				case 5:
					result = Resources.border_nes_mario_bricks;
					break;
				}
			}
			else if (platform == Platform.PLATFORM_FDS && injectionMethod == 1)
			{
				switch (bottomImageIndex)
				{
				case 0:
					result = null;
					break;
				case 1:
					result = Resources.border_nes_mario;
					break;
				case 2:
					result = Resources.border_nes_metroid;
					break;
				case 3:
					result = Resources.border_nes_zelda;
					break;
				case 4:
					result = Resources.border_nes_mario_blocks;
					break;
				case 5:
					result = Resources.border_nes_mario_bricks;
					break;
				}
			}
			else if (platform == Platform.PLATFORM_SNES && injectionMethod == 4)
			{
				switch (bottomImageIndex)
				{
				case 0:
					result = null;
					break;
				case 1:
					result = Resources.border_snes_gray;
					break;
				case 2:
					result = Resources.border_snes_sfc_flat;
					break;
				case 3:
					result = Resources.border_snes_old_tv;
					break;
				}
			}
			else if (platform == Platform.PLATFORM_GB && (injectionMethod == 1 || injectionMethod == 0 || injectionMethod == 2))
			{
				switch (bottomImageIndex)
				{
				case 0:
					result = null;
					break;
				case 1:
					result = Resources.border_gb;
					break;
				case 2:
					result = Resources.border_poke_red;
					break;
				case 3:
					result = Resources.border_poke_blue;
					break;
				case 4:
					result = Resources.border_kirby;
					break;
				}
			}
			else
			{
				if (platform != Platform.PLATFORM_GBC || (injectionMethod != 1 && injectionMethod != 0 && injectionMethod != 2))
				{
					throw new Exception("Not implemented.");
				}
				switch (bottomImageIndex)
				{
				case 0:
					result = null;
					break;
				case 1:
					result = Resources.border_gbc;
					break;
				case 2:
					result = Resources.border_transparent_gbc;
					break;
				case 3:
					result = (Bitmap)frmGBCContentOptionsEditor.CreateColorizedBorder(borderColor);
					break;
				case 4:
					result = Resources.border_poke_gold;
					break;
				case 5:
					result = Resources.border_poke_silver;
					break;
				case 6:
					result = Resources.border_poke_tcg;
					break;
				case 7:
					result = Resources.border_poke_gold;
					break;
				}
			}
			return result;
		}

		private void RefreshPalettesPreviewGB()
		{
			picDefaultPaletteColorLCD.BackColor = FinalApplicationSettings.DefaultDefaultPaletteGB.ColorLCD;
			picDefaultPaletteColor0.BackColor = FinalApplicationSettings.DefaultDefaultPaletteGB.Color0;
			picDefaultPaletteColor1.BackColor = FinalApplicationSettings.DefaultDefaultPaletteGB.Color1;
			picDefaultPaletteColor2.BackColor = FinalApplicationSettings.DefaultDefaultPaletteGB.Color2;
			picDefaultPaletteColor3.BackColor = FinalApplicationSettings.DefaultDefaultPaletteGB.Color3;
			picAlternativePaletteColorLCD.BackColor = FinalApplicationSettings.DefaultAlternativePaletteGB.ColorLCD;
			picAlternativePaletteColor0.BackColor = FinalApplicationSettings.DefaultAlternativePaletteGB.Color0;
			picAlternativePaletteColor1.BackColor = FinalApplicationSettings.DefaultAlternativePaletteGB.Color1;
			picAlternativePaletteColor2.BackColor = FinalApplicationSettings.DefaultAlternativePaletteGB.Color2;
			picAlternativePaletteColor3.BackColor = FinalApplicationSettings.DefaultAlternativePaletteGB.Color3;
			picBGPaletteColor0.BackColor = FinalApplicationSettings.DefaultBGPaletteGB.Color0;
			picBGPaletteColor1.BackColor = FinalApplicationSettings.DefaultBGPaletteGB.Color1;
			picBGPaletteColor2.BackColor = FinalApplicationSettings.DefaultBGPaletteGB.Color2;
			picBGPaletteColor3.BackColor = FinalApplicationSettings.DefaultBGPaletteGB.Color3;
			picOBJ0PaletteColor0.BackColor = FinalApplicationSettings.DefaultOBJ0PaletteGB.Color0;
			picOBJ0PaletteColor1.BackColor = FinalApplicationSettings.DefaultOBJ0PaletteGB.Color1;
			picOBJ0PaletteColor2.BackColor = FinalApplicationSettings.DefaultOBJ0PaletteGB.Color2;
			picOBJ0PaletteColor3.BackColor = FinalApplicationSettings.DefaultOBJ0PaletteGB.Color3;
			picOBJ1PaletteColor0.BackColor = FinalApplicationSettings.DefaultOBJ1PaletteGB.Color0;
			picOBJ1PaletteColor1.BackColor = FinalApplicationSettings.DefaultOBJ1PaletteGB.Color1;
			picOBJ1PaletteColor2.BackColor = FinalApplicationSettings.DefaultOBJ1PaletteGB.Color2;
			picOBJ1PaletteColor3.BackColor = FinalApplicationSettings.DefaultOBJ1PaletteGB.Color3;
		}

		public static bool ValidateIPv4(string ipString)
		{
			if (string.IsNullOrWhiteSpace(ipString))
			{
				return false;
			}
			string[] array = ipString.Split('.');
			if (array.Length != 4)
			{
				return false;
			}
			byte tempForParsing;
			return array.All((string r) => byte.TryParse(r, out tempForParsing));
		}

		private void comboLanguages_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.Language = (CultureInfo)comboLanguages.SelectedItem;
				MadeChanges = true;
				NeedRestart = true;
			}
		}

		private void chkMakeSound_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.MakeSoundWhenFinishingCIA = chkMakeSound.Checked;
				MadeChanges = true;
			}
		}

		private void chkOpenCIAFolder_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.OpenCIAFolderWhenFinishingCIA = chkOpenCIAFolder.Checked;
				MadeChanges = true;
			}
		}

		private void chkInstallCIAToIP_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.InstallCIAWhenFinishingCIA = chkInstallCIAToIP.Checked;
				MadeChanges = true;
			}
		}

		private void txt3DSIP_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.IP3DS = txt3DSIP.Text.Trim();
				MadeChanges = true;
			}
		}

		private void picFind3DSIP_Click(object sender, EventArgs e)
		{
			string first3DS = IPv4.GetFirst3DS();
			if (first3DS != "")
			{
				txt3DSIP.Text = first3DS;
			}
		}

		private void chkShowDialog_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.ShowPopupDialogWhenFinishingCIA = chkShowDialog.Checked;
				MadeChanges = true;
			}
		}

		private void chkShowTooltips_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.ShowTooltips = chkShowTooltips.Checked;
				MadeChanges = true;
			}
		}

		private void chkAutoUpdateDatabases_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.AutoUpdateDatabases = chkAutoUpdateDatabases.Checked;
				MadeChanges = true;
			}
		}

		private void btnLoadGBABios_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathGBABios))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathGBABios;
			}
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			byte[] file = File.ReadAllBytes(openFileDialog.FileName);
			if (Utils.GetMD5(file) == constants.md5_bios_gba)
			{
				PlatformCommonUtils.ApplicationSettings.LastPathGBABios = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\gba_bios.bin"))
				{
					File.Delete(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\gba_bios.bin");
				}
				if (!Directory.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios"))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios");
				}
				File.Copy(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\gba_bios.bin");
				FinalApplicationSettings.GBABios = Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\gba_bios.bin";
				MadeChanges = true;
				txtGBABios.Text = Utils.GetRelativePath(FinalApplicationSettings.GBABios, Path.GetDirectoryName(Application.ExecutablePath));
			}
			else
			{
				NsuiMessageBox.Show(string.Format(strings.error_bios_file_bad_md5, Utils.GetMD5(file), constants.md5_bios_gba), constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnLoadFDSBios_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathFDSBios))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathFDSBios;
			}
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			byte[] file = File.ReadAllBytes(openFileDialog.FileName);
			if (Utils.GetMD5(file) == constants.md5_bios_fds)
			{
				PlatformCommonUtils.ApplicationSettings.LastPathFDSBios = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\fds_bios.bin"))
				{
					File.Delete(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\fds_bios.bin");
				}
				if (!Directory.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios"))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(Application.ExecutablePath) + "\\bios");
				}
				File.Copy(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\fds_bios.bin");
				FinalApplicationSettings.FDSBios = Path.GetDirectoryName(Application.ExecutablePath) + "\\bios\\fds_bios.bin";
				MadeChanges = true;
				txtFDSBios.Text = Utils.GetRelativePath(FinalApplicationSettings.FDSBios, Path.GetDirectoryName(Application.ExecutablePath));
			}
			else
			{
				NsuiMessageBox.Show(string.Format(strings.error_bios_file_bad_md5, Utils.GetMD5(file), constants.md5_bios_fds), constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void comboDefaultBannerFrameStyleNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[0] = comboDefaultBannerFrameStyleNES.SelectedIndex;
				MadeChanges = true;
				switch ((NESBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[0])
				{
				case NESBannerFrameStyle.BANNER_3D_NES:
					lblDefaultBannerColorNES.Enabled = false;
					picDefaultBannerColorNES.Enabled = false;
					lblDefaultCartColorNES.Enabled = false;
					picDefaultCartColorNES.Enabled = false;
					break;
				case NESBannerFrameStyle.BANNER_3D_FAMICOM:
					lblDefaultBannerColorNES.Enabled = false;
					picDefaultBannerColorNES.Enabled = false;
					lblDefaultCartColorNES.Enabled = true;
					picDefaultCartColorNES.Enabled = true;
					break;
				case NESBannerFrameStyle.BANNER_3D_FAMICOM_DISK_SYSTEM:
					lblDefaultBannerColorNES.Enabled = false;
					picDefaultBannerColorNES.Enabled = false;
					lblDefaultCartColorNES.Enabled = false;
					picDefaultCartColorNES.Enabled = false;
					break;
				case NESBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorNES.Enabled = true;
					picDefaultBannerColorNES.Enabled = true;
					lblDefaultCartColorNES.Enabled = false;
					picDefaultCartColorNES.Enabled = false;
					break;
				case NESBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorNES.Enabled = false;
					picDefaultBannerColorNES.Enabled = false;
					lblDefaultCartColorNES.Enabled = false;
					picDefaultCartColorNES.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[0] = ((!radFitBannerByWidthNES.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[0] = (radFitBannerByHeightNES.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorNES_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[0];
			colorPickerDialog.OriginalColor = frmNESInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[0] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorNES.BackColor = FinalApplicationSettings.DefaultBannerColor[0];
			}
		}

		private void picDefaultCartColorNES_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultCartColorNES;
			colorPickerDialog.OriginalColor = frmNESInject.DEFAULT_CART_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultCartColorNES = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultCartColorNES.BackColor = FinalApplicationSettings.DefaultCartColorNES;
			}
		}

		private void btnChangeDefaultBannerFont1NES_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[0];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[0] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1NES.Text = FinalApplicationSettings.DefaultBannerFont1[0].Name;
			}
		}

		private void btnChangeDefaultBannerFont2NES_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[0];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[0] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2NES.Text = FinalApplicationSettings.DefaultBannerFont2[0].Name;
			}
		}

		private void trkBannerTextBrightnessNES_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[0] = (byte)trkBannerTextBrightnessNES.Value;
				MadeChanges = true;
				lblActualTextBrightnessNES.Text = FinalApplicationSettings.DefaultBannerTextBrightness[0].ToString();
			}
		}

		private void comboDefaultIconFrameStyleNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[0] = (IconFrameStyle)comboDefaultIconFrameStyleNES.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[0] = ((!radFitIconByWidthNES.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[0] = (radFitIconByHeightNES.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			FinalApplicationSettings.DefaultInjectionMethod[0] = comboInjectionMethodNES.SelectedIndex;
			MadeChanges = true;
			switch (FinalApplicationSettings.DefaultInjectionMethod[0])
			{
			case 0:
				panelScreenSizeNES.Size = new Size(219, 72);
				radCustomResolutionNES.Visible = true;
				lblCustomWidthNES.Visible = true;
				txtCustomResolutionWidthNES.Visible = true;
				lblCustomHeightNES.Visible = true;
				txtCustomResolutionHeightNES.Visible = true;
				lblDefaultBottomScreenImageNES.Visible = false;
				comboBottomScreenNES.Visible = false;
				picBottomScreenPreviewNES.Visible = false;
				lblDefaultBorderImageNES.Visible = false;
				comboBorderImageNES.Visible = false;
				picBorderPreviewNES.Visible = false;
				btnChangeDefaultButtonsLayoutNES.Visible = false;
				btnChangeDefaultCoreOptionsNES.Visible = false;
				chkEnableBilinearFilterNES.Visible = false;
				chkDisableDarkFilterNES.Visible = true;
				chkDisableDarkFilterNES.Location = new Point(6, 205);
				chkEnableSuspendPointNES.Visible = true;
				chkEnableSuspendPointNES.Enabled = false;
				chkEnableSuspendPointNES.Location = new Point(6, 226);
				chkEnableRewindFeatureNES.Visible = false;
				chkEnableDownloadPlayNES.Visible = true;
				chkEnableDownloadPlayNES.Location = new Point(6, 247);
				chkCropOverscanNES.Visible = true;
				chkCropOverscanNES.Location = new Point(6, 268);
				chkStretchToFillNES.Visible = false;
				btnCustomizeOverscanCropNES.Visible = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				btnCustomizeOverscanCropNES.Location = new Point(6, 289);
				groupDefaultContentOptionsNES.Size = new Size(234, 318 - ((!btnCustomizeOverscanCropNES.Visible) ? btnCustomizeOverscanCropNES.Height : 0));
				break;
			case 1:
				panelScreenSizeNES.Size = new Size(219, 72);
				radCustomResolutionNES.Visible = true;
				lblCustomWidthNES.Visible = true;
				txtCustomResolutionWidthNES.Visible = true;
				lblCustomHeightNES.Visible = true;
				txtCustomResolutionHeightNES.Visible = true;
				lblDefaultBottomScreenImageNES.Visible = false;
				comboBottomScreenNES.Visible = false;
				picBottomScreenPreviewNES.Visible = false;
				lblDefaultBorderImageNES.Visible = false;
				comboBorderImageNES.Visible = false;
				picBorderPreviewNES.Visible = false;
				btnChangeDefaultButtonsLayoutNES.Visible = false;
				btnChangeDefaultCoreOptionsNES.Visible = false;
				chkEnableBilinearFilterNES.Visible = false;
				chkDisableDarkFilterNES.Visible = true;
				chkDisableDarkFilterNES.Location = new Point(6, 205);
				chkEnableSuspendPointNES.Visible = true;
				chkEnableSuspendPointNES.Enabled = false;
				chkEnableSuspendPointNES.Location = new Point(6, 226);
				chkEnableRewindFeatureNES.Visible = false;
				chkEnableDownloadPlayNES.Visible = false;
				chkCropOverscanNES.Visible = true;
				chkCropOverscanNES.Location = new Point(6, 247);
				chkStretchToFillNES.Visible = false;
				btnCustomizeOverscanCropNES.Visible = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				btnCustomizeOverscanCropNES.Location = new Point(6, 268);
				groupDefaultContentOptionsNES.Size = new Size(234, 297 - ((!btnCustomizeOverscanCropNES.Visible) ? btnCustomizeOverscanCropNES.Height : 0));
				break;
			case 2:
				panelScreenSizeNES.Size = new Size(219, 54);
				radCustomResolutionNES.Visible = false;
				lblCustomWidthNES.Visible = false;
				txtCustomResolutionWidthNES.Visible = false;
				lblCustomHeightNES.Visible = false;
				txtCustomResolutionHeightNES.Visible = false;
				lblDefaultBottomScreenImageNES.Visible = true;
				comboBottomScreenNES.Visible = true;
				picBottomScreenPreviewNES.Visible = true;
				lblDefaultBorderImageNES.Visible = true;
				comboBorderImageNES.Visible = true;
				picBorderPreviewNES.Visible = true;
				btnChangeDefaultButtonsLayoutNES.Visible = true;
				btnChangeDefaultButtonsLayoutNES.Location = new Point(234, 364);
				btnChangeDefaultCoreOptionsNES.Visible = true;
				btnChangeDefaultCoreOptionsNES.Location = new Point(234, 390);
				chkEnableBilinearFilterNES.Visible = false;
				chkDisableDarkFilterNES.Visible = false;
				chkEnableSuspendPointNES.Visible = true;
				chkEnableSuspendPointNES.Enabled = true;
				chkEnableSuspendPointNES.Location = new Point(6, 142);
				chkEnableRewindFeatureNES.Visible = false;
				chkEnableDownloadPlayNES.Visible = false;
				chkCropOverscanNES.Visible = true;
				chkCropOverscanNES.Location = new Point(6, 163);
				chkStretchToFillNES.Visible = true;
				chkStretchToFillNES.Enabled = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				chkStretchToFillNES.Location = new Point(6, 184);
				btnCustomizeOverscanCropNES.Visible = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				btnCustomizeOverscanCropNES.Location = new Point(6, 205);
				groupDefaultContentOptionsNES.Size = new Size(462, 419);
				if (comboBottomScreenNES.SelectedIndex != comboBottomScreenNES.Items.Count - 1 && comboBottomScreenNES.SelectedIndex != -1)
				{
					comboBottomScreenNES_SelectedIndexChanged(sender, e);
				}
				if (radCustomResolutionNES.Checked)
				{
					radRecommendedResolutionNES.Checked = true;
				}
				break;
			case 3:
			case 4:
			case 5:
				panelScreenSizeNES.Size = new Size(219, 72);
				radCustomResolutionNES.Visible = true;
				lblCustomWidthNES.Visible = true;
				txtCustomResolutionWidthNES.Visible = true;
				lblCustomHeightNES.Visible = true;
				txtCustomResolutionHeightNES.Visible = true;
				lblDefaultBottomScreenImageNES.Visible = true;
				comboBottomScreenNES.Visible = true;
				picBottomScreenPreviewNES.Visible = true;
				lblDefaultBorderImageNES.Visible = false;
				comboBorderImageNES.Visible = false;
				picBorderPreviewNES.Visible = false;
				btnChangeDefaultButtonsLayoutNES.Visible = true;
				btnChangeDefaultButtonsLayoutNES.Location = new Point(234, 189);
				btnChangeDefaultCoreOptionsNES.Visible = true;
				btnChangeDefaultCoreOptionsNES.Location = new Point(234, 215);
				chkEnableBilinearFilterNES.Visible = true;
				chkEnableBilinearFilterNES.Location = new Point(6, 205);
				chkDisableDarkFilterNES.Visible = false;
				chkEnableSuspendPointNES.Visible = true;
				chkEnableSuspendPointNES.Enabled = true;
				chkEnableSuspendPointNES.Location = new Point(6, 226);
				chkEnableRewindFeatureNES.Visible = true;
				chkEnableRewindFeatureNES.Location = new Point(6, 247);
				chkCropOverscanNES.Visible = true;
				chkCropOverscanNES.Location = new Point(6, 268);
				chkStretchToFillNES.Visible = true;
				chkStretchToFillNES.Enabled = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				chkStretchToFillNES.Location = new Point(6, 289);
				btnCustomizeOverscanCropNES.Visible = FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable;
				btnCustomizeOverscanCropNES.Location = new Point(6, 310);
				groupDefaultContentOptionsNES.Size = new Size(462, 339 - ((!btnCustomizeOverscanCropNES.Visible) ? btnCustomizeOverscanCropNES.Height : 0));
				if (comboBottomScreenNES.SelectedIndex != comboBottomScreenNES.Items.Count - 1 && comboBottomScreenNES.SelectedIndex != -1)
				{
					comboBottomScreenNES_SelectedIndexChanged(sender, e);
				}
				break;
			}
		}

		private void chkEnableDownloadPlayNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableDownloadPlayNES = chkEnableDownloadPlayNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkCropOverscanNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultOverscanCropInfoNES.Enable = chkCropOverscanNES.Checked;
				MadeChanges = true;
				comboInjectionMethodNES_SelectedIndexChanged(sender, e);
			}
		}

		private void chkStretchToFillNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultOverscanCropInfoNES.StretchToFill = chkStretchToFillNES.Checked;
				MadeChanges = true;
			}
		}

		private void btnCustomizeOverscanCropNES_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmOverscanCropEditor frmOverscanCropEditor2 = new frmOverscanCropEditor(FinalApplicationSettings.DefaultOverscanCropInfoNES, new OverscanCropInfo(), (NESInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[0]);
				if (frmOverscanCropEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultOverscanCropInfoNES = new OverscanCropInfo(frmOverscanCropEditor2.FinalOverscanCropInfo);
					MadeChanges = true;
				}
				frmOverscanCropEditor2.Dispose();
			}
		}

		private void radPixelPerfectResolutionNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[0] = new Size(frmNESInject.PIXEL_PERFECT_RESOLUTION.Width, frmNESInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[0] = new Size(frmNESInject.RECOMMENDED_RESOLUTION.Width, frmNESInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[0] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionNES.Checked)
				{
					txtCustomResolutionWidthNES.Enabled = true;
					txtCustomResolutionHeightNES.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[0] = new Size(Convert.ToInt32(txtCustomResolutionWidthNES.Text), Convert.ToInt32(txtCustomResolutionHeightNES.Text));
				}
				else
				{
					txtCustomResolutionWidthNES.Enabled = false;
					txtCustomResolutionHeightNES.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthNES_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionNES.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthNES.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthNES.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthNES.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[0] = new Size(num, FinalApplicationSettings.DefaultScreenSize[0].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthNES.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightNES_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionNES.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightNES.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightNES.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightNES.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[0] = new Size(FinalApplicationSettings.DefaultScreenSize[0].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightNES.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[0] = chkEnableBilinearFilterNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisableDarkFilterNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisableDarkFilter[0] = chkDisableDarkFilterNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[0] = chkEnableSuspendPointNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[0] = chkEnableRewindFeatureNES.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenNES.SelectedIndex < comboBottomScreenNES.Items.Count - 1 && comboBottomScreenNES.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[0] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenNES.SelectedIndex, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[0].Item1, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
					DoRefresh = false;
					comboBottomScreenNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenNES.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[0].Item1, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
						DoRefresh = false;
						comboBottomScreenNES.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenNES.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[0].Item1, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
					DoRefresh = false;
					comboBottomScreenNES.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenNES.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenNES = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[0] != null && FinalApplicationSettings.DefaultBottomScreenImage[0].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[0].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[0] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[0].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[0].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[0].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[0] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewNES.Image = FinalApplicationSettings.DefaultBottomScreenImage[0].Item1;
		}

		private void comboBorderImageNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBorderImageNES.SelectedIndex < comboBorderImageNES.Items.Count - 1 && comboBorderImageNES.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBorderImage[0] = new Tuple<Bitmap, string>(GetAppropriateBorderBitmap(comboBorderImageNES.SelectedIndex, Color.Empty, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderNES;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[0].Item1, Color.Empty, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
					DoRefresh = false;
					comboBorderImageNES.SelectedIndex = ((appropriateBorderIndex == -1) ? (comboBorderImageNES.Items.Count - 1) : appropriateBorderIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 400 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBorderIndex2 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[0].Item1, Color.Empty, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
						DoRefresh = false;
						comboBorderImageNES.SelectedIndex = ((appropriateBorderIndex2 == -1) ? (comboBorderImageNES.Items.Count - 1) : appropriateBorderIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBorderIndex3 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[0].Item1, Color.Empty, Platform.PLATFORM_NES, FinalApplicationSettings.DefaultInjectionMethod[0]);
					DoRefresh = false;
					comboBorderImageNES.SelectedIndex = ((appropriateBorderIndex3 == -1) ? (comboBorderImageNES.Items.Count - 1) : appropriateBorderIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBorderNES = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBorderImage[0] != null)
				{
					FinalApplicationSettings.DefaultBorderImage[0].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBorderImage[0] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBorderImage[0].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBorderImage[0].Item1.Width, FinalApplicationSettings.DefaultBorderImage[0].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBorderImage[0] = null;
				}
			}
			MadeChanges = true;
			picBorderPreviewNES.Image = FinalApplicationSettings.DefaultBorderImage[0].Item1;
		}

		private void btnChangeDefaultButtonsLayoutNES_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[0], Platform.PLATFORM_NES, (NESInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[0]);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[0] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsNES_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmNESInject.CoreOptionsFCEUMM);
				list.AddRange(frmNESInject.CoreOptionsNestopia);
				list.AddRange(frmNESInject.CoreOptionsVirtuaNES3DS);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[0], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[0] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void comboDefaultBannerFrameStyleFDS_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[1] = comboDefaultBannerFrameStyleFDS.SelectedIndex;
				MadeChanges = true;
				switch ((FDSBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[1])
				{
				case FDSBannerFrameStyle.BANNER_3D_NES:
					lblDefaultBannerColorFDS.Enabled = false;
					picDefaultBannerColorFDS.Enabled = false;
					lblDefaultCartColorFDS.Enabled = false;
					picDefaultCartColorFDS.Enabled = false;
					break;
				case FDSBannerFrameStyle.BANNER_3D_FAMICOM:
					lblDefaultBannerColorFDS.Enabled = false;
					picDefaultBannerColorFDS.Enabled = false;
					lblDefaultCartColorFDS.Enabled = true;
					picDefaultCartColorFDS.Enabled = true;
					break;
				case FDSBannerFrameStyle.BANNER_3D_FAMICOM_DISK_SYSTEM:
					lblDefaultBannerColorFDS.Enabled = false;
					picDefaultBannerColorFDS.Enabled = false;
					lblDefaultCartColorFDS.Enabled = false;
					picDefaultCartColorFDS.Enabled = false;
					break;
				case FDSBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorFDS.Enabled = true;
					picDefaultBannerColorFDS.Enabled = true;
					lblDefaultCartColorFDS.Enabled = false;
					picDefaultCartColorFDS.Enabled = false;
					break;
				case FDSBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorFDS.Enabled = false;
					picDefaultBannerColorFDS.Enabled = false;
					lblDefaultCartColorFDS.Enabled = false;
					picDefaultCartColorFDS.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[1] = ((!radFitBannerByWidthFDS.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[1] = (radFitBannerByHeightFDS.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorFDS_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[1];
			colorPickerDialog.OriginalColor = frmFDSInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[1] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorFDS.BackColor = FinalApplicationSettings.DefaultBannerColor[1];
			}
		}

		private void picDefaultCartColorFDS_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultCartColorFDS;
			colorPickerDialog.OriginalColor = frmFDSInject.DEFAULT_CART_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultCartColorFDS = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultCartColorFDS.BackColor = FinalApplicationSettings.DefaultCartColorFDS;
			}
		}

		private void btnChangeDefaultBannerFont1FDS_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[1];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[1] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1FDS.Text = FinalApplicationSettings.DefaultBannerFont1[1].Name;
			}
		}

		private void btnChangeDefaultBannerFont2FDS_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[1];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[1] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2FDS.Text = FinalApplicationSettings.DefaultBannerFont2[1].Name;
			}
		}

		private void trkBannerTextBrightnessFDS_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[1] = (byte)trkBannerTextBrightnessFDS.Value;
				MadeChanges = true;
				lblActualTextBrightnessFDS.Text = FinalApplicationSettings.DefaultBannerTextBrightness[1].ToString();
			}
		}

		private void comboDefaultIconFrameStyleFDS_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[1] = (IconFrameStyle)comboDefaultIconFrameStyleFDS.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[1] = ((!radFitIconByWidthFDS.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[1] = (radFitIconByHeightFDS.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodFDS_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			FinalApplicationSettings.DefaultInjectionMethod[1] = comboInjectionMethodFDS.SelectedIndex;
			MadeChanges = true;
			switch (FinalApplicationSettings.DefaultInjectionMethod[1])
			{
			case 0:
				panelScreenSizeFDS.Size = new Size(219, 72);
				radCustomResolutionFDS.Visible = true;
				lblCustomWidthFDS.Visible = true;
				txtCustomResolutionWidthFDS.Visible = true;
				lblCustomHeightFDS.Visible = true;
				txtCustomResolutionHeightFDS.Visible = true;
				lblDefaultBottomScreenImageFDS.Visible = false;
				comboBottomScreenFDS.Visible = false;
				picBottomScreenPreviewFDS.Visible = false;
				lblDefaultBorderImageFDS.Visible = false;
				comboBorderImageFDS.Visible = false;
				picBorderPreviewFDS.Visible = false;
				btnChangeDefaultButtonsLayoutFDS.Visible = false;
				btnChangeDefaultCoreOptionsFDS.Visible = false;
				chkEnableBilinearFilterFDS.Visible = false;
				chkDisableDarkFilterFDS.Visible = true;
				chkDisableDarkFilterFDS.Location = new Point(6, 205);
				chkEnableSuspendPointFDS.Visible = true;
				chkEnableSuspendPointFDS.Enabled = false;
				chkEnableSuspendPointFDS.Location = new Point(6, 226);
				chkEnableRewindFeatureFDS.Visible = false;
				chkEnableDownloadPlayFDS.Visible = true;
				chkEnableDownloadPlayFDS.Location = new Point(6, 247);
				chkCropOverscanFDS.Visible = true;
				chkCropOverscanFDS.Location = new Point(6, 268);
				chkStretchToFillFDS.Visible = false;
				btnCustomizeOverscanCropFDS.Visible = FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable;
				btnCustomizeOverscanCropFDS.Location = new Point(6, 289);
				groupDefaultContentOptionsFDS.Size = new Size(234, 318 - ((!btnCustomizeOverscanCropFDS.Visible) ? btnCustomizeOverscanCropFDS.Height : 0));
				break;
			case 1:
				panelScreenSizeFDS.Size = new Size(219, 54);
				radCustomResolutionFDS.Visible = false;
				lblCustomWidthFDS.Visible = false;
				txtCustomResolutionWidthFDS.Visible = false;
				lblCustomHeightFDS.Visible = false;
				txtCustomResolutionHeightFDS.Visible = false;
				lblDefaultBottomScreenImageFDS.Visible = true;
				comboBottomScreenFDS.Visible = true;
				picBottomScreenPreviewFDS.Visible = true;
				lblDefaultBorderImageFDS.Visible = true;
				comboBorderImageFDS.Visible = true;
				picBorderPreviewFDS.Visible = true;
				btnChangeDefaultButtonsLayoutFDS.Visible = true;
				btnChangeDefaultButtonsLayoutFDS.Location = new Point(234, 364);
				btnChangeDefaultCoreOptionsFDS.Visible = true;
				btnChangeDefaultCoreOptionsFDS.Location = new Point(234, 390);
				chkEnableBilinearFilterFDS.Visible = false;
				chkDisableDarkFilterFDS.Visible = false;
				chkEnableSuspendPointFDS.Visible = true;
				chkEnableSuspendPointFDS.Enabled = true;
				chkEnableSuspendPointFDS.Location = new Point(6, 142);
				chkEnableRewindFeatureFDS.Visible = false;
				chkEnableDownloadPlayFDS.Visible = false;
				chkCropOverscanFDS.Visible = true;
				chkCropOverscanFDS.Location = new Point(6, 163);
				chkStretchToFillFDS.Visible = true;
				chkStretchToFillFDS.Enabled = FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable;
				chkStretchToFillFDS.Location = new Point(6, 184);
				btnCustomizeOverscanCropFDS.Visible = FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable;
				btnCustomizeOverscanCropFDS.Location = new Point(6, 205);
				groupDefaultContentOptionsFDS.Size = new Size(462, 419);
				if (comboBottomScreenFDS.SelectedIndex != comboBottomScreenFDS.Items.Count - 1 && comboBottomScreenFDS.SelectedIndex != -1)
				{
					comboBottomScreenFDS_SelectedIndexChanged(sender, e);
				}
				if (radCustomResolutionFDS.Checked)
				{
					radRecommendedResolutionFDS.Checked = true;
				}
				break;
			case 2:
			case 3:
				panelScreenSizeFDS.Size = new Size(219, 72);
				radCustomResolutionFDS.Visible = true;
				lblCustomWidthFDS.Visible = true;
				txtCustomResolutionWidthFDS.Visible = true;
				lblCustomHeightFDS.Visible = true;
				txtCustomResolutionHeightFDS.Visible = true;
				lblDefaultBottomScreenImageFDS.Visible = true;
				comboBottomScreenFDS.Visible = true;
				picBottomScreenPreviewFDS.Visible = true;
				lblDefaultBorderImageFDS.Visible = false;
				comboBorderImageFDS.Visible = false;
				picBorderPreviewFDS.Visible = false;
				btnChangeDefaultButtonsLayoutFDS.Visible = true;
				btnChangeDefaultButtonsLayoutFDS.Location = new Point(234, 189);
				btnChangeDefaultCoreOptionsFDS.Visible = true;
				btnChangeDefaultCoreOptionsFDS.Location = new Point(234, 215);
				chkEnableBilinearFilterFDS.Visible = true;
				chkEnableBilinearFilterFDS.Location = new Point(6, 205);
				chkDisableDarkFilterFDS.Visible = false;
				chkEnableSuspendPointFDS.Visible = true;
				chkEnableSuspendPointFDS.Enabled = true;
				chkEnableSuspendPointFDS.Location = new Point(6, 226);
				chkEnableRewindFeatureFDS.Visible = true;
				chkEnableRewindFeatureFDS.Location = new Point(6, 247);
				chkCropOverscanFDS.Visible = true;
				chkCropOverscanFDS.Location = new Point(6, 268);
				chkStretchToFillFDS.Visible = true;
				chkStretchToFillFDS.Enabled = FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable;
				chkStretchToFillFDS.Location = new Point(6, 289);
				btnCustomizeOverscanCropFDS.Visible = FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable;
				btnCustomizeOverscanCropFDS.Location = new Point(6, 310);
				groupDefaultContentOptionsFDS.Size = new Size(462, 339 - ((!btnCustomizeOverscanCropFDS.Visible) ? btnCustomizeOverscanCropFDS.Height : 0));
				if (comboBottomScreenFDS.SelectedIndex != comboBottomScreenFDS.Items.Count - 1 && comboBottomScreenFDS.SelectedIndex != -1)
				{
					comboBottomScreenFDS_SelectedIndexChanged(sender, e);
				}
				break;
			}
		}

		private void chkEnableDownloadPlayFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableDownloadPlayFDS = chkEnableDownloadPlayFDS.Checked;
				MadeChanges = true;
			}
		}

		private void chkCropOverscanFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultOverscanCropInfoFDS.Enable = chkCropOverscanFDS.Checked;
				MadeChanges = true;
				comboInjectionMethodFDS_SelectedIndexChanged(sender, e);
			}
		}

		private void chkStretchToFillFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultOverscanCropInfoFDS.StretchToFill = chkStretchToFillFDS.Checked;
				MadeChanges = true;
			}
		}

		private void btnCustomizeOverscanCropFDS_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmOverscanCropEditor frmOverscanCropEditor2 = new frmOverscanCropEditor(FinalApplicationSettings.DefaultOverscanCropInfoFDS, new OverscanCropInfo(), (FDSInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[1]);
				if (frmOverscanCropEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultOverscanCropInfoFDS = new OverscanCropInfo(frmOverscanCropEditor2.FinalOverscanCropInfo);
					MadeChanges = true;
				}
				frmOverscanCropEditor2.Dispose();
			}
		}

		private void radPixelPerfectResolutionFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionFDS.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[1] = new Size(frmFDSInject.PIXEL_PERFECT_RESOLUTION.Width, frmFDSInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionFDS.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[1] = new Size(frmFDSInject.RECOMMENDED_RESOLUTION.Width, frmFDSInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionFDS.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[1] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionFDS.Checked)
				{
					txtCustomResolutionWidthFDS.Enabled = true;
					txtCustomResolutionHeightFDS.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[1] = new Size(Convert.ToInt32(txtCustomResolutionWidthFDS.Text), Convert.ToInt32(txtCustomResolutionHeightFDS.Text));
				}
				else
				{
					txtCustomResolutionWidthFDS.Enabled = false;
					txtCustomResolutionHeightFDS.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthFDS_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionFDS.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthFDS.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthFDS.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthFDS.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[1] = new Size(num, FinalApplicationSettings.DefaultScreenSize[1].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthFDS.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightFDS_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionFDS.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightFDS.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightFDS.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightFDS.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[1] = new Size(FinalApplicationSettings.DefaultScreenSize[1].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightFDS.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[1] = chkEnableBilinearFilterFDS.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisableDarkFilterFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisableDarkFilter[1] = chkDisableDarkFilterFDS.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[1] = chkEnableSuspendPointFDS.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureFDS_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[1] = chkEnableRewindFeatureFDS.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenFDS_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenFDS.SelectedIndex < comboBottomScreenFDS.Items.Count - 1 && comboBottomScreenFDS.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[1] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenFDS.SelectedIndex, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenFDS))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenFDS;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[1].Item1, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
					DoRefresh = false;
					comboBottomScreenFDS.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenFDS.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[1].Item1, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
						DoRefresh = false;
						comboBottomScreenFDS.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenFDS.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[1].Item1, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
					DoRefresh = false;
					comboBottomScreenFDS.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenFDS.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenFDS = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[1] != null && FinalApplicationSettings.DefaultBottomScreenImage[1].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[1].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[1] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[1].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[1].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[1].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[1] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewFDS.Image = FinalApplicationSettings.DefaultBottomScreenImage[1].Item1;
		}

		private void comboBorderImageFDS_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBorderImageFDS.SelectedIndex < comboBorderImageFDS.Items.Count - 1 && comboBorderImageFDS.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBorderImage[1] = new Tuple<Bitmap, string>(GetAppropriateBorderBitmap(comboBorderImageFDS.SelectedIndex, Color.Empty, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderFDS))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderFDS;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[1].Item1, Color.Empty, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
					DoRefresh = false;
					comboBorderImageFDS.SelectedIndex = ((appropriateBorderIndex == -1) ? (comboBorderImageFDS.Items.Count - 1) : appropriateBorderIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 400 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBorderIndex2 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[1].Item1, Color.Empty, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
						DoRefresh = false;
						comboBorderImageFDS.SelectedIndex = ((appropriateBorderIndex2 == -1) ? (comboBorderImageFDS.Items.Count - 1) : appropriateBorderIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBorderIndex3 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[1].Item1, Color.Empty, Platform.PLATFORM_FDS, FinalApplicationSettings.DefaultInjectionMethod[1]);
					DoRefresh = false;
					comboBorderImageFDS.SelectedIndex = ((appropriateBorderIndex3 == -1) ? (comboBorderImageFDS.Items.Count - 1) : appropriateBorderIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBorderFDS = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBorderImage[1] != null)
				{
					FinalApplicationSettings.DefaultBorderImage[1].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBorderImage[1] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBorderImage[1].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBorderImage[1].Item1.Width, FinalApplicationSettings.DefaultBorderImage[1].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBorderImage[1] = null;
				}
			}
			MadeChanges = true;
			picBorderPreviewFDS.Image = FinalApplicationSettings.DefaultBorderImage[1].Item1;
		}

		private void btnChangeDefaultButtonsLayoutFDS_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[1], Platform.PLATFORM_FDS, (FDSInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[1]);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[1] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsFDS_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmFDSInject.CoreOptionsFCEUMM);
				list.AddRange(frmFDSInject.CoreOptionsNestopia);
				list.AddRange(frmFDSInject.CoreOptionsVirtuaNES3DS);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[1], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[1] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void comboDefaultBannerFrameStyleSNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[2] = comboDefaultBannerFrameStyleSNES.SelectedIndex;
				MadeChanges = true;
				switch ((SNESBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[2])
				{
				case SNESBannerFrameStyle.BANNER_3D_SNES:
					lblDefaultBannerColorSNES.Enabled = false;
					picDefaultBannerColorSNES.Enabled = false;
					break;
				case SNESBannerFrameStyle.BANNER_3D_SUPER_FAMICOM:
					lblDefaultBannerColorSNES.Enabled = false;
					picDefaultBannerColorSNES.Enabled = false;
					break;
				case SNESBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorSNES.Enabled = true;
					picDefaultBannerColorSNES.Enabled = true;
					break;
				case SNESBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorSNES.Enabled = false;
					picDefaultBannerColorSNES.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[2] = ((!radFitBannerByWidthSNES.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[2] = (radFitBannerByHeightSNES.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorSNES_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[2];
			colorPickerDialog.OriginalColor = frmSNESInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[2] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorSNES.BackColor = FinalApplicationSettings.DefaultBannerColor[2];
			}
		}

		private void btnChangeDefaultBannerFont1SNES_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[2];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[2] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1SNES.Text = FinalApplicationSettings.DefaultBannerFont1[2].Name;
			}
		}

		private void btnChangeDefaultBannerFont2SNES_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[2];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[2] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2SNES.Text = FinalApplicationSettings.DefaultBannerFont2[2].Name;
			}
		}

		private void trkBannerTextBrightnessSNES_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[2] = (byte)trkBannerTextBrightnessSNES.Value;
				MadeChanges = true;
				lblActualTextBrightnessSNES.Text = FinalApplicationSettings.DefaultBannerTextBrightness[2].ToString();
			}
		}

		private void comboDefaultIconFrameStyleSNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[2] = (IconFrameStyle)comboDefaultIconFrameStyleSNES.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[2] = ((!radFitIconByWidthSNES.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[2] = (radFitIconByHeightSNES.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodSNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			FinalApplicationSettings.DefaultInjectionMethod[2] = comboInjectionMethodSNES.SelectedIndex;
			MadeChanges = true;
			switch (FinalApplicationSettings.DefaultInjectionMethod[2])
			{
			case 0:
				lblDefaultVolumeSNES.Visible = true;
				trkDefaultVolumeSNES.Visible = true;
				lblActualVolumeSNES.Visible = true;
				lblDefaultScreenSizeSNES.Visible = false;
				panelScreenSizeSNES.Visible = false;
				lblCustomWidthSNES.Visible = false;
				txtCustomResolutionWidthSNES.Visible = false;
				lblCustomHeightSNES.Visible = false;
				txtCustomResolutionHeightSNES.Visible = false;
				lblDefaultBottomScreenImageSNES.Visible = false;
				comboBottomScreenSNES.Visible = false;
				picBottomScreenPreviewSNES.Visible = false;
				lblDefaultBorderImageSNES.Visible = false;
				comboBorderImageSNES.Visible = false;
				picBorderPreviewSNES.Visible = false;
				btnChangeDefaultButtonsLayoutSNES.Visible = false;
				btnChangeDefaultCoreOptionsSNES.Visible = false;
				chkEnableBilinearFilterSNES.Visible = false;
				chkEnableRewindFeatureSNES.Visible = false;
				chkEnableSuspendPointSNES.Visible = false;
				groupDefaultContentOptionsSNES.Size = new Size(234, 121);
				break;
			case 4:
				lblDefaultVolumeSNES.Visible = false;
				trkDefaultVolumeSNES.Visible = false;
				lblActualVolumeSNES.Visible = false;
				lblDefaultScreenSizeSNES.Visible = true;
				panelScreenSizeSNES.Visible = true;
				panelScreenSizeSNES.Size = new Size(219, 54);
				radCustomResolutionSNES.Visible = false;
				lblCustomWidthSNES.Visible = false;
				txtCustomResolutionWidthSNES.Visible = false;
				lblCustomHeightSNES.Visible = false;
				txtCustomResolutionHeightSNES.Visible = false;
				lblDefaultBottomScreenImageSNES.Visible = true;
				comboBottomScreenSNES.Visible = true;
				picBottomScreenPreviewSNES.Visible = true;
				lblDefaultBorderImageSNES.Visible = true;
				comboBorderImageSNES.Visible = true;
				picBorderPreviewSNES.Visible = true;
				btnChangeDefaultButtonsLayoutSNES.Visible = true;
				btnChangeDefaultButtonsLayoutSNES.Location = new Point(234, 364);
				btnChangeDefaultCoreOptionsSNES.Visible = true;
				btnChangeDefaultCoreOptionsSNES.Location = new Point(234, 390);
				chkEnableBilinearFilterSNES.Visible = false;
				chkEnableRewindFeatureSNES.Visible = false;
				chkEnableSuspendPointSNES.Visible = true;
				chkEnableSuspendPointSNES.Location = new Point(6, 142);
				groupDefaultContentOptionsSNES.Size = new Size(462, 419);
				if (comboBottomScreenSNES.SelectedIndex != comboBottomScreenSNES.Items.Count - 1 && comboBottomScreenSNES.SelectedIndex != -1)
				{
					comboBottomScreenSNES_SelectedIndexChanged(sender, e);
				}
				if (radCustomResolutionSNES.Checked)
				{
					radRecommendedResolutionSNES.Checked = true;
				}
				radRecommendedResolutionSNES.Text = string.Format("{0} (" + frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Width + "x" + frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Height + ")", strings.content_options_recommended_resolution_radiobutton);
				radRecommendedResolutionSNES_CheckedChanged(sender, e);
				break;
			case 1:
			case 2:
			case 3:
				lblDefaultVolumeSNES.Visible = false;
				trkDefaultVolumeSNES.Visible = false;
				lblActualVolumeSNES.Visible = false;
				lblDefaultScreenSizeSNES.Visible = true;
				panelScreenSizeSNES.Visible = true;
				panelScreenSizeSNES.Size = new Size(219, 72);
				radCustomResolutionSNES.Visible = true;
				lblCustomWidthSNES.Visible = true;
				txtCustomResolutionWidthSNES.Visible = true;
				lblCustomHeightSNES.Visible = true;
				txtCustomResolutionHeightSNES.Visible = true;
				lblDefaultBottomScreenImageSNES.Visible = true;
				comboBottomScreenSNES.Visible = true;
				picBottomScreenPreviewSNES.Visible = true;
				lblDefaultBorderImageSNES.Visible = false;
				comboBorderImageSNES.Visible = false;
				picBorderPreviewSNES.Visible = false;
				btnChangeDefaultButtonsLayoutSNES.Visible = true;
				btnChangeDefaultButtonsLayoutSNES.Location = new Point(234, 189);
				btnChangeDefaultCoreOptionsSNES.Visible = true;
				btnChangeDefaultCoreOptionsSNES.Location = new Point(234, 215);
				chkEnableBilinearFilterSNES.Visible = true;
				chkEnableRewindFeatureSNES.Visible = true;
				chkEnableSuspendPointSNES.Visible = true;
				chkEnableSuspendPointSNES.Location = new Point(6, 226);
				groupDefaultContentOptionsSNES.Size = new Size(462, 271);
				if (comboBottomScreenSNES.SelectedIndex != comboBottomScreenSNES.Items.Count - 1 && comboBottomScreenSNES.SelectedIndex != -1)
				{
					comboBottomScreenSNES_SelectedIndexChanged(sender, e);
				}
				radRecommendedResolutionSNES.Text = string.Format("{0} (" + frmSNESInject.RECOMMENDED_RESOLUTION_VC.Width + "x" + frmSNESInject.RECOMMENDED_RESOLUTION_VC.Height + ")", strings.content_options_recommended_resolution_radiobutton);
				radRecommendedResolutionSNES_CheckedChanged(sender, e);
				break;
			}
		}

		private void radPixelPerfectResolutionSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionSNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[2] = new Size(frmSNESInject.PIXEL_PERFECT_RESOLUTION.Width, frmSNESInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionSNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[2] = new Size((FinalApplicationSettings.DefaultInjectionMethod[2] == 4) ? frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Width : frmSNESInject.RECOMMENDED_RESOLUTION_VC.Width, (FinalApplicationSettings.DefaultInjectionMethod[2] == 4) ? frmSNESInject.RECOMMENDED_RESOLUTION_SNES9X_3DS.Height : frmSNESInject.RECOMMENDED_RESOLUTION_VC.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionSNES.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[2] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionSNES.Checked)
				{
					txtCustomResolutionWidthSNES.Enabled = true;
					txtCustomResolutionHeightSNES.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[2] = new Size(Convert.ToInt32(txtCustomResolutionWidthSNES.Text), Convert.ToInt32(txtCustomResolutionHeightSNES.Text));
				}
				else
				{
					txtCustomResolutionWidthSNES.Enabled = false;
					txtCustomResolutionHeightSNES.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthSNES_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionSNES.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthSNES.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthSNES.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthSNES.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[2] = new Size(num, FinalApplicationSettings.DefaultScreenSize[2].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthSNES.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightSNES_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionSNES.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightSNES.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightSNES.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightSNES.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[2] = new Size(FinalApplicationSettings.DefaultScreenSize[2].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightSNES.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[2] = chkEnableBilinearFilterSNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[2] = chkEnableSuspendPointSNES.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureSNES_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[2] = chkEnableRewindFeatureSNES.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenSNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenSNES.SelectedIndex < comboBottomScreenSNES.Items.Count - 1 && comboBottomScreenSNES.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[2] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenSNES.SelectedIndex, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenSNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenSNES;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[2].Item1, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
					DoRefresh = false;
					comboBottomScreenSNES.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenSNES.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[2].Item1, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
						DoRefresh = false;
						comboBottomScreenSNES.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenSNES.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[2].Item1, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
					DoRefresh = false;
					comboBottomScreenSNES.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenSNES.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenSNES = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[2] != null && FinalApplicationSettings.DefaultBottomScreenImage[2].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[2].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[2] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[2].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[2].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[2].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[2] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewSNES.Image = FinalApplicationSettings.DefaultBottomScreenImage[2].Item1;
		}

		private void comboBorderImageSNES_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBorderImageSNES.SelectedIndex < comboBorderImageSNES.Items.Count - 1 && comboBorderImageSNES.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBorderImage[2] = new Tuple<Bitmap, string>(GetAppropriateBorderBitmap(comboBorderImageSNES.SelectedIndex, Color.Empty, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderSNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderSNES;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[2].Item1, Color.Empty, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
					DoRefresh = false;
					comboBorderImageSNES.SelectedIndex = ((appropriateBorderIndex == -1) ? (comboBorderImageSNES.Items.Count - 1) : appropriateBorderIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 400 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBorderIndex2 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[2].Item1, Color.Empty, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
						DoRefresh = false;
						comboBorderImageSNES.SelectedIndex = ((appropriateBorderIndex2 == -1) ? (comboBorderImageSNES.Items.Count - 1) : appropriateBorderIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBorderIndex3 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[2].Item1, Color.Empty, Platform.PLATFORM_SNES, FinalApplicationSettings.DefaultInjectionMethod[2]);
					DoRefresh = false;
					comboBorderImageSNES.SelectedIndex = ((appropriateBorderIndex3 == -1) ? (comboBorderImageSNES.Items.Count - 1) : appropriateBorderIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBorderSNES = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBorderImage[2] != null)
				{
					FinalApplicationSettings.DefaultBorderImage[2].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBorderImage[2] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBorderImage[2].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBorderImage[2].Item1.Width, FinalApplicationSettings.DefaultBorderImage[2].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBorderImage[2] = null;
				}
			}
			MadeChanges = true;
			picBorderPreviewSNES.Image = FinalApplicationSettings.DefaultBorderImage[2].Item1;
		}

		private void btnChangeDefaultButtonsLayoutSNES_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[2], Platform.PLATFORM_SNES);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[2] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsSNES_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmSNESInject.CoreOptionsPocketSNES);
				list.AddRange(frmSNESInject.CoreOptionsCATSFC);
				list.AddRange(frmSNESInject.CoreOptionsSnes9xOld3DS);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[2], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[2] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void comboDefaultBannerFrameStyleGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[3] = comboDefaultBannerFrameStyleGB.SelectedIndex;
				MadeChanges = true;
				switch ((GBBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[3])
				{
				case GBBannerFrameStyle.BANNER_3D_GB:
					lblDefaultBannerColorGB.Enabled = false;
					picDefaultBannerColorGB.Enabled = false;
					lblDefaultCartColorGB.Enabled = true;
					picDefaultCartColorGB.Enabled = true;
					break;
				case GBBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorGB.Enabled = true;
					picDefaultBannerColorGB.Enabled = true;
					lblDefaultCartColorGB.Enabled = false;
					picDefaultCartColorGB.Enabled = false;
					break;
				case GBBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorGB.Enabled = false;
					picDefaultBannerColorGB.Enabled = false;
					lblDefaultCartColorGB.Enabled = false;
					picDefaultCartColorGB.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[3] = ((!radFitBannerByWidthGB.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[3] = (radFitBannerByHeightGB.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorGB_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[3];
			colorPickerDialog.OriginalColor = frmGBInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[3] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorGB.BackColor = FinalApplicationSettings.DefaultBannerColor[3];
			}
		}

		private void picDefaultCartColorGB_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultCartColorGB;
			colorPickerDialog.OriginalColor = frmGBInject.DEFAULT_CART_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultCartColorGB = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultCartColorGB.BackColor = FinalApplicationSettings.DefaultCartColorGB;
			}
		}

		private void btnChangeDefaultBannerFont1GB_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[3];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[3] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1GB.Text = FinalApplicationSettings.DefaultBannerFont1[3].Name;
			}
		}

		private void btnChangeDefaultBannerFont2GB_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[3];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[3] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2GB.Text = FinalApplicationSettings.DefaultBannerFont2[3].Name;
			}
		}

		private void trkBannerTextBrightnessGB_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[3] = (byte)trkBannerTextBrightnessGB.Value;
				MadeChanges = true;
				lblActualTextBrightnessGB.Text = FinalApplicationSettings.DefaultBannerTextBrightness[3].ToString();
			}
		}

		private void comboDefaultIconFrameStyleGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[3] = (IconFrameStyle)comboDefaultIconFrameStyleGB.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[3] = ((!radFitIconByWidthGB.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[3] = (radFitIconByHeightGB.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultInjectionMethod[3] = comboInjectionMethodGB.SelectedIndex;
				MadeChanges = true;
				switch ((GBInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[3])
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					lblDefaultBottomScreenImageGB.Visible = false;
					comboBottomScreenGB.Visible = false;
					picBottomScreenPreviewGB.Visible = false;
					lblDefaultBorderImageGB.Visible = true;
					comboBorderImageGB.Visible = true;
					picBorderPreviewGB.Visible = true;
					lblDefaultBorderImageGB.Location = new Point(234, 16);
					comboBorderImageGB.Location = new Point(237, 37);
					picBorderPreviewGB.Location = new Point(237, 64);
					chkEnableSuspendPointGB.Visible = true;
					chkEnableSuspendPointGB.Location = new Point(6, 226);
					chkEnableSuspendPointGB.Enabled = false;
					chkEnableBilinearFilterGB.Visible = false;
					chkDisableDarkFilterGB.Visible = true;
					chkDisableDarkFilterGB.Location = new Point(6, 205);
					chkEnableRewindFeatureGB.Visible = false;
					chkDisablePowerLEDGB.Visible = true;
					lblDefaultSoundMultiSampleGB.Visible = false;
					comboSoundMultiSampleGB.Visible = true;
					panelDefaultColorizationModesGB.Visible = true;
					btnChangeDefaultButtonsLayoutGB.Visible = false;
					btnChangeDefaultCoreOptionsGB.Visible = false;
					groupDefaultContentOptionsGB.Size = new Size(462, 447);
					break;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
					lblDefaultBottomScreenImageGB.Visible = false;
					comboBottomScreenGB.Visible = false;
					picBottomScreenPreviewGB.Visible = false;
					lblDefaultBorderImageGB.Visible = true;
					comboBorderImageGB.Visible = true;
					picBorderPreviewGB.Visible = true;
					lblDefaultBorderImageGB.Location = new Point(234, 16);
					comboBorderImageGB.Location = new Point(237, 37);
					picBorderPreviewGB.Location = new Point(237, 64);
					chkEnableSuspendPointGB.Visible = true;
					chkEnableSuspendPointGB.Location = new Point(6, 226);
					chkEnableSuspendPointGB.Enabled = false;
					chkEnableBilinearFilterGB.Visible = false;
					chkDisableDarkFilterGB.Visible = true;
					chkDisableDarkFilterGB.Location = new Point(6, 205);
					chkEnableRewindFeatureGB.Visible = false;
					chkDisablePowerLEDGB.Visible = true;
					lblDefaultSoundMultiSampleGB.Visible = true;
					comboSoundMultiSampleGB.Visible = true;
					panelDefaultColorizationModesGB.Visible = true;
					btnChangeDefaultButtonsLayoutGB.Visible = false;
					btnChangeDefaultCoreOptionsGB.Visible = false;
					groupDefaultContentOptionsGB.Size = new Size(462, 447);
					break;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					lblDefaultBottomScreenImageGB.Visible = false;
					comboBottomScreenGB.Visible = false;
					picBottomScreenPreviewGB.Visible = false;
					lblDefaultBorderImageGB.Visible = true;
					comboBorderImageGB.Visible = true;
					picBorderPreviewGB.Visible = true;
					lblDefaultBorderImageGB.Location = new Point(234, 16);
					comboBorderImageGB.Location = new Point(237, 37);
					picBorderPreviewGB.Location = new Point(237, 64);
					chkEnableSuspendPointGB.Visible = true;
					chkEnableSuspendPointGB.Location = new Point(6, 226);
					chkEnableSuspendPointGB.Enabled = false;
					chkEnableBilinearFilterGB.Visible = false;
					chkDisableDarkFilterGB.Visible = true;
					chkDisableDarkFilterGB.Location = new Point(6, 205);
					chkEnableRewindFeatureGB.Visible = false;
					chkDisablePowerLEDGB.Visible = true;
					lblDefaultSoundMultiSampleGB.Visible = false;
					comboSoundMultiSampleGB.Visible = true;
					panelDefaultColorizationModesGB.Visible = true;
					btnChangeDefaultButtonsLayoutGB.Visible = false;
					btnChangeDefaultCoreOptionsGB.Visible = false;
					groupDefaultContentOptionsGB.Size = new Size(462, 447);
					break;
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					lblDefaultBottomScreenImageGB.Visible = true;
					comboBottomScreenGB.Visible = true;
					picBottomScreenPreviewGB.Visible = true;
					lblDefaultBorderImageGB.Visible = false;
					comboBorderImageGB.Visible = false;
					picBorderPreviewGB.Visible = false;
					chkEnableSuspendPointGB.Visible = true;
					chkEnableSuspendPointGB.Location = new Point(6, 226);
					chkEnableSuspendPointGB.Enabled = true;
					chkEnableBilinearFilterGB.Visible = true;
					chkDisableDarkFilterGB.Visible = false;
					chkEnableRewindFeatureGB.Visible = true;
					chkEnableRewindFeatureGB.Location = new Point(6, 247);
					chkDisablePowerLEDGB.Visible = false;
					lblDefaultSoundMultiSampleGB.Visible = false;
					comboSoundMultiSampleGB.Visible = false;
					panelDefaultColorizationModesGB.Visible = false;
					btnChangeDefaultButtonsLayoutGB.Visible = true;
					btnChangeDefaultCoreOptionsGB.Visible = true;
					groupDefaultContentOptionsGB.Size = new Size(462, 271);
					break;
				}
			}
		}

		private void radPixelPerfectResolutionGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionGB.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[3] = new Size(frmGBInject.PIXEL_PERFECT_RESOLUTION.Width, frmGBInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionGB.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[3] = new Size(frmGBInject.RECOMMENDED_RESOLUTION.Width, frmGBInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionGB.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[3] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionGB.Checked)
				{
					txtCustomResolutionWidthGB.Enabled = true;
					txtCustomResolutionHeightGB.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[3] = new Size(Convert.ToInt32(txtCustomResolutionWidthGB.Text), Convert.ToInt32(txtCustomResolutionHeightGB.Text));
				}
				else
				{
					txtCustomResolutionWidthGB.Enabled = false;
					txtCustomResolutionHeightGB.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthGB_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGB.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthGB.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthGB.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthGB.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[3] = new Size(num, FinalApplicationSettings.DefaultScreenSize[3].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthGB.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightGB_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGB.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightGB.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightGB.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightGB.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[3] = new Size(FinalApplicationSettings.DefaultScreenSize[3].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightGB.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[3] = chkEnableBilinearFilterGB.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisableDarkFilterGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisableDarkFilter[3] = chkDisableDarkFilterGB.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[3] = chkEnableSuspendPointGB.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[3] = chkEnableRewindFeatureGB.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisablePowerLEDGB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisablePowerLedGB = chkDisablePowerLEDGB.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenGB.SelectedIndex < comboBottomScreenGB.Items.Count - 1 && comboBottomScreenGB.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[3] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenGB.SelectedIndex, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[3].Item1, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
					DoRefresh = false;
					comboBottomScreenGB.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGB.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[3].Item1, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
						DoRefresh = false;
						comboBottomScreenGB.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenGB.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[3].Item1, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
					DoRefresh = false;
					comboBottomScreenGB.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenGB.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGB = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[3] != null && FinalApplicationSettings.DefaultBottomScreenImage[3].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[3].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[3] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[3].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[3].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[3].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[3] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewGB.Image = FinalApplicationSettings.DefaultBottomScreenImage[3].Item1;
		}

		private void comboBorderImageGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBorderImageGB.SelectedIndex < comboBorderImageGB.Items.Count - 1 && comboBorderImageGB.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBorderImage[3] = new Tuple<Bitmap, string>(GetAppropriateBorderBitmap(comboBorderImageGB.SelectedIndex, Color.Empty, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderGB))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderGB;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[3].Item1, Color.Empty, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
					DoRefresh = false;
					comboBorderImageGB.SelectedIndex = ((appropriateBorderIndex == -1) ? (comboBorderImageGB.Items.Count - 1) : appropriateBorderIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 400 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBorderIndex2 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[3].Item1, Color.Empty, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
						DoRefresh = false;
						comboBorderImageGB.SelectedIndex = ((appropriateBorderIndex2 == -1) ? (comboBorderImageGB.Items.Count - 1) : appropriateBorderIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBorderIndex3 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[3].Item1, Color.Empty, Platform.PLATFORM_GB, FinalApplicationSettings.DefaultInjectionMethod[3]);
					DoRefresh = false;
					comboBorderImageGB.SelectedIndex = ((appropriateBorderIndex3 == -1) ? (comboBorderImageGB.Items.Count - 1) : appropriateBorderIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBorderGB = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBorderImage[3] != null)
				{
					FinalApplicationSettings.DefaultBorderImage[3].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBorderImage[3] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBorderImage[3].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBorderImage[3].Item1.Width, FinalApplicationSettings.DefaultBorderImage[3].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBorderImage[3] = null;
				}
			}
			MadeChanges = true;
			picBorderPreviewGB.Image = FinalApplicationSettings.DefaultBorderImage[3].Item1;
		}

		private void btnChangeDefaultButtonsLayoutGB_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[3], Platform.PLATFORM_GB);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[3] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsGB_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmGBInject.CoreOptionsGambatte);
				list.AddRange(frmGBInject.CoreOptionsTGBDual);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[3], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[3] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void comboSoundMultiSampleGB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSoundMultiSampleGB = comboSoundMultiSampleGB.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radOldColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radOldColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = true;
				panelAlternativePalette.Visible = true;
				panelBGPalette.Visible = false;
				panelOBJ0Palette.Visible = false;
				panelOBJ1Palette.Visible = false;
				btnSwapGlobalPalettesGB.Visible = true;
				FinalApplicationSettings.DefaultPaletteColorizationModeGB = ContentOptions.ColorizationMode.MODE_OLD;
				MadeChanges = true;
			}
		}

		private void radBootstrap1ColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radBootstrap1ColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = false;
				panelAlternativePalette.Visible = false;
				panelBGPalette.Visible = true;
				panelOBJ0Palette.Visible = true;
				panelOBJ1Palette.Visible = true;
				btnSwapGlobalPalettesGB.Visible = false;
				FinalApplicationSettings.DefaultPaletteColorizationModeGB = ContentOptions.ColorizationMode.MODE_BOOTSTRAP1;
				MadeChanges = true;
			}
		}

		private void radBootstrap2ColorizationMode_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radBootstrap2ColorizationMode.Checked)
			{
				panelDefaultPalette.Visible = false;
				panelAlternativePalette.Visible = false;
				panelBGPalette.Visible = true;
				panelOBJ0Palette.Visible = true;
				panelOBJ1Palette.Visible = false;
				btnSwapGlobalPalettesGB.Visible = false;
				FinalApplicationSettings.DefaultPaletteColorizationModeGB = ContentOptions.ColorizationMode.MODE_BOOTSTRAP2;
				MadeChanges = true;
			}
		}

		private void btnEditDefaultPalette_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmPaletteEditor frmPaletteEditor2 = new frmPaletteEditor(FinalApplicationSettings.DefaultDefaultPaletteGB, new Palette(frmGBInject.DEFAULT_PALETTE_COLORLCD, frmGBInject.DEFAULT_PALETTE_COLOR0, frmGBInject.DEFAULT_PALETTE_COLOR1, frmGBInject.DEFAULT_PALETTE_COLOR2, frmGBInject.DEFAULT_PALETTE_COLOR3), editLCDColor: true);
				if (frmPaletteEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultDefaultPaletteGB = frmPaletteEditor2.FinalPalette;
					MadeChanges = true;
					RefreshPalettesPreviewGB();
				}
				frmPaletteEditor2.Dispose();
			}
		}

		private void btnEditAlternativePalette_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmPaletteEditor frmPaletteEditor2 = new frmPaletteEditor(FinalApplicationSettings.DefaultAlternativePaletteGB, new Palette(frmGBInject.ALTERNATIVE_PALETTE_COLORLCD, frmGBInject.ALTERNATIVE_PALETTE_COLOR0, frmGBInject.ALTERNATIVE_PALETTE_COLOR1, frmGBInject.ALTERNATIVE_PALETTE_COLOR2, frmGBInject.ALTERNATIVE_PALETTE_COLOR3), editLCDColor: true);
				if (frmPaletteEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultAlternativePaletteGB = frmPaletteEditor2.FinalPalette;
					MadeChanges = true;
					RefreshPalettesPreviewGB();
				}
				frmPaletteEditor2.Dispose();
			}
		}

		private void btnEditBGPalette_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmPaletteEditor frmPaletteEditor2 = new frmPaletteEditor(FinalApplicationSettings.DefaultBGPaletteGB, new Palette(frmGBInject.BG_PALETTE_COLOR0, frmGBInject.BG_PALETTE_COLOR1, frmGBInject.BG_PALETTE_COLOR2, frmGBInject.BG_PALETTE_COLOR3), editLCDColor: false);
				if (frmPaletteEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultBGPaletteGB = frmPaletteEditor2.FinalPalette;
					MadeChanges = true;
					RefreshPalettesPreviewGB();
				}
				frmPaletteEditor2.Dispose();
			}
		}

		private void btnEditOBJ0Palette_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmPaletteEditor frmPaletteEditor2 = new frmPaletteEditor(FinalApplicationSettings.DefaultOBJ0PaletteGB, new Palette(frmGBInject.OBJ0_PALETTE_COLOR0, frmGBInject.OBJ0_PALETTE_COLOR1, frmGBInject.OBJ0_PALETTE_COLOR2, frmGBInject.OBJ0_PALETTE_COLOR3), editLCDColor: false);
				if (frmPaletteEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultOBJ0PaletteGB = frmPaletteEditor2.FinalPalette;
					MadeChanges = true;
					RefreshPalettesPreviewGB();
				}
				frmPaletteEditor2.Dispose();
			}
		}

		private void btnEditOBJ1Palette_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmPaletteEditor frmPaletteEditor2 = new frmPaletteEditor(FinalApplicationSettings.DefaultOBJ1PaletteGB, new Palette(frmGBInject.OBJ1_PALETTE_COLOR0, frmGBInject.OBJ1_PALETTE_COLOR1, frmGBInject.OBJ1_PALETTE_COLOR2, frmGBInject.OBJ1_PALETTE_COLOR3), editLCDColor: false);
				if (frmPaletteEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultOBJ1PaletteGB = frmPaletteEditor2.FinalPalette;
					MadeChanges = true;
					RefreshPalettesPreviewGB();
				}
				frmPaletteEditor2.Dispose();
			}
		}

		private void btnSwapGlobalPalettesGB_Click(object sender, EventArgs e)
		{
			Palette defaultDefaultPaletteGB = FinalApplicationSettings.DefaultDefaultPaletteGB;
			FinalApplicationSettings.DefaultDefaultPaletteGB = FinalApplicationSettings.DefaultAlternativePaletteGB;
			FinalApplicationSettings.DefaultAlternativePaletteGB = defaultDefaultPaletteGB;
			RefreshPalettesPreviewGB();
		}

		private void btnLoadSchemeGB_Click(object sender, EventArgs e)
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
					FinalApplicationSettings.DefaultDefaultPaletteGB = new Palette(original);
					resourceReader.GetResourceData("AlternativePalette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalApplicationSettings.DefaultAlternativePaletteGB = new Palette(original);
					resourceReader.GetResourceData("BGPalette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalApplicationSettings.DefaultBGPaletteGB = new Palette(original);
					resourceReader.GetResourceData("OBJ0Palette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalApplicationSettings.DefaultOBJ0PaletteGB = new Palette(original);
					resourceReader.GetResourceData("OBJ1Palette", out resourceType, out resourceData);
					original = Utils.FromByteArray<Palette>(resourceData);
					FinalApplicationSettings.DefaultOBJ1PaletteGB = new Palette(original);
					PlatformCommonUtils.ApplicationSettings.LastPathLoadPaletteSchemeGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
				catch
				{
				}
				RefreshPalettesPreviewGB();
			}
		}

		private void btnSaveSchemeGB_Click(object sender, EventArgs e)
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
				if (frmGBContentOptionsEditor.SaveScheme(saveFileDialog.FileName, FinalApplicationSettings.DefaultDefaultPaletteGB, FinalApplicationSettings.DefaultAlternativePaletteGB, FinalApplicationSettings.DefaultBGPaletteGB, FinalApplicationSettings.DefaultOBJ0PaletteGB, FinalApplicationSettings.DefaultOBJ1PaletteGB) == 1)
				{
					PlatformCommonUtils.ApplicationSettings.LastPathSavePaletteSchemeGB = Path.GetDirectoryName(saveFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
		}

		private void comboDefaultBannerFrameStyleGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[4] = comboDefaultBannerFrameStyleGBC.SelectedIndex;
				MadeChanges = true;
				switch ((GBCBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[4])
				{
				case GBCBannerFrameStyle.BANNER_3D_GBC:
					lblDefaultBannerColorGBC.Enabled = true;
					picDefaultBannerColorGBC.Enabled = true;
					break;
				case GBCBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorGBC.Enabled = true;
					picDefaultBannerColorGBC.Enabled = true;
					break;
				case GBCBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorGBC.Enabled = false;
					picDefaultBannerColorGBC.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[4] = ((!radFitBannerByWidthGBC.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[4] = (radFitBannerByHeightGBC.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorGBC_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[4];
			colorPickerDialog.OriginalColor = frmGBCInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[4] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorGBC.BackColor = FinalApplicationSettings.DefaultBannerColor[4];
			}
		}

		private void btnChangeDefaultBannerFont1GBC_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[4];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[4] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1GBC.Text = FinalApplicationSettings.DefaultBannerFont1[4].Name;
			}
		}

		private void btnChangeDefaultBannerFont2GBC_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[4];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[4] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2GBC.Text = FinalApplicationSettings.DefaultBannerFont2[4].Name;
			}
		}

		private void trkBannerTextBrightnessGBC_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[4] = (byte)trkBannerTextBrightnessGBC.Value;
				MadeChanges = true;
				lblActualTextBrightnessGBC.Text = FinalApplicationSettings.DefaultBannerTextBrightness[4].ToString();
			}
		}

		private void comboDefaultIconFrameStyleGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[4] = (IconFrameStyle)comboDefaultIconFrameStyleGBC.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[4] = ((!radFitIconByWidthGBC.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[4] = (radFitIconByHeightGBC.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultInjectionMethod[4] = comboInjectionMethodGBC.SelectedIndex;
				MadeChanges = true;
				switch ((GBCInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[4])
				{
				case GBCInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					lblDefaultBottomScreenImageGBC.Visible = false;
					comboBottomScreenGBC.Visible = false;
					picBottomScreenPreviewGBC.Visible = false;
					lblDefaultBorderImageGBC.Visible = true;
					comboBorderImageGBC.Visible = true;
					picBorderPreviewGBC.Visible = true;
					lblDefaultBorderImageGBC.Location = new Point(234, 16);
					comboBorderImageGBC.Location = new Point(237, 37);
					picBorderPreviewGBC.Location = new Point(237, 64);
					chkEnableSuspendPointGBC.Visible = true;
					chkEnableSuspendPointGBC.Location = new Point(6, 226);
					chkEnableSuspendPointGBC.Enabled = false;
					chkEnableBilinearFilterGBC.Visible = false;
					chkDisableDarkFilterGBC.Visible = true;
					chkDisableDarkFilterGBC.Location = new Point(6, 205);
					chkEnableRewindFeatureGBC.Visible = false;
					chkDisablePowerLEDGBC.Visible = true;
					lblDefaultSoundMultiSampleGBC.Visible = false;
					comboSoundMultiSampleGBC.Visible = true;
					btnChangeDefaultButtonsLayoutGBC.Visible = false;
					btnChangeDefaultCoreOptionsGBC.Visible = false;
					groupDefaultContentOptionsGBC.Size = new Size(462, 260);
					break;
				case GBCInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
					lblDefaultBottomScreenImageGBC.Visible = false;
					comboBottomScreenGBC.Visible = false;
					picBottomScreenPreviewGBC.Visible = false;
					lblDefaultBorderImageGBC.Visible = true;
					comboBorderImageGBC.Visible = true;
					picBorderPreviewGBC.Visible = true;
					lblDefaultBorderImageGBC.Location = new Point(234, 16);
					comboBorderImageGBC.Location = new Point(237, 37);
					picBorderPreviewGBC.Location = new Point(237, 64);
					chkEnableSuspendPointGBC.Visible = true;
					chkEnableSuspendPointGBC.Location = new Point(6, 226);
					chkEnableSuspendPointGBC.Enabled = false;
					chkEnableBilinearFilterGBC.Visible = false;
					chkDisableDarkFilterGBC.Visible = true;
					chkDisableDarkFilterGBC.Location = new Point(6, 205);
					chkEnableRewindFeatureGBC.Visible = false;
					chkDisablePowerLEDGBC.Visible = true;
					lblDefaultSoundMultiSampleGBC.Visible = true;
					comboSoundMultiSampleGBC.Visible = true;
					btnChangeDefaultButtonsLayoutGBC.Visible = false;
					btnChangeDefaultCoreOptionsGBC.Visible = false;
					groupDefaultContentOptionsGBC.Size = new Size(462, 260);
					break;
				case GBCInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					lblDefaultBottomScreenImageGBC.Visible = false;
					comboBottomScreenGBC.Visible = false;
					picBottomScreenPreviewGBC.Visible = false;
					lblDefaultBorderImageGBC.Visible = true;
					comboBorderImageGBC.Visible = true;
					picBorderPreviewGBC.Visible = true;
					lblDefaultBorderImageGBC.Location = new Point(234, 16);
					comboBorderImageGBC.Location = new Point(237, 37);
					picBorderPreviewGBC.Location = new Point(237, 64);
					chkEnableSuspendPointGBC.Visible = true;
					chkEnableSuspendPointGBC.Location = new Point(6, 226);
					chkEnableSuspendPointGBC.Enabled = false;
					chkEnableBilinearFilterGBC.Visible = false;
					chkDisableDarkFilterGBC.Visible = true;
					chkDisableDarkFilterGBC.Location = new Point(6, 205);
					chkEnableRewindFeatureGBC.Visible = false;
					chkDisablePowerLEDGBC.Visible = true;
					lblDefaultSoundMultiSampleGBC.Visible = false;
					comboSoundMultiSampleGBC.Visible = true;
					btnChangeDefaultButtonsLayoutGBC.Visible = false;
					btnChangeDefaultCoreOptionsGBC.Visible = false;
					groupDefaultContentOptionsGBC.Size = new Size(462, 260);
					break;
				case GBCInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				case GBCInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					lblDefaultBottomScreenImageGBC.Visible = true;
					comboBottomScreenGBC.Visible = true;
					picBottomScreenPreviewGBC.Visible = true;
					lblDefaultBorderImageGBC.Visible = false;
					comboBorderImageGBC.Visible = false;
					picBorderPreviewGBC.Visible = false;
					chkEnableSuspendPointGBC.Visible = true;
					chkEnableSuspendPointGBC.Location = new Point(6, 226);
					chkEnableSuspendPointGBC.Enabled = true;
					chkEnableBilinearFilterGBC.Visible = true;
					chkDisableDarkFilterGBC.Visible = false;
					chkEnableRewindFeatureGBC.Visible = true;
					chkEnableRewindFeatureGBC.Location = new Point(6, 247);
					chkDisablePowerLEDGBC.Visible = false;
					lblDefaultSoundMultiSampleGBC.Visible = false;
					comboSoundMultiSampleGBC.Visible = false;
					btnChangeDefaultButtonsLayoutGBC.Visible = true;
					btnChangeDefaultCoreOptionsGBC.Visible = true;
					groupDefaultContentOptionsGBC.Size = new Size(462, 271);
					break;
				}
			}
		}

		private void radPixelPerfectResolutionGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionGBC.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[4] = new Size(frmGBCInject.PIXEL_PERFECT_RESOLUTION.Width, frmGBCInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionGBC.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[4] = new Size(frmGBCInject.RECOMMENDED_RESOLUTION.Width, frmGBCInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionGBC.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[4] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionGBC.Checked)
				{
					txtCustomResolutionWidthGBC.Enabled = true;
					txtCustomResolutionHeightGBC.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[4] = new Size(Convert.ToInt32(txtCustomResolutionWidthGBC.Text), Convert.ToInt32(txtCustomResolutionHeightGBC.Text));
				}
				else
				{
					txtCustomResolutionWidthGBC.Enabled = false;
					txtCustomResolutionHeightGBC.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthGBC_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGBC.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthGBC.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthGBC.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthGBC.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[4] = new Size(num, FinalApplicationSettings.DefaultScreenSize[4].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthGBC.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightGBC_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGBC.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightGBC.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightGBC.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightGBC.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[4] = new Size(FinalApplicationSettings.DefaultScreenSize[4].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightGBC.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[4] = chkEnableBilinearFilterGBC.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisableDarkFilterGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisableDarkFilter[4] = chkDisableDarkFilterGBC.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[4] = chkEnableSuspendPointGBC.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[4] = chkEnableRewindFeatureGBC.Checked;
				MadeChanges = true;
			}
		}

		private void chkDisablePowerLEDGBC_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultDisablePowerLedGBC = chkDisablePowerLEDGBC.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenGBC.SelectedIndex < comboBottomScreenGBC.Items.Count - 1 && comboBottomScreenGBC.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[4] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenGBC.SelectedIndex, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBC))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBC;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[4].Item1, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
					DoRefresh = false;
					comboBottomScreenGBC.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGBC.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[4].Item1, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
						DoRefresh = false;
						comboBottomScreenGBC.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenGBC.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[4].Item1, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
					DoRefresh = false;
					comboBottomScreenGBC.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenGBC.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBC = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[4] != null && FinalApplicationSettings.DefaultBottomScreenImage[4].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[4].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[4] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[4].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[4].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[4].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[4] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewGBC.Image = FinalApplicationSettings.DefaultBottomScreenImage[4].Item1;
		}

		private void comboBorderImageGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBorderImageGBC.SelectedIndex == 3)
			{
				ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
				colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBorderColorGBC;
				colorPickerDialog.OriginalColor = frmGBCInject.DEFAULT_BORDER_COLOR;
				if (colorPickerDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[4].Item1, FinalApplicationSettings.DefaultBorderColorGBC, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
					DoRefresh = false;
					comboBorderImageGBC.SelectedIndex = ((appropriateBorderIndex == -1) ? (comboBorderImageGBC.Items.Count - 1) : appropriateBorderIndex);
					DoRefresh = true;
					return;
				}
				FinalApplicationSettings.DefaultBorderColorGBC = colorPickerDialog.SelectedColor;
				FinalApplicationSettings.DefaultBorderImage[4] = new Tuple<Bitmap, string>((Bitmap)frmGBCContentOptionsEditor.CreateColorizedBorder(FinalApplicationSettings.DefaultBorderColorGBC), null);
			}
			else if (comboBorderImageGBC.SelectedIndex < comboBorderImageGBC.Items.Count - 1 && comboBorderImageGBC.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBorderImage[4] = new Tuple<Bitmap, string>(GetAppropriateBorderBitmap(comboBorderImageGBC.SelectedIndex, Color.Empty, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBorderGBC))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBorderGBC;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBorderIndex2 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[4].Item1, FinalApplicationSettings.DefaultBorderColorGBC, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
					DoRefresh = false;
					comboBorderImageGBC.SelectedIndex = ((appropriateBorderIndex2 == -1) ? (comboBorderImageGBC.Items.Count - 1) : appropriateBorderIndex2);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 400 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_border_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBorderIndex3 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[4].Item1, FinalApplicationSettings.DefaultBorderColorGBC, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
						DoRefresh = false;
						comboBorderImageGBC.SelectedIndex = ((appropriateBorderIndex3 == -1) ? (comboBorderImageGBC.Items.Count - 1) : appropriateBorderIndex3);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBorderIndex4 = GetAppropriateBorderIndex(FinalApplicationSettings.DefaultBorderImage[4].Item1, FinalApplicationSettings.DefaultBorderColorGBC, Platform.PLATFORM_GBC, FinalApplicationSettings.DefaultInjectionMethod[4]);
					DoRefresh = false;
					comboBorderImageGBC.SelectedIndex = ((appropriateBorderIndex4 == -1) ? (comboBorderImageGBC.Items.Count - 1) : appropriateBorderIndex4);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBorderGBC = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBorderImage[4] != null)
				{
					FinalApplicationSettings.DefaultBorderImage[4].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBorderImage[4] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBorderImage[4].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBorderImage[4].Item1.Width, FinalApplicationSettings.DefaultBorderImage[4].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBorderImage[4] = null;
				}
			}
			MadeChanges = true;
			picBorderPreviewGBC.Image = FinalApplicationSettings.DefaultBorderImage[4].Item1;
		}

		private void btnChangeDefaultButtonsLayoutGBC_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[4], Platform.PLATFORM_GBC);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[4] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsGBC_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmGBCInject.CoreOptionsGambatte);
				list.AddRange(frmGBCInject.CoreOptionsTGBDual);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[4], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[4] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void comboSoundMultiSampleGBC_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSoundMultiSampleGBC = comboSoundMultiSampleGBC.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void comboDefaultBannerFrameStyleGBA_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[5] = comboDefaultBannerFrameStyleGBA.SelectedIndex;
				MadeChanges = true;
				switch ((GBABannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[5])
				{
				case GBABannerFrameStyle.BANNER_3D_GBA:
					lblDefaultBannerColorGBA.Enabled = false;
					picDefaultBannerColorGBA.Enabled = false;
					break;
				case GBABannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorGBA.Enabled = false;
					picDefaultBannerColorGBA.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[5] = ((!radFitBannerByWidthGBA.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[5] = (radFitBannerByHeightGBA.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorGBA_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[5];
			colorPickerDialog.OriginalColor = frmGBAInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[5] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorGBA.BackColor = FinalApplicationSettings.DefaultBannerColor[5];
			}
		}

		private void btnChangeDefaultBannerFont1GBA_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[5];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[5] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1GBA.Text = FinalApplicationSettings.DefaultBannerFont1[5].Name;
			}
		}

		private void btnChangeDefaultBannerFont2GBA_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[5];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[5] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2GBA.Text = FinalApplicationSettings.DefaultBannerFont2[5].Name;
			}
		}

		private void trkBannerTextBrightnessGBA_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[5] = (byte)trkBannerTextBrightnessGBA.Value;
				MadeChanges = true;
				lblActualTextBrightnessGBA.Text = FinalApplicationSettings.DefaultBannerTextBrightness[5].ToString();
			}
		}

		private void comboDefaultIconFrameStyleGBA_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[5] = (IconFrameStyle)comboDefaultIconFrameStyleGBA.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[5] = ((!radFitIconByWidthGBA.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[5] = (radFitIconByHeightGBA.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodGBA_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultInjectionMethod[5] = comboInjectionMethodGBA.SelectedIndex;
				MadeChanges = true;
				switch ((GBAInjectionMethod)FinalApplicationSettings.DefaultInjectionMethod[5])
				{
				case GBAInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					lblDefaultScreenSizeGBA.Visible = false;
					panelScreenSizeGBA.Visible = false;
					lblCustomWidthGBA.Visible = false;
					txtCustomResolutionWidthGBA.Visible = false;
					lblCustomHeightGBA.Visible = false;
					txtCustomResolutionHeightGBA.Visible = false;
					chkEnableBilinearFilterGBA.Visible = false;
					chkEnableSuspendPointGBA.Visible = false;
					chkEnableRewindFeatureGBA.Visible = false;
					lblDefaultBottomScreenImageGBA.Visible = false;
					comboBottomScreenGBA.Visible = false;
					picBottomScreenPreviewGBA.Visible = false;
					btnChangeDefaultButtonsLayoutGBA.Visible = false;
					btnChangeDefaultCoreOptionsGBA.Visible = false;
					lblDefaultColorConfigGBA.Visible = true;
					comboDefaultColorConfigGBA.Visible = true;
					lblDefaultGhostingGBA.Visible = true;
					trkDefaultGhostingGBA.Visible = true;
					lblActualGhostingGBA.Visible = true;
					panelDefaultSleepAndResetPatchGBA.Visible = true;
					groupDefaultContentOptionsGBA.Size = new Size(462, 540);
					break;
				case GBAInjectionMethod.METHOD_RETROARCH_MGBA_FORWARDER:
				case GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER:
					lblDefaultScreenSizeGBA.Visible = true;
					panelScreenSizeGBA.Visible = true;
					lblCustomWidthGBA.Visible = true;
					txtCustomResolutionWidthGBA.Visible = true;
					lblCustomHeightGBA.Visible = true;
					txtCustomResolutionHeightGBA.Visible = true;
					chkEnableBilinearFilterGBA.Visible = true;
					chkEnableSuspendPointGBA.Visible = true;
					chkEnableRewindFeatureGBA.Visible = true;
					lblDefaultBottomScreenImageGBA.Visible = true;
					comboBottomScreenGBA.Visible = true;
					picBottomScreenPreviewGBA.Visible = true;
					btnChangeDefaultButtonsLayoutGBA.Visible = true;
					btnChangeDefaultCoreOptionsGBA.Visible = true;
					lblDefaultColorConfigGBA.Visible = false;
					comboDefaultColorConfigGBA.Visible = false;
					lblDefaultGhostingGBA.Visible = false;
					trkDefaultGhostingGBA.Visible = false;
					lblActualGhostingGBA.Visible = false;
					panelDefaultSleepAndResetPatchGBA.Visible = false;
					groupDefaultContentOptionsGBA.Size = new Size(462, 271);
					break;
				}
			}
		}

		private void radPixelPerfectResolutionGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionGBA.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[5] = new Size(frmGBAInject.PIXEL_PERFECT_RESOLUTION.Width, frmGBAInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionGBA.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[5] = new Size(frmGBAInject.RECOMMENDED_RESOLUTION.Width, frmGBAInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionGBA.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[5] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionGBA.Checked)
				{
					txtCustomResolutionWidthGBA.Enabled = true;
					txtCustomResolutionHeightGBA.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[5] = new Size(Convert.ToInt32(txtCustomResolutionWidthGBA.Text), Convert.ToInt32(txtCustomResolutionHeightGBA.Text));
				}
				else
				{
					txtCustomResolutionWidthGBA.Enabled = false;
					txtCustomResolutionHeightGBA.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthGBA_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGBA.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthGBA.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthGBA.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthGBA.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[5] = new Size(num, FinalApplicationSettings.DefaultScreenSize[5].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthGBA.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightGBA_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGBA.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightGBA.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightGBA.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightGBA.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[5] = new Size(FinalApplicationSettings.DefaultScreenSize[5].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightGBA.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[5] = chkEnableBilinearFilterGBA.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[5] = chkEnableSuspendPointGBA.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureGBA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[5] = chkEnableRewindFeatureGBA.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenGBA_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenGBA.SelectedIndex < comboBottomScreenGBA.Items.Count - 1 && comboBottomScreenGBA.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[5] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenGBA.SelectedIndex, Platform.PLATFORM_GBA, FinalApplicationSettings.DefaultInjectionMethod[5]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[5].Item1, Platform.PLATFORM_GBA, FinalApplicationSettings.DefaultInjectionMethod[5]);
					DoRefresh = false;
					comboBottomScreenGBA.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGBA.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[5].Item1, Platform.PLATFORM_GBA, FinalApplicationSettings.DefaultInjectionMethod[5]);
						DoRefresh = false;
						comboBottomScreenGBA.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenGBA.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[5].Item1, Platform.PLATFORM_GBA, FinalApplicationSettings.DefaultInjectionMethod[5]);
					DoRefresh = false;
					comboBottomScreenGBA.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenGBA.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGBA = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[5] != null && FinalApplicationSettings.DefaultBottomScreenImage[5].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[5].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[5] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[5].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[5].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[5].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[5] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewGBA.Image = FinalApplicationSettings.DefaultBottomScreenImage[5].Item1;
		}

		private void btnChangeDefaultButtonsLayoutGBA_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[5], Platform.PLATFORM_GBA);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[5] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsGBA_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmGBAInject.CoreOptionsMGBA);
				list.AddRange(frmGBAInject.CoreOptionsGPSP);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[5], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[5] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void trkDefaultGhostingGBA_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultGhostingAdjustmentGBA = (byte)trkDefaultGhostingGBA.Value;
				MadeChanges = true;
				lblActualGhostingGBA.Text = FinalApplicationSettings.DefaultGhostingAdjustmentGBA.ToString();
			}
		}

		private void comboDefaultColorConfigGBA_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultScreenColorConfigGBA = (ContentOptions.ColorConfig)comboDefaultColorConfigGBA.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void chkApplySleepPatch_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultApplySleepPatchGBA = chkApplySleepPatch.Checked;
				MadeChanges = true;
				panelSleepPatchButtonCombo.Enabled = FinalApplicationSettings.DefaultApplySleepPatchGBA;
			}
		}

		private void chkApplyRebootPatch_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultApplyRebootPatchGBA = chkApplyRebootPatch.Checked;
				MadeChanges = true;
				panelRebootPatchButtonCombo.Enabled = FinalApplicationSettings.DefaultApplyRebootPatchGBA;
			}
		}

		private void chkSleepButtonA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingA = chkSleepButtonA.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingB = chkSleepButtonB.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingSelect = chkSleepButtonSelect.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingStart = chkSleepButtonStart.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingRight = chkSleepButtonRight.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingLeft = chkSleepButtonLeft.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingUp = chkSleepButtonUp.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingDown = chkSleepButtonDown.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonL_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingL = chkSleepButtonL.Checked;
				MadeChanges = true;
			}
		}

		private void chkSleepButtonR_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSleepButtonComboGBA.UsingR = chkSleepButtonR.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingA = chkWakeUpButtonA.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingB = chkWakeUpButtonB.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingSelect = chkWakeUpButtonSelect.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingStart = chkWakeUpButtonStart.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingRight = chkWakeUpButtonRight.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingLeft = chkWakeUpButtonLeft.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingUp = chkWakeUpButtonUp.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingDown = chkWakeUpButtonDown.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonL_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingL = chkWakeUpButtonL.Checked;
				MadeChanges = true;
			}
		}

		private void chkWakeUpButtonR_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultWakeUpButtonComboGBA.UsingR = chkWakeUpButtonR.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonA_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingA = chkRebootButtonA.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonB_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingB = chkRebootButtonB.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonSelect_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingSelect = chkRebootButtonSelect.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonStart_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingStart = chkRebootButtonStart.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonRight_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingRight = chkRebootButtonRight.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonLeft_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingLeft = chkRebootButtonLeft.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonUp_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingUp = chkRebootButtonUp.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonDown_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingDown = chkRebootButtonDown.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonL_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingL = chkRebootButtonL.Checked;
				MadeChanges = true;
			}
		}

		private void chkRebootButtonR_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultRebootButtonComboGBA.UsingR = chkRebootButtonR.Checked;
				MadeChanges = true;
			}
		}

		private void comboDefaultBannerFrameStyleGEN_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFrameStyle[6] = comboDefaultBannerFrameStyleGEN.SelectedIndex;
				MadeChanges = true;
				switch ((GENBannerFrameStyle)FinalApplicationSettings.DefaultBannerFrameStyle[6])
				{
				case GENBannerFrameStyle.BANNER_3D_MEGA_DRIVE:
					lblDefaultBannerColorGEN.Enabled = false;
					picDefaultBannerColorGEN.Enabled = false;
					break;
				case GENBannerFrameStyle.BANNER_3D_COLORED_FRAME:
					lblDefaultBannerColorGEN.Enabled = true;
					picDefaultBannerColorGEN.Enabled = true;
					break;
				case GENBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
					lblDefaultBannerColorGEN.Enabled = false;
					picDefaultBannerColorGEN.Enabled = false;
					break;
				}
			}
		}

		private void radFitBannerByWidthGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[6] = ((!radFitBannerByWidthGEN.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitBannerByHeightGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerFit[6] = (radFitBannerByHeightGEN.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void picDefaultBannerColorGEN_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = FinalApplicationSettings.DefaultBannerColor[6];
			colorPickerDialog.OriginalColor = frmGENInject.DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				FinalApplicationSettings.DefaultBannerColor[6] = colorPickerDialog.SelectedColor;
				MadeChanges = true;
				picDefaultBannerColorGEN.BackColor = FinalApplicationSettings.DefaultBannerColor[6];
			}
		}

		private void btnChangeDefaultBannerFont1GEN_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont1[6];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont1[6] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont1GEN.Text = FinalApplicationSettings.DefaultBannerFont1[6].Name;
			}
		}

		private void btnChangeDefaultBannerFont2GEN_Click(object sender, EventArgs e)
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = FinalApplicationSettings.DefaultBannerFont2[6];
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				FinalApplicationSettings.DefaultBannerFont2[6] = fontDialog.Font;
				MadeChanges = true;
				lblCurrentDefaultBannerFont2GEN.Text = FinalApplicationSettings.DefaultBannerFont2[6].Name;
			}
		}

		private void trkBannerTextBrightnessGEN_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultBannerTextBrightness[6] = (byte)trkBannerTextBrightnessGEN.Value;
				MadeChanges = true;
				lblActualTextBrightnessGEN.Text = FinalApplicationSettings.DefaultBannerTextBrightness[6].ToString();
			}
		}

		private void comboDefaultIconFrameStyleGEN_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFrameStyle[6] = (IconFrameStyle)comboDefaultIconFrameStyleGEN.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radFitIconByWidthGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[6] = ((!radFitIconByWidthGEN.Checked) ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void radFitIconByHeightGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultIconFit[6] = (radFitIconByHeightGEN.Checked ? ApplicationSettings.FitStyle.FIT_HEIGHT : ApplicationSettings.FitStyle.FIT_WIDTH);
				MadeChanges = true;
			}
		}

		private void comboInjectionMethodGEN_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultInjectionMethod[6] = comboInjectionMethodGEN.SelectedIndex;
				MadeChanges = true;
			}
		}

		private void radPixelPerfectResolutionGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radPixelPerfectResolutionGEN.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[6] = new Size(frmGENInject.PIXEL_PERFECT_RESOLUTION.Width, frmGENInject.PIXEL_PERFECT_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radRecommendedResolutionGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radRecommendedResolutionGEN.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[6] = new Size(frmGENInject.RECOMMENDED_RESOLUTION.Width, frmGENInject.RECOMMENDED_RESOLUTION.Height);
				MadeChanges = true;
			}
		}

		private void radFullScreenResolutionGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radFullScreenResolutionGEN.Checked)
			{
				FinalApplicationSettings.DefaultScreenSize[6] = new Size(400, 240);
				MadeChanges = true;
			}
		}

		private void radCustomResolutionGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCustomResolutionGEN.Checked)
				{
					txtCustomResolutionWidthGEN.Enabled = true;
					txtCustomResolutionHeightGEN.Enabled = true;
					FinalApplicationSettings.DefaultScreenSize[6] = new Size(Convert.ToInt32(txtCustomResolutionWidthGEN.Text), Convert.ToInt32(txtCustomResolutionHeightGEN.Text));
				}
				else
				{
					txtCustomResolutionWidthGEN.Enabled = false;
					txtCustomResolutionHeightGEN.Enabled = false;
				}
				MadeChanges = true;
			}
		}

		private void txtCustomResolutionWidthGEN_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGEN.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionWidthGEN.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionWidthGEN.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionWidthGEN.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[6] = new Size(num, FinalApplicationSettings.DefaultScreenSize[6].Height);
				}
			}
			catch
			{
				txtCustomResolutionWidthGEN.Text = "0";
			}
			MadeChanges = true;
		}

		private void txtCustomResolutionHeightGEN_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh || !radCustomResolutionGEN.Checked)
			{
				return;
			}
			char[] array = txtCustomResolutionHeightGEN.Text.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!"0123456789".Contains(array[i]))
				{
					txtCustomResolutionHeightGEN.Text = "0";
					return;
				}
			}
			try
			{
				int num = Convert.ToInt32(string.Join("", array));
				if (num > 400)
				{
					txtCustomResolutionHeightGEN.Text = 400.ToString();
				}
				else
				{
					FinalApplicationSettings.DefaultScreenSize[6] = new Size(FinalApplicationSettings.DefaultScreenSize[6].Width, num);
				}
			}
			catch
			{
				txtCustomResolutionHeightGEN.Text = "0";
			}
			MadeChanges = true;
		}

		private void chkEnableBilinearFilterGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableBilinearFilter[6] = chkEnableBilinearFilterGEN.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableSuspendPointGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableSuspendPoint[6] = chkEnableSuspendPointGEN.Checked;
				MadeChanges = true;
			}
		}

		private void chkEnableRewindFeatureGEN_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultEnableRewindFeature[6] = chkEnableRewindFeatureGEN.Checked;
				MadeChanges = true;
			}
		}

		private void comboBottomScreenGEN_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (comboBottomScreenGEN.SelectedIndex < comboBottomScreenGEN.Items.Count - 1 && comboBottomScreenGEN.SelectedIndex != -1)
			{
				FinalApplicationSettings.DefaultBottomScreenImage[6] = new Tuple<Bitmap, string>(GetAppropriateBottomScreenBitmap(comboBottomScreenGEN.SelectedIndex, Platform.PLATFORM_GEN, FinalApplicationSettings.DefaultInjectionMethod[6]), null);
			}
			else
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = strings.dialog_filter_images;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN;
				}
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					int appropriateBottomScreenIndex = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[6].Item1, Platform.PLATFORM_GEN, FinalApplicationSettings.DefaultInjectionMethod[6]);
					DoRefresh = false;
					comboBottomScreenGEN.SelectedIndex = ((appropriateBottomScreenIndex == -1) ? (comboBottomScreenGEN.Items.Count - 1) : appropriateBottomScreenIndex);
					DoRefresh = true;
					return;
				}
				Bitmap bitmap;
				try
				{
					bitmap = new Bitmap(openFileDialog.FileName);
					if (bitmap.Width != 320 || bitmap.Height != 240)
					{
						NsuiMessageBox.Show(strings.error_bottom_screen_image, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						int appropriateBottomScreenIndex2 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[6].Item1, Platform.PLATFORM_GEN, FinalApplicationSettings.DefaultInjectionMethod[6]);
						DoRefresh = false;
						comboBottomScreenGEN.SelectedIndex = ((appropriateBottomScreenIndex2 == -1) ? (comboBottomScreenGEN.Items.Count - 1) : appropriateBottomScreenIndex2);
						DoRefresh = true;
						return;
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					int appropriateBottomScreenIndex3 = GetAppropriateBottomScreenIndex(FinalApplicationSettings.DefaultBottomScreenImage[6].Item1, Platform.PLATFORM_GEN, FinalApplicationSettings.DefaultInjectionMethod[6]);
					DoRefresh = false;
					comboBottomScreenGEN.SelectedIndex = ((appropriateBottomScreenIndex3 == -1) ? (comboBottomScreenGEN.Items.Count - 1) : appropriateBottomScreenIndex3);
					DoRefresh = true;
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (FinalApplicationSettings.DefaultBottomScreenImage[6] != null && FinalApplicationSettings.DefaultBottomScreenImage[6].Item1 != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[6].Item1.Dispose();
				}
				if (bitmap != null)
				{
					FinalApplicationSettings.DefaultBottomScreenImage[6] = new Tuple<Bitmap, string>(new Bitmap(320, 240, PixelFormat.Format24bppRgb), Utils.GetRelativePath(openFileDialog.FileName, Path.GetDirectoryName(Application.ExecutablePath)));
					using (Graphics graphics = Graphics.FromImage(FinalApplicationSettings.DefaultBottomScreenImage[6].Item1))
					{
						graphics.DrawImage(bitmap, new Rectangle(0, 0, FinalApplicationSettings.DefaultBottomScreenImage[6].Item1.Width, FinalApplicationSettings.DefaultBottomScreenImage[6].Item1.Height));
					}
					bitmap.Dispose();
				}
				else
				{
					FinalApplicationSettings.DefaultBottomScreenImage[6] = null;
				}
			}
			MadeChanges = true;
			picBottomScreenPreviewGEN.Image = FinalApplicationSettings.DefaultBottomScreenImage[6].Item1;
		}

		private void btnChangeDefaultButtonsLayoutGEN_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				frmButtonRemapper frmButtonRemapper2 = new frmButtonRemapper(FinalApplicationSettings.DefaultButtonsLayout[6], Platform.PLATFORM_GEN);
				if (frmButtonRemapper2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultButtonsLayout[6] = frmButtonRemapper2.FinalMapping;
					MadeChanges = true;
				}
				frmButtonRemapper2.Dispose();
			}
		}

		private void btnChangeDefaultCoreOptionsGEN_Click(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				List<string> list = new List<string>();
				list.AddRange(frmGENInject.CoreOptionsPicodrive);
				list.AddRange(frmGENInject.CoreOptionsGenesisPlusGX);
				frmCoreOptionsEditor frmCoreOptionsEditor2 = new frmCoreOptionsEditor(FinalApplicationSettings.DefaultCoreOptions[6], list);
				if (frmCoreOptionsEditor2.ShowDialog() == DialogResult.OK)
				{
					FinalApplicationSettings.DefaultCoreOptions[6] = frmCoreOptionsEditor2.FinalCoreOptions;
					MadeChanges = true;
				}
				frmCoreOptionsEditor2.Dispose();
			}
		}

		private void trkDefaultVolumeSNES_ValueChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				FinalApplicationSettings.DefaultSoundVolumeSNES = (byte)trkDefaultVolumeSNES.Value;
				MadeChanges = true;
				lblActualVolumeSNES.Text = FinalApplicationSettings.DefaultSoundVolumeSNES.ToString();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmSettings));
			this.btnSave = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.txt3DSIP = new System.Windows.Forms.TextBox();
			this.lbl3DSIP = new System.Windows.Forms.Label();
			this.picFind3DSIP = new System.Windows.Forms.PictureBox();
			this.chkShowTooltips = new System.Windows.Forms.CheckBox();
			this.chkAutoUpdateDatabases = new System.Windows.Forms.CheckBox();
			this.tabSettings = new System.Windows.Forms.TabControl();
			this.tabMisc = new System.Windows.Forms.TabPage();
			this.chkShowDialog = new System.Windows.Forms.CheckBox();
			this.chkInstallCIAToIP = new System.Windows.Forms.CheckBox();
			this.lblWhenExportingCIA = new System.Windows.Forms.Label();
			this.chkMakeSound = new System.Windows.Forms.CheckBox();
			this.chkOpenCIAFolder = new System.Windows.Forms.CheckBox();
			this.lblLanguage = new System.Windows.Forms.Label();
			this.comboLanguages = new System.Windows.Forms.ComboBox();
			this.tabBios = new System.Windows.Forms.TabPage();
			this.btnLoadFDSBios = new System.Windows.Forms.Button();
			this.txtFDSBios = new System.Windows.Forms.TextBox();
			this.lblFDSBios = new System.Windows.Forms.Label();
			this.btnLoadGBABios = new System.Windows.Forms.Button();
			this.txtGBABios = new System.Windows.Forms.TextBox();
			this.lblGBABios = new System.Windows.Forms.Label();
			this.tabNES = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsNES = new System.Windows.Forms.GroupBox();
			this.chkStretchToFillNES = new System.Windows.Forms.CheckBox();
			this.btnCustomizeOverscanCropNES = new System.Windows.Forms.Button();
			this.chkCropOverscanNES = new System.Windows.Forms.CheckBox();
			this.picBorderPreviewNES = new PictureBoxWithInterpolationMode();
			this.comboBorderImageNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultBorderImageNES = new System.Windows.Forms.Label();
			this.btnChangeDefaultCoreOptionsNES = new System.Windows.Forms.Button();
			this.chkDisableDarkFilterNES = new System.Windows.Forms.CheckBox();
			this.chkEnableBilinearFilterNES = new System.Windows.Forms.CheckBox();
			this.chkEnableSuspendPointNES = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureNES = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageNES = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewNES = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenNES = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutNES = new System.Windows.Forms.Button();
			this.panelScreenSizeNES = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionNES = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionNES = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionNES = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionNES = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeNES = new System.Windows.Forms.Label();
			this.lblCustomHeightNES = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightNES = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthNES = new System.Windows.Forms.TextBox();
			this.lblCustomWidthNES = new System.Windows.Forms.Label();
			this.chkEnableDownloadPlayNES = new System.Windows.Forms.CheckBox();
			this.lblDefaultInjectionMethodNES = new System.Windows.Forms.Label();
			this.comboInjectionMethodNES = new System.Windows.Forms.ComboBox();
			this.groupDefaultBannerSettingsNES = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessNES = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessNES = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessNES = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2NES = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2NES = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2NES = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1NES = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1NES = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1NES = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleNES = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitNES = new System.Windows.Forms.Label();
			this.lblDefaultCartColorNES = new System.Windows.Forms.Label();
			this.picDefaultCartColorNES = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.panelBannerFitNES = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthNES = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightNES = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorNES = new System.Windows.Forms.Label();
			this.picDefaultBannerColorNES = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsNES = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleNES = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitNES = new System.Windows.Forms.Label();
			this.panelIconFitNES = new System.Windows.Forms.Panel();
			this.radFitIconByWidthNES = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightNES = new System.Windows.Forms.RadioButton();
			this.tabFDS = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsFDS = new System.Windows.Forms.GroupBox();
			this.chkStretchToFillFDS = new System.Windows.Forms.CheckBox();
			this.btnCustomizeOverscanCropFDS = new System.Windows.Forms.Button();
			this.chkCropOverscanFDS = new System.Windows.Forms.CheckBox();
			this.chkEnableDownloadPlayFDS = new System.Windows.Forms.CheckBox();
			this.picBorderPreviewFDS = new PictureBoxWithInterpolationMode();
			this.comboBorderImageFDS = new System.Windows.Forms.ComboBox();
			this.lblDefaultBorderImageFDS = new System.Windows.Forms.Label();
			this.btnChangeDefaultCoreOptionsFDS = new System.Windows.Forms.Button();
			this.chkDisableDarkFilterFDS = new System.Windows.Forms.CheckBox();
			this.chkEnableBilinearFilterFDS = new System.Windows.Forms.CheckBox();
			this.chkEnableSuspendPointFDS = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureFDS = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageFDS = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewFDS = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenFDS = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutFDS = new System.Windows.Forms.Button();
			this.panelScreenSizeFDS = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionFDS = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionFDS = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionFDS = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionFDS = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeFDS = new System.Windows.Forms.Label();
			this.lblCustomHeightFDS = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightFDS = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthFDS = new System.Windows.Forms.TextBox();
			this.lblCustomWidthFDS = new System.Windows.Forms.Label();
			this.lblDefaultInjectionMethodFDS = new System.Windows.Forms.Label();
			this.comboInjectionMethodFDS = new System.Windows.Forms.ComboBox();
			this.groupDefaultBannerSettingsFDS = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessFDS = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessFDS = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessFDS = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2FDS = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2FDS = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2FDS = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1FDS = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1FDS = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1FDS = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleFDS = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleFDS = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitFDS = new System.Windows.Forms.Label();
			this.lblDefaultCartColorFDS = new System.Windows.Forms.Label();
			this.picDefaultCartColorFDS = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.panelBannerFitFDS = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthFDS = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightFDS = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorFDS = new System.Windows.Forms.Label();
			this.picDefaultBannerColorFDS = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsFDS = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleFDS = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleFDS = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitFDS = new System.Windows.Forms.Label();
			this.panelIconFitFDS = new System.Windows.Forms.Panel();
			this.radFitIconByWidthFDS = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightFDS = new System.Windows.Forms.RadioButton();
			this.tabSNES = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsSNES = new System.Windows.Forms.GroupBox();
			this.trkDefaultVolumeSNES = new System.Windows.Forms.TrackBar();
			this.lblActualVolumeSNES = new System.Windows.Forms.Label();
			this.picBorderPreviewSNES = new System.Windows.Forms.PictureBox();
			this.comboBorderImageSNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultBorderImageSNES = new System.Windows.Forms.Label();
			this.btnChangeDefaultCoreOptionsSNES = new System.Windows.Forms.Button();
			this.chkEnableBilinearFilterSNES = new System.Windows.Forms.CheckBox();
			this.chkEnableSuspendPointSNES = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureSNES = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageSNES = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewSNES = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenSNES = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutSNES = new System.Windows.Forms.Button();
			this.panelScreenSizeSNES = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionSNES = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionSNES = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionSNES = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionSNES = new System.Windows.Forms.RadioButton();
			this.lblCustomHeightSNES = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightSNES = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthSNES = new System.Windows.Forms.TextBox();
			this.lblCustomWidthSNES = new System.Windows.Forms.Label();
			this.comboInjectionMethodSNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultInjectionMethodSNES = new System.Windows.Forms.Label();
			this.lblDefaultVolumeSNES = new System.Windows.Forms.Label();
			this.lblDefaultScreenSizeSNES = new System.Windows.Forms.Label();
			this.groupDefaultBannerSettingsSNES = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessSNES = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessSNES = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessSNES = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2SNES = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2SNES = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2SNES = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1SNES = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1SNES = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1SNES = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleSNES = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleSNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitSNES = new System.Windows.Forms.Label();
			this.panelBannerFitSNES = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthSNES = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightSNES = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorSNES = new System.Windows.Forms.Label();
			this.picDefaultBannerColorSNES = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsSNES = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleSNES = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleSNES = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitSNES = new System.Windows.Forms.Label();
			this.panelIconFitSNES = new System.Windows.Forms.Panel();
			this.radFitIconByWidthSNES = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightSNES = new System.Windows.Forms.RadioButton();
			this.tabGB = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsGB = new System.Windows.Forms.GroupBox();
			this.comboSoundMultiSampleGB = new System.Windows.Forms.ComboBox();
			this.lblDefaultSoundMultiSampleGB = new System.Windows.Forms.Label();
			this.chkDisablePowerLEDGB = new System.Windows.Forms.CheckBox();
			this.picBorderPreviewGB = new System.Windows.Forms.PictureBox();
			this.comboBorderImageGB = new System.Windows.Forms.ComboBox();
			this.lblDefaultBorderImageGB = new System.Windows.Forms.Label();
			this.btnChangeDefaultCoreOptionsGB = new System.Windows.Forms.Button();
			this.chkDisableDarkFilterGB = new System.Windows.Forms.CheckBox();
			this.chkEnableBilinearFilterGB = new System.Windows.Forms.CheckBox();
			this.chkEnableSuspendPointGB = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureGB = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageGB = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewGB = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenGB = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutGB = new System.Windows.Forms.Button();
			this.panelScreenSizeGB = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionGB = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionGB = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionGB = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionGB = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeGB = new System.Windows.Forms.Label();
			this.lblCustomHeightGB = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightGB = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthGB = new System.Windows.Forms.TextBox();
			this.lblCustomWidthGB = new System.Windows.Forms.Label();
			this.lblDefaultInjectionMethodGB = new System.Windows.Forms.Label();
			this.comboInjectionMethodGB = new System.Windows.Forms.ComboBox();
			this.panelDefaultColorizationModesGB = new System.Windows.Forms.Panel();
			this.lblDefaultPalettesGB = new System.Windows.Forms.Label();
			this.btnSwapGlobalPalettesGB = new System.Windows.Forms.Button();
			this.radBootstrap2ColorizationMode = new System.Windows.Forms.RadioButton();
			this.radBootstrap1ColorizationMode = new System.Windows.Forms.RadioButton();
			this.btnLoadSchemeGB = new System.Windows.Forms.Button();
			this.radOldColorizationMode = new System.Windows.Forms.RadioButton();
			this.btnSaveSchemeGB = new System.Windows.Forms.Button();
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
			this.groupDefaultBannerSettingsGB = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessGB = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessGB = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessGB = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2GB = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2GB = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2GB = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1GB = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1GB = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1GB = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleGB = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleGB = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitGB = new System.Windows.Forms.Label();
			this.lblDefaultCartColorGB = new System.Windows.Forms.Label();
			this.picDefaultCartColorGB = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.panelBannerFitGB = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthGB = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightGB = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorGB = new System.Windows.Forms.Label();
			this.picDefaultBannerColorGB = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsGB = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleGB = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleGB = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitGB = new System.Windows.Forms.Label();
			this.panelIconFitGB = new System.Windows.Forms.Panel();
			this.radFitIconByWidthGB = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightGB = new System.Windows.Forms.RadioButton();
			this.tabGBC = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsGBC = new System.Windows.Forms.GroupBox();
			this.comboSoundMultiSampleGBC = new System.Windows.Forms.ComboBox();
			this.picBorderPreviewGBC = new System.Windows.Forms.PictureBox();
			this.comboBorderImageGBC = new System.Windows.Forms.ComboBox();
			this.lblDefaultBorderImageGBC = new System.Windows.Forms.Label();
			this.lblDefaultSoundMultiSampleGBC = new System.Windows.Forms.Label();
			this.chkDisablePowerLEDGBC = new System.Windows.Forms.CheckBox();
			this.btnChangeDefaultCoreOptionsGBC = new System.Windows.Forms.Button();
			this.chkDisableDarkFilterGBC = new System.Windows.Forms.CheckBox();
			this.chkEnableBilinearFilterGBC = new System.Windows.Forms.CheckBox();
			this.chkEnableSuspendPointGBC = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureGBC = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageGBC = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewGBC = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenGBC = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutGBC = new System.Windows.Forms.Button();
			this.panelScreenSizeGBC = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionGBC = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionGBC = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionGBC = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionGBC = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeGBC = new System.Windows.Forms.Label();
			this.lblCustomHeightGBC = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightGBC = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthGBC = new System.Windows.Forms.TextBox();
			this.lblCustomWidthGBC = new System.Windows.Forms.Label();
			this.lblDefaultInjectionMethodGBC = new System.Windows.Forms.Label();
			this.comboInjectionMethodGBC = new System.Windows.Forms.ComboBox();
			this.groupDefaultBannerSettingsGBC = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessGBC = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessGBC = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessGBC = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2GBC = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2GBC = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2GBC = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1GBC = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1GBC = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1GBC = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleGBC = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleGBC = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitGBC = new System.Windows.Forms.Label();
			this.panelBannerFitGBC = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthGBC = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightGBC = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorGBC = new System.Windows.Forms.Label();
			this.picDefaultBannerColorGBC = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsGBC = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleGBC = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleGBC = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitGBC = new System.Windows.Forms.Label();
			this.panelIconFitGBC = new System.Windows.Forms.Panel();
			this.radFitIconByWidthGBC = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightGBC = new System.Windows.Forms.RadioButton();
			this.tabGBA = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsGBA = new System.Windows.Forms.GroupBox();
			this.panelDefaultSleepAndResetPatchGBA = new System.Windows.Forms.Panel();
			this.panelSleepPatchButtonCombo = new System.Windows.Forms.Panel();
			this.chkSleepButtonR = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonL = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonDown = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonUp = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonLeft = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonRight = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonStart = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonSelect = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonB = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonL = new System.Windows.Forms.CheckBox();
			this.lblWakeUpButtonCombo = new System.Windows.Forms.Label();
			this.chkWakeUpButtonR = new System.Windows.Forms.CheckBox();
			this.lblSleepButtonCombo = new System.Windows.Forms.Label();
			this.chkWakeUpButtonDown = new System.Windows.Forms.CheckBox();
			this.chkSleepButtonA = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonUp = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonLeft = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonRight = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonStart = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonSelect = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonB = new System.Windows.Forms.CheckBox();
			this.chkWakeUpButtonA = new System.Windows.Forms.CheckBox();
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
			this.chkApplySleepPatch = new System.Windows.Forms.CheckBox();
			this.chkApplyRebootPatch = new System.Windows.Forms.CheckBox();
			this.comboDefaultColorConfigGBA = new System.Windows.Forms.ComboBox();
			this.trkDefaultGhostingGBA = new System.Windows.Forms.TrackBar();
			this.lblActualGhostingGBA = new System.Windows.Forms.Label();
			this.lblDefaultColorConfigGBA = new System.Windows.Forms.Label();
			this.btnChangeDefaultCoreOptionsGBA = new System.Windows.Forms.Button();
			this.chkEnableBilinearFilterGBA = new System.Windows.Forms.CheckBox();
			this.picBottomScreenPreviewGBA = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenGBA = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutGBA = new System.Windows.Forms.Button();
			this.panelScreenSizeGBA = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionGBA = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionGBA = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionGBA = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionGBA = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeGBA = new System.Windows.Forms.Label();
			this.lblCustomHeightGBA = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightGBA = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthGBA = new System.Windows.Forms.TextBox();
			this.lblCustomWidthGBA = new System.Windows.Forms.Label();
			this.lblDefaultInjectionMethodGBA = new System.Windows.Forms.Label();
			this.comboInjectionMethodGBA = new System.Windows.Forms.ComboBox();
			this.chkEnableSuspendPointGBA = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureGBA = new System.Windows.Forms.CheckBox();
			this.lblDefaultGhostingGBA = new System.Windows.Forms.Label();
			this.lblDefaultBottomScreenImageGBA = new System.Windows.Forms.Label();
			this.groupDefaultBannerSettingsGBA = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessGBA = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessGBA = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessGBA = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2GBA = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2GBA = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2GBA = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1GBA = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1GBA = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1GBA = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleGBA = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleGBA = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitGBA = new System.Windows.Forms.Label();
			this.panelBannerFitGBA = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthGBA = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightGBA = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorGBA = new System.Windows.Forms.Label();
			this.picDefaultBannerColorGBA = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsGBA = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleGBA = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleGBA = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitGBA = new System.Windows.Forms.Label();
			this.panelIconFitGBA = new System.Windows.Forms.Panel();
			this.radFitIconByWidthGBA = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightGBA = new System.Windows.Forms.RadioButton();
			this.tabGEN = new System.Windows.Forms.TabPage();
			this.groupDefaultContentOptionsGEN = new System.Windows.Forms.GroupBox();
			this.btnChangeDefaultCoreOptionsGEN = new System.Windows.Forms.Button();
			this.chkEnableBilinearFilterGEN = new System.Windows.Forms.CheckBox();
			this.lblDefaultBottomScreenImageGEN = new System.Windows.Forms.Label();
			this.picBottomScreenPreviewGEN = new System.Windows.Forms.PictureBox();
			this.comboBottomScreenGEN = new System.Windows.Forms.ComboBox();
			this.btnChangeDefaultButtonsLayoutGEN = new System.Windows.Forms.Button();
			this.panelScreenSizeGEN = new System.Windows.Forms.Panel();
			this.radPixelPerfectResolutionGEN = new System.Windows.Forms.RadioButton();
			this.radCustomResolutionGEN = new System.Windows.Forms.RadioButton();
			this.radRecommendedResolutionGEN = new System.Windows.Forms.RadioButton();
			this.radFullScreenResolutionGEN = new System.Windows.Forms.RadioButton();
			this.lblDefaultScreenSizeGEN = new System.Windows.Forms.Label();
			this.lblCustomHeightGEN = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeightGEN = new System.Windows.Forms.TextBox();
			this.txtCustomResolutionWidthGEN = new System.Windows.Forms.TextBox();
			this.lblCustomWidthGEN = new System.Windows.Forms.Label();
			this.lblDefaultInjectionMethodGEN = new System.Windows.Forms.Label();
			this.comboInjectionMethodGEN = new System.Windows.Forms.ComboBox();
			this.chkEnableSuspendPointGEN = new System.Windows.Forms.CheckBox();
			this.chkEnableRewindFeatureGEN = new System.Windows.Forms.CheckBox();
			this.groupDefaultBannerSettingsGEN = new System.Windows.Forms.GroupBox();
			this.trkBannerTextBrightnessGEN = new System.Windows.Forms.TrackBar();
			this.lblActualTextBrightnessGEN = new System.Windows.Forms.Label();
			this.lblDefaultBannerTextBrightnessGEN = new System.Windows.Forms.Label();
			this.lblCurrentDefaultBannerFont2GEN = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont2GEN = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont2GEN = new System.Windows.Forms.Button();
			this.lblCurrentDefaultBannerFont1GEN = new System.Windows.Forms.Label();
			this.lblDefaultBannerFont1GEN = new System.Windows.Forms.Label();
			this.btnChangeDefaultBannerFont1GEN = new System.Windows.Forms.Button();
			this.lblDefaultBannerFrameStyleGEN = new System.Windows.Forms.Label();
			this.comboDefaultBannerFrameStyleGEN = new System.Windows.Forms.ComboBox();
			this.lblDefaultBannerFitGEN = new System.Windows.Forms.Label();
			this.panelBannerFitGEN = new System.Windows.Forms.Panel();
			this.radFitBannerByWidthGEN = new System.Windows.Forms.RadioButton();
			this.radFitBannerByHeightGEN = new System.Windows.Forms.RadioButton();
			this.lblDefaultBannerColorGEN = new System.Windows.Forms.Label();
			this.picDefaultBannerColorGEN = new New_Super_Ultimate_Injector_for_3DS.DisabledAblePictureBox();
			this.groupDefaultIconSettingsGEN = new System.Windows.Forms.GroupBox();
			this.lblDefaultIconFrameStyleGEN = new System.Windows.Forms.Label();
			this.comboDefaultIconFrameStyleGEN = new System.Windows.Forms.ComboBox();
			this.lblDefaultIconFitGEN = new System.Windows.Forms.Label();
			this.panelIconFitGEN = new System.Windows.Forms.Panel();
			this.radFitIconByWidthGEN = new System.Windows.Forms.RadioButton();
			this.radFitIconByHeightGEN = new System.Windows.Forms.RadioButton();
			((System.ComponentModel.ISupportInitialize)this.picFind3DSIP).BeginInit();
			this.tabSettings.SuspendLayout();
			this.tabMisc.SuspendLayout();
			this.tabBios.SuspendLayout();
			this.tabNES.SuspendLayout();
			this.groupDefaultContentOptionsNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewNES).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewNES).BeginInit();
			this.panelScreenSizeNES.SuspendLayout();
			this.groupDefaultBannerSettingsNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessNES).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorNES).BeginInit();
			this.panelBannerFitNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorNES).BeginInit();
			this.groupDefaultIconSettingsNES.SuspendLayout();
			this.panelIconFitNES.SuspendLayout();
			this.tabFDS.SuspendLayout();
			this.groupDefaultContentOptionsFDS.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewFDS).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewFDS).BeginInit();
			this.panelScreenSizeFDS.SuspendLayout();
			this.groupDefaultBannerSettingsFDS.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessFDS).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorFDS).BeginInit();
			this.panelBannerFitFDS.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorFDS).BeginInit();
			this.groupDefaultIconSettingsFDS.SuspendLayout();
			this.panelIconFitFDS.SuspendLayout();
			this.tabSNES.SuspendLayout();
			this.groupDefaultContentOptionsSNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkDefaultVolumeSNES).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewSNES).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewSNES).BeginInit();
			this.panelScreenSizeSNES.SuspendLayout();
			this.groupDefaultBannerSettingsSNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessSNES).BeginInit();
			this.panelBannerFitSNES.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorSNES).BeginInit();
			this.groupDefaultIconSettingsSNES.SuspendLayout();
			this.panelIconFitSNES.SuspendLayout();
			this.tabGB.SuspendLayout();
			this.groupDefaultContentOptionsGB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewGB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGB).BeginInit();
			this.panelScreenSizeGB.SuspendLayout();
			this.panelDefaultColorizationModesGB.SuspendLayout();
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
			this.groupDefaultBannerSettingsGB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorGB).BeginInit();
			this.panelBannerFitGB.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGB).BeginInit();
			this.groupDefaultIconSettingsGB.SuspendLayout();
			this.panelIconFitGB.SuspendLayout();
			this.tabGBC.SuspendLayout();
			this.groupDefaultContentOptionsGBC.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewGBC).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGBC).BeginInit();
			this.panelScreenSizeGBC.SuspendLayout();
			this.groupDefaultBannerSettingsGBC.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGBC).BeginInit();
			this.panelBannerFitGBC.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGBC).BeginInit();
			this.groupDefaultIconSettingsGBC.SuspendLayout();
			this.panelIconFitGBC.SuspendLayout();
			this.tabGBA.SuspendLayout();
			this.groupDefaultContentOptionsGBA.SuspendLayout();
			this.panelDefaultSleepAndResetPatchGBA.SuspendLayout();
			this.panelSleepPatchButtonCombo.SuspendLayout();
			this.panelRebootPatchButtonCombo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkDefaultGhostingGBA).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGBA).BeginInit();
			this.panelScreenSizeGBA.SuspendLayout();
			this.groupDefaultBannerSettingsGBA.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGBA).BeginInit();
			this.panelBannerFitGBA.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGBA).BeginInit();
			this.groupDefaultIconSettingsGBA.SuspendLayout();
			this.panelIconFitGBA.SuspendLayout();
			this.tabGEN.SuspendLayout();
			this.groupDefaultContentOptionsGEN.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGEN).BeginInit();
			this.panelScreenSizeGEN.SuspendLayout();
			this.groupDefaultBannerSettingsGEN.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGEN).BeginInit();
			this.panelBannerFitGEN.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGEN).BeginInit();
			this.groupDefaultIconSettingsGEN.SuspendLayout();
			this.panelIconFitGEN.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.btnSave, "btnSave");
			this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnSave.Name = "btnSave";
			this.btnSave.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txt3DSIP, "txt3DSIP");
			this.txt3DSIP.Name = "txt3DSIP";
			this.txt3DSIP.TextChanged += new System.EventHandler(txt3DSIP_TextChanged);
			this.lbl3DSIP.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lbl3DSIP, "lbl3DSIP");
			this.lbl3DSIP.Name = "lbl3DSIP";
			this.picFind3DSIP.Cursor = System.Windows.Forms.Cursors.Hand;
			this.picFind3DSIP.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.find_ip_image;
			componentResourceManager.ApplyResources(this.picFind3DSIP, "picFind3DSIP");
			this.picFind3DSIP.Name = "picFind3DSIP";
			this.picFind3DSIP.TabStop = false;
			this.picFind3DSIP.Click += new System.EventHandler(picFind3DSIP_Click);
			this.chkShowTooltips.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkShowTooltips, "chkShowTooltips");
			this.chkShowTooltips.Name = "chkShowTooltips";
			this.chkShowTooltips.UseVisualStyleBackColor = false;
			this.chkShowTooltips.CheckedChanged += new System.EventHandler(chkShowTooltips_CheckedChanged);
			this.chkAutoUpdateDatabases.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkAutoUpdateDatabases, "chkAutoUpdateDatabases");
			this.chkAutoUpdateDatabases.Name = "chkAutoUpdateDatabases";
			this.chkAutoUpdateDatabases.UseVisualStyleBackColor = false;
			this.chkAutoUpdateDatabases.CheckedChanged += new System.EventHandler(chkAutoUpdateDatabases_CheckedChanged);
			componentResourceManager.ApplyResources(this.tabSettings, "tabSettings");
			this.tabSettings.Controls.Add(this.tabMisc);
			this.tabSettings.Controls.Add(this.tabBios);
			this.tabSettings.Controls.Add(this.tabNES);
			this.tabSettings.Controls.Add(this.tabFDS);
			this.tabSettings.Controls.Add(this.tabSNES);
			this.tabSettings.Controls.Add(this.tabGB);
			this.tabSettings.Controls.Add(this.tabGBC);
			this.tabSettings.Controls.Add(this.tabGBA);
			this.tabSettings.Controls.Add(this.tabGEN);
			this.tabSettings.Multiline = true;
			this.tabSettings.Name = "tabSettings";
			this.tabSettings.SelectedIndex = 0;
			this.tabMisc.Controls.Add(this.chkShowDialog);
			this.tabMisc.Controls.Add(this.chkInstallCIAToIP);
			this.tabMisc.Controls.Add(this.lblWhenExportingCIA);
			this.tabMisc.Controls.Add(this.chkMakeSound);
			this.tabMisc.Controls.Add(this.chkOpenCIAFolder);
			this.tabMisc.Controls.Add(this.lblLanguage);
			this.tabMisc.Controls.Add(this.picFind3DSIP);
			this.tabMisc.Controls.Add(this.chkAutoUpdateDatabases);
			this.tabMisc.Controls.Add(this.lbl3DSIP);
			this.tabMisc.Controls.Add(this.comboLanguages);
			this.tabMisc.Controls.Add(this.txt3DSIP);
			this.tabMisc.Controls.Add(this.chkShowTooltips);
			componentResourceManager.ApplyResources(this.tabMisc, "tabMisc");
			this.tabMisc.Name = "tabMisc";
			this.tabMisc.UseVisualStyleBackColor = true;
			this.chkShowDialog.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkShowDialog, "chkShowDialog");
			this.chkShowDialog.Name = "chkShowDialog";
			this.chkShowDialog.UseVisualStyleBackColor = false;
			this.chkShowDialog.CheckedChanged += new System.EventHandler(chkShowDialog_CheckedChanged);
			this.chkInstallCIAToIP.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkInstallCIAToIP, "chkInstallCIAToIP");
			this.chkInstallCIAToIP.Name = "chkInstallCIAToIP";
			this.chkInstallCIAToIP.UseVisualStyleBackColor = false;
			this.chkInstallCIAToIP.CheckedChanged += new System.EventHandler(chkInstallCIAToIP_CheckedChanged);
			this.lblWhenExportingCIA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblWhenExportingCIA, "lblWhenExportingCIA");
			this.lblWhenExportingCIA.Name = "lblWhenExportingCIA";
			this.chkMakeSound.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkMakeSound, "chkMakeSound");
			this.chkMakeSound.Name = "chkMakeSound";
			this.chkMakeSound.UseVisualStyleBackColor = false;
			this.chkMakeSound.CheckedChanged += new System.EventHandler(chkMakeSound_CheckedChanged);
			this.chkOpenCIAFolder.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkOpenCIAFolder, "chkOpenCIAFolder");
			this.chkOpenCIAFolder.Name = "chkOpenCIAFolder";
			this.chkOpenCIAFolder.UseVisualStyleBackColor = false;
			this.chkOpenCIAFolder.CheckedChanged += new System.EventHandler(chkOpenCIAFolder_CheckedChanged);
			this.lblLanguage.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblLanguage, "lblLanguage");
			this.lblLanguage.Name = "lblLanguage";
			this.lblLanguage.UseMnemonic = false;
			this.comboLanguages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboLanguages.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboLanguages, "comboLanguages");
			this.comboLanguages.Name = "comboLanguages";
			this.comboLanguages.SelectedIndexChanged += new System.EventHandler(comboLanguages_SelectedIndexChanged);
			this.tabBios.Controls.Add(this.btnLoadFDSBios);
			this.tabBios.Controls.Add(this.txtFDSBios);
			this.tabBios.Controls.Add(this.lblFDSBios);
			this.tabBios.Controls.Add(this.btnLoadGBABios);
			this.tabBios.Controls.Add(this.txtGBABios);
			this.tabBios.Controls.Add(this.lblGBABios);
			componentResourceManager.ApplyResources(this.tabBios, "tabBios");
			this.tabBios.Name = "tabBios";
			this.tabBios.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.btnLoadFDSBios, "btnLoadFDSBios");
			this.btnLoadFDSBios.Name = "btnLoadFDSBios";
			this.btnLoadFDSBios.UseMnemonic = false;
			this.btnLoadFDSBios.Click += new System.EventHandler(btnLoadFDSBios_Click);
			componentResourceManager.ApplyResources(this.txtFDSBios, "txtFDSBios");
			this.txtFDSBios.Name = "txtFDSBios";
			this.lblFDSBios.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblFDSBios, "lblFDSBios");
			this.lblFDSBios.Name = "lblFDSBios";
			this.lblFDSBios.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnLoadGBABios, "btnLoadGBABios");
			this.btnLoadGBABios.Name = "btnLoadGBABios";
			this.btnLoadGBABios.UseMnemonic = false;
			this.btnLoadGBABios.Click += new System.EventHandler(btnLoadGBABios_Click);
			componentResourceManager.ApplyResources(this.txtGBABios, "txtGBABios");
			this.txtGBABios.Name = "txtGBABios";
			this.lblGBABios.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGBABios, "lblGBABios");
			this.lblGBABios.Name = "lblGBABios";
			this.lblGBABios.UseMnemonic = false;
			this.tabNES.Controls.Add(this.groupDefaultContentOptionsNES);
			this.tabNES.Controls.Add(this.groupDefaultBannerSettingsNES);
			this.tabNES.Controls.Add(this.groupDefaultIconSettingsNES);
			componentResourceManager.ApplyResources(this.tabNES, "tabNES");
			this.tabNES.Name = "tabNES";
			this.tabNES.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkStretchToFillNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.btnCustomizeOverscanCropNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkCropOverscanNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.picBorderPreviewNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.comboBorderImageNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblDefaultBorderImageNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.btnChangeDefaultCoreOptionsNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkDisableDarkFilterNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkEnableBilinearFilterNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkEnableSuspendPointNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkEnableRewindFeatureNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblDefaultBottomScreenImageNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.picBottomScreenPreviewNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.comboBottomScreenNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.btnChangeDefaultButtonsLayoutNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.panelScreenSizeNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblDefaultScreenSizeNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblCustomHeightNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.txtCustomResolutionHeightNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.txtCustomResolutionWidthNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblCustomWidthNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.chkEnableDownloadPlayNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.lblDefaultInjectionMethodNES);
			this.groupDefaultContentOptionsNES.Controls.Add(this.comboInjectionMethodNES);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsNES, "groupDefaultContentOptionsNES");
			this.groupDefaultContentOptionsNES.Name = "groupDefaultContentOptionsNES";
			this.groupDefaultContentOptionsNES.TabStop = false;
			this.chkStretchToFillNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkStretchToFillNES, "chkStretchToFillNES");
			this.chkStretchToFillNES.Name = "chkStretchToFillNES";
			this.chkStretchToFillNES.UseMnemonic = false;
			this.chkStretchToFillNES.UseVisualStyleBackColor = false;
			this.chkStretchToFillNES.CheckedChanged += new System.EventHandler(chkStretchToFillNES_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnCustomizeOverscanCropNES, "btnCustomizeOverscanCropNES");
			this.btnCustomizeOverscanCropNES.Name = "btnCustomizeOverscanCropNES";
			this.btnCustomizeOverscanCropNES.UseMnemonic = false;
			this.btnCustomizeOverscanCropNES.UseVisualStyleBackColor = true;
			this.btnCustomizeOverscanCropNES.Click += new System.EventHandler(btnCustomizeOverscanCropNES_Click);
			this.chkCropOverscanNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkCropOverscanNES, "chkCropOverscanNES");
			this.chkCropOverscanNES.Name = "chkCropOverscanNES";
			this.chkCropOverscanNES.UseMnemonic = false;
			this.chkCropOverscanNES.UseVisualStyleBackColor = false;
			this.chkCropOverscanNES.CheckedChanged += new System.EventHandler(chkCropOverscanNES_CheckedChanged);
			this.picBorderPreviewNES.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreviewNES, "picBorderPreviewNES");
			this.picBorderPreviewNES.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picBorderPreviewNES.Name = "picBorderPreviewNES";
			this.picBorderPreviewNES.TabStop = false;
			this.comboBorderImageNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImageNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImageNES, "comboBorderImageNES");
			this.comboBorderImageNES.Name = "comboBorderImageNES";
			this.comboBorderImageNES.SelectedIndexChanged += new System.EventHandler(comboBorderImageNES_SelectedIndexChanged);
			this.lblDefaultBorderImageNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBorderImageNES, "lblDefaultBorderImageNES");
			this.lblDefaultBorderImageNES.Name = "lblDefaultBorderImageNES";
			this.lblDefaultBorderImageNES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsNES, "btnChangeDefaultCoreOptionsNES");
			this.btnChangeDefaultCoreOptionsNES.Name = "btnChangeDefaultCoreOptionsNES";
			this.btnChangeDefaultCoreOptionsNES.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsNES.Click += new System.EventHandler(btnChangeDefaultCoreOptionsNES_Click);
			this.chkDisableDarkFilterNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisableDarkFilterNES, "chkDisableDarkFilterNES");
			this.chkDisableDarkFilterNES.Name = "chkDisableDarkFilterNES";
			this.chkDisableDarkFilterNES.UseMnemonic = false;
			this.chkDisableDarkFilterNES.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilterNES.CheckedChanged += new System.EventHandler(chkDisableDarkFilterNES_CheckedChanged);
			this.chkEnableBilinearFilterNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterNES, "chkEnableBilinearFilterNES");
			this.chkEnableBilinearFilterNES.Name = "chkEnableBilinearFilterNES";
			this.chkEnableBilinearFilterNES.UseMnemonic = false;
			this.chkEnableBilinearFilterNES.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterNES.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterNES_CheckedChanged);
			this.chkEnableSuspendPointNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointNES, "chkEnableSuspendPointNES");
			this.chkEnableSuspendPointNES.Name = "chkEnableSuspendPointNES";
			this.chkEnableSuspendPointNES.UseMnemonic = false;
			this.chkEnableSuspendPointNES.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointNES.CheckedChanged += new System.EventHandler(chkEnableSuspendPointNES_CheckedChanged);
			this.chkEnableRewindFeatureNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureNES, "chkEnableRewindFeatureNES");
			this.chkEnableRewindFeatureNES.Name = "chkEnableRewindFeatureNES";
			this.chkEnableRewindFeatureNES.UseMnemonic = false;
			this.chkEnableRewindFeatureNES.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureNES.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureNES_CheckedChanged);
			this.lblDefaultBottomScreenImageNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageNES, "lblDefaultBottomScreenImageNES");
			this.lblDefaultBottomScreenImageNES.Name = "lblDefaultBottomScreenImageNES";
			this.lblDefaultBottomScreenImageNES.UseMnemonic = false;
			this.picBottomScreenPreviewNES.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewNES, "picBottomScreenPreviewNES");
			this.picBottomScreenPreviewNES.Name = "picBottomScreenPreviewNES";
			this.picBottomScreenPreviewNES.TabStop = false;
			this.comboBottomScreenNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenNES, "comboBottomScreenNES");
			this.comboBottomScreenNES.Name = "comboBottomScreenNES";
			this.comboBottomScreenNES.SelectedIndexChanged += new System.EventHandler(comboBottomScreenNES_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutNES, "btnChangeDefaultButtonsLayoutNES");
			this.btnChangeDefaultButtonsLayoutNES.Name = "btnChangeDefaultButtonsLayoutNES";
			this.btnChangeDefaultButtonsLayoutNES.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutNES.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutNES_Click);
			this.panelScreenSizeNES.BackColor = System.Drawing.Color.Transparent;
			this.panelScreenSizeNES.Controls.Add(this.radPixelPerfectResolutionNES);
			this.panelScreenSizeNES.Controls.Add(this.radCustomResolutionNES);
			this.panelScreenSizeNES.Controls.Add(this.radRecommendedResolutionNES);
			this.panelScreenSizeNES.Controls.Add(this.radFullScreenResolutionNES);
			componentResourceManager.ApplyResources(this.panelScreenSizeNES, "panelScreenSizeNES");
			this.panelScreenSizeNES.Name = "panelScreenSizeNES";
			this.radPixelPerfectResolutionNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionNES, "radPixelPerfectResolutionNES");
			this.radPixelPerfectResolutionNES.Name = "radPixelPerfectResolutionNES";
			this.radPixelPerfectResolutionNES.UseMnemonic = false;
			this.radPixelPerfectResolutionNES.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionNES.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionNES_CheckedChanged);
			this.radCustomResolutionNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionNES, "radCustomResolutionNES");
			this.radCustomResolutionNES.Name = "radCustomResolutionNES";
			this.radCustomResolutionNES.UseMnemonic = false;
			this.radCustomResolutionNES.UseVisualStyleBackColor = false;
			this.radCustomResolutionNES.CheckedChanged += new System.EventHandler(radCustomResolutionNES_CheckedChanged);
			this.radRecommendedResolutionNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionNES, "radRecommendedResolutionNES");
			this.radRecommendedResolutionNES.Name = "radRecommendedResolutionNES";
			this.radRecommendedResolutionNES.UseMnemonic = false;
			this.radRecommendedResolutionNES.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionNES.CheckedChanged += new System.EventHandler(radRecommendedResolutionNES_CheckedChanged);
			this.radFullScreenResolutionNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionNES, "radFullScreenResolutionNES");
			this.radFullScreenResolutionNES.Name = "radFullScreenResolutionNES";
			this.radFullScreenResolutionNES.UseMnemonic = false;
			this.radFullScreenResolutionNES.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionNES.CheckedChanged += new System.EventHandler(radFullScreenResolutionNES_CheckedChanged);
			this.lblDefaultScreenSizeNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeNES, "lblDefaultScreenSizeNES");
			this.lblDefaultScreenSizeNES.Name = "lblDefaultScreenSizeNES";
			this.lblDefaultScreenSizeNES.UseMnemonic = false;
			this.lblCustomHeightNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightNES, "lblCustomHeightNES");
			this.lblCustomHeightNES.Name = "lblCustomHeightNES";
			this.lblCustomHeightNES.UseMnemonic = false;
			this.txtCustomResolutionHeightNES.BackColor = System.Drawing.SystemColors.Window;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightNES, "txtCustomResolutionHeightNES");
			this.txtCustomResolutionHeightNES.Name = "txtCustomResolutionHeightNES";
			this.txtCustomResolutionHeightNES.TextChanged += new System.EventHandler(txtCustomResolutionHeightNES_TextChanged);
			this.txtCustomResolutionWidthNES.BackColor = System.Drawing.SystemColors.Window;
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthNES, "txtCustomResolutionWidthNES");
			this.txtCustomResolutionWidthNES.Name = "txtCustomResolutionWidthNES";
			this.txtCustomResolutionWidthNES.TextChanged += new System.EventHandler(txtCustomResolutionWidthNES_TextChanged);
			this.lblCustomWidthNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthNES, "lblCustomWidthNES");
			this.lblCustomWidthNES.Name = "lblCustomWidthNES";
			this.lblCustomWidthNES.UseMnemonic = false;
			this.chkEnableDownloadPlayNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableDownloadPlayNES, "chkEnableDownloadPlayNES");
			this.chkEnableDownloadPlayNES.Name = "chkEnableDownloadPlayNES";
			this.chkEnableDownloadPlayNES.UseMnemonic = false;
			this.chkEnableDownloadPlayNES.UseVisualStyleBackColor = false;
			this.chkEnableDownloadPlayNES.CheckedChanged += new System.EventHandler(chkEnableDownloadPlayNES_CheckedChanged);
			this.lblDefaultInjectionMethodNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodNES, "lblDefaultInjectionMethodNES");
			this.lblDefaultInjectionMethodNES.Name = "lblDefaultInjectionMethodNES";
			this.lblDefaultInjectionMethodNES.UseMnemonic = false;
			this.comboInjectionMethodNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodNES, "comboInjectionMethodNES");
			this.comboInjectionMethodNES.Name = "comboInjectionMethodNES";
			this.comboInjectionMethodNES.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodNES_SelectedIndexChanged);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.trkBannerTextBrightnessNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblActualTextBrightnessNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerTextBrightnessNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblCurrentDefaultBannerFont2NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerFont2NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.btnChangeDefaultBannerFont2NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblCurrentDefaultBannerFont1NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerFont1NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.btnChangeDefaultBannerFont1NES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerFrameStyleNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.comboDefaultBannerFrameStyleNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerFitNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultCartColorNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.picDefaultCartColorNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.panelBannerFitNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.lblDefaultBannerColorNES);
			this.groupDefaultBannerSettingsNES.Controls.Add(this.picDefaultBannerColorNES);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsNES, "groupDefaultBannerSettingsNES");
			this.groupDefaultBannerSettingsNES.Name = "groupDefaultBannerSettingsNES";
			this.groupDefaultBannerSettingsNES.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessNES, "trkBannerTextBrightnessNES");
			this.trkBannerTextBrightnessNES.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessNES.LargeChange = 1;
			this.trkBannerTextBrightnessNES.Maximum = 255;
			this.trkBannerTextBrightnessNES.Name = "trkBannerTextBrightnessNES";
			this.trkBannerTextBrightnessNES.ValueChanged += new System.EventHandler(trkBannerTextBrightnessNES_ValueChanged);
			this.lblActualTextBrightnessNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessNES, "lblActualTextBrightnessNES");
			this.lblActualTextBrightnessNES.Name = "lblActualTextBrightnessNES";
			this.lblDefaultBannerTextBrightnessNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessNES, "lblDefaultBannerTextBrightnessNES");
			this.lblDefaultBannerTextBrightnessNES.Name = "lblDefaultBannerTextBrightnessNES";
			this.lblDefaultBannerTextBrightnessNES.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2NES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2NES, "lblCurrentDefaultBannerFont2NES");
			this.lblCurrentDefaultBannerFont2NES.Name = "lblCurrentDefaultBannerFont2NES";
			this.lblCurrentDefaultBannerFont2NES.UseMnemonic = false;
			this.lblDefaultBannerFont2NES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2NES, "lblDefaultBannerFont2NES");
			this.lblDefaultBannerFont2NES.Name = "lblDefaultBannerFont2NES";
			this.lblDefaultBannerFont2NES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2NES, "btnChangeDefaultBannerFont2NES");
			this.btnChangeDefaultBannerFont2NES.Name = "btnChangeDefaultBannerFont2NES";
			this.btnChangeDefaultBannerFont2NES.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2NES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2NES.Click += new System.EventHandler(btnChangeDefaultBannerFont2NES_Click);
			this.lblCurrentDefaultBannerFont1NES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1NES, "lblCurrentDefaultBannerFont1NES");
			this.lblCurrentDefaultBannerFont1NES.Name = "lblCurrentDefaultBannerFont1NES";
			this.lblCurrentDefaultBannerFont1NES.UseMnemonic = false;
			this.lblDefaultBannerFont1NES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1NES, "lblDefaultBannerFont1NES");
			this.lblDefaultBannerFont1NES.Name = "lblDefaultBannerFont1NES";
			this.lblDefaultBannerFont1NES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1NES, "btnChangeDefaultBannerFont1NES");
			this.btnChangeDefaultBannerFont1NES.Name = "btnChangeDefaultBannerFont1NES";
			this.btnChangeDefaultBannerFont1NES.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1NES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1NES.Click += new System.EventHandler(btnChangeDefaultBannerFont1NES_Click);
			this.lblDefaultBannerFrameStyleNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleNES, "lblDefaultBannerFrameStyleNES");
			this.lblDefaultBannerFrameStyleNES.Name = "lblDefaultBannerFrameStyleNES";
			this.lblDefaultBannerFrameStyleNES.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleNES, "comboDefaultBannerFrameStyleNES");
			this.comboDefaultBannerFrameStyleNES.Name = "comboDefaultBannerFrameStyleNES";
			this.comboDefaultBannerFrameStyleNES.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleNES_SelectedIndexChanged);
			this.lblDefaultBannerFitNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitNES, "lblDefaultBannerFitNES");
			this.lblDefaultBannerFitNES.Name = "lblDefaultBannerFitNES";
			this.lblDefaultBannerFitNES.UseMnemonic = false;
			this.lblDefaultCartColorNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultCartColorNES, "lblDefaultCartColorNES");
			this.lblDefaultCartColorNES.Name = "lblDefaultCartColorNES";
			this.lblDefaultCartColorNES.UseMnemonic = false;
			this.picDefaultCartColorNES.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultCartColorNES.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultCartColorNES, "picDefaultCartColorNES");
			this.picDefaultCartColorNES.Name = "picDefaultCartColorNES";
			this.picDefaultCartColorNES.TabStop = false;
			this.picDefaultCartColorNES.Click += new System.EventHandler(picDefaultCartColorNES_Click);
			this.panelBannerFitNES.Controls.Add(this.radFitBannerByWidthNES);
			this.panelBannerFitNES.Controls.Add(this.radFitBannerByHeightNES);
			componentResourceManager.ApplyResources(this.panelBannerFitNES, "panelBannerFitNES");
			this.panelBannerFitNES.Name = "panelBannerFitNES";
			this.radFitBannerByWidthNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthNES, "radFitBannerByWidthNES");
			this.radFitBannerByWidthNES.Name = "radFitBannerByWidthNES";
			this.radFitBannerByWidthNES.UseMnemonic = false;
			this.radFitBannerByWidthNES.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthNES.CheckedChanged += new System.EventHandler(radFitBannerByWidthNES_CheckedChanged);
			this.radFitBannerByHeightNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightNES, "radFitBannerByHeightNES");
			this.radFitBannerByHeightNES.Name = "radFitBannerByHeightNES";
			this.radFitBannerByHeightNES.UseMnemonic = false;
			this.radFitBannerByHeightNES.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightNES.CheckedChanged += new System.EventHandler(radFitBannerByHeightNES_CheckedChanged);
			this.lblDefaultBannerColorNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorNES, "lblDefaultBannerColorNES");
			this.lblDefaultBannerColorNES.Name = "lblDefaultBannerColorNES";
			this.lblDefaultBannerColorNES.UseMnemonic = false;
			this.picDefaultBannerColorNES.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorNES.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorNES, "picDefaultBannerColorNES");
			this.picDefaultBannerColorNES.Name = "picDefaultBannerColorNES";
			this.picDefaultBannerColorNES.TabStop = false;
			this.picDefaultBannerColorNES.Click += new System.EventHandler(picDefaultBannerColorNES_Click);
			this.groupDefaultIconSettingsNES.Controls.Add(this.lblDefaultIconFrameStyleNES);
			this.groupDefaultIconSettingsNES.Controls.Add(this.comboDefaultIconFrameStyleNES);
			this.groupDefaultIconSettingsNES.Controls.Add(this.lblDefaultIconFitNES);
			this.groupDefaultIconSettingsNES.Controls.Add(this.panelIconFitNES);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsNES, "groupDefaultIconSettingsNES");
			this.groupDefaultIconSettingsNES.Name = "groupDefaultIconSettingsNES";
			this.groupDefaultIconSettingsNES.TabStop = false;
			this.lblDefaultIconFrameStyleNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleNES, "lblDefaultIconFrameStyleNES");
			this.lblDefaultIconFrameStyleNES.Name = "lblDefaultIconFrameStyleNES";
			this.lblDefaultIconFrameStyleNES.UseMnemonic = false;
			this.comboDefaultIconFrameStyleNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleNES, "comboDefaultIconFrameStyleNES");
			this.comboDefaultIconFrameStyleNES.Name = "comboDefaultIconFrameStyleNES";
			this.comboDefaultIconFrameStyleNES.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleNES_SelectedIndexChanged);
			this.lblDefaultIconFitNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitNES, "lblDefaultIconFitNES");
			this.lblDefaultIconFitNES.Name = "lblDefaultIconFitNES";
			this.lblDefaultIconFitNES.UseMnemonic = false;
			this.panelIconFitNES.Controls.Add(this.radFitIconByWidthNES);
			this.panelIconFitNES.Controls.Add(this.radFitIconByHeightNES);
			componentResourceManager.ApplyResources(this.panelIconFitNES, "panelIconFitNES");
			this.panelIconFitNES.Name = "panelIconFitNES";
			this.radFitIconByWidthNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthNES, "radFitIconByWidthNES");
			this.radFitIconByWidthNES.Name = "radFitIconByWidthNES";
			this.radFitIconByWidthNES.UseMnemonic = false;
			this.radFitIconByWidthNES.UseVisualStyleBackColor = false;
			this.radFitIconByWidthNES.CheckedChanged += new System.EventHandler(radFitIconByWidthNES_CheckedChanged);
			this.radFitIconByHeightNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightNES, "radFitIconByHeightNES");
			this.radFitIconByHeightNES.Name = "radFitIconByHeightNES";
			this.radFitIconByHeightNES.UseMnemonic = false;
			this.radFitIconByHeightNES.UseVisualStyleBackColor = false;
			this.radFitIconByHeightNES.CheckedChanged += new System.EventHandler(radFitIconByHeightNES_CheckedChanged);
			this.tabFDS.Controls.Add(this.groupDefaultContentOptionsFDS);
			this.tabFDS.Controls.Add(this.groupDefaultBannerSettingsFDS);
			this.tabFDS.Controls.Add(this.groupDefaultIconSettingsFDS);
			componentResourceManager.ApplyResources(this.tabFDS, "tabFDS");
			this.tabFDS.Name = "tabFDS";
			this.tabFDS.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkStretchToFillFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.btnCustomizeOverscanCropFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkCropOverscanFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkEnableDownloadPlayFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.picBorderPreviewFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.comboBorderImageFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblDefaultBorderImageFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.btnChangeDefaultCoreOptionsFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkDisableDarkFilterFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkEnableBilinearFilterFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkEnableSuspendPointFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.chkEnableRewindFeatureFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblDefaultBottomScreenImageFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.picBottomScreenPreviewFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.comboBottomScreenFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.btnChangeDefaultButtonsLayoutFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.panelScreenSizeFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblDefaultScreenSizeFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblCustomHeightFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.txtCustomResolutionHeightFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.txtCustomResolutionWidthFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblCustomWidthFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.lblDefaultInjectionMethodFDS);
			this.groupDefaultContentOptionsFDS.Controls.Add(this.comboInjectionMethodFDS);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsFDS, "groupDefaultContentOptionsFDS");
			this.groupDefaultContentOptionsFDS.Name = "groupDefaultContentOptionsFDS";
			this.groupDefaultContentOptionsFDS.TabStop = false;
			this.chkStretchToFillFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkStretchToFillFDS, "chkStretchToFillFDS");
			this.chkStretchToFillFDS.Name = "chkStretchToFillFDS";
			this.chkStretchToFillFDS.UseMnemonic = false;
			this.chkStretchToFillFDS.UseVisualStyleBackColor = false;
			this.chkStretchToFillFDS.CheckedChanged += new System.EventHandler(chkStretchToFillFDS_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnCustomizeOverscanCropFDS, "btnCustomizeOverscanCropFDS");
			this.btnCustomizeOverscanCropFDS.Name = "btnCustomizeOverscanCropFDS";
			this.btnCustomizeOverscanCropFDS.UseMnemonic = false;
			this.btnCustomizeOverscanCropFDS.UseVisualStyleBackColor = true;
			this.btnCustomizeOverscanCropFDS.Click += new System.EventHandler(btnCustomizeOverscanCropFDS_Click);
			this.chkCropOverscanFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkCropOverscanFDS, "chkCropOverscanFDS");
			this.chkCropOverscanFDS.Name = "chkCropOverscanFDS";
			this.chkCropOverscanFDS.UseMnemonic = false;
			this.chkCropOverscanFDS.UseVisualStyleBackColor = false;
			this.chkCropOverscanFDS.CheckedChanged += new System.EventHandler(chkCropOverscanFDS_CheckedChanged);
			this.chkEnableDownloadPlayFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableDownloadPlayFDS, "chkEnableDownloadPlayFDS");
			this.chkEnableDownloadPlayFDS.Name = "chkEnableDownloadPlayFDS";
			this.chkEnableDownloadPlayFDS.UseMnemonic = false;
			this.chkEnableDownloadPlayFDS.UseVisualStyleBackColor = false;
			this.chkEnableDownloadPlayFDS.CheckedChanged += new System.EventHandler(chkEnableDownloadPlayFDS_CheckedChanged);
			this.picBorderPreviewFDS.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreviewFDS, "picBorderPreviewFDS");
			this.picBorderPreviewFDS.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picBorderPreviewFDS.Name = "picBorderPreviewFDS";
			this.picBorderPreviewFDS.TabStop = false;
			this.comboBorderImageFDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImageFDS.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImageFDS, "comboBorderImageFDS");
			this.comboBorderImageFDS.Name = "comboBorderImageFDS";
			this.comboBorderImageFDS.SelectedIndexChanged += new System.EventHandler(comboBorderImageFDS_SelectedIndexChanged);
			this.lblDefaultBorderImageFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBorderImageFDS, "lblDefaultBorderImageFDS");
			this.lblDefaultBorderImageFDS.Name = "lblDefaultBorderImageFDS";
			this.lblDefaultBorderImageFDS.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsFDS, "btnChangeDefaultCoreOptionsFDS");
			this.btnChangeDefaultCoreOptionsFDS.Name = "btnChangeDefaultCoreOptionsFDS";
			this.btnChangeDefaultCoreOptionsFDS.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsFDS.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsFDS.Click += new System.EventHandler(btnChangeDefaultCoreOptionsFDS_Click);
			this.chkDisableDarkFilterFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisableDarkFilterFDS, "chkDisableDarkFilterFDS");
			this.chkDisableDarkFilterFDS.Name = "chkDisableDarkFilterFDS";
			this.chkDisableDarkFilterFDS.UseMnemonic = false;
			this.chkDisableDarkFilterFDS.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilterFDS.CheckedChanged += new System.EventHandler(chkDisableDarkFilterFDS_CheckedChanged);
			this.chkEnableBilinearFilterFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterFDS, "chkEnableBilinearFilterFDS");
			this.chkEnableBilinearFilterFDS.Name = "chkEnableBilinearFilterFDS";
			this.chkEnableBilinearFilterFDS.UseMnemonic = false;
			this.chkEnableBilinearFilterFDS.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterFDS.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterFDS_CheckedChanged);
			this.chkEnableSuspendPointFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointFDS, "chkEnableSuspendPointFDS");
			this.chkEnableSuspendPointFDS.Name = "chkEnableSuspendPointFDS";
			this.chkEnableSuspendPointFDS.UseMnemonic = false;
			this.chkEnableSuspendPointFDS.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointFDS.CheckedChanged += new System.EventHandler(chkEnableSuspendPointFDS_CheckedChanged);
			this.chkEnableRewindFeatureFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureFDS, "chkEnableRewindFeatureFDS");
			this.chkEnableRewindFeatureFDS.Name = "chkEnableRewindFeatureFDS";
			this.chkEnableRewindFeatureFDS.UseMnemonic = false;
			this.chkEnableRewindFeatureFDS.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureFDS.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureFDS_CheckedChanged);
			this.lblDefaultBottomScreenImageFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageFDS, "lblDefaultBottomScreenImageFDS");
			this.lblDefaultBottomScreenImageFDS.Name = "lblDefaultBottomScreenImageFDS";
			this.lblDefaultBottomScreenImageFDS.UseMnemonic = false;
			this.picBottomScreenPreviewFDS.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewFDS, "picBottomScreenPreviewFDS");
			this.picBottomScreenPreviewFDS.Name = "picBottomScreenPreviewFDS";
			this.picBottomScreenPreviewFDS.TabStop = false;
			this.comboBottomScreenFDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenFDS.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenFDS, "comboBottomScreenFDS");
			this.comboBottomScreenFDS.Name = "comboBottomScreenFDS";
			this.comboBottomScreenFDS.SelectedIndexChanged += new System.EventHandler(comboBottomScreenFDS_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutFDS, "btnChangeDefaultButtonsLayoutFDS");
			this.btnChangeDefaultButtonsLayoutFDS.Name = "btnChangeDefaultButtonsLayoutFDS";
			this.btnChangeDefaultButtonsLayoutFDS.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutFDS.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutFDS.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutFDS_Click);
			this.panelScreenSizeFDS.Controls.Add(this.radPixelPerfectResolutionFDS);
			this.panelScreenSizeFDS.Controls.Add(this.radCustomResolutionFDS);
			this.panelScreenSizeFDS.Controls.Add(this.radRecommendedResolutionFDS);
			this.panelScreenSizeFDS.Controls.Add(this.radFullScreenResolutionFDS);
			componentResourceManager.ApplyResources(this.panelScreenSizeFDS, "panelScreenSizeFDS");
			this.panelScreenSizeFDS.Name = "panelScreenSizeFDS";
			this.radPixelPerfectResolutionFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionFDS, "radPixelPerfectResolutionFDS");
			this.radPixelPerfectResolutionFDS.Name = "radPixelPerfectResolutionFDS";
			this.radPixelPerfectResolutionFDS.UseMnemonic = false;
			this.radPixelPerfectResolutionFDS.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionFDS.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionFDS_CheckedChanged);
			this.radCustomResolutionFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionFDS, "radCustomResolutionFDS");
			this.radCustomResolutionFDS.Name = "radCustomResolutionFDS";
			this.radCustomResolutionFDS.UseMnemonic = false;
			this.radCustomResolutionFDS.UseVisualStyleBackColor = false;
			this.radCustomResolutionFDS.CheckedChanged += new System.EventHandler(radCustomResolutionFDS_CheckedChanged);
			this.radRecommendedResolutionFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionFDS, "radRecommendedResolutionFDS");
			this.radRecommendedResolutionFDS.Name = "radRecommendedResolutionFDS";
			this.radRecommendedResolutionFDS.UseMnemonic = false;
			this.radRecommendedResolutionFDS.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionFDS.CheckedChanged += new System.EventHandler(radRecommendedResolutionFDS_CheckedChanged);
			this.radFullScreenResolutionFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionFDS, "radFullScreenResolutionFDS");
			this.radFullScreenResolutionFDS.Name = "radFullScreenResolutionFDS";
			this.radFullScreenResolutionFDS.UseMnemonic = false;
			this.radFullScreenResolutionFDS.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionFDS.CheckedChanged += new System.EventHandler(radFullScreenResolutionFDS_CheckedChanged);
			this.lblDefaultScreenSizeFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeFDS, "lblDefaultScreenSizeFDS");
			this.lblDefaultScreenSizeFDS.Name = "lblDefaultScreenSizeFDS";
			this.lblDefaultScreenSizeFDS.UseMnemonic = false;
			this.lblCustomHeightFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightFDS, "lblCustomHeightFDS");
			this.lblCustomHeightFDS.Name = "lblCustomHeightFDS";
			this.lblCustomHeightFDS.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightFDS, "txtCustomResolutionHeightFDS");
			this.txtCustomResolutionHeightFDS.Name = "txtCustomResolutionHeightFDS";
			this.txtCustomResolutionHeightFDS.TextChanged += new System.EventHandler(txtCustomResolutionHeightFDS_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthFDS, "txtCustomResolutionWidthFDS");
			this.txtCustomResolutionWidthFDS.Name = "txtCustomResolutionWidthFDS";
			this.txtCustomResolutionWidthFDS.TextChanged += new System.EventHandler(txtCustomResolutionWidthFDS_TextChanged);
			this.lblCustomWidthFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthFDS, "lblCustomWidthFDS");
			this.lblCustomWidthFDS.Name = "lblCustomWidthFDS";
			this.lblCustomWidthFDS.UseMnemonic = false;
			this.lblDefaultInjectionMethodFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodFDS, "lblDefaultInjectionMethodFDS");
			this.lblDefaultInjectionMethodFDS.Name = "lblDefaultInjectionMethodFDS";
			this.lblDefaultInjectionMethodFDS.UseMnemonic = false;
			this.comboInjectionMethodFDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodFDS.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodFDS, "comboInjectionMethodFDS");
			this.comboInjectionMethodFDS.Name = "comboInjectionMethodFDS";
			this.comboInjectionMethodFDS.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodFDS_SelectedIndexChanged);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.trkBannerTextBrightnessFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblActualTextBrightnessFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerTextBrightnessFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblCurrentDefaultBannerFont2FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerFont2FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.btnChangeDefaultBannerFont2FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblCurrentDefaultBannerFont1FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerFont1FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.btnChangeDefaultBannerFont1FDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerFrameStyleFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.comboDefaultBannerFrameStyleFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerFitFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultCartColorFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.picDefaultCartColorFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.panelBannerFitFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.lblDefaultBannerColorFDS);
			this.groupDefaultBannerSettingsFDS.Controls.Add(this.picDefaultBannerColorFDS);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsFDS, "groupDefaultBannerSettingsFDS");
			this.groupDefaultBannerSettingsFDS.Name = "groupDefaultBannerSettingsFDS";
			this.groupDefaultBannerSettingsFDS.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessFDS, "trkBannerTextBrightnessFDS");
			this.trkBannerTextBrightnessFDS.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessFDS.LargeChange = 1;
			this.trkBannerTextBrightnessFDS.Maximum = 255;
			this.trkBannerTextBrightnessFDS.Name = "trkBannerTextBrightnessFDS";
			this.trkBannerTextBrightnessFDS.ValueChanged += new System.EventHandler(trkBannerTextBrightnessFDS_ValueChanged);
			this.lblActualTextBrightnessFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessFDS, "lblActualTextBrightnessFDS");
			this.lblActualTextBrightnessFDS.Name = "lblActualTextBrightnessFDS";
			this.lblDefaultBannerTextBrightnessFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessFDS, "lblDefaultBannerTextBrightnessFDS");
			this.lblDefaultBannerTextBrightnessFDS.Name = "lblDefaultBannerTextBrightnessFDS";
			this.lblDefaultBannerTextBrightnessFDS.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2FDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2FDS, "lblCurrentDefaultBannerFont2FDS");
			this.lblCurrentDefaultBannerFont2FDS.Name = "lblCurrentDefaultBannerFont2FDS";
			this.lblCurrentDefaultBannerFont2FDS.UseMnemonic = false;
			this.lblDefaultBannerFont2FDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2FDS, "lblDefaultBannerFont2FDS");
			this.lblDefaultBannerFont2FDS.Name = "lblDefaultBannerFont2FDS";
			this.lblDefaultBannerFont2FDS.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2FDS, "btnChangeDefaultBannerFont2FDS");
			this.btnChangeDefaultBannerFont2FDS.Name = "btnChangeDefaultBannerFont2FDS";
			this.btnChangeDefaultBannerFont2FDS.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2FDS.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2FDS.Click += new System.EventHandler(btnChangeDefaultBannerFont2FDS_Click);
			this.lblCurrentDefaultBannerFont1FDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1FDS, "lblCurrentDefaultBannerFont1FDS");
			this.lblCurrentDefaultBannerFont1FDS.Name = "lblCurrentDefaultBannerFont1FDS";
			this.lblCurrentDefaultBannerFont1FDS.UseMnemonic = false;
			this.lblDefaultBannerFont1FDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1FDS, "lblDefaultBannerFont1FDS");
			this.lblDefaultBannerFont1FDS.Name = "lblDefaultBannerFont1FDS";
			this.lblDefaultBannerFont1FDS.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1FDS, "btnChangeDefaultBannerFont1FDS");
			this.btnChangeDefaultBannerFont1FDS.Name = "btnChangeDefaultBannerFont1FDS";
			this.btnChangeDefaultBannerFont1FDS.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1FDS.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1FDS.Click += new System.EventHandler(btnChangeDefaultBannerFont1FDS_Click);
			this.lblDefaultBannerFrameStyleFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleFDS, "lblDefaultBannerFrameStyleFDS");
			this.lblDefaultBannerFrameStyleFDS.Name = "lblDefaultBannerFrameStyleFDS";
			this.lblDefaultBannerFrameStyleFDS.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleFDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleFDS.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleFDS, "comboDefaultBannerFrameStyleFDS");
			this.comboDefaultBannerFrameStyleFDS.Name = "comboDefaultBannerFrameStyleFDS";
			this.comboDefaultBannerFrameStyleFDS.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleFDS_SelectedIndexChanged);
			this.lblDefaultBannerFitFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitFDS, "lblDefaultBannerFitFDS");
			this.lblDefaultBannerFitFDS.Name = "lblDefaultBannerFitFDS";
			this.lblDefaultBannerFitFDS.UseMnemonic = false;
			this.lblDefaultCartColorFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultCartColorFDS, "lblDefaultCartColorFDS");
			this.lblDefaultCartColorFDS.Name = "lblDefaultCartColorFDS";
			this.lblDefaultCartColorFDS.UseMnemonic = false;
			this.picDefaultCartColorFDS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultCartColorFDS.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultCartColorFDS, "picDefaultCartColorFDS");
			this.picDefaultCartColorFDS.Name = "picDefaultCartColorFDS";
			this.picDefaultCartColorFDS.TabStop = false;
			this.picDefaultCartColorFDS.Click += new System.EventHandler(picDefaultCartColorFDS_Click);
			this.panelBannerFitFDS.Controls.Add(this.radFitBannerByWidthFDS);
			this.panelBannerFitFDS.Controls.Add(this.radFitBannerByHeightFDS);
			componentResourceManager.ApplyResources(this.panelBannerFitFDS, "panelBannerFitFDS");
			this.panelBannerFitFDS.Name = "panelBannerFitFDS";
			this.radFitBannerByWidthFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthFDS, "radFitBannerByWidthFDS");
			this.radFitBannerByWidthFDS.Name = "radFitBannerByWidthFDS";
			this.radFitBannerByWidthFDS.UseMnemonic = false;
			this.radFitBannerByWidthFDS.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthFDS.CheckedChanged += new System.EventHandler(radFitBannerByWidthFDS_CheckedChanged);
			this.radFitBannerByHeightFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightFDS, "radFitBannerByHeightFDS");
			this.radFitBannerByHeightFDS.Name = "radFitBannerByHeightFDS";
			this.radFitBannerByHeightFDS.UseMnemonic = false;
			this.radFitBannerByHeightFDS.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightFDS.CheckedChanged += new System.EventHandler(radFitBannerByHeightFDS_CheckedChanged);
			this.lblDefaultBannerColorFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorFDS, "lblDefaultBannerColorFDS");
			this.lblDefaultBannerColorFDS.Name = "lblDefaultBannerColorFDS";
			this.lblDefaultBannerColorFDS.UseMnemonic = false;
			this.picDefaultBannerColorFDS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorFDS.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorFDS, "picDefaultBannerColorFDS");
			this.picDefaultBannerColorFDS.Name = "picDefaultBannerColorFDS";
			this.picDefaultBannerColorFDS.TabStop = false;
			this.picDefaultBannerColorFDS.Click += new System.EventHandler(picDefaultBannerColorFDS_Click);
			this.groupDefaultIconSettingsFDS.Controls.Add(this.lblDefaultIconFrameStyleFDS);
			this.groupDefaultIconSettingsFDS.Controls.Add(this.comboDefaultIconFrameStyleFDS);
			this.groupDefaultIconSettingsFDS.Controls.Add(this.lblDefaultIconFitFDS);
			this.groupDefaultIconSettingsFDS.Controls.Add(this.panelIconFitFDS);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsFDS, "groupDefaultIconSettingsFDS");
			this.groupDefaultIconSettingsFDS.Name = "groupDefaultIconSettingsFDS";
			this.groupDefaultIconSettingsFDS.TabStop = false;
			this.lblDefaultIconFrameStyleFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleFDS, "lblDefaultIconFrameStyleFDS");
			this.lblDefaultIconFrameStyleFDS.Name = "lblDefaultIconFrameStyleFDS";
			this.lblDefaultIconFrameStyleFDS.UseMnemonic = false;
			this.comboDefaultIconFrameStyleFDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleFDS.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleFDS, "comboDefaultIconFrameStyleFDS");
			this.comboDefaultIconFrameStyleFDS.Name = "comboDefaultIconFrameStyleFDS";
			this.comboDefaultIconFrameStyleFDS.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleFDS_SelectedIndexChanged);
			this.lblDefaultIconFitFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitFDS, "lblDefaultIconFitFDS");
			this.lblDefaultIconFitFDS.Name = "lblDefaultIconFitFDS";
			this.lblDefaultIconFitFDS.UseMnemonic = false;
			this.panelIconFitFDS.Controls.Add(this.radFitIconByWidthFDS);
			this.panelIconFitFDS.Controls.Add(this.radFitIconByHeightFDS);
			componentResourceManager.ApplyResources(this.panelIconFitFDS, "panelIconFitFDS");
			this.panelIconFitFDS.Name = "panelIconFitFDS";
			this.radFitIconByWidthFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthFDS, "radFitIconByWidthFDS");
			this.radFitIconByWidthFDS.Name = "radFitIconByWidthFDS";
			this.radFitIconByWidthFDS.UseMnemonic = false;
			this.radFitIconByWidthFDS.UseVisualStyleBackColor = false;
			this.radFitIconByWidthFDS.CheckedChanged += new System.EventHandler(radFitIconByWidthFDS_CheckedChanged);
			this.radFitIconByHeightFDS.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightFDS, "radFitIconByHeightFDS");
			this.radFitIconByHeightFDS.Name = "radFitIconByHeightFDS";
			this.radFitIconByHeightFDS.UseMnemonic = false;
			this.radFitIconByHeightFDS.UseVisualStyleBackColor = false;
			this.radFitIconByHeightFDS.CheckedChanged += new System.EventHandler(radFitIconByHeightFDS_CheckedChanged);
			this.tabSNES.Controls.Add(this.groupDefaultContentOptionsSNES);
			this.tabSNES.Controls.Add(this.groupDefaultBannerSettingsSNES);
			this.tabSNES.Controls.Add(this.groupDefaultIconSettingsSNES);
			componentResourceManager.ApplyResources(this.tabSNES, "tabSNES");
			this.tabSNES.Name = "tabSNES";
			this.tabSNES.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsSNES.Controls.Add(this.trkDefaultVolumeSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblActualVolumeSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.picBorderPreviewSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.comboBorderImageSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblDefaultBorderImageSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.btnChangeDefaultCoreOptionsSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.chkEnableBilinearFilterSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.chkEnableSuspendPointSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.chkEnableRewindFeatureSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblDefaultBottomScreenImageSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.picBottomScreenPreviewSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.comboBottomScreenSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.btnChangeDefaultButtonsLayoutSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.panelScreenSizeSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblCustomHeightSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.txtCustomResolutionHeightSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.txtCustomResolutionWidthSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblCustomWidthSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.comboInjectionMethodSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblDefaultInjectionMethodSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblDefaultVolumeSNES);
			this.groupDefaultContentOptionsSNES.Controls.Add(this.lblDefaultScreenSizeSNES);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsSNES, "groupDefaultContentOptionsSNES");
			this.groupDefaultContentOptionsSNES.Name = "groupDefaultContentOptionsSNES";
			this.groupDefaultContentOptionsSNES.TabStop = false;
			componentResourceManager.ApplyResources(this.trkDefaultVolumeSNES, "trkDefaultVolumeSNES");
			this.trkDefaultVolumeSNES.BackColor = System.Drawing.SystemColors.ControlLightLight;
			this.trkDefaultVolumeSNES.LargeChange = 1;
			this.trkDefaultVolumeSNES.Maximum = 255;
			this.trkDefaultVolumeSNES.Name = "trkDefaultVolumeSNES";
			this.trkDefaultVolumeSNES.ValueChanged += new System.EventHandler(trkDefaultVolumeSNES_ValueChanged);
			this.lblActualVolumeSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualVolumeSNES, "lblActualVolumeSNES");
			this.lblActualVolumeSNES.Name = "lblActualVolumeSNES";
			this.picBorderPreviewSNES.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreviewSNES, "picBorderPreviewSNES");
			this.picBorderPreviewSNES.Name = "picBorderPreviewSNES";
			this.picBorderPreviewSNES.TabStop = false;
			this.comboBorderImageSNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImageSNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImageSNES, "comboBorderImageSNES");
			this.comboBorderImageSNES.Name = "comboBorderImageSNES";
			this.comboBorderImageSNES.SelectedIndexChanged += new System.EventHandler(comboBorderImageSNES_SelectedIndexChanged);
			this.lblDefaultBorderImageSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBorderImageSNES, "lblDefaultBorderImageSNES");
			this.lblDefaultBorderImageSNES.Name = "lblDefaultBorderImageSNES";
			this.lblDefaultBorderImageSNES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsSNES, "btnChangeDefaultCoreOptionsSNES");
			this.btnChangeDefaultCoreOptionsSNES.Name = "btnChangeDefaultCoreOptionsSNES";
			this.btnChangeDefaultCoreOptionsSNES.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsSNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsSNES.Click += new System.EventHandler(btnChangeDefaultCoreOptionsSNES_Click);
			this.chkEnableBilinearFilterSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterSNES, "chkEnableBilinearFilterSNES");
			this.chkEnableBilinearFilterSNES.Name = "chkEnableBilinearFilterSNES";
			this.chkEnableBilinearFilterSNES.UseMnemonic = false;
			this.chkEnableBilinearFilterSNES.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterSNES.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterSNES_CheckedChanged);
			this.chkEnableSuspendPointSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointSNES, "chkEnableSuspendPointSNES");
			this.chkEnableSuspendPointSNES.Name = "chkEnableSuspendPointSNES";
			this.chkEnableSuspendPointSNES.UseMnemonic = false;
			this.chkEnableSuspendPointSNES.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointSNES.CheckedChanged += new System.EventHandler(chkEnableSuspendPointSNES_CheckedChanged);
			this.chkEnableRewindFeatureSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureSNES, "chkEnableRewindFeatureSNES");
			this.chkEnableRewindFeatureSNES.Name = "chkEnableRewindFeatureSNES";
			this.chkEnableRewindFeatureSNES.UseMnemonic = false;
			this.chkEnableRewindFeatureSNES.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureSNES.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureSNES_CheckedChanged);
			this.lblDefaultBottomScreenImageSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageSNES, "lblDefaultBottomScreenImageSNES");
			this.lblDefaultBottomScreenImageSNES.Name = "lblDefaultBottomScreenImageSNES";
			this.lblDefaultBottomScreenImageSNES.UseMnemonic = false;
			this.picBottomScreenPreviewSNES.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewSNES, "picBottomScreenPreviewSNES");
			this.picBottomScreenPreviewSNES.Name = "picBottomScreenPreviewSNES";
			this.picBottomScreenPreviewSNES.TabStop = false;
			this.comboBottomScreenSNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenSNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenSNES, "comboBottomScreenSNES");
			this.comboBottomScreenSNES.Name = "comboBottomScreenSNES";
			this.comboBottomScreenSNES.SelectedIndexChanged += new System.EventHandler(comboBottomScreenSNES_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutSNES, "btnChangeDefaultButtonsLayoutSNES");
			this.btnChangeDefaultButtonsLayoutSNES.Name = "btnChangeDefaultButtonsLayoutSNES";
			this.btnChangeDefaultButtonsLayoutSNES.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutSNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutSNES.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutSNES_Click);
			this.panelScreenSizeSNES.Controls.Add(this.radPixelPerfectResolutionSNES);
			this.panelScreenSizeSNES.Controls.Add(this.radCustomResolutionSNES);
			this.panelScreenSizeSNES.Controls.Add(this.radRecommendedResolutionSNES);
			this.panelScreenSizeSNES.Controls.Add(this.radFullScreenResolutionSNES);
			componentResourceManager.ApplyResources(this.panelScreenSizeSNES, "panelScreenSizeSNES");
			this.panelScreenSizeSNES.Name = "panelScreenSizeSNES";
			this.radPixelPerfectResolutionSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionSNES, "radPixelPerfectResolutionSNES");
			this.radPixelPerfectResolutionSNES.Name = "radPixelPerfectResolutionSNES";
			this.radPixelPerfectResolutionSNES.UseMnemonic = false;
			this.radPixelPerfectResolutionSNES.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionSNES.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionSNES_CheckedChanged);
			this.radCustomResolutionSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionSNES, "radCustomResolutionSNES");
			this.radCustomResolutionSNES.Name = "radCustomResolutionSNES";
			this.radCustomResolutionSNES.UseMnemonic = false;
			this.radCustomResolutionSNES.UseVisualStyleBackColor = false;
			this.radCustomResolutionSNES.CheckedChanged += new System.EventHandler(radCustomResolutionSNES_CheckedChanged);
			this.radRecommendedResolutionSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionSNES, "radRecommendedResolutionSNES");
			this.radRecommendedResolutionSNES.Name = "radRecommendedResolutionSNES";
			this.radRecommendedResolutionSNES.UseMnemonic = false;
			this.radRecommendedResolutionSNES.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionSNES.CheckedChanged += new System.EventHandler(radRecommendedResolutionSNES_CheckedChanged);
			this.radFullScreenResolutionSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionSNES, "radFullScreenResolutionSNES");
			this.radFullScreenResolutionSNES.Name = "radFullScreenResolutionSNES";
			this.radFullScreenResolutionSNES.UseMnemonic = false;
			this.radFullScreenResolutionSNES.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionSNES.CheckedChanged += new System.EventHandler(radFullScreenResolutionSNES_CheckedChanged);
			this.lblCustomHeightSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightSNES, "lblCustomHeightSNES");
			this.lblCustomHeightSNES.Name = "lblCustomHeightSNES";
			this.lblCustomHeightSNES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightSNES, "txtCustomResolutionHeightSNES");
			this.txtCustomResolutionHeightSNES.Name = "txtCustomResolutionHeightSNES";
			this.txtCustomResolutionHeightSNES.TextChanged += new System.EventHandler(txtCustomResolutionHeightSNES_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthSNES, "txtCustomResolutionWidthSNES");
			this.txtCustomResolutionWidthSNES.Name = "txtCustomResolutionWidthSNES";
			this.txtCustomResolutionWidthSNES.TextChanged += new System.EventHandler(txtCustomResolutionWidthSNES_TextChanged);
			this.lblCustomWidthSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthSNES, "lblCustomWidthSNES");
			this.lblCustomWidthSNES.Name = "lblCustomWidthSNES";
			this.lblCustomWidthSNES.UseMnemonic = false;
			this.comboInjectionMethodSNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodSNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodSNES, "comboInjectionMethodSNES");
			this.comboInjectionMethodSNES.Name = "comboInjectionMethodSNES";
			this.comboInjectionMethodSNES.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodSNES_SelectedIndexChanged);
			this.lblDefaultInjectionMethodSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodSNES, "lblDefaultInjectionMethodSNES");
			this.lblDefaultInjectionMethodSNES.Name = "lblDefaultInjectionMethodSNES";
			this.lblDefaultInjectionMethodSNES.UseMnemonic = false;
			this.lblDefaultVolumeSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultVolumeSNES, "lblDefaultVolumeSNES");
			this.lblDefaultVolumeSNES.Name = "lblDefaultVolumeSNES";
			this.lblDefaultVolumeSNES.UseMnemonic = false;
			this.lblDefaultScreenSizeSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeSNES, "lblDefaultScreenSizeSNES");
			this.lblDefaultScreenSizeSNES.Name = "lblDefaultScreenSizeSNES";
			this.lblDefaultScreenSizeSNES.UseMnemonic = false;
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.trkBannerTextBrightnessSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblActualTextBrightnessSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerTextBrightnessSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblCurrentDefaultBannerFont2SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerFont2SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.btnChangeDefaultBannerFont2SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblCurrentDefaultBannerFont1SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerFont1SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.btnChangeDefaultBannerFont1SNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerFrameStyleSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.comboDefaultBannerFrameStyleSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerFitSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.panelBannerFitSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.lblDefaultBannerColorSNES);
			this.groupDefaultBannerSettingsSNES.Controls.Add(this.picDefaultBannerColorSNES);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsSNES, "groupDefaultBannerSettingsSNES");
			this.groupDefaultBannerSettingsSNES.Name = "groupDefaultBannerSettingsSNES";
			this.groupDefaultBannerSettingsSNES.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessSNES, "trkBannerTextBrightnessSNES");
			this.trkBannerTextBrightnessSNES.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessSNES.LargeChange = 1;
			this.trkBannerTextBrightnessSNES.Maximum = 255;
			this.trkBannerTextBrightnessSNES.Name = "trkBannerTextBrightnessSNES";
			this.trkBannerTextBrightnessSNES.ValueChanged += new System.EventHandler(trkBannerTextBrightnessSNES_ValueChanged);
			this.lblActualTextBrightnessSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessSNES, "lblActualTextBrightnessSNES");
			this.lblActualTextBrightnessSNES.Name = "lblActualTextBrightnessSNES";
			this.lblDefaultBannerTextBrightnessSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessSNES, "lblDefaultBannerTextBrightnessSNES");
			this.lblDefaultBannerTextBrightnessSNES.Name = "lblDefaultBannerTextBrightnessSNES";
			this.lblDefaultBannerTextBrightnessSNES.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2SNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2SNES, "lblCurrentDefaultBannerFont2SNES");
			this.lblCurrentDefaultBannerFont2SNES.Name = "lblCurrentDefaultBannerFont2SNES";
			this.lblCurrentDefaultBannerFont2SNES.UseMnemonic = false;
			this.lblDefaultBannerFont2SNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2SNES, "lblDefaultBannerFont2SNES");
			this.lblDefaultBannerFont2SNES.Name = "lblDefaultBannerFont2SNES";
			this.lblDefaultBannerFont2SNES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2SNES, "btnChangeDefaultBannerFont2SNES");
			this.btnChangeDefaultBannerFont2SNES.Name = "btnChangeDefaultBannerFont2SNES";
			this.btnChangeDefaultBannerFont2SNES.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2SNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2SNES.Click += new System.EventHandler(btnChangeDefaultBannerFont2SNES_Click);
			this.lblCurrentDefaultBannerFont1SNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1SNES, "lblCurrentDefaultBannerFont1SNES");
			this.lblCurrentDefaultBannerFont1SNES.Name = "lblCurrentDefaultBannerFont1SNES";
			this.lblCurrentDefaultBannerFont1SNES.UseMnemonic = false;
			this.lblDefaultBannerFont1SNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1SNES, "lblDefaultBannerFont1SNES");
			this.lblDefaultBannerFont1SNES.Name = "lblDefaultBannerFont1SNES";
			this.lblDefaultBannerFont1SNES.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1SNES, "btnChangeDefaultBannerFont1SNES");
			this.btnChangeDefaultBannerFont1SNES.Name = "btnChangeDefaultBannerFont1SNES";
			this.btnChangeDefaultBannerFont1SNES.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1SNES.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1SNES.Click += new System.EventHandler(btnChangeDefaultBannerFont1SNES_Click);
			this.lblDefaultBannerFrameStyleSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleSNES, "lblDefaultBannerFrameStyleSNES");
			this.lblDefaultBannerFrameStyleSNES.Name = "lblDefaultBannerFrameStyleSNES";
			this.lblDefaultBannerFrameStyleSNES.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleSNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleSNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleSNES, "comboDefaultBannerFrameStyleSNES");
			this.comboDefaultBannerFrameStyleSNES.Name = "comboDefaultBannerFrameStyleSNES";
			this.comboDefaultBannerFrameStyleSNES.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleSNES_SelectedIndexChanged);
			this.lblDefaultBannerFitSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitSNES, "lblDefaultBannerFitSNES");
			this.lblDefaultBannerFitSNES.Name = "lblDefaultBannerFitSNES";
			this.lblDefaultBannerFitSNES.UseMnemonic = false;
			this.panelBannerFitSNES.Controls.Add(this.radFitBannerByWidthSNES);
			this.panelBannerFitSNES.Controls.Add(this.radFitBannerByHeightSNES);
			componentResourceManager.ApplyResources(this.panelBannerFitSNES, "panelBannerFitSNES");
			this.panelBannerFitSNES.Name = "panelBannerFitSNES";
			this.radFitBannerByWidthSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthSNES, "radFitBannerByWidthSNES");
			this.radFitBannerByWidthSNES.Name = "radFitBannerByWidthSNES";
			this.radFitBannerByWidthSNES.UseMnemonic = false;
			this.radFitBannerByWidthSNES.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthSNES.CheckedChanged += new System.EventHandler(radFitBannerByWidthSNES_CheckedChanged);
			this.radFitBannerByHeightSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightSNES, "radFitBannerByHeightSNES");
			this.radFitBannerByHeightSNES.Name = "radFitBannerByHeightSNES";
			this.radFitBannerByHeightSNES.UseMnemonic = false;
			this.radFitBannerByHeightSNES.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightSNES.CheckedChanged += new System.EventHandler(radFitBannerByHeightSNES_CheckedChanged);
			this.lblDefaultBannerColorSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorSNES, "lblDefaultBannerColorSNES");
			this.lblDefaultBannerColorSNES.Name = "lblDefaultBannerColorSNES";
			this.lblDefaultBannerColorSNES.UseMnemonic = false;
			this.picDefaultBannerColorSNES.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorSNES.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorSNES, "picDefaultBannerColorSNES");
			this.picDefaultBannerColorSNES.Name = "picDefaultBannerColorSNES";
			this.picDefaultBannerColorSNES.TabStop = false;
			this.picDefaultBannerColorSNES.Click += new System.EventHandler(picDefaultBannerColorSNES_Click);
			this.groupDefaultIconSettingsSNES.Controls.Add(this.lblDefaultIconFrameStyleSNES);
			this.groupDefaultIconSettingsSNES.Controls.Add(this.comboDefaultIconFrameStyleSNES);
			this.groupDefaultIconSettingsSNES.Controls.Add(this.lblDefaultIconFitSNES);
			this.groupDefaultIconSettingsSNES.Controls.Add(this.panelIconFitSNES);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsSNES, "groupDefaultIconSettingsSNES");
			this.groupDefaultIconSettingsSNES.Name = "groupDefaultIconSettingsSNES";
			this.groupDefaultIconSettingsSNES.TabStop = false;
			this.lblDefaultIconFrameStyleSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleSNES, "lblDefaultIconFrameStyleSNES");
			this.lblDefaultIconFrameStyleSNES.Name = "lblDefaultIconFrameStyleSNES";
			this.lblDefaultIconFrameStyleSNES.UseMnemonic = false;
			this.comboDefaultIconFrameStyleSNES.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleSNES.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleSNES, "comboDefaultIconFrameStyleSNES");
			this.comboDefaultIconFrameStyleSNES.Name = "comboDefaultIconFrameStyleSNES";
			this.comboDefaultIconFrameStyleSNES.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleSNES_SelectedIndexChanged);
			this.lblDefaultIconFitSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitSNES, "lblDefaultIconFitSNES");
			this.lblDefaultIconFitSNES.Name = "lblDefaultIconFitSNES";
			this.lblDefaultIconFitSNES.UseMnemonic = false;
			this.panelIconFitSNES.Controls.Add(this.radFitIconByWidthSNES);
			this.panelIconFitSNES.Controls.Add(this.radFitIconByHeightSNES);
			componentResourceManager.ApplyResources(this.panelIconFitSNES, "panelIconFitSNES");
			this.panelIconFitSNES.Name = "panelIconFitSNES";
			this.radFitIconByWidthSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthSNES, "radFitIconByWidthSNES");
			this.radFitIconByWidthSNES.Name = "radFitIconByWidthSNES";
			this.radFitIconByWidthSNES.UseMnemonic = false;
			this.radFitIconByWidthSNES.UseVisualStyleBackColor = false;
			this.radFitIconByWidthSNES.CheckedChanged += new System.EventHandler(radFitIconByWidthSNES_CheckedChanged);
			this.radFitIconByHeightSNES.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightSNES, "radFitIconByHeightSNES");
			this.radFitIconByHeightSNES.Name = "radFitIconByHeightSNES";
			this.radFitIconByHeightSNES.UseMnemonic = false;
			this.radFitIconByHeightSNES.UseVisualStyleBackColor = false;
			this.radFitIconByHeightSNES.CheckedChanged += new System.EventHandler(radFitIconByHeightSNES_CheckedChanged);
			this.tabGB.Controls.Add(this.groupDefaultContentOptionsGB);
			this.tabGB.Controls.Add(this.groupDefaultBannerSettingsGB);
			this.tabGB.Controls.Add(this.groupDefaultIconSettingsGB);
			componentResourceManager.ApplyResources(this.tabGB, "tabGB");
			this.tabGB.Name = "tabGB";
			this.tabGB.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsGB.Controls.Add(this.comboSoundMultiSampleGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblDefaultSoundMultiSampleGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.chkDisablePowerLEDGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.picBorderPreviewGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.comboBorderImageGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblDefaultBorderImageGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.btnChangeDefaultCoreOptionsGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.chkDisableDarkFilterGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.chkEnableBilinearFilterGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.chkEnableSuspendPointGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.chkEnableRewindFeatureGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblDefaultBottomScreenImageGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.picBottomScreenPreviewGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.comboBottomScreenGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.btnChangeDefaultButtonsLayoutGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.panelScreenSizeGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblDefaultScreenSizeGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblCustomHeightGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.txtCustomResolutionHeightGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.txtCustomResolutionWidthGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblCustomWidthGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.lblDefaultInjectionMethodGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.comboInjectionMethodGB);
			this.groupDefaultContentOptionsGB.Controls.Add(this.panelDefaultColorizationModesGB);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsGB, "groupDefaultContentOptionsGB");
			this.groupDefaultContentOptionsGB.Name = "groupDefaultContentOptionsGB";
			this.groupDefaultContentOptionsGB.TabStop = false;
			this.comboSoundMultiSampleGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboSoundMultiSampleGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboSoundMultiSampleGB, "comboSoundMultiSampleGB");
			this.comboSoundMultiSampleGB.Name = "comboSoundMultiSampleGB";
			this.comboSoundMultiSampleGB.SelectedIndexChanged += new System.EventHandler(comboSoundMultiSampleGB_SelectedIndexChanged);
			this.lblDefaultSoundMultiSampleGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultSoundMultiSampleGB, "lblDefaultSoundMultiSampleGB");
			this.lblDefaultSoundMultiSampleGB.Name = "lblDefaultSoundMultiSampleGB";
			this.lblDefaultSoundMultiSampleGB.UseMnemonic = false;
			this.chkDisablePowerLEDGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisablePowerLEDGB, "chkDisablePowerLEDGB");
			this.chkDisablePowerLEDGB.Name = "chkDisablePowerLEDGB";
			this.chkDisablePowerLEDGB.UseMnemonic = false;
			this.chkDisablePowerLEDGB.UseVisualStyleBackColor = false;
			this.chkDisablePowerLEDGB.CheckedChanged += new System.EventHandler(chkDisablePowerLEDGB_CheckedChanged);
			this.picBorderPreviewGB.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreviewGB, "picBorderPreviewGB");
			this.picBorderPreviewGB.Name = "picBorderPreviewGB";
			this.picBorderPreviewGB.TabStop = false;
			this.comboBorderImageGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImageGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImageGB, "comboBorderImageGB");
			this.comboBorderImageGB.Name = "comboBorderImageGB";
			this.comboBorderImageGB.SelectedIndexChanged += new System.EventHandler(comboBorderImageGB_SelectedIndexChanged);
			this.lblDefaultBorderImageGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBorderImageGB, "lblDefaultBorderImageGB");
			this.lblDefaultBorderImageGB.Name = "lblDefaultBorderImageGB";
			this.lblDefaultBorderImageGB.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsGB, "btnChangeDefaultCoreOptionsGB");
			this.btnChangeDefaultCoreOptionsGB.Name = "btnChangeDefaultCoreOptionsGB";
			this.btnChangeDefaultCoreOptionsGB.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsGB.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsGB.Click += new System.EventHandler(btnChangeDefaultCoreOptionsGB_Click);
			this.chkDisableDarkFilterGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisableDarkFilterGB, "chkDisableDarkFilterGB");
			this.chkDisableDarkFilterGB.Name = "chkDisableDarkFilterGB";
			this.chkDisableDarkFilterGB.UseMnemonic = false;
			this.chkDisableDarkFilterGB.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilterGB.CheckedChanged += new System.EventHandler(chkDisableDarkFilterGB_CheckedChanged);
			this.chkEnableBilinearFilterGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterGB, "chkEnableBilinearFilterGB");
			this.chkEnableBilinearFilterGB.Name = "chkEnableBilinearFilterGB";
			this.chkEnableBilinearFilterGB.UseMnemonic = false;
			this.chkEnableBilinearFilterGB.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterGB.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterGB_CheckedChanged);
			this.chkEnableSuspendPointGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointGB, "chkEnableSuspendPointGB");
			this.chkEnableSuspendPointGB.Name = "chkEnableSuspendPointGB";
			this.chkEnableSuspendPointGB.UseMnemonic = false;
			this.chkEnableSuspendPointGB.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointGB.CheckedChanged += new System.EventHandler(chkEnableSuspendPointGB_CheckedChanged);
			this.chkEnableRewindFeatureGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureGB, "chkEnableRewindFeatureGB");
			this.chkEnableRewindFeatureGB.Name = "chkEnableRewindFeatureGB";
			this.chkEnableRewindFeatureGB.UseMnemonic = false;
			this.chkEnableRewindFeatureGB.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureGB.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureGB_CheckedChanged);
			this.lblDefaultBottomScreenImageGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageGB, "lblDefaultBottomScreenImageGB");
			this.lblDefaultBottomScreenImageGB.Name = "lblDefaultBottomScreenImageGB";
			this.lblDefaultBottomScreenImageGB.UseMnemonic = false;
			this.picBottomScreenPreviewGB.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewGB, "picBottomScreenPreviewGB");
			this.picBottomScreenPreviewGB.Name = "picBottomScreenPreviewGB";
			this.picBottomScreenPreviewGB.TabStop = false;
			this.comboBottomScreenGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenGB, "comboBottomScreenGB");
			this.comboBottomScreenGB.Name = "comboBottomScreenGB";
			this.comboBottomScreenGB.SelectedIndexChanged += new System.EventHandler(comboBottomScreenGB_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutGB, "btnChangeDefaultButtonsLayoutGB");
			this.btnChangeDefaultButtonsLayoutGB.Name = "btnChangeDefaultButtonsLayoutGB";
			this.btnChangeDefaultButtonsLayoutGB.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutGB.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutGB.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutGB_Click);
			this.panelScreenSizeGB.Controls.Add(this.radPixelPerfectResolutionGB);
			this.panelScreenSizeGB.Controls.Add(this.radCustomResolutionGB);
			this.panelScreenSizeGB.Controls.Add(this.radRecommendedResolutionGB);
			this.panelScreenSizeGB.Controls.Add(this.radFullScreenResolutionGB);
			componentResourceManager.ApplyResources(this.panelScreenSizeGB, "panelScreenSizeGB");
			this.panelScreenSizeGB.Name = "panelScreenSizeGB";
			this.radPixelPerfectResolutionGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionGB, "radPixelPerfectResolutionGB");
			this.radPixelPerfectResolutionGB.Name = "radPixelPerfectResolutionGB";
			this.radPixelPerfectResolutionGB.UseMnemonic = false;
			this.radPixelPerfectResolutionGB.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionGB.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionGB_CheckedChanged);
			this.radCustomResolutionGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionGB, "radCustomResolutionGB");
			this.radCustomResolutionGB.Name = "radCustomResolutionGB";
			this.radCustomResolutionGB.UseMnemonic = false;
			this.radCustomResolutionGB.UseVisualStyleBackColor = false;
			this.radCustomResolutionGB.CheckedChanged += new System.EventHandler(radCustomResolutionGB_CheckedChanged);
			this.radRecommendedResolutionGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionGB, "radRecommendedResolutionGB");
			this.radRecommendedResolutionGB.Name = "radRecommendedResolutionGB";
			this.radRecommendedResolutionGB.UseMnemonic = false;
			this.radRecommendedResolutionGB.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionGB.CheckedChanged += new System.EventHandler(radRecommendedResolutionGB_CheckedChanged);
			this.radFullScreenResolutionGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionGB, "radFullScreenResolutionGB");
			this.radFullScreenResolutionGB.Name = "radFullScreenResolutionGB";
			this.radFullScreenResolutionGB.UseMnemonic = false;
			this.radFullScreenResolutionGB.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionGB.CheckedChanged += new System.EventHandler(radFullScreenResolutionGB_CheckedChanged);
			this.lblDefaultScreenSizeGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeGB, "lblDefaultScreenSizeGB");
			this.lblDefaultScreenSizeGB.Name = "lblDefaultScreenSizeGB";
			this.lblDefaultScreenSizeGB.UseMnemonic = false;
			this.lblCustomHeightGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightGB, "lblCustomHeightGB");
			this.lblCustomHeightGB.Name = "lblCustomHeightGB";
			this.lblCustomHeightGB.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightGB, "txtCustomResolutionHeightGB");
			this.txtCustomResolutionHeightGB.Name = "txtCustomResolutionHeightGB";
			this.txtCustomResolutionHeightGB.TextChanged += new System.EventHandler(txtCustomResolutionHeightGB_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthGB, "txtCustomResolutionWidthGB");
			this.txtCustomResolutionWidthGB.Name = "txtCustomResolutionWidthGB";
			this.txtCustomResolutionWidthGB.TextChanged += new System.EventHandler(txtCustomResolutionWidthGB_TextChanged);
			this.lblCustomWidthGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthGB, "lblCustomWidthGB");
			this.lblCustomWidthGB.Name = "lblCustomWidthGB";
			this.lblCustomWidthGB.UseMnemonic = false;
			this.lblDefaultInjectionMethodGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodGB, "lblDefaultInjectionMethodGB");
			this.lblDefaultInjectionMethodGB.Name = "lblDefaultInjectionMethodGB";
			this.lblDefaultInjectionMethodGB.UseMnemonic = false;
			this.comboInjectionMethodGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodGB, "comboInjectionMethodGB");
			this.comboInjectionMethodGB.Name = "comboInjectionMethodGB";
			this.comboInjectionMethodGB.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodGB_SelectedIndexChanged);
			this.panelDefaultColorizationModesGB.BackColor = System.Drawing.Color.Transparent;
			this.panelDefaultColorizationModesGB.Controls.Add(this.lblDefaultPalettesGB);
			this.panelDefaultColorizationModesGB.Controls.Add(this.btnSwapGlobalPalettesGB);
			this.panelDefaultColorizationModesGB.Controls.Add(this.radBootstrap2ColorizationMode);
			this.panelDefaultColorizationModesGB.Controls.Add(this.radBootstrap1ColorizationMode);
			this.panelDefaultColorizationModesGB.Controls.Add(this.btnLoadSchemeGB);
			this.panelDefaultColorizationModesGB.Controls.Add(this.radOldColorizationMode);
			this.panelDefaultColorizationModesGB.Controls.Add(this.btnSaveSchemeGB);
			this.panelDefaultColorizationModesGB.Controls.Add(this.panelBGPalette);
			this.panelDefaultColorizationModesGB.Controls.Add(this.panelOBJ1Palette);
			this.panelDefaultColorizationModesGB.Controls.Add(this.panelAlternativePalette);
			this.panelDefaultColorizationModesGB.Controls.Add(this.panelOBJ0Palette);
			this.panelDefaultColorizationModesGB.Controls.Add(this.panelDefaultPalette);
			componentResourceManager.ApplyResources(this.panelDefaultColorizationModesGB, "panelDefaultColorizationModesGB");
			this.panelDefaultColorizationModesGB.Name = "panelDefaultColorizationModesGB";
			this.lblDefaultPalettesGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultPalettesGB, "lblDefaultPalettesGB");
			this.lblDefaultPalettesGB.Name = "lblDefaultPalettesGB";
			this.lblDefaultPalettesGB.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnSwapGlobalPalettesGB, "btnSwapGlobalPalettesGB");
			this.btnSwapGlobalPalettesGB.Name = "btnSwapGlobalPalettesGB";
			this.btnSwapGlobalPalettesGB.UseMnemonic = false;
			this.btnSwapGlobalPalettesGB.UseVisualStyleBackColor = true;
			this.btnSwapGlobalPalettesGB.Click += new System.EventHandler(btnSwapGlobalPalettesGB_Click);
			this.radBootstrap2ColorizationMode.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radBootstrap2ColorizationMode, "radBootstrap2ColorizationMode");
			this.radBootstrap2ColorizationMode.Name = "radBootstrap2ColorizationMode";
			this.radBootstrap2ColorizationMode.UseMnemonic = false;
			this.radBootstrap2ColorizationMode.UseVisualStyleBackColor = false;
			this.radBootstrap2ColorizationMode.CheckedChanged += new System.EventHandler(radBootstrap2ColorizationMode_CheckedChanged);
			this.radBootstrap1ColorizationMode.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radBootstrap1ColorizationMode, "radBootstrap1ColorizationMode");
			this.radBootstrap1ColorizationMode.Name = "radBootstrap1ColorizationMode";
			this.radBootstrap1ColorizationMode.UseMnemonic = false;
			this.radBootstrap1ColorizationMode.UseVisualStyleBackColor = false;
			this.radBootstrap1ColorizationMode.CheckedChanged += new System.EventHandler(radBootstrap1ColorizationMode_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnLoadSchemeGB, "btnLoadSchemeGB");
			this.btnLoadSchemeGB.Name = "btnLoadSchemeGB";
			this.btnLoadSchemeGB.UseMnemonic = false;
			this.btnLoadSchemeGB.UseVisualStyleBackColor = true;
			this.btnLoadSchemeGB.Click += new System.EventHandler(btnLoadSchemeGB_Click);
			this.radOldColorizationMode.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radOldColorizationMode, "radOldColorizationMode");
			this.radOldColorizationMode.Name = "radOldColorizationMode";
			this.radOldColorizationMode.UseMnemonic = false;
			this.radOldColorizationMode.UseVisualStyleBackColor = false;
			this.radOldColorizationMode.CheckedChanged += new System.EventHandler(radOldColorizationMode_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnSaveSchemeGB, "btnSaveSchemeGB");
			this.btnSaveSchemeGB.Name = "btnSaveSchemeGB";
			this.btnSaveSchemeGB.UseMnemonic = false;
			this.btnSaveSchemeGB.UseVisualStyleBackColor = true;
			this.btnSaveSchemeGB.Click += new System.EventHandler(btnSaveSchemeGB_Click);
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
			this.groupDefaultBannerSettingsGB.Controls.Add(this.trkBannerTextBrightnessGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblActualTextBrightnessGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerTextBrightnessGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblCurrentDefaultBannerFont2GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerFont2GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.btnChangeDefaultBannerFont2GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblCurrentDefaultBannerFont1GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerFont1GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.btnChangeDefaultBannerFont1GB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerFrameStyleGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.comboDefaultBannerFrameStyleGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerFitGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultCartColorGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.picDefaultCartColorGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.panelBannerFitGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.lblDefaultBannerColorGB);
			this.groupDefaultBannerSettingsGB.Controls.Add(this.picDefaultBannerColorGB);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsGB, "groupDefaultBannerSettingsGB");
			this.groupDefaultBannerSettingsGB.Name = "groupDefaultBannerSettingsGB";
			this.groupDefaultBannerSettingsGB.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessGB, "trkBannerTextBrightnessGB");
			this.trkBannerTextBrightnessGB.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessGB.LargeChange = 1;
			this.trkBannerTextBrightnessGB.Maximum = 255;
			this.trkBannerTextBrightnessGB.Name = "trkBannerTextBrightnessGB";
			this.trkBannerTextBrightnessGB.ValueChanged += new System.EventHandler(trkBannerTextBrightnessGB_ValueChanged);
			this.lblActualTextBrightnessGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessGB, "lblActualTextBrightnessGB");
			this.lblActualTextBrightnessGB.Name = "lblActualTextBrightnessGB";
			this.lblDefaultBannerTextBrightnessGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessGB, "lblDefaultBannerTextBrightnessGB");
			this.lblDefaultBannerTextBrightnessGB.Name = "lblDefaultBannerTextBrightnessGB";
			this.lblDefaultBannerTextBrightnessGB.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2GB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2GB, "lblCurrentDefaultBannerFont2GB");
			this.lblCurrentDefaultBannerFont2GB.Name = "lblCurrentDefaultBannerFont2GB";
			this.lblCurrentDefaultBannerFont2GB.UseMnemonic = false;
			this.lblDefaultBannerFont2GB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2GB, "lblDefaultBannerFont2GB");
			this.lblDefaultBannerFont2GB.Name = "lblDefaultBannerFont2GB";
			this.lblDefaultBannerFont2GB.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2GB, "btnChangeDefaultBannerFont2GB");
			this.btnChangeDefaultBannerFont2GB.Name = "btnChangeDefaultBannerFont2GB";
			this.btnChangeDefaultBannerFont2GB.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2GB.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2GB.Click += new System.EventHandler(btnChangeDefaultBannerFont2GB_Click);
			this.lblCurrentDefaultBannerFont1GB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1GB, "lblCurrentDefaultBannerFont1GB");
			this.lblCurrentDefaultBannerFont1GB.Name = "lblCurrentDefaultBannerFont1GB";
			this.lblCurrentDefaultBannerFont1GB.UseMnemonic = false;
			this.lblDefaultBannerFont1GB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1GB, "lblDefaultBannerFont1GB");
			this.lblDefaultBannerFont1GB.Name = "lblDefaultBannerFont1GB";
			this.lblDefaultBannerFont1GB.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1GB, "btnChangeDefaultBannerFont1GB");
			this.btnChangeDefaultBannerFont1GB.Name = "btnChangeDefaultBannerFont1GB";
			this.btnChangeDefaultBannerFont1GB.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1GB.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1GB.Click += new System.EventHandler(btnChangeDefaultBannerFont1GB_Click);
			this.lblDefaultBannerFrameStyleGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleGB, "lblDefaultBannerFrameStyleGB");
			this.lblDefaultBannerFrameStyleGB.Name = "lblDefaultBannerFrameStyleGB";
			this.lblDefaultBannerFrameStyleGB.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleGB, "comboDefaultBannerFrameStyleGB");
			this.comboDefaultBannerFrameStyleGB.Name = "comboDefaultBannerFrameStyleGB";
			this.comboDefaultBannerFrameStyleGB.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleGB_SelectedIndexChanged);
			this.lblDefaultBannerFitGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitGB, "lblDefaultBannerFitGB");
			this.lblDefaultBannerFitGB.Name = "lblDefaultBannerFitGB";
			this.lblDefaultBannerFitGB.UseMnemonic = false;
			this.lblDefaultCartColorGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultCartColorGB, "lblDefaultCartColorGB");
			this.lblDefaultCartColorGB.Name = "lblDefaultCartColorGB";
			this.lblDefaultCartColorGB.UseMnemonic = false;
			this.picDefaultCartColorGB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultCartColorGB.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultCartColorGB, "picDefaultCartColorGB");
			this.picDefaultCartColorGB.Name = "picDefaultCartColorGB";
			this.picDefaultCartColorGB.TabStop = false;
			this.picDefaultCartColorGB.Click += new System.EventHandler(picDefaultCartColorGB_Click);
			this.panelBannerFitGB.Controls.Add(this.radFitBannerByWidthGB);
			this.panelBannerFitGB.Controls.Add(this.radFitBannerByHeightGB);
			componentResourceManager.ApplyResources(this.panelBannerFitGB, "panelBannerFitGB");
			this.panelBannerFitGB.Name = "panelBannerFitGB";
			this.radFitBannerByWidthGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthGB, "radFitBannerByWidthGB");
			this.radFitBannerByWidthGB.Name = "radFitBannerByWidthGB";
			this.radFitBannerByWidthGB.UseMnemonic = false;
			this.radFitBannerByWidthGB.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthGB.CheckedChanged += new System.EventHandler(radFitBannerByWidthGB_CheckedChanged);
			this.radFitBannerByHeightGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightGB, "radFitBannerByHeightGB");
			this.radFitBannerByHeightGB.Name = "radFitBannerByHeightGB";
			this.radFitBannerByHeightGB.UseMnemonic = false;
			this.radFitBannerByHeightGB.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightGB.CheckedChanged += new System.EventHandler(radFitBannerByHeightGB_CheckedChanged);
			this.lblDefaultBannerColorGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorGB, "lblDefaultBannerColorGB");
			this.lblDefaultBannerColorGB.Name = "lblDefaultBannerColorGB";
			this.lblDefaultBannerColorGB.UseMnemonic = false;
			this.picDefaultBannerColorGB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorGB.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorGB, "picDefaultBannerColorGB");
			this.picDefaultBannerColorGB.Name = "picDefaultBannerColorGB";
			this.picDefaultBannerColorGB.TabStop = false;
			this.picDefaultBannerColorGB.Click += new System.EventHandler(picDefaultBannerColorGB_Click);
			this.groupDefaultIconSettingsGB.Controls.Add(this.lblDefaultIconFrameStyleGB);
			this.groupDefaultIconSettingsGB.Controls.Add(this.comboDefaultIconFrameStyleGB);
			this.groupDefaultIconSettingsGB.Controls.Add(this.lblDefaultIconFitGB);
			this.groupDefaultIconSettingsGB.Controls.Add(this.panelIconFitGB);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsGB, "groupDefaultIconSettingsGB");
			this.groupDefaultIconSettingsGB.Name = "groupDefaultIconSettingsGB";
			this.groupDefaultIconSettingsGB.TabStop = false;
			this.lblDefaultIconFrameStyleGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleGB, "lblDefaultIconFrameStyleGB");
			this.lblDefaultIconFrameStyleGB.Name = "lblDefaultIconFrameStyleGB";
			this.lblDefaultIconFrameStyleGB.UseMnemonic = false;
			this.comboDefaultIconFrameStyleGB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleGB.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleGB, "comboDefaultIconFrameStyleGB");
			this.comboDefaultIconFrameStyleGB.Name = "comboDefaultIconFrameStyleGB";
			this.comboDefaultIconFrameStyleGB.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleGB_SelectedIndexChanged);
			this.lblDefaultIconFitGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitGB, "lblDefaultIconFitGB");
			this.lblDefaultIconFitGB.Name = "lblDefaultIconFitGB";
			this.lblDefaultIconFitGB.UseMnemonic = false;
			this.panelIconFitGB.Controls.Add(this.radFitIconByWidthGB);
			this.panelIconFitGB.Controls.Add(this.radFitIconByHeightGB);
			componentResourceManager.ApplyResources(this.panelIconFitGB, "panelIconFitGB");
			this.panelIconFitGB.Name = "panelIconFitGB";
			this.radFitIconByWidthGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthGB, "radFitIconByWidthGB");
			this.radFitIconByWidthGB.Name = "radFitIconByWidthGB";
			this.radFitIconByWidthGB.UseMnemonic = false;
			this.radFitIconByWidthGB.UseVisualStyleBackColor = false;
			this.radFitIconByWidthGB.CheckedChanged += new System.EventHandler(radFitIconByWidthGB_CheckedChanged);
			this.radFitIconByHeightGB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightGB, "radFitIconByHeightGB");
			this.radFitIconByHeightGB.Name = "radFitIconByHeightGB";
			this.radFitIconByHeightGB.UseMnemonic = false;
			this.radFitIconByHeightGB.UseVisualStyleBackColor = false;
			this.radFitIconByHeightGB.CheckedChanged += new System.EventHandler(radFitIconByHeightGB_CheckedChanged);
			this.tabGBC.Controls.Add(this.groupDefaultContentOptionsGBC);
			this.tabGBC.Controls.Add(this.groupDefaultBannerSettingsGBC);
			this.tabGBC.Controls.Add(this.groupDefaultIconSettingsGBC);
			componentResourceManager.ApplyResources(this.tabGBC, "tabGBC");
			this.tabGBC.Name = "tabGBC";
			this.tabGBC.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsGBC.Controls.Add(this.comboSoundMultiSampleGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.picBorderPreviewGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.comboBorderImageGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblDefaultBorderImageGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblDefaultSoundMultiSampleGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.chkDisablePowerLEDGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.btnChangeDefaultCoreOptionsGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.chkDisableDarkFilterGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.chkEnableBilinearFilterGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.chkEnableSuspendPointGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.chkEnableRewindFeatureGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblDefaultBottomScreenImageGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.picBottomScreenPreviewGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.comboBottomScreenGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.btnChangeDefaultButtonsLayoutGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.panelScreenSizeGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblDefaultScreenSizeGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblCustomHeightGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.txtCustomResolutionHeightGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.txtCustomResolutionWidthGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblCustomWidthGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.lblDefaultInjectionMethodGBC);
			this.groupDefaultContentOptionsGBC.Controls.Add(this.comboInjectionMethodGBC);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsGBC, "groupDefaultContentOptionsGBC");
			this.groupDefaultContentOptionsGBC.Name = "groupDefaultContentOptionsGBC";
			this.groupDefaultContentOptionsGBC.TabStop = false;
			this.comboSoundMultiSampleGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboSoundMultiSampleGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboSoundMultiSampleGBC, "comboSoundMultiSampleGBC");
			this.comboSoundMultiSampleGBC.Name = "comboSoundMultiSampleGBC";
			this.comboSoundMultiSampleGBC.SelectedIndexChanged += new System.EventHandler(comboSoundMultiSampleGBC_SelectedIndexChanged);
			this.picBorderPreviewGBC.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBorderPreviewGBC, "picBorderPreviewGBC");
			this.picBorderPreviewGBC.Name = "picBorderPreviewGBC";
			this.picBorderPreviewGBC.TabStop = false;
			this.comboBorderImageGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBorderImageGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBorderImageGBC, "comboBorderImageGBC");
			this.comboBorderImageGBC.Name = "comboBorderImageGBC";
			this.comboBorderImageGBC.SelectedIndexChanged += new System.EventHandler(comboBorderImageGBC_SelectedIndexChanged);
			this.lblDefaultBorderImageGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBorderImageGBC, "lblDefaultBorderImageGBC");
			this.lblDefaultBorderImageGBC.Name = "lblDefaultBorderImageGBC";
			this.lblDefaultBorderImageGBC.UseMnemonic = false;
			this.lblDefaultSoundMultiSampleGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultSoundMultiSampleGBC, "lblDefaultSoundMultiSampleGBC");
			this.lblDefaultSoundMultiSampleGBC.Name = "lblDefaultSoundMultiSampleGBC";
			this.lblDefaultSoundMultiSampleGBC.UseMnemonic = false;
			this.chkDisablePowerLEDGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisablePowerLEDGBC, "chkDisablePowerLEDGBC");
			this.chkDisablePowerLEDGBC.Name = "chkDisablePowerLEDGBC";
			this.chkDisablePowerLEDGBC.UseMnemonic = false;
			this.chkDisablePowerLEDGBC.UseVisualStyleBackColor = false;
			this.chkDisablePowerLEDGBC.CheckedChanged += new System.EventHandler(chkDisablePowerLEDGBC_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsGBC, "btnChangeDefaultCoreOptionsGBC");
			this.btnChangeDefaultCoreOptionsGBC.Name = "btnChangeDefaultCoreOptionsGBC";
			this.btnChangeDefaultCoreOptionsGBC.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsGBC.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsGBC.Click += new System.EventHandler(btnChangeDefaultCoreOptionsGBC_Click);
			this.chkDisableDarkFilterGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkDisableDarkFilterGBC, "chkDisableDarkFilterGBC");
			this.chkDisableDarkFilterGBC.Name = "chkDisableDarkFilterGBC";
			this.chkDisableDarkFilterGBC.UseMnemonic = false;
			this.chkDisableDarkFilterGBC.UseVisualStyleBackColor = false;
			this.chkDisableDarkFilterGBC.CheckedChanged += new System.EventHandler(chkDisableDarkFilterGBC_CheckedChanged);
			this.chkEnableBilinearFilterGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterGBC, "chkEnableBilinearFilterGBC");
			this.chkEnableBilinearFilterGBC.Name = "chkEnableBilinearFilterGBC";
			this.chkEnableBilinearFilterGBC.UseMnemonic = false;
			this.chkEnableBilinearFilterGBC.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterGBC.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterGBC_CheckedChanged);
			this.chkEnableSuspendPointGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointGBC, "chkEnableSuspendPointGBC");
			this.chkEnableSuspendPointGBC.Name = "chkEnableSuspendPointGBC";
			this.chkEnableSuspendPointGBC.UseMnemonic = false;
			this.chkEnableSuspendPointGBC.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointGBC.CheckedChanged += new System.EventHandler(chkEnableSuspendPointGBC_CheckedChanged);
			this.chkEnableRewindFeatureGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureGBC, "chkEnableRewindFeatureGBC");
			this.chkEnableRewindFeatureGBC.Name = "chkEnableRewindFeatureGBC";
			this.chkEnableRewindFeatureGBC.UseMnemonic = false;
			this.chkEnableRewindFeatureGBC.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureGBC.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureGBC_CheckedChanged);
			this.lblDefaultBottomScreenImageGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageGBC, "lblDefaultBottomScreenImageGBC");
			this.lblDefaultBottomScreenImageGBC.Name = "lblDefaultBottomScreenImageGBC";
			this.lblDefaultBottomScreenImageGBC.UseMnemonic = false;
			this.picBottomScreenPreviewGBC.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewGBC, "picBottomScreenPreviewGBC");
			this.picBottomScreenPreviewGBC.Name = "picBottomScreenPreviewGBC";
			this.picBottomScreenPreviewGBC.TabStop = false;
			this.comboBottomScreenGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenGBC, "comboBottomScreenGBC");
			this.comboBottomScreenGBC.Name = "comboBottomScreenGBC";
			this.comboBottomScreenGBC.SelectedIndexChanged += new System.EventHandler(comboBottomScreenGBC_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutGBC, "btnChangeDefaultButtonsLayoutGBC");
			this.btnChangeDefaultButtonsLayoutGBC.Name = "btnChangeDefaultButtonsLayoutGBC";
			this.btnChangeDefaultButtonsLayoutGBC.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutGBC.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutGBC.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutGBC_Click);
			this.panelScreenSizeGBC.Controls.Add(this.radPixelPerfectResolutionGBC);
			this.panelScreenSizeGBC.Controls.Add(this.radCustomResolutionGBC);
			this.panelScreenSizeGBC.Controls.Add(this.radRecommendedResolutionGBC);
			this.panelScreenSizeGBC.Controls.Add(this.radFullScreenResolutionGBC);
			componentResourceManager.ApplyResources(this.panelScreenSizeGBC, "panelScreenSizeGBC");
			this.panelScreenSizeGBC.Name = "panelScreenSizeGBC";
			this.radPixelPerfectResolutionGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionGBC, "radPixelPerfectResolutionGBC");
			this.radPixelPerfectResolutionGBC.Name = "radPixelPerfectResolutionGBC";
			this.radPixelPerfectResolutionGBC.UseMnemonic = false;
			this.radPixelPerfectResolutionGBC.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionGBC.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionGBC_CheckedChanged);
			this.radCustomResolutionGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionGBC, "radCustomResolutionGBC");
			this.radCustomResolutionGBC.Name = "radCustomResolutionGBC";
			this.radCustomResolutionGBC.UseMnemonic = false;
			this.radCustomResolutionGBC.UseVisualStyleBackColor = false;
			this.radCustomResolutionGBC.CheckedChanged += new System.EventHandler(radCustomResolutionGBC_CheckedChanged);
			this.radRecommendedResolutionGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionGBC, "radRecommendedResolutionGBC");
			this.radRecommendedResolutionGBC.Name = "radRecommendedResolutionGBC";
			this.radRecommendedResolutionGBC.UseMnemonic = false;
			this.radRecommendedResolutionGBC.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionGBC.CheckedChanged += new System.EventHandler(radRecommendedResolutionGBC_CheckedChanged);
			this.radFullScreenResolutionGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionGBC, "radFullScreenResolutionGBC");
			this.radFullScreenResolutionGBC.Name = "radFullScreenResolutionGBC";
			this.radFullScreenResolutionGBC.UseMnemonic = false;
			this.radFullScreenResolutionGBC.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionGBC.CheckedChanged += new System.EventHandler(radFullScreenResolutionGBC_CheckedChanged);
			this.lblDefaultScreenSizeGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeGBC, "lblDefaultScreenSizeGBC");
			this.lblDefaultScreenSizeGBC.Name = "lblDefaultScreenSizeGBC";
			this.lblDefaultScreenSizeGBC.UseMnemonic = false;
			this.lblCustomHeightGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightGBC, "lblCustomHeightGBC");
			this.lblCustomHeightGBC.Name = "lblCustomHeightGBC";
			this.lblCustomHeightGBC.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightGBC, "txtCustomResolutionHeightGBC");
			this.txtCustomResolutionHeightGBC.Name = "txtCustomResolutionHeightGBC";
			this.txtCustomResolutionHeightGBC.TextChanged += new System.EventHandler(txtCustomResolutionHeightGBC_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthGBC, "txtCustomResolutionWidthGBC");
			this.txtCustomResolutionWidthGBC.Name = "txtCustomResolutionWidthGBC";
			this.txtCustomResolutionWidthGBC.TextChanged += new System.EventHandler(txtCustomResolutionWidthGBC_TextChanged);
			this.lblCustomWidthGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthGBC, "lblCustomWidthGBC");
			this.lblCustomWidthGBC.Name = "lblCustomWidthGBC";
			this.lblCustomWidthGBC.UseMnemonic = false;
			this.lblDefaultInjectionMethodGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodGBC, "lblDefaultInjectionMethodGBC");
			this.lblDefaultInjectionMethodGBC.Name = "lblDefaultInjectionMethodGBC";
			this.lblDefaultInjectionMethodGBC.UseMnemonic = false;
			this.comboInjectionMethodGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodGBC, "comboInjectionMethodGBC");
			this.comboInjectionMethodGBC.Name = "comboInjectionMethodGBC";
			this.comboInjectionMethodGBC.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodGBC_SelectedIndexChanged);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.trkBannerTextBrightnessGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblActualTextBrightnessGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerTextBrightnessGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblCurrentDefaultBannerFont2GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerFont2GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.btnChangeDefaultBannerFont2GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblCurrentDefaultBannerFont1GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerFont1GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.btnChangeDefaultBannerFont1GBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerFrameStyleGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.comboDefaultBannerFrameStyleGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerFitGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.panelBannerFitGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.lblDefaultBannerColorGBC);
			this.groupDefaultBannerSettingsGBC.Controls.Add(this.picDefaultBannerColorGBC);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsGBC, "groupDefaultBannerSettingsGBC");
			this.groupDefaultBannerSettingsGBC.Name = "groupDefaultBannerSettingsGBC";
			this.groupDefaultBannerSettingsGBC.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessGBC, "trkBannerTextBrightnessGBC");
			this.trkBannerTextBrightnessGBC.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessGBC.LargeChange = 1;
			this.trkBannerTextBrightnessGBC.Maximum = 255;
			this.trkBannerTextBrightnessGBC.Name = "trkBannerTextBrightnessGBC";
			this.trkBannerTextBrightnessGBC.ValueChanged += new System.EventHandler(trkBannerTextBrightnessGBC_ValueChanged);
			this.lblActualTextBrightnessGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessGBC, "lblActualTextBrightnessGBC");
			this.lblActualTextBrightnessGBC.Name = "lblActualTextBrightnessGBC";
			this.lblDefaultBannerTextBrightnessGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessGBC, "lblDefaultBannerTextBrightnessGBC");
			this.lblDefaultBannerTextBrightnessGBC.Name = "lblDefaultBannerTextBrightnessGBC";
			this.lblDefaultBannerTextBrightnessGBC.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2GBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2GBC, "lblCurrentDefaultBannerFont2GBC");
			this.lblCurrentDefaultBannerFont2GBC.Name = "lblCurrentDefaultBannerFont2GBC";
			this.lblCurrentDefaultBannerFont2GBC.UseMnemonic = false;
			this.lblDefaultBannerFont2GBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2GBC, "lblDefaultBannerFont2GBC");
			this.lblDefaultBannerFont2GBC.Name = "lblDefaultBannerFont2GBC";
			this.lblDefaultBannerFont2GBC.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2GBC, "btnChangeDefaultBannerFont2GBC");
			this.btnChangeDefaultBannerFont2GBC.Name = "btnChangeDefaultBannerFont2GBC";
			this.btnChangeDefaultBannerFont2GBC.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2GBC.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2GBC.Click += new System.EventHandler(btnChangeDefaultBannerFont2GBC_Click);
			this.lblCurrentDefaultBannerFont1GBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1GBC, "lblCurrentDefaultBannerFont1GBC");
			this.lblCurrentDefaultBannerFont1GBC.Name = "lblCurrentDefaultBannerFont1GBC";
			this.lblCurrentDefaultBannerFont1GBC.UseMnemonic = false;
			this.lblDefaultBannerFont1GBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1GBC, "lblDefaultBannerFont1GBC");
			this.lblDefaultBannerFont1GBC.Name = "lblDefaultBannerFont1GBC";
			this.lblDefaultBannerFont1GBC.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1GBC, "btnChangeDefaultBannerFont1GBC");
			this.btnChangeDefaultBannerFont1GBC.Name = "btnChangeDefaultBannerFont1GBC";
			this.btnChangeDefaultBannerFont1GBC.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1GBC.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1GBC.Click += new System.EventHandler(btnChangeDefaultBannerFont1GBC_Click);
			this.lblDefaultBannerFrameStyleGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleGBC, "lblDefaultBannerFrameStyleGBC");
			this.lblDefaultBannerFrameStyleGBC.Name = "lblDefaultBannerFrameStyleGBC";
			this.lblDefaultBannerFrameStyleGBC.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleGBC, "comboDefaultBannerFrameStyleGBC");
			this.comboDefaultBannerFrameStyleGBC.Name = "comboDefaultBannerFrameStyleGBC";
			this.comboDefaultBannerFrameStyleGBC.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleGBC_SelectedIndexChanged);
			this.lblDefaultBannerFitGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitGBC, "lblDefaultBannerFitGBC");
			this.lblDefaultBannerFitGBC.Name = "lblDefaultBannerFitGBC";
			this.lblDefaultBannerFitGBC.UseMnemonic = false;
			this.panelBannerFitGBC.Controls.Add(this.radFitBannerByWidthGBC);
			this.panelBannerFitGBC.Controls.Add(this.radFitBannerByHeightGBC);
			componentResourceManager.ApplyResources(this.panelBannerFitGBC, "panelBannerFitGBC");
			this.panelBannerFitGBC.Name = "panelBannerFitGBC";
			this.radFitBannerByWidthGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthGBC, "radFitBannerByWidthGBC");
			this.radFitBannerByWidthGBC.Name = "radFitBannerByWidthGBC";
			this.radFitBannerByWidthGBC.UseMnemonic = false;
			this.radFitBannerByWidthGBC.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthGBC.CheckedChanged += new System.EventHandler(radFitBannerByWidthGBC_CheckedChanged);
			this.radFitBannerByHeightGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightGBC, "radFitBannerByHeightGBC");
			this.radFitBannerByHeightGBC.Name = "radFitBannerByHeightGBC";
			this.radFitBannerByHeightGBC.UseMnemonic = false;
			this.radFitBannerByHeightGBC.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightGBC.CheckedChanged += new System.EventHandler(radFitBannerByHeightGBC_CheckedChanged);
			this.lblDefaultBannerColorGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorGBC, "lblDefaultBannerColorGBC");
			this.lblDefaultBannerColorGBC.Name = "lblDefaultBannerColorGBC";
			this.lblDefaultBannerColorGBC.UseMnemonic = false;
			this.picDefaultBannerColorGBC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorGBC.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorGBC, "picDefaultBannerColorGBC");
			this.picDefaultBannerColorGBC.Name = "picDefaultBannerColorGBC";
			this.picDefaultBannerColorGBC.TabStop = false;
			this.picDefaultBannerColorGBC.Click += new System.EventHandler(picDefaultBannerColorGBC_Click);
			this.groupDefaultIconSettingsGBC.Controls.Add(this.lblDefaultIconFrameStyleGBC);
			this.groupDefaultIconSettingsGBC.Controls.Add(this.comboDefaultIconFrameStyleGBC);
			this.groupDefaultIconSettingsGBC.Controls.Add(this.lblDefaultIconFitGBC);
			this.groupDefaultIconSettingsGBC.Controls.Add(this.panelIconFitGBC);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsGBC, "groupDefaultIconSettingsGBC");
			this.groupDefaultIconSettingsGBC.Name = "groupDefaultIconSettingsGBC";
			this.groupDefaultIconSettingsGBC.TabStop = false;
			this.lblDefaultIconFrameStyleGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleGBC, "lblDefaultIconFrameStyleGBC");
			this.lblDefaultIconFrameStyleGBC.Name = "lblDefaultIconFrameStyleGBC";
			this.lblDefaultIconFrameStyleGBC.UseMnemonic = false;
			this.comboDefaultIconFrameStyleGBC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleGBC.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleGBC, "comboDefaultIconFrameStyleGBC");
			this.comboDefaultIconFrameStyleGBC.Name = "comboDefaultIconFrameStyleGBC";
			this.comboDefaultIconFrameStyleGBC.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleGBC_SelectedIndexChanged);
			this.lblDefaultIconFitGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitGBC, "lblDefaultIconFitGBC");
			this.lblDefaultIconFitGBC.Name = "lblDefaultIconFitGBC";
			this.lblDefaultIconFitGBC.UseMnemonic = false;
			this.panelIconFitGBC.Controls.Add(this.radFitIconByWidthGBC);
			this.panelIconFitGBC.Controls.Add(this.radFitIconByHeightGBC);
			componentResourceManager.ApplyResources(this.panelIconFitGBC, "panelIconFitGBC");
			this.panelIconFitGBC.Name = "panelIconFitGBC";
			this.radFitIconByWidthGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthGBC, "radFitIconByWidthGBC");
			this.radFitIconByWidthGBC.Name = "radFitIconByWidthGBC";
			this.radFitIconByWidthGBC.UseMnemonic = false;
			this.radFitIconByWidthGBC.UseVisualStyleBackColor = false;
			this.radFitIconByWidthGBC.CheckedChanged += new System.EventHandler(radFitIconByWidthGBC_CheckedChanged);
			this.radFitIconByHeightGBC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightGBC, "radFitIconByHeightGBC");
			this.radFitIconByHeightGBC.Name = "radFitIconByHeightGBC";
			this.radFitIconByHeightGBC.UseMnemonic = false;
			this.radFitIconByHeightGBC.UseVisualStyleBackColor = false;
			this.radFitIconByHeightGBC.CheckedChanged += new System.EventHandler(radFitIconByHeightGBC_CheckedChanged);
			this.tabGBA.Controls.Add(this.groupDefaultContentOptionsGBA);
			this.tabGBA.Controls.Add(this.groupDefaultBannerSettingsGBA);
			this.tabGBA.Controls.Add(this.groupDefaultIconSettingsGBA);
			componentResourceManager.ApplyResources(this.tabGBA, "tabGBA");
			this.tabGBA.Name = "tabGBA";
			this.tabGBA.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsGBA.Controls.Add(this.panelDefaultSleepAndResetPatchGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.comboDefaultColorConfigGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.trkDefaultGhostingGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblActualGhostingGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblDefaultColorConfigGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.btnChangeDefaultCoreOptionsGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.chkEnableBilinearFilterGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.picBottomScreenPreviewGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.comboBottomScreenGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.btnChangeDefaultButtonsLayoutGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.panelScreenSizeGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblDefaultScreenSizeGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblCustomHeightGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.txtCustomResolutionHeightGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.txtCustomResolutionWidthGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblCustomWidthGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblDefaultInjectionMethodGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.comboInjectionMethodGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.chkEnableSuspendPointGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.chkEnableRewindFeatureGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblDefaultGhostingGBA);
			this.groupDefaultContentOptionsGBA.Controls.Add(this.lblDefaultBottomScreenImageGBA);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsGBA, "groupDefaultContentOptionsGBA");
			this.groupDefaultContentOptionsGBA.Name = "groupDefaultContentOptionsGBA";
			this.groupDefaultContentOptionsGBA.TabStop = false;
			this.panelDefaultSleepAndResetPatchGBA.BackColor = System.Drawing.Color.Transparent;
			this.panelDefaultSleepAndResetPatchGBA.Controls.Add(this.panelSleepPatchButtonCombo);
			this.panelDefaultSleepAndResetPatchGBA.Controls.Add(this.panelRebootPatchButtonCombo);
			this.panelDefaultSleepAndResetPatchGBA.Controls.Add(this.chkApplySleepPatch);
			this.panelDefaultSleepAndResetPatchGBA.Controls.Add(this.chkApplyRebootPatch);
			componentResourceManager.ApplyResources(this.panelDefaultSleepAndResetPatchGBA, "panelDefaultSleepAndResetPatchGBA");
			this.panelDefaultSleepAndResetPatchGBA.Name = "panelDefaultSleepAndResetPatchGBA";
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
			this.chkSleepButtonR.BackColor = System.Drawing.Color.Transparent;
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
			componentResourceManager.ApplyResources(this.chkSleepButtonDown, "chkSleepButtonDown");
			this.chkSleepButtonDown.Name = "chkSleepButtonDown";
			this.chkSleepButtonDown.UseMnemonic = false;
			this.chkSleepButtonDown.UseVisualStyleBackColor = false;
			this.chkSleepButtonDown.CheckedChanged += new System.EventHandler(chkSleepButtonDown_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonUp, "chkSleepButtonUp");
			this.chkSleepButtonUp.Name = "chkSleepButtonUp";
			this.chkSleepButtonUp.UseMnemonic = false;
			this.chkSleepButtonUp.UseVisualStyleBackColor = false;
			this.chkSleepButtonUp.CheckedChanged += new System.EventHandler(chkSleepButtonUp_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonLeft, "chkSleepButtonLeft");
			this.chkSleepButtonLeft.Name = "chkSleepButtonLeft";
			this.chkSleepButtonLeft.UseMnemonic = false;
			this.chkSleepButtonLeft.UseVisualStyleBackColor = false;
			this.chkSleepButtonLeft.CheckedChanged += new System.EventHandler(chkSleepButtonLeft_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonRight, "chkSleepButtonRight");
			this.chkSleepButtonRight.Name = "chkSleepButtonRight";
			this.chkSleepButtonRight.UseMnemonic = false;
			this.chkSleepButtonRight.UseVisualStyleBackColor = false;
			this.chkSleepButtonRight.CheckedChanged += new System.EventHandler(chkSleepButtonRight_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonStart, "chkSleepButtonStart");
			this.chkSleepButtonStart.Name = "chkSleepButtonStart";
			this.chkSleepButtonStart.UseMnemonic = false;
			this.chkSleepButtonStart.UseVisualStyleBackColor = false;
			this.chkSleepButtonStart.CheckedChanged += new System.EventHandler(chkSleepButtonStart_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkSleepButtonSelect, "chkSleepButtonSelect");
			this.chkSleepButtonSelect.Name = "chkSleepButtonSelect";
			this.chkSleepButtonSelect.UseMnemonic = false;
			this.chkSleepButtonSelect.UseVisualStyleBackColor = false;
			this.chkSleepButtonSelect.CheckedChanged += new System.EventHandler(chkSleepButtonSelect_CheckedChanged);
			this.chkSleepButtonB.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkSleepButtonB, "chkSleepButtonB");
			this.chkSleepButtonB.Name = "chkSleepButtonB";
			this.chkSleepButtonB.UseMnemonic = false;
			this.chkSleepButtonB.UseVisualStyleBackColor = false;
			this.chkSleepButtonB.CheckedChanged += new System.EventHandler(chkSleepButtonB_CheckedChanged);
			componentResourceManager.ApplyResources(this.chkWakeUpButtonL, "chkWakeUpButtonL");
			this.chkWakeUpButtonL.Name = "chkWakeUpButtonL";
			this.chkWakeUpButtonL.UseMnemonic = false;
			this.chkWakeUpButtonL.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonL.CheckedChanged += new System.EventHandler(chkWakeUpButtonL_CheckedChanged);
			this.lblWakeUpButtonCombo.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblWakeUpButtonCombo, "lblWakeUpButtonCombo");
			this.lblWakeUpButtonCombo.Name = "lblWakeUpButtonCombo";
			componentResourceManager.ApplyResources(this.chkWakeUpButtonR, "chkWakeUpButtonR");
			this.chkWakeUpButtonR.Name = "chkWakeUpButtonR";
			this.chkWakeUpButtonR.UseMnemonic = false;
			this.chkWakeUpButtonR.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonR.CheckedChanged += new System.EventHandler(chkWakeUpButtonR_CheckedChanged);
			this.lblSleepButtonCombo.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblSleepButtonCombo, "lblSleepButtonCombo");
			this.lblSleepButtonCombo.Name = "lblSleepButtonCombo";
			componentResourceManager.ApplyResources(this.chkWakeUpButtonDown, "chkWakeUpButtonDown");
			this.chkWakeUpButtonDown.Name = "chkWakeUpButtonDown";
			this.chkWakeUpButtonDown.UseMnemonic = false;
			this.chkWakeUpButtonDown.UseVisualStyleBackColor = false;
			this.chkWakeUpButtonDown.CheckedChanged += new System.EventHandler(chkWakeUpButtonDown_CheckedChanged);
			this.chkSleepButtonA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkSleepButtonA, "chkSleepButtonA");
			this.chkSleepButtonA.Name = "chkSleepButtonA";
			this.chkSleepButtonA.UseMnemonic = false;
			this.chkSleepButtonA.UseVisualStyleBackColor = false;
			this.chkSleepButtonA.CheckedChanged += new System.EventHandler(chkSleepButtonA_CheckedChanged);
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
			this.lblRebootButtonCombo.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblRebootButtonCombo, "lblRebootButtonCombo");
			this.lblRebootButtonCombo.Name = "lblRebootButtonCombo";
			this.chkRebootButtonA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkRebootButtonA, "chkRebootButtonA");
			this.chkRebootButtonA.Name = "chkRebootButtonA";
			this.chkRebootButtonA.UseMnemonic = false;
			this.chkRebootButtonA.UseVisualStyleBackColor = false;
			this.chkRebootButtonA.CheckedChanged += new System.EventHandler(chkRebootButtonA_CheckedChanged);
			this.chkApplySleepPatch.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkApplySleepPatch, "chkApplySleepPatch");
			this.chkApplySleepPatch.Name = "chkApplySleepPatch";
			this.chkApplySleepPatch.UseMnemonic = false;
			this.chkApplySleepPatch.UseVisualStyleBackColor = false;
			this.chkApplySleepPatch.CheckedChanged += new System.EventHandler(chkApplySleepPatch_CheckedChanged);
			this.chkApplyRebootPatch.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkApplyRebootPatch, "chkApplyRebootPatch");
			this.chkApplyRebootPatch.Name = "chkApplyRebootPatch";
			this.chkApplyRebootPatch.UseMnemonic = false;
			this.chkApplyRebootPatch.UseVisualStyleBackColor = false;
			this.chkApplyRebootPatch.CheckedChanged += new System.EventHandler(chkApplyRebootPatch_CheckedChanged);
			this.comboDefaultColorConfigGBA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultColorConfigGBA.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultColorConfigGBA, "comboDefaultColorConfigGBA");
			this.comboDefaultColorConfigGBA.Name = "comboDefaultColorConfigGBA";
			this.comboDefaultColorConfigGBA.SelectedIndexChanged += new System.EventHandler(comboDefaultColorConfigGBA_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.trkDefaultGhostingGBA, "trkDefaultGhostingGBA");
			this.trkDefaultGhostingGBA.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkDefaultGhostingGBA.LargeChange = 1;
			this.trkDefaultGhostingGBA.Maximum = 254;
			this.trkDefaultGhostingGBA.Name = "trkDefaultGhostingGBA";
			this.trkDefaultGhostingGBA.ValueChanged += new System.EventHandler(trkDefaultGhostingGBA_ValueChanged);
			this.lblActualGhostingGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualGhostingGBA, "lblActualGhostingGBA");
			this.lblActualGhostingGBA.Name = "lblActualGhostingGBA";
			this.lblDefaultColorConfigGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultColorConfigGBA, "lblDefaultColorConfigGBA");
			this.lblDefaultColorConfigGBA.Name = "lblDefaultColorConfigGBA";
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsGBA, "btnChangeDefaultCoreOptionsGBA");
			this.btnChangeDefaultCoreOptionsGBA.Name = "btnChangeDefaultCoreOptionsGBA";
			this.btnChangeDefaultCoreOptionsGBA.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsGBA.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsGBA.Click += new System.EventHandler(btnChangeDefaultCoreOptionsGBA_Click);
			this.chkEnableBilinearFilterGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterGBA, "chkEnableBilinearFilterGBA");
			this.chkEnableBilinearFilterGBA.Name = "chkEnableBilinearFilterGBA";
			this.chkEnableBilinearFilterGBA.UseMnemonic = false;
			this.chkEnableBilinearFilterGBA.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterGBA.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterGBA_CheckedChanged);
			this.picBottomScreenPreviewGBA.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewGBA, "picBottomScreenPreviewGBA");
			this.picBottomScreenPreviewGBA.Name = "picBottomScreenPreviewGBA";
			this.picBottomScreenPreviewGBA.TabStop = false;
			this.comboBottomScreenGBA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenGBA.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenGBA, "comboBottomScreenGBA");
			this.comboBottomScreenGBA.Name = "comboBottomScreenGBA";
			this.comboBottomScreenGBA.SelectedIndexChanged += new System.EventHandler(comboBottomScreenGBA_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutGBA, "btnChangeDefaultButtonsLayoutGBA");
			this.btnChangeDefaultButtonsLayoutGBA.Name = "btnChangeDefaultButtonsLayoutGBA";
			this.btnChangeDefaultButtonsLayoutGBA.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutGBA.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutGBA.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutGBA_Click);
			this.panelScreenSizeGBA.Controls.Add(this.radPixelPerfectResolutionGBA);
			this.panelScreenSizeGBA.Controls.Add(this.radCustomResolutionGBA);
			this.panelScreenSizeGBA.Controls.Add(this.radRecommendedResolutionGBA);
			this.panelScreenSizeGBA.Controls.Add(this.radFullScreenResolutionGBA);
			componentResourceManager.ApplyResources(this.panelScreenSizeGBA, "panelScreenSizeGBA");
			this.panelScreenSizeGBA.Name = "panelScreenSizeGBA";
			this.radPixelPerfectResolutionGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionGBA, "radPixelPerfectResolutionGBA");
			this.radPixelPerfectResolutionGBA.Name = "radPixelPerfectResolutionGBA";
			this.radPixelPerfectResolutionGBA.UseMnemonic = false;
			this.radPixelPerfectResolutionGBA.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionGBA.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionGBA_CheckedChanged);
			this.radCustomResolutionGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionGBA, "radCustomResolutionGBA");
			this.radCustomResolutionGBA.Name = "radCustomResolutionGBA";
			this.radCustomResolutionGBA.UseMnemonic = false;
			this.radCustomResolutionGBA.UseVisualStyleBackColor = false;
			this.radCustomResolutionGBA.CheckedChanged += new System.EventHandler(radCustomResolutionGBA_CheckedChanged);
			this.radRecommendedResolutionGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionGBA, "radRecommendedResolutionGBA");
			this.radRecommendedResolutionGBA.Name = "radRecommendedResolutionGBA";
			this.radRecommendedResolutionGBA.UseMnemonic = false;
			this.radRecommendedResolutionGBA.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionGBA.CheckedChanged += new System.EventHandler(radRecommendedResolutionGBA_CheckedChanged);
			this.radFullScreenResolutionGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionGBA, "radFullScreenResolutionGBA");
			this.radFullScreenResolutionGBA.Name = "radFullScreenResolutionGBA";
			this.radFullScreenResolutionGBA.UseMnemonic = false;
			this.radFullScreenResolutionGBA.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionGBA.CheckedChanged += new System.EventHandler(radFullScreenResolutionGBA_CheckedChanged);
			this.lblDefaultScreenSizeGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeGBA, "lblDefaultScreenSizeGBA");
			this.lblDefaultScreenSizeGBA.Name = "lblDefaultScreenSizeGBA";
			this.lblDefaultScreenSizeGBA.UseMnemonic = false;
			this.lblCustomHeightGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightGBA, "lblCustomHeightGBA");
			this.lblCustomHeightGBA.Name = "lblCustomHeightGBA";
			this.lblCustomHeightGBA.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightGBA, "txtCustomResolutionHeightGBA");
			this.txtCustomResolutionHeightGBA.Name = "txtCustomResolutionHeightGBA";
			this.txtCustomResolutionHeightGBA.TextChanged += new System.EventHandler(txtCustomResolutionHeightGBA_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthGBA, "txtCustomResolutionWidthGBA");
			this.txtCustomResolutionWidthGBA.Name = "txtCustomResolutionWidthGBA";
			this.txtCustomResolutionWidthGBA.TextChanged += new System.EventHandler(txtCustomResolutionWidthGBA_TextChanged);
			this.lblCustomWidthGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthGBA, "lblCustomWidthGBA");
			this.lblCustomWidthGBA.Name = "lblCustomWidthGBA";
			this.lblCustomWidthGBA.UseMnemonic = false;
			this.lblDefaultInjectionMethodGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodGBA, "lblDefaultInjectionMethodGBA");
			this.lblDefaultInjectionMethodGBA.Name = "lblDefaultInjectionMethodGBA";
			this.lblDefaultInjectionMethodGBA.UseMnemonic = false;
			this.comboInjectionMethodGBA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodGBA.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodGBA, "comboInjectionMethodGBA");
			this.comboInjectionMethodGBA.Name = "comboInjectionMethodGBA";
			this.comboInjectionMethodGBA.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodGBA_SelectedIndexChanged);
			this.chkEnableSuspendPointGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointGBA, "chkEnableSuspendPointGBA");
			this.chkEnableSuspendPointGBA.Name = "chkEnableSuspendPointGBA";
			this.chkEnableSuspendPointGBA.UseMnemonic = false;
			this.chkEnableSuspendPointGBA.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointGBA.CheckedChanged += new System.EventHandler(chkEnableSuspendPointGBA_CheckedChanged);
			this.chkEnableRewindFeatureGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureGBA, "chkEnableRewindFeatureGBA");
			this.chkEnableRewindFeatureGBA.Name = "chkEnableRewindFeatureGBA";
			this.chkEnableRewindFeatureGBA.UseMnemonic = false;
			this.chkEnableRewindFeatureGBA.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureGBA.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureGBA_CheckedChanged);
			this.lblDefaultGhostingGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultGhostingGBA, "lblDefaultGhostingGBA");
			this.lblDefaultGhostingGBA.Name = "lblDefaultGhostingGBA";
			this.lblDefaultBottomScreenImageGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageGBA, "lblDefaultBottomScreenImageGBA");
			this.lblDefaultBottomScreenImageGBA.Name = "lblDefaultBottomScreenImageGBA";
			this.lblDefaultBottomScreenImageGBA.UseMnemonic = false;
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.trkBannerTextBrightnessGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblActualTextBrightnessGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerTextBrightnessGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblCurrentDefaultBannerFont2GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerFont2GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.btnChangeDefaultBannerFont2GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblCurrentDefaultBannerFont1GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerFont1GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.btnChangeDefaultBannerFont1GBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerFrameStyleGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.comboDefaultBannerFrameStyleGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerFitGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.panelBannerFitGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.lblDefaultBannerColorGBA);
			this.groupDefaultBannerSettingsGBA.Controls.Add(this.picDefaultBannerColorGBA);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsGBA, "groupDefaultBannerSettingsGBA");
			this.groupDefaultBannerSettingsGBA.Name = "groupDefaultBannerSettingsGBA";
			this.groupDefaultBannerSettingsGBA.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessGBA, "trkBannerTextBrightnessGBA");
			this.trkBannerTextBrightnessGBA.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessGBA.LargeChange = 1;
			this.trkBannerTextBrightnessGBA.Maximum = 255;
			this.trkBannerTextBrightnessGBA.Name = "trkBannerTextBrightnessGBA";
			this.trkBannerTextBrightnessGBA.ValueChanged += new System.EventHandler(trkBannerTextBrightnessGBA_ValueChanged);
			this.lblActualTextBrightnessGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessGBA, "lblActualTextBrightnessGBA");
			this.lblActualTextBrightnessGBA.Name = "lblActualTextBrightnessGBA";
			this.lblDefaultBannerTextBrightnessGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessGBA, "lblDefaultBannerTextBrightnessGBA");
			this.lblDefaultBannerTextBrightnessGBA.Name = "lblDefaultBannerTextBrightnessGBA";
			this.lblDefaultBannerTextBrightnessGBA.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2GBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2GBA, "lblCurrentDefaultBannerFont2GBA");
			this.lblCurrentDefaultBannerFont2GBA.Name = "lblCurrentDefaultBannerFont2GBA";
			this.lblCurrentDefaultBannerFont2GBA.UseMnemonic = false;
			this.lblDefaultBannerFont2GBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2GBA, "lblDefaultBannerFont2GBA");
			this.lblDefaultBannerFont2GBA.Name = "lblDefaultBannerFont2GBA";
			this.lblDefaultBannerFont2GBA.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2GBA, "btnChangeDefaultBannerFont2GBA");
			this.btnChangeDefaultBannerFont2GBA.Name = "btnChangeDefaultBannerFont2GBA";
			this.btnChangeDefaultBannerFont2GBA.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2GBA.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2GBA.Click += new System.EventHandler(btnChangeDefaultBannerFont2GBA_Click);
			this.lblCurrentDefaultBannerFont1GBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1GBA, "lblCurrentDefaultBannerFont1GBA");
			this.lblCurrentDefaultBannerFont1GBA.Name = "lblCurrentDefaultBannerFont1GBA";
			this.lblCurrentDefaultBannerFont1GBA.UseMnemonic = false;
			this.lblDefaultBannerFont1GBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1GBA, "lblDefaultBannerFont1GBA");
			this.lblDefaultBannerFont1GBA.Name = "lblDefaultBannerFont1GBA";
			this.lblDefaultBannerFont1GBA.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1GBA, "btnChangeDefaultBannerFont1GBA");
			this.btnChangeDefaultBannerFont1GBA.Name = "btnChangeDefaultBannerFont1GBA";
			this.btnChangeDefaultBannerFont1GBA.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1GBA.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1GBA.Click += new System.EventHandler(btnChangeDefaultBannerFont1GBA_Click);
			this.lblDefaultBannerFrameStyleGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleGBA, "lblDefaultBannerFrameStyleGBA");
			this.lblDefaultBannerFrameStyleGBA.Name = "lblDefaultBannerFrameStyleGBA";
			this.lblDefaultBannerFrameStyleGBA.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleGBA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleGBA.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleGBA, "comboDefaultBannerFrameStyleGBA");
			this.comboDefaultBannerFrameStyleGBA.Name = "comboDefaultBannerFrameStyleGBA";
			this.comboDefaultBannerFrameStyleGBA.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleGBA_SelectedIndexChanged);
			this.lblDefaultBannerFitGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitGBA, "lblDefaultBannerFitGBA");
			this.lblDefaultBannerFitGBA.Name = "lblDefaultBannerFitGBA";
			this.lblDefaultBannerFitGBA.UseMnemonic = false;
			this.panelBannerFitGBA.Controls.Add(this.radFitBannerByWidthGBA);
			this.panelBannerFitGBA.Controls.Add(this.radFitBannerByHeightGBA);
			componentResourceManager.ApplyResources(this.panelBannerFitGBA, "panelBannerFitGBA");
			this.panelBannerFitGBA.Name = "panelBannerFitGBA";
			this.radFitBannerByWidthGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthGBA, "radFitBannerByWidthGBA");
			this.radFitBannerByWidthGBA.Name = "radFitBannerByWidthGBA";
			this.radFitBannerByWidthGBA.UseMnemonic = false;
			this.radFitBannerByWidthGBA.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthGBA.CheckedChanged += new System.EventHandler(radFitBannerByWidthGBA_CheckedChanged);
			this.radFitBannerByHeightGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightGBA, "radFitBannerByHeightGBA");
			this.radFitBannerByHeightGBA.Name = "radFitBannerByHeightGBA";
			this.radFitBannerByHeightGBA.UseMnemonic = false;
			this.radFitBannerByHeightGBA.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightGBA.CheckedChanged += new System.EventHandler(radFitBannerByHeightGBA_CheckedChanged);
			this.lblDefaultBannerColorGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorGBA, "lblDefaultBannerColorGBA");
			this.lblDefaultBannerColorGBA.Name = "lblDefaultBannerColorGBA";
			this.lblDefaultBannerColorGBA.UseMnemonic = false;
			this.picDefaultBannerColorGBA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorGBA.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorGBA, "picDefaultBannerColorGBA");
			this.picDefaultBannerColorGBA.Name = "picDefaultBannerColorGBA";
			this.picDefaultBannerColorGBA.TabStop = false;
			this.picDefaultBannerColorGBA.Click += new System.EventHandler(picDefaultBannerColorGBA_Click);
			this.groupDefaultIconSettingsGBA.Controls.Add(this.lblDefaultIconFrameStyleGBA);
			this.groupDefaultIconSettingsGBA.Controls.Add(this.comboDefaultIconFrameStyleGBA);
			this.groupDefaultIconSettingsGBA.Controls.Add(this.lblDefaultIconFitGBA);
			this.groupDefaultIconSettingsGBA.Controls.Add(this.panelIconFitGBA);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsGBA, "groupDefaultIconSettingsGBA");
			this.groupDefaultIconSettingsGBA.Name = "groupDefaultIconSettingsGBA";
			this.groupDefaultIconSettingsGBA.TabStop = false;
			this.lblDefaultIconFrameStyleGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleGBA, "lblDefaultIconFrameStyleGBA");
			this.lblDefaultIconFrameStyleGBA.Name = "lblDefaultIconFrameStyleGBA";
			this.lblDefaultIconFrameStyleGBA.UseMnemonic = false;
			this.comboDefaultIconFrameStyleGBA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleGBA.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleGBA, "comboDefaultIconFrameStyleGBA");
			this.comboDefaultIconFrameStyleGBA.Name = "comboDefaultIconFrameStyleGBA";
			this.comboDefaultIconFrameStyleGBA.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleGBA_SelectedIndexChanged);
			this.lblDefaultIconFitGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitGBA, "lblDefaultIconFitGBA");
			this.lblDefaultIconFitGBA.Name = "lblDefaultIconFitGBA";
			this.lblDefaultIconFitGBA.UseMnemonic = false;
			this.panelIconFitGBA.Controls.Add(this.radFitIconByWidthGBA);
			this.panelIconFitGBA.Controls.Add(this.radFitIconByHeightGBA);
			componentResourceManager.ApplyResources(this.panelIconFitGBA, "panelIconFitGBA");
			this.panelIconFitGBA.Name = "panelIconFitGBA";
			this.radFitIconByWidthGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthGBA, "radFitIconByWidthGBA");
			this.radFitIconByWidthGBA.Name = "radFitIconByWidthGBA";
			this.radFitIconByWidthGBA.UseMnemonic = false;
			this.radFitIconByWidthGBA.UseVisualStyleBackColor = false;
			this.radFitIconByWidthGBA.CheckedChanged += new System.EventHandler(radFitIconByWidthGBA_CheckedChanged);
			this.radFitIconByHeightGBA.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightGBA, "radFitIconByHeightGBA");
			this.radFitIconByHeightGBA.Name = "radFitIconByHeightGBA";
			this.radFitIconByHeightGBA.UseMnemonic = false;
			this.radFitIconByHeightGBA.UseVisualStyleBackColor = false;
			this.radFitIconByHeightGBA.CheckedChanged += new System.EventHandler(radFitIconByHeightGBA_CheckedChanged);
			this.tabGEN.Controls.Add(this.groupDefaultContentOptionsGEN);
			this.tabGEN.Controls.Add(this.groupDefaultBannerSettingsGEN);
			this.tabGEN.Controls.Add(this.groupDefaultIconSettingsGEN);
			componentResourceManager.ApplyResources(this.tabGEN, "tabGEN");
			this.tabGEN.Name = "tabGEN";
			this.tabGEN.UseVisualStyleBackColor = true;
			this.groupDefaultContentOptionsGEN.Controls.Add(this.btnChangeDefaultCoreOptionsGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.chkEnableBilinearFilterGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.lblDefaultBottomScreenImageGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.picBottomScreenPreviewGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.comboBottomScreenGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.btnChangeDefaultButtonsLayoutGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.panelScreenSizeGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.lblDefaultScreenSizeGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.lblCustomHeightGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.txtCustomResolutionHeightGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.txtCustomResolutionWidthGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.lblCustomWidthGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.lblDefaultInjectionMethodGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.comboInjectionMethodGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.chkEnableSuspendPointGEN);
			this.groupDefaultContentOptionsGEN.Controls.Add(this.chkEnableRewindFeatureGEN);
			componentResourceManager.ApplyResources(this.groupDefaultContentOptionsGEN, "groupDefaultContentOptionsGEN");
			this.groupDefaultContentOptionsGEN.Name = "groupDefaultContentOptionsGEN";
			this.groupDefaultContentOptionsGEN.TabStop = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultCoreOptionsGEN, "btnChangeDefaultCoreOptionsGEN");
			this.btnChangeDefaultCoreOptionsGEN.Name = "btnChangeDefaultCoreOptionsGEN";
			this.btnChangeDefaultCoreOptionsGEN.UseMnemonic = false;
			this.btnChangeDefaultCoreOptionsGEN.UseVisualStyleBackColor = true;
			this.btnChangeDefaultCoreOptionsGEN.Click += new System.EventHandler(btnChangeDefaultCoreOptionsGEN_Click);
			this.chkEnableBilinearFilterGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableBilinearFilterGEN, "chkEnableBilinearFilterGEN");
			this.chkEnableBilinearFilterGEN.Name = "chkEnableBilinearFilterGEN";
			this.chkEnableBilinearFilterGEN.UseMnemonic = false;
			this.chkEnableBilinearFilterGEN.UseVisualStyleBackColor = false;
			this.chkEnableBilinearFilterGEN.CheckedChanged += new System.EventHandler(chkEnableBilinearFilterGEN_CheckedChanged);
			this.lblDefaultBottomScreenImageGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBottomScreenImageGEN, "lblDefaultBottomScreenImageGEN");
			this.lblDefaultBottomScreenImageGEN.Name = "lblDefaultBottomScreenImageGEN";
			this.lblDefaultBottomScreenImageGEN.UseMnemonic = false;
			this.picBottomScreenPreviewGEN.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreviewGEN, "picBottomScreenPreviewGEN");
			this.picBottomScreenPreviewGEN.Name = "picBottomScreenPreviewGEN";
			this.picBottomScreenPreviewGEN.TabStop = false;
			this.comboBottomScreenGEN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBottomScreenGEN.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBottomScreenGEN, "comboBottomScreenGEN");
			this.comboBottomScreenGEN.Name = "comboBottomScreenGEN";
			this.comboBottomScreenGEN.SelectedIndexChanged += new System.EventHandler(comboBottomScreenGEN_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.btnChangeDefaultButtonsLayoutGEN, "btnChangeDefaultButtonsLayoutGEN");
			this.btnChangeDefaultButtonsLayoutGEN.Name = "btnChangeDefaultButtonsLayoutGEN";
			this.btnChangeDefaultButtonsLayoutGEN.UseMnemonic = false;
			this.btnChangeDefaultButtonsLayoutGEN.UseVisualStyleBackColor = true;
			this.btnChangeDefaultButtonsLayoutGEN.Click += new System.EventHandler(btnChangeDefaultButtonsLayoutGEN_Click);
			this.panelScreenSizeGEN.Controls.Add(this.radPixelPerfectResolutionGEN);
			this.panelScreenSizeGEN.Controls.Add(this.radCustomResolutionGEN);
			this.panelScreenSizeGEN.Controls.Add(this.radRecommendedResolutionGEN);
			this.panelScreenSizeGEN.Controls.Add(this.radFullScreenResolutionGEN);
			componentResourceManager.ApplyResources(this.panelScreenSizeGEN, "panelScreenSizeGEN");
			this.panelScreenSizeGEN.Name = "panelScreenSizeGEN";
			this.radPixelPerfectResolutionGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radPixelPerfectResolutionGEN, "radPixelPerfectResolutionGEN");
			this.radPixelPerfectResolutionGEN.Name = "radPixelPerfectResolutionGEN";
			this.radPixelPerfectResolutionGEN.UseMnemonic = false;
			this.radPixelPerfectResolutionGEN.UseVisualStyleBackColor = false;
			this.radPixelPerfectResolutionGEN.CheckedChanged += new System.EventHandler(radPixelPerfectResolutionGEN_CheckedChanged);
			this.radCustomResolutionGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radCustomResolutionGEN, "radCustomResolutionGEN");
			this.radCustomResolutionGEN.Name = "radCustomResolutionGEN";
			this.radCustomResolutionGEN.UseMnemonic = false;
			this.radCustomResolutionGEN.UseVisualStyleBackColor = false;
			this.radCustomResolutionGEN.CheckedChanged += new System.EventHandler(radCustomResolutionGEN_CheckedChanged);
			this.radRecommendedResolutionGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radRecommendedResolutionGEN, "radRecommendedResolutionGEN");
			this.radRecommendedResolutionGEN.Name = "radRecommendedResolutionGEN";
			this.radRecommendedResolutionGEN.UseMnemonic = false;
			this.radRecommendedResolutionGEN.UseVisualStyleBackColor = false;
			this.radRecommendedResolutionGEN.CheckedChanged += new System.EventHandler(radRecommendedResolutionGEN_CheckedChanged);
			this.radFullScreenResolutionGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFullScreenResolutionGEN, "radFullScreenResolutionGEN");
			this.radFullScreenResolutionGEN.Name = "radFullScreenResolutionGEN";
			this.radFullScreenResolutionGEN.UseMnemonic = false;
			this.radFullScreenResolutionGEN.UseVisualStyleBackColor = false;
			this.radFullScreenResolutionGEN.CheckedChanged += new System.EventHandler(radFullScreenResolutionGEN_CheckedChanged);
			this.lblDefaultScreenSizeGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultScreenSizeGEN, "lblDefaultScreenSizeGEN");
			this.lblDefaultScreenSizeGEN.Name = "lblDefaultScreenSizeGEN";
			this.lblDefaultScreenSizeGEN.UseMnemonic = false;
			this.lblCustomHeightGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomHeightGEN, "lblCustomHeightGEN");
			this.lblCustomHeightGEN.Name = "lblCustomHeightGEN";
			this.lblCustomHeightGEN.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCustomResolutionHeightGEN, "txtCustomResolutionHeightGEN");
			this.txtCustomResolutionHeightGEN.Name = "txtCustomResolutionHeightGEN";
			this.txtCustomResolutionHeightGEN.TextChanged += new System.EventHandler(txtCustomResolutionHeightGEN_TextChanged);
			componentResourceManager.ApplyResources(this.txtCustomResolutionWidthGEN, "txtCustomResolutionWidthGEN");
			this.txtCustomResolutionWidthGEN.Name = "txtCustomResolutionWidthGEN";
			this.txtCustomResolutionWidthGEN.TextChanged += new System.EventHandler(txtCustomResolutionWidthGEN_TextChanged);
			this.lblCustomWidthGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCustomWidthGEN, "lblCustomWidthGEN");
			this.lblCustomWidthGEN.Name = "lblCustomWidthGEN";
			this.lblCustomWidthGEN.UseMnemonic = false;
			this.lblDefaultInjectionMethodGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultInjectionMethodGEN, "lblDefaultInjectionMethodGEN");
			this.lblDefaultInjectionMethodGEN.Name = "lblDefaultInjectionMethodGEN";
			this.lblDefaultInjectionMethodGEN.UseMnemonic = false;
			this.comboInjectionMethodGEN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethodGEN.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethodGEN, "comboInjectionMethodGEN");
			this.comboInjectionMethodGEN.Name = "comboInjectionMethodGEN";
			this.comboInjectionMethodGEN.SelectedIndexChanged += new System.EventHandler(comboInjectionMethodGEN_SelectedIndexChanged);
			this.chkEnableSuspendPointGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableSuspendPointGEN, "chkEnableSuspendPointGEN");
			this.chkEnableSuspendPointGEN.Name = "chkEnableSuspendPointGEN";
			this.chkEnableSuspendPointGEN.UseMnemonic = false;
			this.chkEnableSuspendPointGEN.UseVisualStyleBackColor = false;
			this.chkEnableSuspendPointGEN.CheckedChanged += new System.EventHandler(chkEnableSuspendPointGEN_CheckedChanged);
			this.chkEnableRewindFeatureGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.chkEnableRewindFeatureGEN, "chkEnableRewindFeatureGEN");
			this.chkEnableRewindFeatureGEN.Name = "chkEnableRewindFeatureGEN";
			this.chkEnableRewindFeatureGEN.UseMnemonic = false;
			this.chkEnableRewindFeatureGEN.UseVisualStyleBackColor = false;
			this.chkEnableRewindFeatureGEN.CheckedChanged += new System.EventHandler(chkEnableRewindFeatureGEN_CheckedChanged);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.trkBannerTextBrightnessGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblActualTextBrightnessGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerTextBrightnessGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblCurrentDefaultBannerFont2GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerFont2GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.btnChangeDefaultBannerFont2GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblCurrentDefaultBannerFont1GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerFont1GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.btnChangeDefaultBannerFont1GEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerFrameStyleGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.comboDefaultBannerFrameStyleGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerFitGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.panelBannerFitGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.lblDefaultBannerColorGEN);
			this.groupDefaultBannerSettingsGEN.Controls.Add(this.picDefaultBannerColorGEN);
			componentResourceManager.ApplyResources(this.groupDefaultBannerSettingsGEN, "groupDefaultBannerSettingsGEN");
			this.groupDefaultBannerSettingsGEN.Name = "groupDefaultBannerSettingsGEN";
			this.groupDefaultBannerSettingsGEN.TabStop = false;
			componentResourceManager.ApplyResources(this.trkBannerTextBrightnessGEN, "trkBannerTextBrightnessGEN");
			this.trkBannerTextBrightnessGEN.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.trkBannerTextBrightnessGEN.LargeChange = 1;
			this.trkBannerTextBrightnessGEN.Maximum = 255;
			this.trkBannerTextBrightnessGEN.Name = "trkBannerTextBrightnessGEN";
			this.trkBannerTextBrightnessGEN.ValueChanged += new System.EventHandler(trkBannerTextBrightnessGEN_ValueChanged);
			this.lblActualTextBrightnessGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblActualTextBrightnessGEN, "lblActualTextBrightnessGEN");
			this.lblActualTextBrightnessGEN.Name = "lblActualTextBrightnessGEN";
			this.lblDefaultBannerTextBrightnessGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerTextBrightnessGEN, "lblDefaultBannerTextBrightnessGEN");
			this.lblDefaultBannerTextBrightnessGEN.Name = "lblDefaultBannerTextBrightnessGEN";
			this.lblDefaultBannerTextBrightnessGEN.UseMnemonic = false;
			this.lblCurrentDefaultBannerFont2GEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont2GEN, "lblCurrentDefaultBannerFont2GEN");
			this.lblCurrentDefaultBannerFont2GEN.Name = "lblCurrentDefaultBannerFont2GEN";
			this.lblCurrentDefaultBannerFont2GEN.UseMnemonic = false;
			this.lblDefaultBannerFont2GEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont2GEN, "lblDefaultBannerFont2GEN");
			this.lblDefaultBannerFont2GEN.Name = "lblDefaultBannerFont2GEN";
			this.lblDefaultBannerFont2GEN.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont2GEN, "btnChangeDefaultBannerFont2GEN");
			this.btnChangeDefaultBannerFont2GEN.Name = "btnChangeDefaultBannerFont2GEN";
			this.btnChangeDefaultBannerFont2GEN.UseMnemonic = false;
			this.btnChangeDefaultBannerFont2GEN.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont2GEN.Click += new System.EventHandler(btnChangeDefaultBannerFont2GEN_Click);
			this.lblCurrentDefaultBannerFont1GEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblCurrentDefaultBannerFont1GEN, "lblCurrentDefaultBannerFont1GEN");
			this.lblCurrentDefaultBannerFont1GEN.Name = "lblCurrentDefaultBannerFont1GEN";
			this.lblCurrentDefaultBannerFont1GEN.UseMnemonic = false;
			this.lblDefaultBannerFont1GEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFont1GEN, "lblDefaultBannerFont1GEN");
			this.lblDefaultBannerFont1GEN.Name = "lblDefaultBannerFont1GEN";
			this.lblDefaultBannerFont1GEN.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnChangeDefaultBannerFont1GEN, "btnChangeDefaultBannerFont1GEN");
			this.btnChangeDefaultBannerFont1GEN.Name = "btnChangeDefaultBannerFont1GEN";
			this.btnChangeDefaultBannerFont1GEN.UseMnemonic = false;
			this.btnChangeDefaultBannerFont1GEN.UseVisualStyleBackColor = true;
			this.btnChangeDefaultBannerFont1GEN.Click += new System.EventHandler(btnChangeDefaultBannerFont1GEN_Click);
			this.lblDefaultBannerFrameStyleGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFrameStyleGEN, "lblDefaultBannerFrameStyleGEN");
			this.lblDefaultBannerFrameStyleGEN.Name = "lblDefaultBannerFrameStyleGEN";
			this.lblDefaultBannerFrameStyleGEN.UseMnemonic = false;
			this.comboDefaultBannerFrameStyleGEN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultBannerFrameStyleGEN.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultBannerFrameStyleGEN, "comboDefaultBannerFrameStyleGEN");
			this.comboDefaultBannerFrameStyleGEN.Name = "comboDefaultBannerFrameStyleGEN";
			this.comboDefaultBannerFrameStyleGEN.SelectedIndexChanged += new System.EventHandler(comboDefaultBannerFrameStyleGEN_SelectedIndexChanged);
			this.lblDefaultBannerFitGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerFitGEN, "lblDefaultBannerFitGEN");
			this.lblDefaultBannerFitGEN.Name = "lblDefaultBannerFitGEN";
			this.lblDefaultBannerFitGEN.UseMnemonic = false;
			this.panelBannerFitGEN.Controls.Add(this.radFitBannerByWidthGEN);
			this.panelBannerFitGEN.Controls.Add(this.radFitBannerByHeightGEN);
			componentResourceManager.ApplyResources(this.panelBannerFitGEN, "panelBannerFitGEN");
			this.panelBannerFitGEN.Name = "panelBannerFitGEN";
			this.radFitBannerByWidthGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByWidthGEN, "radFitBannerByWidthGEN");
			this.radFitBannerByWidthGEN.Name = "radFitBannerByWidthGEN";
			this.radFitBannerByWidthGEN.UseMnemonic = false;
			this.radFitBannerByWidthGEN.UseVisualStyleBackColor = false;
			this.radFitBannerByWidthGEN.CheckedChanged += new System.EventHandler(radFitBannerByWidthGEN_CheckedChanged);
			this.radFitBannerByHeightGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitBannerByHeightGEN, "radFitBannerByHeightGEN");
			this.radFitBannerByHeightGEN.Name = "radFitBannerByHeightGEN";
			this.radFitBannerByHeightGEN.UseMnemonic = false;
			this.radFitBannerByHeightGEN.UseVisualStyleBackColor = false;
			this.radFitBannerByHeightGEN.CheckedChanged += new System.EventHandler(radFitBannerByHeightGEN_CheckedChanged);
			this.lblDefaultBannerColorGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultBannerColorGEN, "lblDefaultBannerColorGEN");
			this.lblDefaultBannerColorGEN.Name = "lblDefaultBannerColorGEN";
			this.lblDefaultBannerColorGEN.UseMnemonic = false;
			this.picDefaultBannerColorGEN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.picDefaultBannerColorGEN.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDefaultBannerColorGEN, "picDefaultBannerColorGEN");
			this.picDefaultBannerColorGEN.Name = "picDefaultBannerColorGEN";
			this.picDefaultBannerColorGEN.TabStop = false;
			this.picDefaultBannerColorGEN.Click += new System.EventHandler(picDefaultBannerColorGEN_Click);
			this.groupDefaultIconSettingsGEN.Controls.Add(this.lblDefaultIconFrameStyleGEN);
			this.groupDefaultIconSettingsGEN.Controls.Add(this.comboDefaultIconFrameStyleGEN);
			this.groupDefaultIconSettingsGEN.Controls.Add(this.lblDefaultIconFitGEN);
			this.groupDefaultIconSettingsGEN.Controls.Add(this.panelIconFitGEN);
			componentResourceManager.ApplyResources(this.groupDefaultIconSettingsGEN, "groupDefaultIconSettingsGEN");
			this.groupDefaultIconSettingsGEN.Name = "groupDefaultIconSettingsGEN";
			this.groupDefaultIconSettingsGEN.TabStop = false;
			this.lblDefaultIconFrameStyleGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFrameStyleGEN, "lblDefaultIconFrameStyleGEN");
			this.lblDefaultIconFrameStyleGEN.Name = "lblDefaultIconFrameStyleGEN";
			this.lblDefaultIconFrameStyleGEN.UseMnemonic = false;
			this.comboDefaultIconFrameStyleGEN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboDefaultIconFrameStyleGEN.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboDefaultIconFrameStyleGEN, "comboDefaultIconFrameStyleGEN");
			this.comboDefaultIconFrameStyleGEN.Name = "comboDefaultIconFrameStyleGEN";
			this.comboDefaultIconFrameStyleGEN.SelectedIndexChanged += new System.EventHandler(comboDefaultIconFrameStyleGEN_SelectedIndexChanged);
			this.lblDefaultIconFitGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblDefaultIconFitGEN, "lblDefaultIconFitGEN");
			this.lblDefaultIconFitGEN.Name = "lblDefaultIconFitGEN";
			this.lblDefaultIconFitGEN.UseMnemonic = false;
			this.panelIconFitGEN.Controls.Add(this.radFitIconByWidthGEN);
			this.panelIconFitGEN.Controls.Add(this.radFitIconByHeightGEN);
			componentResourceManager.ApplyResources(this.panelIconFitGEN, "panelIconFitGEN");
			this.panelIconFitGEN.Name = "panelIconFitGEN";
			this.radFitIconByWidthGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByWidthGEN, "radFitIconByWidthGEN");
			this.radFitIconByWidthGEN.Name = "radFitIconByWidthGEN";
			this.radFitIconByWidthGEN.UseMnemonic = false;
			this.radFitIconByWidthGEN.UseVisualStyleBackColor = false;
			this.radFitIconByWidthGEN.CheckedChanged += new System.EventHandler(radFitIconByWidthGEN_CheckedChanged);
			this.radFitIconByHeightGEN.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.radFitIconByHeightGEN, "radFitIconByHeightGEN");
			this.radFitIconByHeightGEN.Name = "radFitIconByHeightGEN";
			this.radFitIconByHeightGEN.UseMnemonic = false;
			this.radFitIconByHeightGEN.UseVisualStyleBackColor = false;
			this.radFitIconByHeightGEN.CheckedChanged += new System.EventHandler(radFitIconByHeightGEN_CheckedChanged);
			base.AcceptButton = this.btnSave;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnSave);
			base.Controls.Add(this.tabSettings);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSettings";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			((System.ComponentModel.ISupportInitialize)this.picFind3DSIP).EndInit();
			this.tabSettings.ResumeLayout(false);
			this.tabMisc.ResumeLayout(false);
			this.tabMisc.PerformLayout();
			this.tabBios.ResumeLayout(false);
			this.tabBios.PerformLayout();
			this.tabNES.ResumeLayout(false);
			this.groupDefaultContentOptionsNES.ResumeLayout(false);
			this.groupDefaultContentOptionsNES.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewNES).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewNES).EndInit();
			this.panelScreenSizeNES.ResumeLayout(false);
			this.groupDefaultBannerSettingsNES.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessNES).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorNES).EndInit();
			this.panelBannerFitNES.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorNES).EndInit();
			this.groupDefaultIconSettingsNES.ResumeLayout(false);
			this.panelIconFitNES.ResumeLayout(false);
			this.tabFDS.ResumeLayout(false);
			this.groupDefaultContentOptionsFDS.ResumeLayout(false);
			this.groupDefaultContentOptionsFDS.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewFDS).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewFDS).EndInit();
			this.panelScreenSizeFDS.ResumeLayout(false);
			this.groupDefaultBannerSettingsFDS.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessFDS).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorFDS).EndInit();
			this.panelBannerFitFDS.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorFDS).EndInit();
			this.groupDefaultIconSettingsFDS.ResumeLayout(false);
			this.panelIconFitFDS.ResumeLayout(false);
			this.tabSNES.ResumeLayout(false);
			this.groupDefaultContentOptionsSNES.ResumeLayout(false);
			this.groupDefaultContentOptionsSNES.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.trkDefaultVolumeSNES).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewSNES).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewSNES).EndInit();
			this.panelScreenSizeSNES.ResumeLayout(false);
			this.groupDefaultBannerSettingsSNES.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessSNES).EndInit();
			this.panelBannerFitSNES.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorSNES).EndInit();
			this.groupDefaultIconSettingsSNES.ResumeLayout(false);
			this.panelIconFitSNES.ResumeLayout(false);
			this.tabGB.ResumeLayout(false);
			this.groupDefaultContentOptionsGB.ResumeLayout(false);
			this.groupDefaultContentOptionsGB.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewGB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGB).EndInit();
			this.panelScreenSizeGB.ResumeLayout(false);
			this.panelDefaultColorizationModesGB.ResumeLayout(false);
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
			this.groupDefaultBannerSettingsGB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDefaultCartColorGB).EndInit();
			this.panelBannerFitGB.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGB).EndInit();
			this.groupDefaultIconSettingsGB.ResumeLayout(false);
			this.panelIconFitGB.ResumeLayout(false);
			this.tabGBC.ResumeLayout(false);
			this.groupDefaultContentOptionsGBC.ResumeLayout(false);
			this.groupDefaultContentOptionsGBC.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picBorderPreviewGBC).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGBC).EndInit();
			this.panelScreenSizeGBC.ResumeLayout(false);
			this.groupDefaultBannerSettingsGBC.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGBC).EndInit();
			this.panelBannerFitGBC.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGBC).EndInit();
			this.groupDefaultIconSettingsGBC.ResumeLayout(false);
			this.panelIconFitGBC.ResumeLayout(false);
			this.tabGBA.ResumeLayout(false);
			this.groupDefaultContentOptionsGBA.ResumeLayout(false);
			this.groupDefaultContentOptionsGBA.PerformLayout();
			this.panelDefaultSleepAndResetPatchGBA.ResumeLayout(false);
			this.panelSleepPatchButtonCombo.ResumeLayout(false);
			this.panelRebootPatchButtonCombo.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkDefaultGhostingGBA).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGBA).EndInit();
			this.panelScreenSizeGBA.ResumeLayout(false);
			this.groupDefaultBannerSettingsGBA.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGBA).EndInit();
			this.panelBannerFitGBA.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGBA).EndInit();
			this.groupDefaultIconSettingsGBA.ResumeLayout(false);
			this.panelIconFitGBA.ResumeLayout(false);
			this.tabGEN.ResumeLayout(false);
			this.groupDefaultContentOptionsGEN.ResumeLayout(false);
			this.groupDefaultContentOptionsGEN.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreviewGEN).EndInit();
			this.panelScreenSizeGEN.ResumeLayout(false);
			this.groupDefaultBannerSettingsGEN.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.trkBannerTextBrightnessGEN).EndInit();
			this.panelBannerFitGEN.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picDefaultBannerColorGEN).EndInit();
			this.groupDefaultIconSettingsGEN.ResumeLayout(false);
			this.panelIconFitGEN.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
