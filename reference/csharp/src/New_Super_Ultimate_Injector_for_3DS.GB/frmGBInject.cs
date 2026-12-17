using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DamienG.Security.Cryptography;
using New_Super_Ultimate_Injector_for_3DS.CTR_Graphics;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS.GB
{
	public class frmGBInject : frmBaseProject
	{
		public static readonly Color DEFAULT_BANNER_COLOR = Color.FromArgb(224, 205, 183);

		public static readonly Color DEFAULT_CART_COLOR = Color.FromArgb(123, 109, 107);

		public static readonly Color DEFAULT_PALETTE_COLORLCD = Color.FromArgb(Palette.From5BitColor(25), Palette.From5BitColor(25), Palette.From5BitColor(21));

		public static readonly Color DEFAULT_PALETTE_COLOR0 = Color.FromArgb(Palette.From5BitColor(25), Palette.From5BitColor(25), Palette.From5BitColor(21));

		public static readonly Color DEFAULT_PALETTE_COLOR1 = Color.FromArgb(Palette.From5BitColor(20), Palette.From5BitColor(20), Palette.From5BitColor(17));

		public static readonly Color DEFAULT_PALETTE_COLOR2 = Color.FromArgb(Palette.From5BitColor(13), Palette.From5BitColor(13), Palette.From5BitColor(10));

		public static readonly Color DEFAULT_PALETTE_COLOR3 = Color.FromArgb(Palette.From5BitColor(5), Palette.From5BitColor(5), Palette.From5BitColor(3));

		public static readonly Color ALTERNATIVE_PALETTE_COLORLCD = Color.FromArgb(Palette.From5BitColor(20), Palette.From5BitColor(27), Palette.From5BitColor(7));

		public static readonly Color ALTERNATIVE_PALETTE_COLOR0 = Color.FromArgb(Palette.From5BitColor(23), Palette.From5BitColor(31), Palette.From5BitColor(4));

		public static readonly Color ALTERNATIVE_PALETTE_COLOR1 = Color.FromArgb(Palette.From5BitColor(19), Palette.From5BitColor(29), Palette.From5BitColor(5));

		public static readonly Color ALTERNATIVE_PALETTE_COLOR2 = Color.FromArgb(Palette.From5BitColor(11), Palette.From5BitColor(17), Palette.From5BitColor(8));

		public static readonly Color ALTERNATIVE_PALETTE_COLOR3 = Color.FromArgb(Palette.From5BitColor(9), Palette.From5BitColor(9), Palette.From5BitColor(9));

		public static readonly Color BG_PALETTE_COLOR0 = Color.FromArgb(248, 248, 248);

		public static readonly Color BG_PALETTE_COLOR1 = Color.FromArgb(225, 128, 150);

		public static readonly Color BG_PALETTE_COLOR2 = Color.FromArgb(127, 56, 72);

		public static readonly Color BG_PALETTE_COLOR3 = Color.FromArgb(0, 0, 0);

		public static readonly Color OBJ0_PALETTE_COLOR0 = Color.FromArgb(248, 248, 248);

		public static readonly Color OBJ0_PALETTE_COLOR1 = Color.FromArgb(31, 186, 31);

		public static readonly Color OBJ0_PALETTE_COLOR2 = Color.FromArgb(55, 96, 25);

		public static readonly Color OBJ0_PALETTE_COLOR3 = Color.FromArgb(9, 54, 9);

		public static readonly Color OBJ1_PALETTE_COLOR0 = Color.FromArgb(248, 248, 248);

		public static readonly Color OBJ1_PALETTE_COLOR1 = Color.FromArgb(113, 182, 208);

		public static readonly Color OBJ1_PALETTE_COLOR2 = Color.FromArgb(15, 62, 170);

		public static readonly Color OBJ1_PALETTE_COLOR3 = Color.FromArgb(0, 0, 0);

		public static readonly Size RECOMMENDED_RESOLUTION = new Size(267, 240);

		public static readonly Size PIXEL_PERFECT_RESOLUTION = new Size(160, 144);

		public new GBProjectProperties ProjectProperties = new GBProjectProperties();

		public static string[] CoreOptionsGambatte = new string[10] { "gambatte_gb_colorization", "gambatte_gb_internal_palette", "gambatte_gbc_color_correction", "gambatte_gb_hwmode", "gambatte_gb_link_mode", "gambatte_gb_link_network_port", "gambatte_gb_link_network_server_ip_octet1", "gambatte_gb_link_network_server_ip_octet2", "gambatte_gb_link_network_server_ip_octet3", "gambatte_gb_link_network_server_ip_octet4" };

		public static string[] CoreOptionsTGBDual = new string[4] { "tgbdual_gblink_enable", "tgbdual_screen_placement", "tgbdual_switch_screens", "tgbdual_single_screen_mp" };

		public bool DoRefresh = true;

		private IContainer components;

		public GroupBox groupCIAIconAndName;

		public TextBox txtCIALongName;

		public Label lblCIALongName;

		public Label lblCIAPublisher;

		public Button btnDownloadTitleScreenIcon;

		public Label lblCIAShortName;

		public TextBox txtCIAShortName;

		public Button btnDownloadBoxArtIcon;

		public TextBox txtCIAPublisher;

		public Button btnLoadIcon;

		public Label lblCIAIcon;

		public PictureBox picIcon24;

		public PictureBox picIcon48;

		public RadioButton radFitIconByHeight;

		public RadioButton radFitIconByWidth;

		public GroupBox groupCIABanner;

		public PictureBox pictureBox1;

		public RadioButton radImportIconBinary;

		public RadioButton radCreateIcon;

		public RadioButton radImportBannerBinary;

		public RadioButton radCreateBanner;

		public ComboBox comboBannerStyle;

		public PictureBox pictureBox3;

		public PictureBox pictureBox4;

		public PictureBox pictureBox2;

		public Panel panel2;

		public PictureBox pictureBox5;

		public PictureBox pictureBox6;

		public PictureBox pictureBox7;

		public Panel panel3DGBBanner;

		public PictureBox pic3DGBBannerPreview;

		public Button btnDownloadTitleScreenBanner;

		public Button btnLoadBanner;

		public Panel panel3;

		public RadioButton radFitBannerByHeight;

		public RadioButton radFitBannerByWidth;

		public PictureBox picFooterBanner;

		public PictureBox pic3DSuperFamicomBannerPreview;

		public Button btnChangeFrameColor;

		public PictureBox pictureBox10;

		public PictureBox pictureBox9;

		public PictureBox pictureBox8;

		public GroupBox groupContentOptions;

		public GroupBox groupCIAHeaderOptions;

		public PictureBox picShuffleCIATitleID;

		public PictureBox picShuffleCIAProductCode;

		public TextBox txtCIATitleID;

		public TextBox txtCIAProductCode;

		public Label lblCIAProductCode;

		public Label lblCIATitleID;

		public Label label1;

		public Label label2;

		public Label label3;

		public ComboBox comboInjectionMethod;

		public Label lblInjectionMethod;

		public WebBrowser webInjectionMethodDescription;

		public Button btnEditContentOptions;

		public GroupBox groupGamePatches;

		public Label lblCurrentIPSFile;

		public CheckBox chkIPSPatch;

		public Button btnDownloadBoxArtBanner;

		public Panel panelImportedBanner;

		public Label lblImportedBanner;

		public Panel panel3DColoredFrameBanner;

		public PictureBox pic3DColoredFrameBannerPreview;

		public Panel panelFlat2DImageBanner;

		public PictureBox picFlat2DImageBannerPreview;

		public TrackBar trkBannerOffsetY;

		public TrackBar trkBannerOffsetX;

		public Label lblCIAMinorVersion;

		public Label lblCIAMicroVersion;

		public TextBox txtCIAMicroVersion;

		public TextBox txtCIAMinorVersion;

		public GroupBox groupGameInformation;

		public Label lblCurrentROM;

		public Label lblGameYear;

		public Label lblGameDeveloperPublisher;

		public Label lblGameName;

		public Label lblCurrentVCPatchFile;

		public CheckBox chkVCPatch;

		public CheckBox chkHideFromActivityLog;

		public Button btnChangeCartColor;

		public PictureBox pic3DGBBackBannerPreview;

		public static byte[] GetBootstrapedROM(byte[] rom, ContentOptions.ColorizationMode colorizationMode, Palette BGPalette, Palette OBJ0Palette, Palette OBJ1Palette)
		{
			byte[] array = new byte[rom.Length];
			Array.Copy(rom, array, array.Length);
			if (colorizationMode == ContentOptions.ColorizationMode.MODE_BOOTSTRAP1 || colorizationMode == ContentOptions.ColorizationMode.MODE_BOOTSTRAP2)
			{
				byte[] dataToModify = ((colorizationMode == ContentOptions.ColorizationMode.MODE_BOOTSTRAP1) ? Resources.bootstrap1_gb : Resources.bootstrap2_gb);
				byte[] hexPalette = Palette.GetHexPalette(BGPalette);
				dataToModify = Utils.ReplaceByOffset(dataToModify, hexPalette, 41);
				hexPalette = Palette.GetHexPalette(OBJ0Palette);
				dataToModify = Utils.ReplaceByOffset(dataToModify, hexPalette, 49);
				if (colorizationMode == ContentOptions.ColorizationMode.MODE_BOOTSTRAP1)
				{
					hexPalette = Palette.GetHexPalette(OBJ1Palette);
					dataToModify = Utils.ReplaceByOffset(dataToModify, hexPalette, 57);
				}
				array = Utils.ReplaceByOffset(array, dataToModify, 256);
			}
			return array;
		}

		public override bool RequestSave()
		{
			return PlatformCommonUtils.SaveProjectIntoLibrary(this);
		}

		public override PlatformCommonUtils.ExportCIAResult RequestExportCIA()
		{
			PlatformCommonUtils.ExportCIAResult exportCIAResult = PlatformCommonUtils.ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = strings.dialog_filter_cia;
			saveFileDialog.InitialDirectory = ((!string.IsNullOrEmpty(ProjectProperties.LastCIAExportName)) ? Path.GetDirectoryName(ProjectProperties.LastCIAExportName) : (string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportCIAGB) ? "" : PlatformCommonUtils.ApplicationSettings.LastPathExportCIAGB));
			saveFileDialog.FileName = Utils.MakeValidFileName(string.IsNullOrEmpty(ProjectProperties.LastCIAExportName) ? (PlatformCommonUtils.GetProjectName(ProjectProperties) + ".cia") : Path.GetFileName(ProjectProperties.LastCIAExportName), '\0', fancy: false);
			saveFileDialog.FilterIndex = ((Path.GetExtension(saveFileDialog.FileName).ToLower() == ".cia") ? 1 : 2);
			saveFileDialog.AutoUpgradeEnabled = false;
			if (saveFileDialog.FilterIndex == 1)
			{
				saveFileDialog.FileName = Path.GetFileNameWithoutExtension(saveFileDialog.FileName);
			}
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				if (!saveFileDialog.FileName.ToLower().EndsWith(".cia") && saveFileDialog.FilterIndex == 1)
				{
					saveFileDialog.FileName += ".cia";
				}
				exportCIAResult = PlatformCommonUtils.SaveCIAFromProjectProperties(ProjectProperties, saveFileDialog.FileName);
				if (exportCIAResult == PlatformCommonUtils.ExportCIAResult.RESULT_OK)
				{
					if (PlatformCommonUtils.ApplicationSettings.MakeSoundWhenFinishingCIA)
					{
						SystemSounds.Beep.Play();
					}
					if (PlatformCommonUtils.ApplicationSettings.OpenCIAFolderWhenFinishingCIA)
					{
						NativeMethods.OpenFolderAndSelectFiles(Path.GetDirectoryName(saveFileDialog.FileName), saveFileDialog.FileName);
					}
					if (PlatformCommonUtils.ApplicationSettings.InstallCIAWhenFinishingCIA)
					{
						PlatformCommonUtils.TryToPushCIAToConsole(new string[1] { saveFileDialog.FileName }, PlatformCommonUtils.ApplicationSettings.IP3DS);
					}
					if (PlatformCommonUtils.ApplicationSettings.ShowPopupDialogWhenFinishingCIA)
					{
						NsuiMessageBox.Show(strings.dialog_cia_exported, constants.app_name, MessageBoxButtons.OK);
					}
					PlatformCommonUtils.ApplicationSettings.LastPathExportCIAGB = Path.GetDirectoryName(saveFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
					ProjectProperties.LastCIAExportName = saveFileDialog.FileName;
				}
				else
				{
					ToolLog.ShowExportError(exportCIAResult);
				}
			}
			return exportCIAResult;
		}

		public override bool CanExportCIA()
		{
			return PlatformCommonUtils.CanExportCIA(ProjectProperties);
		}

		public frmGBInject()
		{
			InitializeComponent();
			Text = strings.default_project_name_gb;
			PlatformCommonUtils.RegisterTooltip(txtCIALongName, strings.tooltip_cia_long_name_textbox);
			PlatformCommonUtils.RegisterTooltip(txtCIAShortName, strings.tooltip_cia_short_name_textbox);
			PlatformCommonUtils.RegisterTooltip(txtCIAPublisher, strings.tooltip_cia_publisher_textbox);
			PlatformCommonUtils.RegisterTooltip(picIcon24, strings.tooltip_cia_icon_textbox);
			PlatformCommonUtils.RegisterTooltip(picIcon48, strings.tooltip_cia_icon_textbox);
			PlatformCommonUtils.RegisterTooltip(btnChangeFrameColor, strings.tooltip_change_banner_color_button).Text = strings.injector_change_banner_color_button;
			PlatformCommonUtils.RegisterTooltip(btnChangeCartColor, strings.tooltip_change_cart_color_button).Text = strings.injector_change_cart_color_button;
			PlatformCommonUtils.RegisterTooltip(btnDownloadBoxArtBanner, strings.tooltip_download_boxart_button).Text = strings.injector_download_boxart_button;
			PlatformCommonUtils.RegisterTooltip(btnDownloadBoxArtIcon, strings.tooltip_download_boxart_button).Text = strings.injector_download_boxart_button;
			PlatformCommonUtils.RegisterTooltip(btnDownloadTitleScreenBanner, strings.tooltip_download_titlescreen_button).Text = strings.injector_download_titlescreen_button;
			PlatformCommonUtils.RegisterTooltip(btnDownloadTitleScreenIcon, strings.tooltip_download_titlescreen_button).Text = strings.injector_download_titlescreen_button;
			PlatformCommonUtils.RegisterTooltip(btnEditContentOptions, strings.tooltip_edit_content_options_button).Text = strings.injector_edit_content_options_button;
			PlatformCommonUtils.RegisterTooltip(btnLoadBanner, strings.tooltip_load_image_banner_button).Text = strings.injector_load_image_button;
			PlatformCommonUtils.RegisterTooltip(btnLoadIcon, strings.tooltip_load_image_icon_button).Text = strings.injector_load_image_button;
			chkIPSPatch.Text = strings.injector_apply_ips_patch_checkbox;
			chkVCPatch.Text = strings.injector_apply_vc_patch_checkbox;
			comboBannerStyle.Items.Add(strings.banner_style_game_boy_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_flat_image_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_gb_vc_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_gb_vc_linking_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_gb_vc_alternative_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_gb_retroarch_gambatte_forwarder_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_gb_retroarch_tgb_dual_forwarder_listitem);
			groupCIABanner.Text = strings.injector_cia_banner_groupbox;
			groupCIAHeaderOptions.Text = strings.injector_cia_header_groupbox;
			groupCIAIconAndName.Text = strings.injector_cia_metadata_groupbox;
			groupContentOptions.Text = strings.injector_content_options_groupbox;
			groupGameInformation.Text = strings.injector_game_information_groupbox;
			groupGamePatches.Text = strings.injector_game_patches_groupbox;
			label1.Text = constants.product_code_prefix_gb;
			label2.Text = "000400000";
			label3.Text = "00";
			lblCIAIcon.Text = strings.injector_cia_icon_label;
			lblCIALongName.Text = strings.injector_cia_long_name_label;
			lblCIAMicroVersion.Text = strings.injector_cia_micro_version_label;
			lblCIAMinorVersion.Text = strings.injector_cia_minor_version_label;
			lblCIAProductCode.Text = strings.injector_cia_product_code_label;
			PlatformCommonUtils.RegisterTooltip(txtCIAProductCode, strings.tooltip_cia_product_code_textbox);
			PlatformCommonUtils.RegisterTooltip(picShuffleCIAProductCode, strings.tooltip_cia_random_product_code_button);
			chkHideFromActivityLog.Text = strings.injector__hide_game_from_activity_log_checkbox;
			lblCIAPublisher.Text = strings.injector_cia_publisher_label;
			lblCIAShortName.Text = strings.injector_cia_short_name_label;
			lblCIATitleID.Text = strings.injector_cia_title_id_label;
			PlatformCommonUtils.RegisterTooltip(txtCIATitleID, strings.tooltip_cia_title_id_textbox);
			lblCurrentIPSFile.Text = strings.none;
			lblCurrentVCPatchFile.Text = strings.none;
			lblImportedBanner.Text = strings.injector_imported_banner_binary_label;
			lblInjectionMethod.Text = strings.injector_injection_method_label;
			radCreateBanner.Text = strings.injector_create_banner_radiobutton;
			radCreateIcon.Text = strings.injector_create_icon_radiobutton;
			radFitBannerByHeight.Text = strings.injector_fit_image_by_height_radiobutton;
			radFitBannerByWidth.Text = strings.injector_fit_image_by_width_radiobutton;
			radFitIconByHeight.Text = strings.injector_fit_image_by_height_radiobutton;
			radFitIconByWidth.Text = strings.injector_fit_image_by_width_radiobutton;
			radImportBannerBinary.Text = strings.injector_import_banner_radiobutton;
			radImportIconBinary.Text = strings.injector_import_icon_radiobutton;
			PlatformCommonUtils.RegisterTooltip(picFooterBanner, strings.tooltip_edit_footer_banner_picturebox);
			ProjectProperties.SetProjectForm(this);
			DoRefresh = false;
			comboInjectionMethod.SelectedIndex = 0;
			comboBannerStyle.SelectedIndex = 0;
			DoRefresh = true;
			ProjectProperties.Platform = Platform.PLATFORM_GB;
			if (base.GameOnLibrary == null)
			{
				TrySetFooterBannerFont(out var font, out var font2, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[3].Name, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[3].Size, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[3].Style, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[3].Name, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[3].Size, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[3].Style);
				_ = -1;
				ProjectProperties.ROMFilePath = "";
				ProjectProperties.LastCIAExportName = "";
				ProjectProperties.ROMFileRaw = null;
				ProjectProperties.ImportedIconBinary = null;
				ProjectProperties.UsingImportedIconBinary = false;
				ProjectProperties.IconFrameStyle = PlatformCommonUtils.ApplicationSettings.DefaultIconFrameStyle[3];
				ProjectProperties.FitIconByHeight = PlatformCommonUtils.ApplicationSettings.DefaultIconFit[3] == ApplicationSettings.FitStyle.FIT_HEIGHT;
				ProjectProperties.IconInnerBitmap = null;
				ProjectProperties.ImportedBannerBinary = null;
				ProjectProperties.UsingImportedBannerBinary = false;
				ProjectProperties.BannerFrameStyle = (GBBannerFrameStyle)PlatformCommonUtils.ApplicationSettings.DefaultBannerFrameStyle[3];
				ProjectProperties.BannerFrameColor = PlatformCommonUtils.ApplicationSettings.DefaultBannerColor[3];
				ProjectProperties.BannerCartColor = PlatformCommonUtils.ApplicationSettings.DefaultCartColorGB;
				ProjectProperties.FitBannerByHeight = PlatformCommonUtils.ApplicationSettings.DefaultBannerFit[3] == ApplicationSettings.FitStyle.FIT_HEIGHT;
				ProjectProperties.BannerInnerBitmap = null;
				ProjectProperties.ImportedFooterBanner = null;
				ProjectProperties.UsingImportedFooterBanner = false;
				ProjectProperties.FooterBannerText1 = "";
				ProjectProperties.FooterBannerText2 = "";
				ProjectProperties.FooterBannerFont1 = font;
				ProjectProperties.FooterBannerFont2 = font2;
				ProjectProperties.FooterBannerTextBrightness = PlatformCommonUtils.ApplicationSettings.DefaultBannerTextBrightness[3];
				ProjectProperties.VirtualConsoleInjectable = true;
				ProjectProperties.ContentOptions = new ContentOptions(PlatformCommonUtils.ApplicationSettings.DefaultScreenSize[3], new Mapping3DS(PlatformCommonUtils.ApplicationSettings.DefaultButtonsLayout[3]), PlatformCommonUtils.ApplicationSettings.DefaultBottomScreenImage[3].Item1, PlatformCommonUtils.ApplicationSettings.DefaultEnableRewindFeature[3], PlatformCommonUtils.ApplicationSettings.DefaultEnableSuspendPoint[3], PlatformCommonUtils.ApplicationSettings.DefaultEnableBilinearFilter[3], !PlatformCommonUtils.ApplicationSettings.DefaultDisableDarkFilter[3], new CoreOptions(PlatformCommonUtils.ApplicationSettings.DefaultCoreOptions[3]), PlatformCommonUtils.ApplicationSettings.DefaultSoundMultiSampleGB, PlatformCommonUtils.ApplicationSettings.DefaultBorderImage[3].Item1, PlatformCommonUtils.ApplicationSettings.DefaultPaletteColorizationModeGB, new Palette(PlatformCommonUtils.ApplicationSettings.DefaultDefaultPaletteGB), new Palette(PlatformCommonUtils.ApplicationSettings.DefaultAlternativePaletteGB), new Palette(PlatformCommonUtils.ApplicationSettings.DefaultBGPaletteGB), new Palette(PlatformCommonUtils.ApplicationSettings.DefaultOBJ0PaletteGB), new Palette(PlatformCommonUtils.ApplicationSettings.DefaultOBJ1PaletteGB), !PlatformCommonUtils.ApplicationSettings.DefaultDisablePowerLedGB, Color.Empty, byte.MaxValue, ContentOptions.ColorConfig.MODE_ORIGINAL, 0, applySleepPatch: false, applyRebootPatch: false, null, null, null, null);
				ProjectProperties.InjectionMethod = (GBInjectionMethod)PlatformCommonUtils.ApplicationSettings.DefaultInjectionMethod[3];
				ProjectProperties.IPSPatches = null;
				ProjectProperties.IPSFilePaths = null;
				ProjectProperties.UsingIPSPatch = false;
				ProjectProperties.BannerOffsetX = 0;
				ProjectProperties.BannerOffsetY = 0;
				ProjectProperties.CIAMinorVersion = 0u;
				ProjectProperties.CIAMicroVersion = 0u;
				ProjectProperties.VCPatch = null;
				ProjectProperties.VCPatchFilePath = "";
				ProjectProperties.UsingVCPatch = false;
			}
		}

		public override int LoadROM(string fileName)
		{
			ProjectProperties.VirtualConsoleInjectable = true;
			ProjectProperties.ROMFilePath = fileName;
			ProjectProperties.ROMFileRaw = File.ReadAllBytes(fileName);
			base.MadeChanges = true;
			switch (FetchROMMetadata())
			{
			case FetchROMMetadataResult.RESULT_FOUND_NONE:
				if (NsuiMessageBox.Show(strings.warning_game_not_in_db, constants.app_name, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					frmDatabaseSearch frmDatabaseSearch3 = new frmDatabaseSearch(ProjectProperties.Platform, frmDatabaseSearch.DatabaseSearchMode.MODE_SEARCH_BOTH);
					if (frmDatabaseSearch3.ShowDialog() == DialogResult.OK)
					{
						PlatformCommonUtils.ApplyMetadata(ProjectProperties, frmDatabaseSearch3.FinalGameMetadata, applyMetadata: true, applyImages: true);
					}
				}
				break;
			case FetchROMMetadataResult.RESULT_FOUND_ONLY_IMAGES:
				if (NsuiMessageBox.Show(strings.warning_game_db_found_only_images, constants.app_name, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					frmDatabaseSearch frmDatabaseSearch2 = new frmDatabaseSearch(ProjectProperties.Platform, frmDatabaseSearch.DatabaseSearchMode.MODE_SEARCH_METADATA);
					if (frmDatabaseSearch2.ShowDialog() == DialogResult.OK)
					{
						PlatformCommonUtils.ApplyMetadata(ProjectProperties, frmDatabaseSearch2.FinalGameMetadata, applyMetadata: true, applyImages: false);
					}
				}
				break;
			case FetchROMMetadataResult.RESULT_FOUND_ONLY_METADATA:
				if (NsuiMessageBox.Show(strings.warning_game_db_found_only_metadata, constants.app_name, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					frmDatabaseSearch frmDatabaseSearch = new frmDatabaseSearch(ProjectProperties.Platform, frmDatabaseSearch.DatabaseSearchMode.MODE_SEARCH_IMAGES);
					if (frmDatabaseSearch.ShowDialog() == DialogResult.OK)
					{
						PlatformCommonUtils.ApplyMetadata(ProjectProperties, frmDatabaseSearch.FinalGameMetadata, applyMetadata: false, applyImages: true);
					}
				}
				break;
			}
			ProjectProperties.CIALongName = ProjectProperties.GameName;
			ProjectProperties.CIAShortName = ProjectProperties.GameName;
			ProjectProperties.CIAPublisher = ProjectProperties.GamePublisher;
			ProjectProperties.IconInnerBitmap = null;
			ProjectProperties.BannerInnerBitmap = null;
			ProjectProperties.FooterBannerText1 = Utils.SplitInTrheeLines(ProjectProperties.GameName);
			ProjectProperties.FooterBannerText2 = string.Format(strings.footer_banner_released_template, (ProjectProperties.GameYear == "0000" || ProjectProperties.GameYear == "") ? strings.unknown : ProjectProperties.GameYear);
			ProjectProperties.CIATitleID = PlatformCommonUtils.GetRandomTitleID(base.GameOnLibrary);
			ProjectProperties.CIAProductCode = Utils.RandomString(4, "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
			PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGB = Path.GetDirectoryName(fileName);
			PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
			return 1;
		}

		public static PlatformCommonUtils.ExportCIAResult ExportCIA(GBProjectProperties projectProperties, string pathCIA)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(pathCIA);
				string text = Utils.PrepareAndGetTempFolder();
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				GBInjectionMethod injectionMethod = projectProperties.InjectionMethod;
				bool flag = false;
				bool disableSaveDataBackups = false;
				switch (injectionMethod)
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
					flag = false;
					break;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					flag = true;
					break;
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					flag = projectProperties.ContentOptions.AutomaticSaveAndLoad;
					disableSaveDataBackups = true;
					break;
				default:
					throw new Exception("Not implemented.");
				}
				byte[] bytes = (projectProperties.UsingImportedIconBinary ? PlatformCommonUtils.ApplyFlags(projectProperties.ImportedIconBinary, flag, !projectProperties.HideFromActivityLog, disableSaveDataBackups, new3DSExclusive: false) : PlatformCommonUtils.CreateIconBinary(projectProperties.CIALongName, projectProperties.CIAShortName, projectProperties.CIAPublisher, PlatformCommonUtils.CreateIcon24FromBitmap(projectProperties.IconInnerBitmap, projectProperties.IconFrameStyle, projectProperties.FitIconByHeight, projectProperties.Platform), PlatformCommonUtils.CreateIcon48FromBitmap(projectProperties.IconInnerBitmap, projectProperties.IconFrameStyle, projectProperties.FitIconByHeight, projectProperties.Platform), flag, !projectProperties.HideFromActivityLog, disableSaveDataBackups, new3DSExclusive: false));
				byte[] bytes2 = (projectProperties.UsingImportedBannerBinary ? projectProperties.ImportedBannerBinary : CreateBannerBinary(projectProperties));
				if (Utils.GetPlatform() == Utils.Platform.X64)
				{
					File.WriteAllBytes(text + "\\ctrtool.exe", Resources.tool_ctrtool);
					File.WriteAllBytes(text + "\\makerom.exe", Resources.tool_makerom);
				}
				else
				{
					File.WriteAllBytes(text + "\\ctrtool.exe", Resources.tool_ctrtool32);
					File.WriteAllBytes(text + "\\makerom.exe", Resources.tool_makerom32);
				}
				File.WriteAllBytes(text + "\\3dstool.exe", Resources.tool_3dstool);
				switch (projectProperties.InjectionMethod)
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_gb_vc_linking);
					break;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_gb_vc);
					break;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_gb_vc_alternative);
					break;
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_gb_gambatte);
					break;
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_gb_tgb_dual);
					break;
				}
				Directory.CreateDirectory(text + "\\extracted");
				ProcessStartInfo processStartInfo = new ProcessStartInfo(text + "\\ctrtool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text;
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "--content=DecryptedApp \"base.cia\"";
				Process process = Process.Start(processStartInfo);
				string text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				int exitCode = process.ExitCode;
				process.Close();
				File.Move(directoryInfo.GetFiles("DecryptedApp.0000.*")[0].FullName, text + "\\extracted\\DecryptedPartition0.bin");
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-xtf cxi DecryptedPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs DecryptedExeFS.bin --romfs DecryptedRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				File.Delete(text + "\\base.cia");
				File.Delete(text + "\\extracted\\DecryptedPartition0.bin");
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-xutf exefs DecryptedExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-xtf romfs DecryptedRomFS.bin --romfs-dir ExtractedRomFS";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				byte[] array = new byte[projectProperties.ROMFileRaw.Length];
				Array.Copy(projectProperties.ROMFileRaw, array, projectProperties.ROMFileRaw.Length);
				if (projectProperties.UsingIPSPatch)
				{
					foreach (byte[] iPSPatch in projectProperties.IPSPatches)
					{
						File.WriteAllBytes(text + "\\uips.exe", Resources.tool_uips);
						File.WriteAllBytes(text + "\\rom.bin", array);
						File.WriteAllBytes(text + "\\patch.ips", iPSPatch);
						processStartInfo = new ProcessStartInfo(text + "\\uips.exe");
						processStartInfo.CreateNoWindow = true;
						processStartInfo.WorkingDirectory = text;
						processStartInfo.UseShellExecute = false;
						processStartInfo.RedirectStandardError = true;
						processStartInfo.Arguments = "a \"patch.ips\" \"rom.bin\"";
						process = Process.Start(processStartInfo);
						text2 = "";
						while (text2 == "")
						{
							text2 = process.StandardError.ReadToEnd();
							Application.DoEvents();
						}
						exitCode = process.ExitCode;
						process.Close();
						if (exitCode != 0)
						{
							NsuiMessageBox.Show(string.Format(strings.error_ips_patching, text2), constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
						array = File.ReadAllBytes(text + "\\rom.bin");
						File.Delete(text + "\\rom.bin");
						File.Delete(text + "\\uips.exe");
					}
				}
				array[323] = 0;
				switch (injectionMethod)
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					array = GetBootstrapedROM(array, projectProperties.ContentOptions.PaletteColorizationMode, projectProperties.ContentOptions.BGPalette, projectProperties.ContentOptions.OBJ0Palette, projectProperties.ContentOptions.OBJ1Palette);
					File.Delete(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin");
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin", array);
					if (projectProperties.UsingVCPatch)
					{
						File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom.bin.patch", projectProperties.VCPatch);
					}
					break;
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom" + Path.GetExtension(projectProperties.ROMFilePath).ToLower(), array);
					break;
				}
				string text3 = "gb_" + projectProperties.CIATitleID.ToLower() + "_" + PlatformCommonUtils.GetSafeGameName(projectProperties.CIAShortName);
				switch (injectionMethod)
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
				{
					int width = projectProperties.ContentOptions.ScreenSize.Width;
					int height = projectProperties.ContentOptions.ScreenSize.Height;
					string retroArchConfig = Resources.config_ini_gb_vc;
					retroArchConfig = retroArchConfig.Replace("Width = XXX", "Width = " + width);
					retroArchConfig = retroArchConfig.Replace("Height = XXX", "Height = " + height);
					retroArchConfig = retroArchConfig.Replace("DarkEnable0 = X", "DarkEnable0 = " + (projectProperties.ContentOptions.DarkFilter ? "1" : "0"));
					retroArchConfig = retroArchConfig.Replace("DarkEnable1 = X", "DarkEnable1 = " + (projectProperties.ContentOptions.DarkFilter ? "1" : "0"));
					retroArchConfig = retroArchConfig.Replace("DarkEnable2 = X", "DarkEnable2 = " + (projectProperties.ContentOptions.DarkFilter ? "1" : "0"));
					retroArchConfig = retroArchConfig.Replace("SoundMultiSample = X", "SoundMultiSample = " + projectProperties.ContentOptions.SoundMultiSample);
					if (projectProperties.ContentOptions.PaletteColorizationMode == ContentOptions.ColorizationMode.MODE_OLD)
					{
						Palette alternativePalette = projectProperties.ContentOptions.AlternativePalette;
						retroArchConfig = retroArchConfig.Replace("Color0 = cYY,YY,YY", "Color0 = c" + Palette.To5BitColor(alternativePalette.Color0.R) + "," + Palette.To5BitColor(alternativePalette.Color0.G) + "," + Palette.To5BitColor(alternativePalette.Color0.B));
						retroArchConfig = retroArchConfig.Replace("Color1 = cYY,YY,YY", "Color1 = c" + Palette.To5BitColor(alternativePalette.Color1.R) + "," + Palette.To5BitColor(alternativePalette.Color1.G) + "," + Palette.To5BitColor(alternativePalette.Color1.B));
						retroArchConfig = retroArchConfig.Replace("Color2 = cYY,YY,YY", "Color2 = c" + Palette.To5BitColor(alternativePalette.Color2.R) + "," + Palette.To5BitColor(alternativePalette.Color2.G) + "," + Palette.To5BitColor(alternativePalette.Color2.B));
						retroArchConfig = retroArchConfig.Replace("Color3 = cYY,YY,YY", "Color3 = c" + Palette.To5BitColor(alternativePalette.Color3.R) + "," + Palette.To5BitColor(alternativePalette.Color3.G) + "," + Palette.To5BitColor(alternativePalette.Color3.B));
						retroArchConfig = retroArchConfig.Replace("ColorLCD = cYY,YY,YY", "ColorLCD = c" + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.R) : 0) + "," + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.G) : 0) + "," + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.B) : 0));
						alternativePalette = projectProperties.ContentOptions.DefaultPalette;
						retroArchConfig = retroArchConfig.Replace("Color0 = cXX,XX,XX", "Color0 = c" + Palette.To5BitColor(alternativePalette.Color0.R) + "," + Palette.To5BitColor(alternativePalette.Color0.G) + "," + Palette.To5BitColor(alternativePalette.Color0.B));
						retroArchConfig = retroArchConfig.Replace("Color1 = cXX,XX,XX", "Color1 = c" + Palette.To5BitColor(alternativePalette.Color1.R) + "," + Palette.To5BitColor(alternativePalette.Color1.G) + "," + Palette.To5BitColor(alternativePalette.Color1.B));
						retroArchConfig = retroArchConfig.Replace("Color2 = cXX,XX,XX", "Color2 = c" + Palette.To5BitColor(alternativePalette.Color2.R) + "," + Palette.To5BitColor(alternativePalette.Color2.G) + "," + Palette.To5BitColor(alternativePalette.Color2.B));
						retroArchConfig = retroArchConfig.Replace("Color3 = cXX,XX,XX", "Color3 = c" + Palette.To5BitColor(alternativePalette.Color3.R) + "," + Palette.To5BitColor(alternativePalette.Color3.G) + "," + Palette.To5BitColor(alternativePalette.Color3.B));
						retroArchConfig = retroArchConfig.Replace("ColorLCD = cXX,XX,XX", "ColorLCD = c" + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.R) : 0) + "," + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.G) : 0) + "," + ((projectProperties.ContentOptions.BorderImage != null) ? Palette.To5BitColor(alternativePalette.ColorLCD.B) : 0));
						byte[] array2 = ((injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING || injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE) ? File.ReadAllBytes(text + "\\extracted\\ExtractedRomFS\\layout.arc") : File.ReadAllBytes(text + "\\extracted\\ExtractedRomFS\\VCM\\CGBVCM\\layout.arc"));
						for (int i = 0; i < 6; i++)
						{
							alternativePalette = projectProperties.ContentOptions.DefaultPalette;
							int num;
							switch (injectionMethod)
							{
							default:
								num = 1022360;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
								num = 1022360;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
								num = 1746364;
								break;
							}
							int num2 = num;
							array2[num2 + i * 4] = alternativePalette.Color1.R;
							array2[num2 + 1 + i * 4] = alternativePalette.Color1.G;
							array2[num2 + 2 + i * 4] = alternativePalette.Color1.B;
							int num3;
							switch (injectionMethod)
							{
							default:
								num3 = 1023000;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
								num3 = 1023000;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
								num3 = 1747004;
								break;
							}
							num2 = num3;
							array2[num2 + i * 4] = alternativePalette.Color1.R;
							array2[num2 + 1 + i * 4] = alternativePalette.Color1.G;
							array2[num2 + 2 + i * 4] = alternativePalette.Color1.B;
							int num4;
							switch (injectionMethod)
							{
							default:
								num4 = 1023240;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
								num4 = 1023240;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
								num4 = 1747244;
								break;
							}
							num2 = num4;
							array2[num2 + i * 4] = alternativePalette.Color1.R;
							array2[num2 + 1 + i * 4] = alternativePalette.Color1.G;
							array2[num2 + 2 + i * 4] = alternativePalette.Color1.B;
							alternativePalette = projectProperties.ContentOptions.AlternativePalette;
							int num5;
							switch (injectionMethod)
							{
							default:
								num5 = 1022440;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
								num5 = 1022440;
								break;
							case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
								num5 = 1746444;
								break;
							}
							num2 = num5;
							array2[num2 + i * 4] = alternativePalette.Color1.R;
							array2[num2 + 1 + i * 4] = alternativePalette.Color1.G;
							array2[num2 + 2 + i * 4] = alternativePalette.Color1.B;
						}
						Bitmap bitmap = Utils.CropImage(Utils.RemoveTransparency((projectProperties.ContentOptions.BorderImage != null) ? projectProperties.ContentOptions.BorderImage : Resources.border_none, Color.Black), new Rectangle(333, 167, 66, 66));
						Bitmap bitmap2 = Utils.FillColor(new Bitmap(128, 128), Color.Black, new Rectangle(0, 0, 128, 128));
						Graphics graphics = Graphics.FromImage(bitmap2);
						graphics.DrawImage(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);
						graphics.DrawImage(bitmap, new Rectangle(0, 66, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);
						graphics.DrawImage(bitmap, new Rectangle(0, 132, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);
						byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGB8);
						byte[] dataToModify = array2;
						int startIndex;
						switch (injectionMethod)
						{
						default:
							startIndex = 1249280;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							startIndex = 1249280;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							startIndex = 2023552;
							break;
						}
						array2 = Utils.ReplaceByOffset(dataToModify, dataWithReplacer, startIndex);
						byte[] array3 = array2;
						int num6;
						switch (injectionMethod)
						{
						default:
							num6 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							num6 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							num6 = 1747600;
							break;
						}
						array3[num6 + 4] = 0;
						byte[] array4 = array2;
						int num7;
						switch (injectionMethod)
						{
						default:
							num7 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							num7 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							num7 = 1747600;
							break;
						}
						array4[num7 + 6] = 160;
						byte[] array5 = array2;
						int num8;
						switch (injectionMethod)
						{
						default:
							num8 = 1023724;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							num8 = 1023724;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							num8 = 1747728;
							break;
						}
						array5[num8 + 4] = 0;
						byte[] array6 = array2;
						int num9;
						switch (injectionMethod)
						{
						default:
							num9 = 1023724;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							num9 = 1023724;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							num9 = 1747728;
							break;
						}
						array6[num9 + 6] = 160;
						float value = Math.Max((float)(width + 66) / 2f, 167f);
						byte[] dataToModify2 = array2;
						byte[] bytes3 = BitConverter.GetBytes(value);
						int startIndex2;
						switch (injectionMethod)
						{
						default:
							startIndex2 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
							startIndex2 = 1023596;
							break;
						case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
							startIndex2 = 1747600;
							break;
						}
						array2 = Utils.ReplaceByOffset(dataToModify2, bytes3, startIndex2);
						File.Delete((injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING || injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE) ? (text + "\\extracted\\ExtractedRomFS\\layout.arc") : (text + "\\extracted\\ExtractedRomFS\\VCM\\CGBVCM\\layout.arc"));
						File.WriteAllBytes((injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING || injectionMethod == GBInjectionMethod.METHOD_VIRTUAL_CONSOLE) ? (text + "\\extracted\\ExtractedRomFS\\layout.arc") : (text + "\\extracted\\ExtractedRomFS\\VCM\\CGBVCM\\layout.arc"), array2);
					}
					else
					{
						retroArchConfig = retroArchConfig.Replace("ColorLCD = cXX,XX,XX", "ColorLCD = c31,31,31");
					}
					File.Delete(text + "\\extracted\\ExtractedRomFS\\config.ini");
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\config.ini", retroArchConfig);
					byte[] face_cgb_gb = Resources.face_cgb_gb;
					Bitmap bitmap3 = new Bitmap(512, 256);
					Graphics.FromImage(bitmap3).DrawImage((projectProperties.ContentOptions.BorderImage != null) ? projectProperties.ContentOptions.BorderImage : Resources.border_none, 56, 8);
					byte[] array7 = Textures.FromBitmap(bitmap3, Textures.ImageFormat.RGBA8, ExactSize: true);
					face_cgb_gb = Utils.ReplaceByOffset(face_cgb_gb, array7, 32);
					if (!projectProperties.ContentOptions.ShowPowerLED)
					{
						face_cgb_gb = Utils.FillWithBytes(face_cgb_gb, 0, 32 + array7.Length, face_cgb_gb.Length - 1);
					}
					File.Delete(text + "\\extracted\\ExtractedRomFS\\face_cgb.ttp");
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\face_cgb.ttp", face_cgb_gb);
					break;
				}
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
				{
					if (projectProperties.ContentOptions.BottomScreenImage != null)
					{
						projectProperties.ContentOptions.BottomScreenImage.Save(text + "\\bottom.bmp", ImageFormat.Bmp);
						File.WriteAllBytes(text + "\\magick.exe", Resources.tool_magick);
						processStartInfo = new ProcessStartInfo(text + "\\magick.exe");
						processStartInfo.CreateNoWindow = true;
						processStartInfo.WorkingDirectory = text;
						processStartInfo.UseShellExecute = false;
						processStartInfo.RedirectStandardError = true;
						processStartInfo.Arguments = "bottom.bmp -separate -reverse -channel RGB -combine -rotate 90 bottom.rgb";
						process = Process.Start(processStartInfo);
						text2 = process.StandardError.ReadToEnd();
						process.WaitForExit();
						ToolLog.Record(process, text2);
						exitCode = process.ExitCode;
						process.Close();
						File.Move(text + "\\bottom.rgb", text + "\\extracted\\ExtractedRomFS\\bottom.bin");
					}
					string retroArchConfig = frmBaseProject.GetRetroArchConfig(projectProperties.ContentOptions, text3, PIXEL_PERFECT_RESOLUTION, Platform.PLATFORM_GB);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch.cfg", retroArchConfig);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\internal_name.txt", text3);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\rom_path.txt", "romfs:/rom" + Path.GetExtension(projectProperties.ROMFilePath).ToLower());
					break;
				}
				}
				List<string> list = new List<string>();
				switch (injectionMethod)
				{
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
				{
					list = CoreOptionsGambatte.ToList();
					string coreOptions = frmBaseProject.GetCoreOptions(projectProperties.ContentOptions.CoreOptions, list);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch-core-options.cfg", coreOptions);
					break;
				}
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
				{
					list = CoreOptionsTGBDual.ToList();
					string coreOptions = frmBaseProject.GetCoreOptions(projectProperties.ContentOptions.CoreOptions, list);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch-core-options.cfg", coreOptions);
					break;
				}
				}
				File.Delete(text + "\\extracted\\ExtractedExeFS\\icon.icn");
				File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\icon.icn", bytes);
				File.Delete(text + "\\extracted\\ExtractedExeFS\\banner.bnr");
				File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\banner.bnr", bytes2);
				byte[] array8 = Utils.StringToByteArray("0" + projectProperties.CIATitleID);
				byte[] bytes4 = Encoding.ASCII.GetBytes(constants.product_code_prefix_gb + projectProperties.CIAProductCode);
				array8 = new byte[3]
				{
					array8[2],
					array8[1],
					array8[0]
				};
				byte[] dataToModify3 = File.ReadAllBytes(text + "\\extracted\\DecryptedExHeader.bin");
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array8, 457);
				dataToModify3[459] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array8, 513);
				dataToModify3[515] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array8, 1537);
				dataToModify3[1539] &= 15;
				File.WriteAllBytes(text + "\\extracted\\DecryptedExHeader.bin", dataToModify3);
				dataToModify3 = File.ReadAllBytes(text + "\\extracted\\HeaderNCCH0.bin");
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array8, 265);
				dataToModify3[267] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array8, 281);
				dataToModify3[283] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, bytes4, 336);
				File.WriteAllBytes(text + "\\extracted\\HeaderNCCH0.bin", dataToModify3);
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-ctf romfs CustomRomFS.bin --romfs-dir ExtractedRomFS";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-ctf exefs CustomExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-ctf cxi CustomPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs CustomExeFS.bin --romfs CustomRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				if (File.Exists(fileInfo.FullName))
				{
					File.Delete(fileInfo.FullName);
				}
				processStartInfo = new ProcessStartInfo(text + "\\makerom.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-f cia -minor " + projectProperties.CIAMinorVersion + " -micro " + projectProperties.CIAMicroVersion + " -content CustomPartition0.bin:0:0x00 -o \"" + fileInfo.FullName + "\"";
				process = Process.Start(processStartInfo);
				text2 = process.StandardError.ReadToEnd();
				process.WaitForExit();
				ToolLog.Record(process, text2);
				exitCode = process.ExitCode;
				process.Close();
				try
				{
					if (!ToolLog.KeepTemp)
					{
						Directory.Delete(text, recursive: true);
					}
				}
				catch
				{
				}
				return PlatformCommonUtils.ExportCIAResult.RESULT_OK;
			}
			catch (Exception nsuiEx)
			{
				ToolLog.Exception(nsuiEx);
				return PlatformCommonUtils.ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
			}
		}

		private static byte[] CreateBannerBinary(GBProjectProperties projectProperties)
		{
			GBBannerFrameStyle bannerFrameStyle = projectProperties.BannerFrameStyle;
			bool fitBannerByHeight = projectProperties.FitBannerByHeight;
			Bitmap bitmap = projectProperties.BannerInnerBitmap;
			int bannerOffsetX = projectProperties.BannerOffsetX;
			int bannerOffsetY = projectProperties.BannerOffsetY;
			Color bannerFrameColor = projectProperties.BannerFrameColor;
			Color bannerCartColor = projectProperties.BannerCartColor;
			Bitmap bitmap2 = null;
			Bitmap bitmap3 = null;
			Bitmap picture = null;
			switch (bannerFrameStyle)
			{
			case GBBannerFrameStyle.BANNER_3D_GB:
			{
				bitmap2 = Resources.banner_cgfx_inner_png_gb;
				Bitmap bitmap5 = Utils.FillColor(new Bitmap(80, 72), Color.Black, new Rectangle(0, 0, 80, 72));
				if (bitmap == null)
				{
					bitmap = bitmap5;
				}
				int num;
				int num2;
				if (fitBannerByHeight)
				{
					num = bitmap5.Height;
					num2 = bitmap.Width * bitmap5.Height / bitmap.Height;
				}
				else
				{
					num = bitmap.Height * bitmap5.Width / bitmap.Width;
					num2 = bitmap5.Width;
				}
				Bitmap bitmap4 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				Graphics graphics2 = Graphics.FromImage(bitmap5);
				bannerOffsetX = bannerOffsetX * (bitmap5.Width - bitmap4.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap5.Height - bitmap4.Height) / 2 / 100;
				graphics2.DrawImage(bitmap4, new Rectangle((bitmap5.Width - bitmap4.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap5.Height - bitmap4.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap4.Width, bitmap4.Height), 0, 0, bitmap4.Width, bitmap4.Height, GraphicsUnit.Pixel);
				Graphics.FromImage(bitmap2).DrawImage(bitmap5, 24, 14);
				bitmap3 = ((bannerCartColor == DEFAULT_CART_COLOR) ? Resources.banner_cgfx_cart_color_gb_original : Utils.ApplyColorBlend(Resources.banner_cgfx_cart_color_gb_mask, bannerCartColor));
				break;
			}
			case GBBannerFrameStyle.BANNER_3D_COLORED_FRAME:
			{
				bitmap2 = new Bitmap(Resources.banner_cgfx_inner_png_gba_mask.Width, Resources.banner_cgfx_inner_png_gba_mask.Height);
				Bitmap bitmap5 = Utils.FillColor(new Bitmap(116, 78), Color.Black, new Rectangle(0, 0, 116, 78));
				if (bitmap == null)
				{
					bitmap = bitmap5;
				}
				int num;
				int num2;
				if (fitBannerByHeight)
				{
					num = bitmap5.Height;
					num2 = bitmap.Width * bitmap5.Height / bitmap.Height;
				}
				else
				{
					num = bitmap.Height * bitmap5.Width / bitmap.Width;
					num2 = bitmap5.Width;
				}
				Bitmap bitmap4 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				Graphics graphics3 = Graphics.FromImage(bitmap5);
				bannerOffsetX = bannerOffsetX * (bitmap5.Width - bitmap4.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap5.Height - bitmap4.Height) / 2 / 100;
				graphics3.DrawImage(bitmap4, new Rectangle((bitmap5.Width - bitmap4.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap5.Height - bitmap4.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap4.Width, bitmap4.Height), 0, 0, bitmap4.Width, bitmap4.Height, GraphicsUnit.Pixel);
				Graphics graphics4 = Graphics.FromImage(bitmap2);
				graphics4.DrawImage(bitmap5, 6, 25);
				bitmap3 = Utils.ApplyColorBlend(Resources.banner_cgfx_inner_png_gba_mask, bannerFrameColor);
				picture = Utils.ApplyColorBlend(Resources.banner_cgfx_frame_color_gba_mask, bannerFrameColor);
				graphics4.DrawImage(bitmap3, 0, 0);
				break;
			}
			case GBBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
			{
				bitmap2 = new Bitmap(256, 128);
				if (bitmap == null)
				{
					bitmap = bitmap2;
				}
				int num;
				int num2;
				if (fitBannerByHeight)
				{
					num = bitmap2.Height;
					num2 = bitmap.Width * bitmap2.Height / bitmap.Height;
				}
				else
				{
					num = bitmap.Height * bitmap2.Width / bitmap.Width;
					num2 = bitmap2.Width;
				}
				Bitmap bitmap4 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: true);
				Graphics graphics = Graphics.FromImage(bitmap2);
				bannerOffsetX = bannerOffsetX * (bitmap2.Width - bitmap4.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap2.Height - bitmap4.Height) / 2 / 100;
				graphics.DrawImage(bitmap4, new Rectangle((bitmap2.Width - bitmap4.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap2.Height - bitmap4.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap4.Width, bitmap4.Height), 0, 0, bitmap4.Width, bitmap4.Height, GraphicsUnit.Pixel);
				break;
			}
			}
			Bitmap picture2 = ((!projectProperties.UsingImportedFooterBanner) ? ((Bitmap)frmEditFooterBanner.GetBanner(projectProperties.FooterBannerFont1, projectProperties.FooterBannerFont2, projectProperties.FooterBannerText1, projectProperties.FooterBannerText2, projectProperties.FooterBannerTextBrightness)) : projectProperties.ImportedFooterBanner);
			byte[] array = null;
			string text = Utils.PrepareAndGetTempFolder();
			Directory.CreateDirectory(text + "\\banner_dir");
			switch (bannerFrameStyle)
			{
			case GBBannerFrameStyle.BANNER_3D_GB:
			{
				array = Resources.banner_cgfx_gb;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 45056);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 110592);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 126976);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 16, 16, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 131072);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 8, 8, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 132096);
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 132352);
				dataWithReplacer = Textures.FromBitmap(bitmap3, Textures.ImageFormat.RGB565);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 165120);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap3, 64, 64, transparency: false), Textures.ImageFormat.RGB565);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 197888);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap3, 32, 32, transparency: false), Textures.ImageFormat.RGB565);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 206080);
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", array);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_gb);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_gb);
				break;
			}
			case GBBannerFrameStyle.BANNER_3D_COLORED_FRAME:
			{
				array = Resources.banner_cgfx_gba;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 22656);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 88192);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 104576);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 16, 16, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 108672);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 8, 8, transparency: false), Textures.ImageFormat.RGBA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 109696);
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 109952);
				dataWithReplacer = Textures.FromBitmap(picture, Textures.ImageFormat.ETC1);
				array = Utils.ReplaceByOffset(array, dataWithReplacer, 142720);
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", array);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_gb);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_gba);
				break;
			}
			case GBBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
			{
				File.WriteAllBytes(text + "\\banner_dir\\bannertool.exe", Resources.tool_bannertool);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_gb);
				bitmap2.Save(text + "\\banner_dir\\banner.png");
				Process process = Process.Start(new ProcessStartInfo(text + "\\banner_dir\\bannertool.exe")
				{
					CreateNoWindow = true,
					WorkingDirectory = text + "\\banner_dir",
					UseShellExecute = false,
					RedirectStandardError = true,
					Arguments = "makebanner -i \"banner.png\" -ca \"banner.bcwav\" -o \"banner.bin\""
				});
				process.WaitForExit();
				process.StandardError.ReadToEnd();
				_ = process.ExitCode;
				process.Close();
				File.Move(text + "\\banner_dir\\banner.bin", text + "\\banner.bin");
				break;
			}
			}
			if (bannerFrameStyle != GBBannerFrameStyle.BANNER_FLAT_2D_IMAGE)
			{
				File.WriteAllBytes(text + "\\3dstool.exe", Resources.tool_3dstool);
				Process process2 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
				{
					CreateNoWindow = true,
					WorkingDirectory = text,
					UseShellExecute = false,
					RedirectStandardError = true,
					Arguments = "-c -t banner -f banner.bin --banner-dir banner_dir\\"
				});
				process2.WaitForExit();
				process2.StandardError.ReadToEnd();
				_ = process2.ExitCode;
				process2.Close();
			}
			byte[] result = File.ReadAllBytes(text + "\\banner.bin");
			try
			{
				if (!ToolLog.KeepTemp)
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
			return result;
		}

		private bool CheckROMVCCompatibility(string fileName)
		{
			return true;
		}

		private FetchROMMetadataResult FetchROMMetadata()
		{
			Crc32 crc = new Crc32();
			string text = string.Empty;
			byte[] array = crc.ComputeHash(ProjectProperties.ROMFileRaw);
			foreach (byte b in array)
			{
				text += b.ToString("x2").ToLower();
			}
			string text2 = string.Empty;
			using (SHA1Managed sHA1Managed = new SHA1Managed())
			{
				text2 = BitConverter.ToString(sHA1Managed.ComputeHash(ProjectProperties.ROMFileRaw)).Replace("-", "").ToLower();
			}
			GameMetadata gameMetadata = PlatformCommonUtils.GetGameMetadata(ProjectProperties.Platform, text.ToLower(), PlatformCommonUtils.GetDatabase("db_mame_gb"), "crc=\",\"", "<description>,</description>", "<publisher>,</publisher>", "<year>,</year>");
			if (gameMetadata.description == "")
			{
				gameMetadata = PlatformCommonUtils.GetGameMetadata(ProjectProperties.Platform, text.ToUpper(), PlatformCommonUtils.GetDatabase("db_hyperspin_gb"), "<crc>,</crc>", "<description>,</description>", "<manufacturer>,</manufacturer>", "<year>,</year>");
			}
			if (gameMetadata.description == "")
			{
				gameMetadata = PlatformCommonUtils.GetGameMetadata(Platform.PLATFORM_GBC, text.ToLower(), PlatformCommonUtils.GetDatabase("db_mame_gbc"), "crc=\",\"", "<description>,</description>", "<publisher>,</publisher>", "<year>,</year>");
			}
			if (gameMetadata.description == "")
			{
				gameMetadata = PlatformCommonUtils.GetGameMetadata(Platform.PLATFORM_GBC, text.ToUpper(), PlatformCommonUtils.GetDatabase("db_hyperspin_gbc"), "<crc>,</crc>", "<description>,</description>", "<manufacturer>,</manufacturer>", "<year>,</year>");
			}
			gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_gb"), "crc=\",\"", "<description>,</description>");
			if (gameMetadata.img_database_entry == "")
			{
				gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text2.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_gb"), "sha1=\",\"", "<description>,</description>");
			}
			if (gameMetadata.img_database_entry == "")
			{
				gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_gbc"), "crc=\",\"", "<description>,</description>");
			}
			if (gameMetadata.img_database_entry == "")
			{
				gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text2.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_gbc"), "sha1=\",\"", "<description>,</description>");
			}
			if (!string.IsNullOrEmpty(gameMetadata.img_database_entry) && gameMetadata.img_database_entry.IndexOf("(GB Compatible)") > 0)
			{
				gameMetadata.img_database_entry = gameMetadata.img_database_entry.Remove(gameMetadata.img_database_entry.IndexOf("(GB Compatible)")).Trim();
			}
			return PlatformCommonUtils.ApplyMetadata(ProjectProperties, gameMetadata, applyMetadata: true, applyImages: true);
		}

		private void btnDownloadTitleScreenIcon_Click(object sender, EventArgs e)
		{
			string tmpImgFilePath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			new Thread((ThreadStart)delegate
			{
				try
				{
					WebClient webClient = new WebClient();
					webClient.DownloadFile(new Uri(ProjectProperties.TitleScreenFullURL), tmpImgFilePath);
					webClient.Dispose();
					BeginInvoke((Action)delegate
					{
						using (Bitmap bitmap = new Bitmap(tmpImgFilePath))
						{
							if (ProjectProperties.TitleScreenFullURL.StartsWith(constants.url_prefix_titlescreen_gb))
							{
								ProjectProperties.IconInnerBitmap = Utils.ApplyPalette(bitmap, new Palette(Color.FromArgb(248, 248, 248), Color.FromArgb(168, 168, 168), Color.FromArgb(96, 96, 96), Color.FromArgb(0, 0, 0)), ProjectProperties.ContentOptions.DefaultPalette);
							}
							else
							{
								ProjectProperties.IconInnerBitmap = bitmap;
							}
							base.MadeChanges = true;
						}
						File.Delete(tmpImgFilePath);
					});
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}).Start();
		}

		private void btnDownloadBoxArtIcon_Click(object sender, EventArgs e)
		{
			string tmpImgFilePath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			new Thread((ThreadStart)delegate
			{
				try
				{
					WebClient webClient = new WebClient();
					webClient.DownloadFile(new Uri(ProjectProperties.BoxArtFullURL), tmpImgFilePath);
					webClient.Dispose();
					BeginInvoke((Action)delegate
					{
						using (Bitmap iconInnerBitmap = new Bitmap(tmpImgFilePath))
						{
							ProjectProperties.IconInnerBitmap = iconInnerBitmap;
							base.MadeChanges = true;
						}
						File.Delete(tmpImgFilePath);
					});
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}).Start();
		}

		private void btnDownloadTitleScreenBanner_Click(object sender, EventArgs e)
		{
			string tmpImgFilePath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			new Thread((ThreadStart)delegate
			{
				try
				{
					WebClient webClient = new WebClient();
					webClient.DownloadFile(new Uri(ProjectProperties.TitleScreenFullURL), tmpImgFilePath);
					webClient.Dispose();
					BeginInvoke((Action)delegate
					{
						using (Bitmap bitmap = new Bitmap(tmpImgFilePath))
						{
							if (ProjectProperties.TitleScreenFullURL.StartsWith(constants.url_prefix_titlescreen_gb))
							{
								ProjectProperties.BannerInnerBitmap = Utils.ApplyPalette(bitmap, new Palette(Color.FromArgb(248, 248, 248), Color.FromArgb(168, 168, 168), Color.FromArgb(96, 96, 96), Color.FromArgb(0, 0, 0)), ProjectProperties.ContentOptions.DefaultPalette);
							}
							else
							{
								ProjectProperties.BannerInnerBitmap = bitmap;
							}
							base.MadeChanges = true;
						}
						File.Delete(tmpImgFilePath);
					});
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}).Start();
		}

		public Image Create3DGBBannerPreviewFromBitmap(Bitmap sourceBitmap, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap banner_3d_gb_preview = Resources.banner_3d_gb_preview;
			Bitmap bitmap = Utils.FillColor(new Bitmap(70, 63), Color.Black, new Rectangle(0, 0, 70, 63));
			Graphics graphics = Graphics.FromImage(bitmap);
			if (sourceBitmap != null)
			{
				int num;
				int num2;
				if (stretchByHeight)
				{
					num = bitmap.Height;
					num2 = sourceBitmap.Width * bitmap.Height / sourceBitmap.Height;
				}
				else
				{
					num = sourceBitmap.Height * bitmap.Width / sourceBitmap.Width;
					num2 = bitmap.Width;
				}
				Bitmap bitmap2 = Utils.ResizeBitmap(sourceBitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				diffX = diffX * (bitmap.Width - bitmap2.Width) / 2 / 100;
				diffY = diffY * (bitmap.Height - bitmap2.Height) / 2 / 100;
				graphics.DrawImage(bitmap2, new Rectangle((bitmap.Width - bitmap2.Width) / 2 + (stretchByHeight ? diffX : 0), (bitmap.Height - bitmap2.Height) / 2 + ((!stretchByHeight) ? diffY : 0), bitmap2.Width, bitmap2.Height), 0, 0, bitmap2.Width, bitmap2.Height, GraphicsUnit.Pixel);
				graphics = Graphics.FromImage(banner_3d_gb_preview);
				graphics.DrawImage(bitmap, new Rectangle(62, 27, bitmap.Width, bitmap.Height));
			}
			return banner_3d_gb_preview;
		}

		public Image Create3DGBBannerBackPreviewFromBitmap(Color cartColor)
		{
			Bitmap banner_3d_gb_back_preview = Resources.banner_3d_gb_back_preview;
			Bitmap bitmap = Utils.ApplyColorBlend(Resources.banner_3d_gb_cart_preview_mask, cartColor);
			Graphics.FromImage(banner_3d_gb_back_preview).DrawImage(bitmap, new Rectangle(36, 2, bitmap.Width, bitmap.Height));
			return banner_3d_gb_back_preview;
		}

		public Image CreateFlat2DImageBannerPreviewFromBitmap(Bitmap sourceBitmap, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap bitmap = new Bitmap(256, 128);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (sourceBitmap != null)
			{
				int num;
				int num2;
				if (stretchByHeight)
				{
					num = bitmap.Height;
					num2 = sourceBitmap.Width * bitmap.Height / sourceBitmap.Height;
				}
				else
				{
					num = sourceBitmap.Height * bitmap.Width / sourceBitmap.Width;
					num2 = bitmap.Width;
				}
				Bitmap bitmap2 = Utils.ResizeBitmap(sourceBitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: true);
				diffX = diffX * (bitmap.Width - bitmap2.Width) / 2 / 100;
				diffY = diffY * (bitmap.Height - bitmap2.Height) / 2 / 100;
				graphics.DrawImage(bitmap2, new Rectangle((bitmap.Width - bitmap2.Width) / 2 + (stretchByHeight ? diffX : 0), (bitmap.Height - bitmap2.Height) / 2 + ((!stretchByHeight) ? diffY : 0), bitmap2.Width, bitmap2.Height), 0, 0, bitmap2.Width, bitmap2.Height, GraphicsUnit.Pixel);
			}
			return bitmap;
		}

		public Image Create3DColoredFrameBannerPreviewFromBitmap(Bitmap sourceBitmap, Color frameColor, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap bitmap = new Bitmap(Resources.banner_3d_colored_frame_preview_mask.Width, Resources.banner_3d_colored_frame_preview_mask.Height);
			Bitmap bitmap2;
			if (sourceBitmap != null)
			{
				bitmap2 = Utils.FillColor(new Bitmap(104, 67), Color.Black, new Rectangle(0, 0, 104, 67));
				int num;
				int num2;
				if (stretchByHeight)
				{
					num = bitmap2.Height;
					num2 = sourceBitmap.Width * bitmap2.Height / sourceBitmap.Height;
				}
				else
				{
					num = sourceBitmap.Height * bitmap2.Width / sourceBitmap.Width;
					num2 = bitmap2.Width;
				}
				Bitmap bitmap3 = Utils.ResizeBitmap(sourceBitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				Graphics graphics = Graphics.FromImage(bitmap2);
				diffX = diffX * (bitmap2.Width - bitmap3.Width) / 2 / 100;
				diffY = diffY * (bitmap2.Height - bitmap3.Height) / 2 / 100;
				graphics.DrawImage(bitmap3, new Rectangle((bitmap2.Width - bitmap3.Width) / 2 + (stretchByHeight ? diffX : 0), (bitmap2.Height - bitmap3.Height) / 2 + ((!stretchByHeight) ? diffY : 0), bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
			}
			else
			{
				bitmap2 = Utils.FillColor(new Bitmap(104, 67), Color.FromArgb(32, 32, 32), new Rectangle(0, 0, 104, 67));
			}
			Graphics graphics2 = Graphics.FromImage(bitmap);
			graphics2.DrawImage(bitmap2, 14, 14);
			Bitmap image = Utils.ApplyColorBlend(Resources.banner_3d_colored_frame_preview_mask, frameColor);
			graphics2.DrawImage(image, 0, 0);
			return bitmap;
		}

		private void radFitIconByWidth_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.FitIconByHeight = !radFitIconByWidth.Checked;
				base.MadeChanges = true;
			}
		}

		private void radFitIconByHeight_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.FitIconByHeight = radFitIconByHeight.Checked;
				base.MadeChanges = true;
			}
		}

		private void btnLoadIcon_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_images;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageGB;
			}
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			try
			{
				using (Bitmap bitmap = new Bitmap(openFileDialog.FileName))
				{
					ProjectProperties.IconInnerBitmap = bitmap;
					if (ProjectProperties.BannerInnerBitmap == null)
					{
						ProjectProperties.BannerInnerBitmap = bitmap;
					}
					base.MadeChanges = true;
					PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void radCreateIcon_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCreateIcon.Checked)
				{
					ProjectProperties.UsingImportedIconBinary = false;
				}
				base.MadeChanges = true;
			}
		}

		private void radImportIconBinary_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radImportIconBinary.Checked)
			{
				if (ImportIconBinary() == 0)
				{
					ProjectProperties.UsingImportedIconBinary = true;
					base.MadeChanges = true;
				}
				else
				{
					ProjectProperties.UsingImportedIconBinary = false;
				}
			}
		}

		public override void TryImportIconBinary()
		{
			if (ImportIconBinary() == 0)
			{
				ProjectProperties.UsingImportedIconBinary = true;
				base.MadeChanges = true;
			}
			else
			{
				ProjectProperties.UsingImportedIconBinary = ProjectProperties.UsingImportedIconBinary;
			}
		}

		public override void TryImportBannerBinary()
		{
			if (ImportBannerBinary() == 0)
			{
				ProjectProperties.UsingImportedBannerBinary = true;
				base.MadeChanges = true;
			}
			else
			{
				ProjectProperties.UsingImportedBannerBinary = ProjectProperties.UsingImportedBannerBinary;
			}
		}

		private int ImportIconBinary()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_icon_binary;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathImportIconGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathImportIconGB;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] array = PlatformCommonUtils.ImportIconBinary(openFileDialog.FileName);
				if (array != null)
				{
					ProjectProperties.ImportedIconBinary = array;
					DoRefresh = false;
					txtCIALongName.Text = Encoding.Unicode.GetString(array, 136, 256);
					txtCIAShortName.Text = Encoding.Unicode.GetString(array, 520, 128);
					txtCIAPublisher.Text = Encoding.Unicode.GetString(array, 392, 128);
					DoRefresh = true;
					picIcon48.Image = Textures.ToBitmap(Utils.GetSubArray(array, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					picIcon24.Image = Textures.ToBitmap(Utils.GetSubArray(array, 8256L, 1152L), 24, 24, Textures.ImageFormat.RGB565, ExactSize: true);
					PlatformCommonUtils.ApplicationSettings.LastPathImportIconGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
					return 1;
				}
				NsuiMessageBox.Show(strings.error_not_a_icon_file, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return -1;
			}
			return -1;
		}

		public override int ExportIconBinary()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = strings.dialog_filter_icon_binary;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportIconGB))
			{
				saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportIconGB;
			}
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] bytes;
				if (!ProjectProperties.UsingImportedIconBinary)
				{
					bool flag = false;
					bool disableSaveDataBackups = false;
					switch (ProjectProperties.InjectionMethod)
					{
					case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
						flag = false;
						break;
					case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
						flag = true;
						break;
					case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
					case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
						flag = ProjectProperties.ContentOptions.AutomaticSaveAndLoad;
						disableSaveDataBackups = true;
						break;
					default:
						throw new Exception("Not implemented.");
					}
					bytes = PlatformCommonUtils.CreateIconBinary(ProjectProperties.CIALongName, ProjectProperties.CIAShortName, ProjectProperties.CIAPublisher, PlatformCommonUtils.CreateIcon24FromBitmap(ProjectProperties.IconInnerBitmap, ProjectProperties.IconFrameStyle, ProjectProperties.FitIconByHeight, ProjectProperties.Platform), PlatformCommonUtils.CreateIcon48FromBitmap(ProjectProperties.IconInnerBitmap, ProjectProperties.IconFrameStyle, ProjectProperties.FitIconByHeight, ProjectProperties.Platform), flag, !ProjectProperties.HideFromActivityLog, disableSaveDataBackups, new3DSExclusive: false);
				}
				else
				{
					bytes = ProjectProperties.ImportedIconBinary;
				}
				File.WriteAllBytes(saveFileDialog.FileName, bytes);
				PlatformCommonUtils.ApplicationSettings.LastPathExportIconGB = Path.GetDirectoryName(saveFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			return -1;
		}

		public override int ExportBannerBinary()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = strings.dialog_filter_banner_binary;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportBannerGB))
			{
				saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportBannerGB;
			}
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return -1;
			}
			File.WriteAllBytes(bytes: ProjectProperties.UsingImportedBannerBinary ? ProjectProperties.ImportedBannerBinary : CreateBannerBinary(ProjectProperties), path: saveFileDialog.FileName);
			PlatformCommonUtils.ApplicationSettings.LastPathExportBannerGB = Path.GetDirectoryName(saveFileDialog.FileName);
			PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
			return 0;
		}

		private void radCreateBanner_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (radCreateBanner.Checked)
				{
					ProjectProperties.UsingImportedBannerBinary = false;
				}
				base.MadeChanges = true;
			}
		}

		private void radImportBannerBinary_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh && radImportBannerBinary.Checked)
			{
				if (ImportBannerBinary() == 0)
				{
					ProjectProperties.UsingImportedBannerBinary = true;
					base.MadeChanges = true;
				}
				else
				{
					ProjectProperties.UsingImportedBannerBinary = false;
				}
			}
		}

		private int ImportBannerBinary()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_banner_binary;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathImportBannerGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathImportBannerGB;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] array = File.ReadAllBytes(openFileDialog.FileName);
				if (array[0] == 67 && array[1] == 66 && array[2] == 77 && array[3] == 68)
				{
					ProjectProperties.ImportedBannerBinary = array;
					PlatformCommonUtils.ApplicationSettings.LastPathImportBannerGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
					return 0;
				}
				NsuiMessageBox.Show(strings.error_not_a_banner_file, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return -1;
			}
			return -1;
		}

		private void comboBannerStyle_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (ProjectProperties.BannerFrameStyle != (GBBannerFrameStyle)comboBannerStyle.SelectedIndex)
				{
					base.MadeChanges = true;
				}
				ProjectProperties.BannerFrameStyle = (GBBannerFrameStyle)comboBannerStyle.SelectedIndex;
			}
		}

		private void radFitBannerByWidth_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.FitBannerByHeight = !radFitBannerByWidth.Checked;
				base.MadeChanges = true;
			}
		}

		private void radFitBannerByHeight_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.FitBannerByHeight = radFitBannerByHeight.Checked;
				base.MadeChanges = true;
			}
		}

		private void btnLoadBanner_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_images;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageGB;
			}
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			try
			{
				using (Bitmap bitmap = new Bitmap(openFileDialog.FileName))
				{
					ProjectProperties.BannerInnerBitmap = bitmap;
					if (ProjectProperties.IconInnerBitmap == null)
					{
						ProjectProperties.IconInnerBitmap = bitmap;
					}
					base.MadeChanges = true;
					PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageGB = Path.GetDirectoryName(openFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnChangeFrameColor_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = ProjectProperties.BannerFrameColor;
			colorPickerDialog.OriginalColor = DEFAULT_BANNER_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				ProjectProperties.BannerFrameColor = colorPickerDialog.SelectedColor;
				base.MadeChanges = true;
			}
		}

		private void picFooterBanner_Click(object sender, EventArgs e)
		{
			frmEditFooterBanner frmEditFooterBanner = new frmEditFooterBanner();
			frmEditFooterBanner.ImportedFooterBanner = ProjectProperties.ImportedFooterBanner;
			frmEditFooterBanner.UsingImportedFooterBanner = ProjectProperties.UsingImportedFooterBanner;
			frmEditFooterBanner.Font1 = ProjectProperties.FooterBannerFont1;
			frmEditFooterBanner.Font2 = ProjectProperties.FooterBannerFont2;
			frmEditFooterBanner.txtFooterBannerText1.Text = ProjectProperties.FooterBannerText1;
			frmEditFooterBanner.txtFooterBannerText2.Text = ProjectProperties.FooterBannerText2;
			frmEditFooterBanner.txtBrightness.Text = ProjectProperties.FooterBannerTextBrightness.ToString();
			if (frmEditFooterBanner.ShowDialog() == DialogResult.OK)
			{
				ProjectProperties.ImportedFooterBanner = frmEditFooterBanner.ImportedFooterBanner;
				ProjectProperties.UsingImportedFooterBanner = frmEditFooterBanner.UsingImportedFooterBanner;
				ProjectProperties.FooterBannerText1 = frmEditFooterBanner.txtFooterBannerText1.Text;
				ProjectProperties.FooterBannerText2 = frmEditFooterBanner.txtFooterBannerText2.Text;
				ProjectProperties.FooterBannerFont1 = frmEditFooterBanner.Font1;
				ProjectProperties.FooterBannerFont2 = frmEditFooterBanner.Font2;
				ProjectProperties.FooterBannerTextBrightness = (byte)Convert.ToInt32(frmEditFooterBanner.txtBrightness.Text);
				base.MadeChanges = true;
			}
			frmEditFooterBanner.Dispose();
		}

		private void comboInjectionMethod_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (ProjectProperties.InjectionMethod != (GBInjectionMethod)comboInjectionMethod.SelectedIndex)
				{
					base.MadeChanges = true;
				}
				ProjectProperties.InjectionMethod = (GBInjectionMethod)comboInjectionMethod.SelectedIndex;
			}
		}

		private void btnEditContentOptions_Click(object sender, EventArgs e)
		{
			frmGBContentOptionsEditor frmGBContentOptionsEditor2 = new frmGBContentOptionsEditor(this, ProjectProperties.InjectionMethod, ProjectProperties.ContentOptions, ProjectProperties.ROMFileRaw);
			if (frmGBContentOptionsEditor2.ShowDialog(this) == DialogResult.OK)
			{
				ProjectProperties.ContentOptions = new ContentOptions(frmGBContentOptionsEditor2.FinalContentOptions);
				base.MadeChanges = true;
			}
			frmGBContentOptionsEditor2.Dispose();
		}

		private void picIcon48_Click(object sender, EventArgs e)
		{
			IconFrameStyle iconFrameStyle = (IconFrameStyle)((int)(ProjectProperties.IconFrameStyle + 1) % Enum.GetValues(typeof(IconFrameStyle)).Length);
			ProjectProperties.IconFrameStyle = iconFrameStyle;
		}

		public override void RefreshParentMenus()
		{
			PlatformCommonUtils.MainForm.importBannerbinToolStripMenuItem.Enabled = PlatformCommonUtils.CanImportBannerBin(ProjectProperties);
			PlatformCommonUtils.MainForm.importIconbinToolStripMenuItem.Enabled = PlatformCommonUtils.CanImportIconBin(ProjectProperties);
			PlatformCommonUtils.MainForm.exportBannerbinToolStripMenuItem.Enabled = PlatformCommonUtils.CanExportBannerBin(ProjectProperties);
			PlatformCommonUtils.MainForm.exportIconbinToolStripMenuItem.Enabled = PlatformCommonUtils.CanExportIconBin(ProjectProperties);
			PlatformCommonUtils.MainForm.exportCIAToolStripMenuItem.Enabled = PlatformCommonUtils.CanExportCIA(ProjectProperties);
		}

		private void txtCIALongName_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (ProjectProperties.CIALongName != txtCIALongName.Text.Trim())
				{
					base.MadeChanges = true;
				}
				ProjectProperties.CIALongName = txtCIALongName.Text;
			}
		}

		private void txtCIAShortName_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (ProjectProperties.CIAShortName != txtCIAShortName.Text.Trim())
				{
					base.MadeChanges = true;
				}
				ProjectProperties.CIAShortName = txtCIAShortName.Text;
			}
		}

		private void txtCIAPublisher_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				if (ProjectProperties.CIAPublisher != txtCIAPublisher.Text.Trim())
				{
					base.MadeChanges = true;
				}
				ProjectProperties.CIAPublisher = txtCIAPublisher.Text;
			}
		}

		private void txtCIAProductCode_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !Utils.IsLetterOrNumber(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void txtCIAProductCode_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh && Utils.AreLettersOrNumbers(txtCIAProductCode.Text) && txtCIAProductCode.Text.Length == 4)
			{
				ProjectProperties.CIAProductCode = txtCIAProductCode.Text.Trim().ToUpper();
				base.MadeChanges = true;
			}
		}

		private void txtCIAProductCode_Leave(object sender, EventArgs e)
		{
			if (!Utils.AreLettersOrNumbers(txtCIAProductCode.Text) || txtCIAProductCode.Text.Length != 4)
			{
				txtCIAProductCode.Text = ProjectProperties.CIAProductCode;
				SystemSounds.Beep.Play();
			}
		}

		private void picShuffleProductCode_Click(object sender, EventArgs e)
		{
			ProjectProperties.CIAProductCode = Utils.RandomString(4, "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
			base.MadeChanges = true;
		}

		private void txtCIATitleID_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !Utils.IsHex(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void txtCIATitleID_TextChanged(object sender, EventArgs e)
		{
			if (DoRefresh && Utils.AreHex(txtCIATitleID.Text) && txtCIATitleID.Text.Length == 5)
			{
				ProjectProperties.CIATitleID = txtCIATitleID.Text.Trim().ToUpper();
				base.MadeChanges = true;
			}
		}

		private void txtCIATitleID_Leave(object sender, EventArgs e)
		{
			if (!Utils.AreHex(txtCIATitleID.Text) || txtCIATitleID.Text.Length != 5)
			{
				txtCIATitleID.Text = ProjectProperties.CIATitleID;
				SystemSounds.Beep.Play();
			}
		}

		private void picShuffleCIATitleID_Click(object sender, EventArgs e)
		{
			ProjectProperties.CIATitleID = PlatformCommonUtils.GetRandomTitleID(base.GameOnLibrary);
			base.MadeChanges = true;
		}

		private void chkIPSPatch_CheckedChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (chkIPSPatch.Checked)
			{
				List<byte[]> ipsPatchesList = new List<byte[]>();
				List<string> ipsFilePathsList = new List<string>();
				if (PlatformCommonUtils.LoadIPSPatch(ProjectProperties.Platform, out ipsPatchesList, out ipsFilePathsList) == 0)
				{
					ProjectProperties.IPSPatches = ipsPatchesList;
					ProjectProperties.IPSFilePaths = ipsFilePathsList;
					ProjectProperties.UsingIPSPatch = true;
					base.MadeChanges = true;
				}
				else
				{
					ProjectProperties.UsingIPSPatch = false;
				}
			}
			else
			{
				ProjectProperties.UsingIPSPatch = false;
			}
		}

		private void webInjectionMethodDescription_Navigating(object sender, WebBrowserNavigatingEventArgs e)
		{
			if (e.Url.AbsoluteUri != "about:blank")
			{
				e.Cancel = true;
				Process.Start(e.Url.ToString());
			}
		}

		private void btnDownloadBoxArtBanner_Click(object sender, EventArgs e)
		{
			string tmpImgFilePath = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			new Thread((ThreadStart)delegate
			{
				try
				{
					WebClient webClient = new WebClient();
					webClient.DownloadFile(new Uri(ProjectProperties.BoxArtFullURL), tmpImgFilePath);
					webClient.Dispose();
					BeginInvoke((Action)delegate
					{
						using (Bitmap bannerInnerBitmap = new Bitmap(tmpImgFilePath))
						{
							ProjectProperties.BannerInnerBitmap = bannerInnerBitmap;
							base.MadeChanges = true;
						}
						File.Delete(tmpImgFilePath);
					});
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}).Start();
		}

		private void trkBannerOffsetX_Scroll(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.BannerOffsetX = trkBannerOffsetX.Value;
				base.MadeChanges = true;
			}
		}

		private void trkBannerOffsetY_Scroll(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.BannerOffsetY = trkBannerOffsetY.Value;
				base.MadeChanges = true;
			}
		}

		private void trkBannerOffsetY_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				ProjectProperties.BannerOffsetY = 0;
			}
			base.MadeChanges = true;
		}

		private void trkBannerOffsetX_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				ProjectProperties.BannerOffsetX = 0;
			}
			base.MadeChanges = true;
		}

		private void txtCIAMinorVersion_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			try
			{
				uint num = Convert.ToUInt32(txtCIAMinorVersion.Text);
				if (num < 0)
				{
					num = 0u;
				}
				else if (num > 63)
				{
					num = 63u;
				}
				ProjectProperties.CIAMinorVersion = num;
				base.MadeChanges = true;
			}
			catch
			{
				ProjectProperties.CIAMinorVersion = ProjectProperties.CIAMinorVersion;
			}
		}

		private void txtCIAMicroVersion_TextChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			try
			{
				uint num = Convert.ToUInt32(txtCIAMicroVersion.Text);
				if (num < 0)
				{
					num = 0u;
				}
				else if (num > 15)
				{
					num = 15u;
				}
				ProjectProperties.CIAMicroVersion = num;
				base.MadeChanges = true;
			}
			catch
			{
				ProjectProperties.CIAMicroVersion = ProjectProperties.CIAMicroVersion;
			}
		}

		private void txtCIAMinorVersion_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !Utils.IsNumeric(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void txtCIAMicroVersion_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !Utils.IsNumeric(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void chkHideFromActivityLog_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.HideFromActivityLog = chkHideFromActivityLog.Checked;
				base.MadeChanges = true;
			}
		}

		private void chkVCPatch_CheckedChanged(object sender, EventArgs e)
		{
			if (!DoRefresh)
			{
				return;
			}
			if (chkVCPatch.Checked)
			{
				if (LoadVCPatch() == 0)
				{
					ProjectProperties.UsingVCPatch = true;
					base.MadeChanges = true;
				}
				else
				{
					ProjectProperties.UsingVCPatch = false;
				}
			}
			else
			{
				ProjectProperties.UsingVCPatch = false;
			}
		}

		private int LoadVCPatch()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_vc_patch;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchGB))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchGB;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] vCPatch = File.ReadAllBytes(openFileDialog.FileName);
				ProjectProperties.VCPatch = vCPatch;
				ProjectProperties.VCPatchFilePath = openFileDialog.FileName;
				PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchGB = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			return -1;
		}

		private void btnChangeCartColor_Click(object sender, EventArgs e)
		{
			ColorPickerDialog colorPickerDialog = new ColorPickerDialog();
			colorPickerDialog.OldColor = ProjectProperties.BannerCartColor;
			colorPickerDialog.OriginalColor = DEFAULT_CART_COLOR;
			colorPickerDialog.ShowDialog();
			if (colorPickerDialog.SelectedColor != colorPickerDialog.OldColor)
			{
				ProjectProperties.BannerCartColor = colorPickerDialog.SelectedColor;
				base.MadeChanges = true;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.GB.frmGBInject));
			this.groupCIABanner = new System.Windows.Forms.GroupBox();
			this.btnChangeCartColor = new System.Windows.Forms.Button();
			this.trkBannerOffsetY = new System.Windows.Forms.TrackBar();
			this.trkBannerOffsetX = new System.Windows.Forms.TrackBar();
			this.btnDownloadBoxArtBanner = new System.Windows.Forms.Button();
			this.pictureBox10 = new System.Windows.Forms.PictureBox();
			this.pictureBox9 = new System.Windows.Forms.PictureBox();
			this.pictureBox8 = new System.Windows.Forms.PictureBox();
			this.btnChangeFrameColor = new System.Windows.Forms.Button();
			this.picFooterBanner = new System.Windows.Forms.PictureBox();
			this.panel3 = new System.Windows.Forms.Panel();
			this.radFitBannerByHeight = new System.Windows.Forms.RadioButton();
			this.radFitBannerByWidth = new System.Windows.Forms.RadioButton();
			this.btnDownloadTitleScreenBanner = new System.Windows.Forms.Button();
			this.btnLoadBanner = new System.Windows.Forms.Button();
			this.pictureBox5 = new System.Windows.Forms.PictureBox();
			this.pictureBox6 = new System.Windows.Forms.PictureBox();
			this.pictureBox7 = new System.Windows.Forms.PictureBox();
			this.radImportBannerBinary = new System.Windows.Forms.RadioButton();
			this.radCreateBanner = new System.Windows.Forms.RadioButton();
			this.comboBannerStyle = new System.Windows.Forms.ComboBox();
			this.panel3DGBBanner = new System.Windows.Forms.Panel();
			this.pic3DGBBannerPreview = new System.Windows.Forms.PictureBox();
			this.panelFlat2DImageBanner = new System.Windows.Forms.Panel();
			this.picFlat2DImageBannerPreview = new System.Windows.Forms.PictureBox();
			this.panel3DColoredFrameBanner = new System.Windows.Forms.Panel();
			this.pic3DColoredFrameBannerPreview = new System.Windows.Forms.PictureBox();
			this.panelImportedBanner = new System.Windows.Forms.Panel();
			this.lblImportedBanner = new System.Windows.Forms.Label();
			this.pic3DSuperFamicomBannerPreview = new System.Windows.Forms.PictureBox();
			this.groupCIAIconAndName = new System.Windows.Forms.GroupBox();
			this.panel2 = new System.Windows.Forms.Panel();
			this.radFitIconByHeight = new System.Windows.Forms.RadioButton();
			this.radFitIconByWidth = new System.Windows.Forms.RadioButton();
			this.pictureBox3 = new System.Windows.Forms.PictureBox();
			this.pictureBox4 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.radImportIconBinary = new System.Windows.Forms.RadioButton();
			this.radCreateIcon = new System.Windows.Forms.RadioButton();
			this.txtCIALongName = new System.Windows.Forms.TextBox();
			this.picIcon24 = new System.Windows.Forms.PictureBox();
			this.lblCIALongName = new System.Windows.Forms.Label();
			this.picIcon48 = new System.Windows.Forms.PictureBox();
			this.lblCIAPublisher = new System.Windows.Forms.Label();
			this.btnDownloadTitleScreenIcon = new System.Windows.Forms.Button();
			this.lblCIAShortName = new System.Windows.Forms.Label();
			this.txtCIAShortName = new System.Windows.Forms.TextBox();
			this.btnDownloadBoxArtIcon = new System.Windows.Forms.Button();
			this.txtCIAPublisher = new System.Windows.Forms.TextBox();
			this.btnLoadIcon = new System.Windows.Forms.Button();
			this.lblCIAIcon = new System.Windows.Forms.Label();
			this.groupContentOptions = new System.Windows.Forms.GroupBox();
			this.btnEditContentOptions = new System.Windows.Forms.Button();
			this.webInjectionMethodDescription = new System.Windows.Forms.WebBrowser();
			this.comboInjectionMethod = new System.Windows.Forms.ComboBox();
			this.lblInjectionMethod = new System.Windows.Forms.Label();
			this.groupCIAHeaderOptions = new System.Windows.Forms.GroupBox();
			this.chkHideFromActivityLog = new System.Windows.Forms.CheckBox();
			this.lblCIAMinorVersion = new System.Windows.Forms.Label();
			this.lblCIAMicroVersion = new System.Windows.Forms.Label();
			this.txtCIAMicroVersion = new System.Windows.Forms.TextBox();
			this.txtCIAMinorVersion = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblCIATitleID = new System.Windows.Forms.Label();
			this.lblCIAProductCode = new System.Windows.Forms.Label();
			this.picShuffleCIATitleID = new System.Windows.Forms.PictureBox();
			this.picShuffleCIAProductCode = new System.Windows.Forms.PictureBox();
			this.txtCIATitleID = new System.Windows.Forms.TextBox();
			this.txtCIAProductCode = new System.Windows.Forms.TextBox();
			this.groupGamePatches = new System.Windows.Forms.GroupBox();
			this.lblCurrentVCPatchFile = new System.Windows.Forms.Label();
			this.chkVCPatch = new System.Windows.Forms.CheckBox();
			this.lblCurrentIPSFile = new System.Windows.Forms.Label();
			this.chkIPSPatch = new System.Windows.Forms.CheckBox();
			this.groupGameInformation = new System.Windows.Forms.GroupBox();
			this.lblCurrentROM = new System.Windows.Forms.Label();
			this.lblGameYear = new System.Windows.Forms.Label();
			this.lblGameDeveloperPublisher = new System.Windows.Forms.Label();
			this.lblGameName = new System.Windows.Forms.Label();
			this.pic3DGBBackBannerPreview = new System.Windows.Forms.PictureBox();
			this.groupCIABanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerOffsetY).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.trkBannerOffsetX).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox10).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox9).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox8).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picFooterBanner).BeginInit();
			this.panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox7).BeginInit();
			this.panel3DGBBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DGBBannerPreview).BeginInit();
			this.panelFlat2DImageBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picFlat2DImageBannerPreview).BeginInit();
			this.panel3DColoredFrameBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DColoredFrameBannerPreview).BeginInit();
			this.panelImportedBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DSuperFamicomBannerPreview).BeginInit();
			this.groupCIAIconAndName.SuspendLayout();
			this.panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon24).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon48).BeginInit();
			this.groupContentOptions.SuspendLayout();
			this.groupCIAHeaderOptions.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIATitleID).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIAProductCode).BeginInit();
			this.groupGamePatches.SuspendLayout();
			this.groupGameInformation.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DGBBackBannerPreview).BeginInit();
			base.SuspendLayout();
			this.groupCIABanner.Controls.Add(this.btnChangeCartColor);
			this.groupCIABanner.Controls.Add(this.trkBannerOffsetY);
			this.groupCIABanner.Controls.Add(this.trkBannerOffsetX);
			this.groupCIABanner.Controls.Add(this.btnDownloadBoxArtBanner);
			this.groupCIABanner.Controls.Add(this.pictureBox10);
			this.groupCIABanner.Controls.Add(this.pictureBox9);
			this.groupCIABanner.Controls.Add(this.pictureBox8);
			this.groupCIABanner.Controls.Add(this.btnChangeFrameColor);
			this.groupCIABanner.Controls.Add(this.picFooterBanner);
			this.groupCIABanner.Controls.Add(this.panel3);
			this.groupCIABanner.Controls.Add(this.btnDownloadTitleScreenBanner);
			this.groupCIABanner.Controls.Add(this.btnLoadBanner);
			this.groupCIABanner.Controls.Add(this.pictureBox5);
			this.groupCIABanner.Controls.Add(this.pictureBox6);
			this.groupCIABanner.Controls.Add(this.pictureBox7);
			this.groupCIABanner.Controls.Add(this.radImportBannerBinary);
			this.groupCIABanner.Controls.Add(this.radCreateBanner);
			this.groupCIABanner.Controls.Add(this.comboBannerStyle);
			this.groupCIABanner.Controls.Add(this.panel3DGBBanner);
			this.groupCIABanner.Controls.Add(this.panelFlat2DImageBanner);
			this.groupCIABanner.Controls.Add(this.panel3DColoredFrameBanner);
			this.groupCIABanner.Controls.Add(this.panelImportedBanner);
			componentResourceManager.ApplyResources(this.groupCIABanner, "groupCIABanner");
			this.groupCIABanner.Name = "groupCIABanner";
			this.groupCIABanner.TabStop = false;
			componentResourceManager.ApplyResources(this.btnChangeCartColor, "btnChangeCartColor");
			this.btnChangeCartColor.Name = "btnChangeCartColor";
			this.btnChangeCartColor.UseMnemonic = false;
			this.btnChangeCartColor.UseVisualStyleBackColor = true;
			this.btnChangeCartColor.Click += new System.EventHandler(btnChangeCartColor_Click);
			componentResourceManager.ApplyResources(this.trkBannerOffsetY, "trkBannerOffsetY");
			this.trkBannerOffsetY.Maximum = 100;
			this.trkBannerOffsetY.Minimum = -100;
			this.trkBannerOffsetY.Name = "trkBannerOffsetY";
			this.trkBannerOffsetY.TickStyle = System.Windows.Forms.TickStyle.None;
			this.trkBannerOffsetY.Scroll += new System.EventHandler(trkBannerOffsetY_Scroll);
			this.trkBannerOffsetY.MouseDown += new System.Windows.Forms.MouseEventHandler(trkBannerOffsetY_MouseDown);
			componentResourceManager.ApplyResources(this.trkBannerOffsetX, "trkBannerOffsetX");
			this.trkBannerOffsetX.Maximum = 100;
			this.trkBannerOffsetX.Minimum = -100;
			this.trkBannerOffsetX.Name = "trkBannerOffsetX";
			this.trkBannerOffsetX.TickStyle = System.Windows.Forms.TickStyle.None;
			this.trkBannerOffsetX.Scroll += new System.EventHandler(trkBannerOffsetX_Scroll);
			this.trkBannerOffsetX.MouseDown += new System.Windows.Forms.MouseEventHandler(trkBannerOffsetX_MouseDown);
			componentResourceManager.ApplyResources(this.btnDownloadBoxArtBanner, "btnDownloadBoxArtBanner");
			this.btnDownloadBoxArtBanner.Name = "btnDownloadBoxArtBanner";
			this.btnDownloadBoxArtBanner.UseMnemonic = false;
			this.btnDownloadBoxArtBanner.UseVisualStyleBackColor = true;
			this.btnDownloadBoxArtBanner.Click += new System.EventHandler(btnDownloadBoxArtBanner_Click);
			this.pictureBox10.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox10, "pictureBox10");
			this.pictureBox10.Name = "pictureBox10";
			this.pictureBox10.TabStop = false;
			this.pictureBox9.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox9, "pictureBox9");
			this.pictureBox9.Name = "pictureBox9";
			this.pictureBox9.TabStop = false;
			this.pictureBox8.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox8, "pictureBox8");
			this.pictureBox8.Name = "pictureBox8";
			this.pictureBox8.TabStop = false;
			componentResourceManager.ApplyResources(this.btnChangeFrameColor, "btnChangeFrameColor");
			this.btnChangeFrameColor.Name = "btnChangeFrameColor";
			this.btnChangeFrameColor.UseMnemonic = false;
			this.btnChangeFrameColor.UseVisualStyleBackColor = true;
			this.btnChangeFrameColor.Click += new System.EventHandler(btnChangeFrameColor_Click);
			this.picFooterBanner.BackColor = System.Drawing.SystemColors.Control;
			this.picFooterBanner.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picFooterBanner, "picFooterBanner");
			this.picFooterBanner.Name = "picFooterBanner";
			this.picFooterBanner.TabStop = false;
			this.picFooterBanner.Click += new System.EventHandler(picFooterBanner_Click);
			this.panel3.BackColor = System.Drawing.SystemColors.ControlDark;
			this.panel3.Controls.Add(this.radFitBannerByHeight);
			this.panel3.Controls.Add(this.radFitBannerByWidth);
			componentResourceManager.ApplyResources(this.panel3, "panel3");
			this.panel3.Name = "panel3";
			this.radFitBannerByHeight.BackColor = System.Drawing.SystemColors.ButtonFace;
			componentResourceManager.ApplyResources(this.radFitBannerByHeight, "radFitBannerByHeight");
			this.radFitBannerByHeight.Name = "radFitBannerByHeight";
			this.radFitBannerByHeight.UseMnemonic = false;
			this.radFitBannerByHeight.UseVisualStyleBackColor = false;
			this.radFitBannerByHeight.CheckedChanged += new System.EventHandler(radFitBannerByHeight_CheckedChanged);
			this.radFitBannerByWidth.BackColor = System.Drawing.SystemColors.Control;
			this.radFitBannerByWidth.Checked = true;
			componentResourceManager.ApplyResources(this.radFitBannerByWidth, "radFitBannerByWidth");
			this.radFitBannerByWidth.Name = "radFitBannerByWidth";
			this.radFitBannerByWidth.TabStop = true;
			this.radFitBannerByWidth.UseMnemonic = false;
			this.radFitBannerByWidth.UseVisualStyleBackColor = false;
			this.radFitBannerByWidth.CheckedChanged += new System.EventHandler(radFitBannerByWidth_CheckedChanged);
			componentResourceManager.ApplyResources(this.btnDownloadTitleScreenBanner, "btnDownloadTitleScreenBanner");
			this.btnDownloadTitleScreenBanner.Name = "btnDownloadTitleScreenBanner";
			this.btnDownloadTitleScreenBanner.UseMnemonic = false;
			this.btnDownloadTitleScreenBanner.UseVisualStyleBackColor = true;
			this.btnDownloadTitleScreenBanner.Click += new System.EventHandler(btnDownloadTitleScreenBanner_Click);
			componentResourceManager.ApplyResources(this.btnLoadBanner, "btnLoadBanner");
			this.btnLoadBanner.Name = "btnLoadBanner";
			this.btnLoadBanner.UseMnemonic = false;
			this.btnLoadBanner.UseVisualStyleBackColor = true;
			this.btnLoadBanner.Click += new System.EventHandler(btnLoadBanner_Click);
			this.pictureBox5.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox5, "pictureBox5");
			this.pictureBox5.Name = "pictureBox5";
			this.pictureBox5.TabStop = false;
			this.pictureBox6.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox6, "pictureBox6");
			this.pictureBox6.Name = "pictureBox6";
			this.pictureBox6.TabStop = false;
			this.pictureBox7.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox7, "pictureBox7");
			this.pictureBox7.Name = "pictureBox7";
			this.pictureBox7.TabStop = false;
			componentResourceManager.ApplyResources(this.radImportBannerBinary, "radImportBannerBinary");
			this.radImportBannerBinary.Name = "radImportBannerBinary";
			this.radImportBannerBinary.TabStop = true;
			this.radImportBannerBinary.UseMnemonic = false;
			this.radImportBannerBinary.UseVisualStyleBackColor = true;
			this.radImportBannerBinary.CheckedChanged += new System.EventHandler(radImportBannerBinary_CheckedChanged);
			componentResourceManager.ApplyResources(this.radCreateBanner, "radCreateBanner");
			this.radCreateBanner.Checked = true;
			this.radCreateBanner.Name = "radCreateBanner";
			this.radCreateBanner.TabStop = true;
			this.radCreateBanner.UseMnemonic = false;
			this.radCreateBanner.UseVisualStyleBackColor = true;
			this.radCreateBanner.CheckedChanged += new System.EventHandler(radCreateBanner_CheckedChanged);
			this.comboBannerStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBannerStyle.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboBannerStyle, "comboBannerStyle");
			this.comboBannerStyle.Name = "comboBannerStyle";
			this.comboBannerStyle.SelectedIndexChanged += new System.EventHandler(comboBannerStyle_SelectedIndexChanged);
			this.panel3DGBBanner.Controls.Add(this.pic3DGBBackBannerPreview);
			this.panel3DGBBanner.Controls.Add(this.pic3DGBBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DGBBanner, "panel3DGBBanner");
			this.panel3DGBBanner.Name = "panel3DGBBanner";
			this.pic3DGBBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_gb_preview;
			componentResourceManager.ApplyResources(this.pic3DGBBannerPreview, "pic3DGBBannerPreview");
			this.pic3DGBBannerPreview.Name = "pic3DGBBannerPreview";
			this.pic3DGBBannerPreview.TabStop = false;
			this.panelFlat2DImageBanner.Controls.Add(this.picFlat2DImageBannerPreview);
			componentResourceManager.ApplyResources(this.panelFlat2DImageBanner, "panelFlat2DImageBanner");
			this.panelFlat2DImageBanner.Name = "panelFlat2DImageBanner";
			componentResourceManager.ApplyResources(this.picFlat2DImageBannerPreview, "picFlat2DImageBannerPreview");
			this.picFlat2DImageBannerPreview.Name = "picFlat2DImageBannerPreview";
			this.picFlat2DImageBannerPreview.TabStop = false;
			this.panel3DColoredFrameBanner.Controls.Add(this.pic3DColoredFrameBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DColoredFrameBanner, "panel3DColoredFrameBanner");
			this.panel3DColoredFrameBanner.Name = "panel3DColoredFrameBanner";
			this.pic3DColoredFrameBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_colored_frame_preview_mask;
			componentResourceManager.ApplyResources(this.pic3DColoredFrameBannerPreview, "pic3DColoredFrameBannerPreview");
			this.pic3DColoredFrameBannerPreview.Name = "pic3DColoredFrameBannerPreview";
			this.pic3DColoredFrameBannerPreview.TabStop = false;
			this.panelImportedBanner.Controls.Add(this.lblImportedBanner);
			componentResourceManager.ApplyResources(this.panelImportedBanner, "panelImportedBanner");
			this.panelImportedBanner.Name = "panelImportedBanner";
			componentResourceManager.ApplyResources(this.lblImportedBanner, "lblImportedBanner");
			this.lblImportedBanner.ForeColor = System.Drawing.Color.Red;
			this.lblImportedBanner.Name = "lblImportedBanner";
			this.lblImportedBanner.UseMnemonic = false;
			this.pic3DSuperFamicomBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_super_famicom_preview;
			componentResourceManager.ApplyResources(this.pic3DSuperFamicomBannerPreview, "pic3DSuperFamicomBannerPreview");
			this.pic3DSuperFamicomBannerPreview.Name = "pic3DSuperFamicomBannerPreview";
			this.pic3DSuperFamicomBannerPreview.TabStop = false;
			this.groupCIAIconAndName.Controls.Add(this.panel2);
			this.groupCIAIconAndName.Controls.Add(this.pictureBox3);
			this.groupCIAIconAndName.Controls.Add(this.pictureBox4);
			this.groupCIAIconAndName.Controls.Add(this.pictureBox2);
			this.groupCIAIconAndName.Controls.Add(this.pictureBox1);
			this.groupCIAIconAndName.Controls.Add(this.radImportIconBinary);
			this.groupCIAIconAndName.Controls.Add(this.radCreateIcon);
			this.groupCIAIconAndName.Controls.Add(this.txtCIALongName);
			this.groupCIAIconAndName.Controls.Add(this.picIcon24);
			this.groupCIAIconAndName.Controls.Add(this.lblCIALongName);
			this.groupCIAIconAndName.Controls.Add(this.picIcon48);
			this.groupCIAIconAndName.Controls.Add(this.lblCIAPublisher);
			this.groupCIAIconAndName.Controls.Add(this.btnDownloadTitleScreenIcon);
			this.groupCIAIconAndName.Controls.Add(this.lblCIAShortName);
			this.groupCIAIconAndName.Controls.Add(this.txtCIAShortName);
			this.groupCIAIconAndName.Controls.Add(this.btnDownloadBoxArtIcon);
			this.groupCIAIconAndName.Controls.Add(this.txtCIAPublisher);
			this.groupCIAIconAndName.Controls.Add(this.btnLoadIcon);
			this.groupCIAIconAndName.Controls.Add(this.lblCIAIcon);
			componentResourceManager.ApplyResources(this.groupCIAIconAndName, "groupCIAIconAndName");
			this.groupCIAIconAndName.Name = "groupCIAIconAndName";
			this.groupCIAIconAndName.TabStop = false;
			this.panel2.BackColor = System.Drawing.SystemColors.ControlDark;
			this.panel2.Controls.Add(this.radFitIconByHeight);
			this.panel2.Controls.Add(this.radFitIconByWidth);
			componentResourceManager.ApplyResources(this.panel2, "panel2");
			this.panel2.Name = "panel2";
			this.radFitIconByHeight.BackColor = System.Drawing.SystemColors.Control;
			this.radFitIconByHeight.Checked = true;
			componentResourceManager.ApplyResources(this.radFitIconByHeight, "radFitIconByHeight");
			this.radFitIconByHeight.Name = "radFitIconByHeight";
			this.radFitIconByHeight.TabStop = true;
			this.radFitIconByHeight.UseMnemonic = false;
			this.radFitIconByHeight.UseVisualStyleBackColor = false;
			this.radFitIconByHeight.CheckedChanged += new System.EventHandler(radFitIconByHeight_CheckedChanged);
			this.radFitIconByWidth.BackColor = System.Drawing.SystemColors.Control;
			componentResourceManager.ApplyResources(this.radFitIconByWidth, "radFitIconByWidth");
			this.radFitIconByWidth.Name = "radFitIconByWidth";
			this.radFitIconByWidth.UseMnemonic = false;
			this.radFitIconByWidth.UseVisualStyleBackColor = false;
			this.radFitIconByWidth.CheckedChanged += new System.EventHandler(radFitIconByWidth_CheckedChanged);
			this.pictureBox3.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox3, "pictureBox3");
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.TabStop = false;
			this.pictureBox4.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox4, "pictureBox4");
			this.pictureBox4.Name = "pictureBox4";
			this.pictureBox4.TabStop = false;
			this.pictureBox2.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox2, "pictureBox2");
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.TabStop = false;
			this.pictureBox1.BackColor = System.Drawing.SystemColors.ControlDark;
			componentResourceManager.ApplyResources(this.pictureBox1, "pictureBox1");
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.radImportIconBinary, "radImportIconBinary");
			this.radImportIconBinary.Name = "radImportIconBinary";
			this.radImportIconBinary.TabStop = true;
			this.radImportIconBinary.UseMnemonic = false;
			this.radImportIconBinary.UseVisualStyleBackColor = true;
			this.radImportIconBinary.CheckedChanged += new System.EventHandler(radImportIconBinary_CheckedChanged);
			componentResourceManager.ApplyResources(this.radCreateIcon, "radCreateIcon");
			this.radCreateIcon.Checked = true;
			this.radCreateIcon.Name = "radCreateIcon";
			this.radCreateIcon.TabStop = true;
			this.radCreateIcon.UseMnemonic = false;
			this.radCreateIcon.UseVisualStyleBackColor = true;
			this.radCreateIcon.CheckedChanged += new System.EventHandler(radCreateIcon_CheckedChanged);
			componentResourceManager.ApplyResources(this.txtCIALongName, "txtCIALongName");
			this.txtCIALongName.Name = "txtCIALongName";
			this.txtCIALongName.TextChanged += new System.EventHandler(txtCIALongName_TextChanged);
			this.picIcon24.BackColor = System.Drawing.Color.Black;
			this.picIcon24.Cursor = System.Windows.Forms.Cursors.Hand;
			this.picIcon24.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.icon_24_frame_nintendo;
			componentResourceManager.ApplyResources(this.picIcon24, "picIcon24");
			this.picIcon24.Name = "picIcon24";
			this.picIcon24.TabStop = false;
			this.picIcon24.Click += new System.EventHandler(picIcon48_Click);
			componentResourceManager.ApplyResources(this.lblCIALongName, "lblCIALongName");
			this.lblCIALongName.Name = "lblCIALongName";
			this.lblCIALongName.UseMnemonic = false;
			this.picIcon48.BackColor = System.Drawing.Color.Black;
			this.picIcon48.Cursor = System.Windows.Forms.Cursors.Hand;
			this.picIcon48.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.icon_48_frame_nintendo;
			componentResourceManager.ApplyResources(this.picIcon48, "picIcon48");
			this.picIcon48.Name = "picIcon48";
			this.picIcon48.TabStop = false;
			this.picIcon48.Click += new System.EventHandler(picIcon48_Click);
			componentResourceManager.ApplyResources(this.lblCIAPublisher, "lblCIAPublisher");
			this.lblCIAPublisher.Name = "lblCIAPublisher";
			this.lblCIAPublisher.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnDownloadTitleScreenIcon, "btnDownloadTitleScreenIcon");
			this.btnDownloadTitleScreenIcon.Name = "btnDownloadTitleScreenIcon";
			this.btnDownloadTitleScreenIcon.UseMnemonic = false;
			this.btnDownloadTitleScreenIcon.UseVisualStyleBackColor = true;
			this.btnDownloadTitleScreenIcon.Click += new System.EventHandler(btnDownloadTitleScreenIcon_Click);
			componentResourceManager.ApplyResources(this.lblCIAShortName, "lblCIAShortName");
			this.lblCIAShortName.Name = "lblCIAShortName";
			this.lblCIAShortName.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCIAShortName, "txtCIAShortName");
			this.txtCIAShortName.Name = "txtCIAShortName";
			this.txtCIAShortName.TextChanged += new System.EventHandler(txtCIAShortName_TextChanged);
			componentResourceManager.ApplyResources(this.btnDownloadBoxArtIcon, "btnDownloadBoxArtIcon");
			this.btnDownloadBoxArtIcon.Name = "btnDownloadBoxArtIcon";
			this.btnDownloadBoxArtIcon.UseMnemonic = false;
			this.btnDownloadBoxArtIcon.UseVisualStyleBackColor = true;
			this.btnDownloadBoxArtIcon.Click += new System.EventHandler(btnDownloadBoxArtIcon_Click);
			componentResourceManager.ApplyResources(this.txtCIAPublisher, "txtCIAPublisher");
			this.txtCIAPublisher.Name = "txtCIAPublisher";
			this.txtCIAPublisher.TextChanged += new System.EventHandler(txtCIAPublisher_TextChanged);
			componentResourceManager.ApplyResources(this.btnLoadIcon, "btnLoadIcon");
			this.btnLoadIcon.Name = "btnLoadIcon";
			this.btnLoadIcon.UseMnemonic = false;
			this.btnLoadIcon.UseVisualStyleBackColor = true;
			this.btnLoadIcon.Click += new System.EventHandler(btnLoadIcon_Click);
			componentResourceManager.ApplyResources(this.lblCIAIcon, "lblCIAIcon");
			this.lblCIAIcon.Name = "lblCIAIcon";
			this.lblCIAIcon.UseMnemonic = false;
			this.groupContentOptions.Controls.Add(this.btnEditContentOptions);
			this.groupContentOptions.Controls.Add(this.webInjectionMethodDescription);
			this.groupContentOptions.Controls.Add(this.comboInjectionMethod);
			this.groupContentOptions.Controls.Add(this.lblInjectionMethod);
			componentResourceManager.ApplyResources(this.groupContentOptions, "groupContentOptions");
			this.groupContentOptions.Name = "groupContentOptions";
			this.groupContentOptions.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditContentOptions, "btnEditContentOptions");
			this.btnEditContentOptions.Name = "btnEditContentOptions";
			this.btnEditContentOptions.UseMnemonic = false;
			this.btnEditContentOptions.UseVisualStyleBackColor = true;
			this.btnEditContentOptions.Click += new System.EventHandler(btnEditContentOptions_Click);
			this.webInjectionMethodDescription.IsWebBrowserContextMenuEnabled = false;
			componentResourceManager.ApplyResources(this.webInjectionMethodDescription, "webInjectionMethodDescription");
			this.webInjectionMethodDescription.Name = "webInjectionMethodDescription";
			this.webInjectionMethodDescription.WebBrowserShortcutsEnabled = false;
			this.webInjectionMethodDescription.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(webInjectionMethodDescription_Navigating);
			this.comboInjectionMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboInjectionMethod.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboInjectionMethod, "comboInjectionMethod");
			this.comboInjectionMethod.Name = "comboInjectionMethod";
			this.comboInjectionMethod.SelectedIndexChanged += new System.EventHandler(comboInjectionMethod_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.lblInjectionMethod, "lblInjectionMethod");
			this.lblInjectionMethod.Name = "lblInjectionMethod";
			this.lblInjectionMethod.UseMnemonic = false;
			this.groupCIAHeaderOptions.Controls.Add(this.chkHideFromActivityLog);
			this.groupCIAHeaderOptions.Controls.Add(this.lblCIAMinorVersion);
			this.groupCIAHeaderOptions.Controls.Add(this.lblCIAMicroVersion);
			this.groupCIAHeaderOptions.Controls.Add(this.txtCIAMicroVersion);
			this.groupCIAHeaderOptions.Controls.Add(this.txtCIAMinorVersion);
			this.groupCIAHeaderOptions.Controls.Add(this.label3);
			this.groupCIAHeaderOptions.Controls.Add(this.label1);
			this.groupCIAHeaderOptions.Controls.Add(this.label2);
			this.groupCIAHeaderOptions.Controls.Add(this.lblCIATitleID);
			this.groupCIAHeaderOptions.Controls.Add(this.lblCIAProductCode);
			this.groupCIAHeaderOptions.Controls.Add(this.picShuffleCIATitleID);
			this.groupCIAHeaderOptions.Controls.Add(this.picShuffleCIAProductCode);
			this.groupCIAHeaderOptions.Controls.Add(this.txtCIATitleID);
			this.groupCIAHeaderOptions.Controls.Add(this.txtCIAProductCode);
			componentResourceManager.ApplyResources(this.groupCIAHeaderOptions, "groupCIAHeaderOptions");
			this.groupCIAHeaderOptions.Name = "groupCIAHeaderOptions";
			this.groupCIAHeaderOptions.TabStop = false;
			componentResourceManager.ApplyResources(this.chkHideFromActivityLog, "chkHideFromActivityLog");
			this.chkHideFromActivityLog.Name = "chkHideFromActivityLog";
			this.chkHideFromActivityLog.UseVisualStyleBackColor = true;
			this.chkHideFromActivityLog.CheckedChanged += new System.EventHandler(chkHideFromActivityLog_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblCIAMinorVersion, "lblCIAMinorVersion");
			this.lblCIAMinorVersion.Name = "lblCIAMinorVersion";
			this.lblCIAMinorVersion.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblCIAMicroVersion, "lblCIAMicroVersion");
			this.lblCIAMicroVersion.Name = "lblCIAMicroVersion";
			this.lblCIAMicroVersion.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtCIAMicroVersion, "txtCIAMicroVersion");
			this.txtCIAMicroVersion.Name = "txtCIAMicroVersion";
			this.txtCIAMicroVersion.TextChanged += new System.EventHandler(txtCIAMicroVersion_TextChanged);
			this.txtCIAMicroVersion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtCIAMicroVersion_KeyPress);
			componentResourceManager.ApplyResources(this.txtCIAMinorVersion, "txtCIAMinorVersion");
			this.txtCIAMinorVersion.Name = "txtCIAMinorVersion";
			this.txtCIAMinorVersion.TextChanged += new System.EventHandler(txtCIAMinorVersion_TextChanged);
			this.txtCIAMinorVersion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtCIAMinorVersion_KeyPress);
			componentResourceManager.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			this.label1.UseMnemonic = false;
			this.label2.BackColor = System.Drawing.SystemColors.ButtonFace;
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			this.label2.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblCIATitleID, "lblCIATitleID");
			this.lblCIATitleID.Name = "lblCIATitleID";
			this.lblCIATitleID.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblCIAProductCode, "lblCIAProductCode");
			this.lblCIAProductCode.Name = "lblCIAProductCode";
			this.lblCIAProductCode.UseMnemonic = false;
			this.picShuffleCIATitleID.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picShuffleCIATitleID, "picShuffleCIATitleID");
			this.picShuffleCIATitleID.Name = "picShuffleCIATitleID";
			this.picShuffleCIATitleID.TabStop = false;
			this.picShuffleCIATitleID.Click += new System.EventHandler(picShuffleCIATitleID_Click);
			this.picShuffleCIAProductCode.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picShuffleCIAProductCode, "picShuffleCIAProductCode");
			this.picShuffleCIAProductCode.Name = "picShuffleCIAProductCode";
			this.picShuffleCIAProductCode.TabStop = false;
			this.picShuffleCIAProductCode.Click += new System.EventHandler(picShuffleProductCode_Click);
			componentResourceManager.ApplyResources(this.txtCIATitleID, "txtCIATitleID");
			this.txtCIATitleID.Name = "txtCIATitleID";
			this.txtCIATitleID.TextChanged += new System.EventHandler(txtCIATitleID_TextChanged);
			this.txtCIATitleID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtCIATitleID_KeyPress);
			this.txtCIATitleID.Leave += new System.EventHandler(txtCIATitleID_Leave);
			componentResourceManager.ApplyResources(this.txtCIAProductCode, "txtCIAProductCode");
			this.txtCIAProductCode.Name = "txtCIAProductCode";
			this.txtCIAProductCode.TextChanged += new System.EventHandler(txtCIAProductCode_TextChanged);
			this.txtCIAProductCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtCIAProductCode_KeyPress);
			this.txtCIAProductCode.Leave += new System.EventHandler(txtCIAProductCode_Leave);
			this.groupGamePatches.Controls.Add(this.lblCurrentVCPatchFile);
			this.groupGamePatches.Controls.Add(this.chkVCPatch);
			this.groupGamePatches.Controls.Add(this.lblCurrentIPSFile);
			this.groupGamePatches.Controls.Add(this.chkIPSPatch);
			componentResourceManager.ApplyResources(this.groupGamePatches, "groupGamePatches");
			this.groupGamePatches.Name = "groupGamePatches";
			this.groupGamePatches.TabStop = false;
			componentResourceManager.ApplyResources(this.lblCurrentVCPatchFile, "lblCurrentVCPatchFile");
			this.lblCurrentVCPatchFile.ForeColor = System.Drawing.Color.Black;
			this.lblCurrentVCPatchFile.Name = "lblCurrentVCPatchFile";
			this.lblCurrentVCPatchFile.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.chkVCPatch, "chkVCPatch");
			this.chkVCPatch.Name = "chkVCPatch";
			this.chkVCPatch.UseMnemonic = false;
			this.chkVCPatch.UseVisualStyleBackColor = true;
			this.chkVCPatch.CheckedChanged += new System.EventHandler(chkVCPatch_CheckedChanged);
			componentResourceManager.ApplyResources(this.lblCurrentIPSFile, "lblCurrentIPSFile");
			this.lblCurrentIPSFile.ForeColor = System.Drawing.Color.Black;
			this.lblCurrentIPSFile.Name = "lblCurrentIPSFile";
			this.lblCurrentIPSFile.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.chkIPSPatch, "chkIPSPatch");
			this.chkIPSPatch.Name = "chkIPSPatch";
			this.chkIPSPatch.UseMnemonic = false;
			this.chkIPSPatch.UseVisualStyleBackColor = true;
			this.chkIPSPatch.CheckedChanged += new System.EventHandler(chkIPSPatch_CheckedChanged);
			this.groupGameInformation.Controls.Add(this.lblCurrentROM);
			this.groupGameInformation.Controls.Add(this.lblGameYear);
			this.groupGameInformation.Controls.Add(this.lblGameDeveloperPublisher);
			this.groupGameInformation.Controls.Add(this.lblGameName);
			componentResourceManager.ApplyResources(this.groupGameInformation, "groupGameInformation");
			this.groupGameInformation.Name = "groupGameInformation";
			this.groupGameInformation.TabStop = false;
			componentResourceManager.ApplyResources(this.lblCurrentROM, "lblCurrentROM");
			this.lblCurrentROM.Name = "lblCurrentROM";
			this.lblCurrentROM.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblGameYear, "lblGameYear");
			this.lblGameYear.Name = "lblGameYear";
			this.lblGameYear.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblGameDeveloperPublisher, "lblGameDeveloperPublisher");
			this.lblGameDeveloperPublisher.Name = "lblGameDeveloperPublisher";
			this.lblGameDeveloperPublisher.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.lblGameName, "lblGameName");
			this.lblGameName.Name = "lblGameName";
			this.lblGameName.UseMnemonic = false;
			this.pic3DGBBackBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_gb_back_preview;
			componentResourceManager.ApplyResources(this.pic3DGBBackBannerPreview, "pic3DGBBackBannerPreview");
			this.pic3DGBBackBannerPreview.Name = "pic3DGBBackBannerPreview";
			this.pic3DGBBackBannerPreview.TabStop = false;
			componentResourceManager.ApplyResources(this, "$this");
			this.BackColor = System.Drawing.SystemColors.Control;
			base.Controls.Add(this.groupGameInformation);
			base.Controls.Add(this.groupGamePatches);
			base.Controls.Add(this.groupCIAHeaderOptions);
			base.Controls.Add(this.groupContentOptions);
			base.Controls.Add(this.groupCIABanner);
			base.Controls.Add(this.groupCIAIconAndName);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frmGBInject";
			this.groupCIABanner.ResumeLayout(false);
			this.groupCIABanner.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.trkBannerOffsetY).EndInit();
			((System.ComponentModel.ISupportInitialize)this.trkBannerOffsetX).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox10).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox9).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox8).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picFooterBanner).EndInit();
			this.panel3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox7).EndInit();
			this.panel3DGBBanner.ResumeLayout(false);
			this.panel3DGBBanner.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DGBBannerPreview).EndInit();
			this.panelFlat2DImageBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picFlat2DImageBannerPreview).EndInit();
			this.panel3DColoredFrameBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DColoredFrameBannerPreview).EndInit();
			this.panelImportedBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DSuperFamicomBannerPreview).EndInit();
			this.groupCIAIconAndName.ResumeLayout(false);
			this.groupCIAIconAndName.PerformLayout();
			this.panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon24).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon48).EndInit();
			this.groupContentOptions.ResumeLayout(false);
			this.groupCIAHeaderOptions.ResumeLayout(false);
			this.groupCIAHeaderOptions.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIATitleID).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIAProductCode).EndInit();
			this.groupGamePatches.ResumeLayout(false);
			this.groupGamePatches.PerformLayout();
			this.groupGameInformation.ResumeLayout(false);
			this.groupGameInformation.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DGBBackBannerPreview).EndInit();
			base.ResumeLayout(false);
		}
	}
}
