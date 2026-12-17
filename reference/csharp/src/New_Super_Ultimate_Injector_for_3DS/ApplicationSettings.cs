using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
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
	public class ApplicationSettings
	{
		public enum FitStyle
		{
			FIT_WIDTH,
			FIT_HEIGHT
		}

		public CultureInfo Language;

		public bool ShowPopupDialogWhenFinishingCIA;

		public bool MakeSoundWhenFinishingCIA;

		public bool OpenCIAFolderWhenFinishingCIA;

		public bool InstallCIAWhenFinishingCIA;

		public string IP3DS;

		public bool ShowTooltips;

		public bool AutoUpdateDatabases;

		public string GBABios;

		public string FDSBios;

		public string LastPathImportFooterBanner;

		public string LastPathLoadROMNES;

		public string LastPathLoadROMFDS;

		public string LastPathLoadROMSNES;

		public string LastPathLoadROMGB;

		public string LastPathLoadROMGBC;

		public string LastPathLoadROMGBA;

		public string LastPathLoadROMGEN;

		public string LastPathPushCIA;

		public string LastPathExportProjects;

		public string LastPathExportCIANES;

		public string LastPathExportCIAFDS;

		public string LastPathExportCIASNES;

		public string LastPathExportCIAGB;

		public string LastPathExportCIAGBC;

		public string LastPathExportCIAGBA;

		public string LastPathExportCIAGEN;

		public string LastPathExportCIAsFromLibrary;

		public string LastPathGBABios;

		public string LastPathFDSBios;

		public string LastPathBottomScreenNES;

		public string LastPathBottomScreenFDS;

		public string LastPathBottomScreenSNES;

		public string LastPathBottomScreenGB;

		public string LastPathBottomScreenGBC;

		public string LastPathBottomScreenGBA;

		public string LastPathBottomScreenGEN;

		public string LastPathBorderNES;

		public string LastPathBorderFDS;

		public string LastPathBorderSNES;

		public string LastPathBorderGB;

		public string LastPathBorderGBC;

		public string LastPathLoadPaletteSchemeGB;

		public string LastPathSavePaletteSchemeGB;

		public string LastPathLoadIconImageNES;

		public string LastPathLoadIconImageFDS;

		public string LastPathLoadIconImageSNES;

		public string LastPathLoadIconImageGB;

		public string LastPathLoadIconImageGBC;

		public string LastPathLoadIconImageGBA;

		public string LastPathLoadIconImageGEN;

		public string LastPathExportIconNES;

		public string LastPathExportIconFDS;

		public string LastPathExportIconSNES;

		public string LastPathExportIconGB;

		public string LastPathExportIconGBC;

		public string LastPathExportIconGBA;

		public string LastPathExportIconGEN;

		public string LastPathImportIconNES;

		public string LastPathImportIconFDS;

		public string LastPathImportIconSNES;

		public string LastPathImportIconGB;

		public string LastPathImportIconGBC;

		public string LastPathImportIconGBA;

		public string LastPathImportIconGEN;

		public string LastPathLoadBannerImageNES;

		public string LastPathLoadBannerImageFDS;

		public string LastPathLoadBannerImageSNES;

		public string LastPathLoadBannerImageGB;

		public string LastPathLoadBannerImageGBC;

		public string LastPathLoadBannerImageGBA;

		public string LastPathLoadBannerImageGEN;

		public string LastPathExportBannerNES;

		public string LastPathExportBannerFDS;

		public string LastPathExportBannerSNES;

		public string LastPathExportBannerGB;

		public string LastPathExportBannerGBC;

		public string LastPathExportBannerGBA;

		public string LastPathExportBannerGEN;

		public string LastPathImportBannerNES;

		public string LastPathImportBannerFDS;

		public string LastPathImportBannerSNES;

		public string LastPathImportBannerGB;

		public string LastPathImportBannerGBC;

		public string LastPathImportBannerGBA;

		public string LastPathImportBannerGEN;

		public string LastPathLoadVCPatchNES;

		public string LastPathLoadVCPatchFDS;

		public string LastPathLoadVCPatchGB;

		public string LastPathLoadVCPatchGBC;

		public string LastPathLoadIPSPatchNES;

		public string LastPathLoadIPSPatchFDS;

		public string LastPathLoadIPSPatchSNES;

		public string LastPathLoadIPSPatchGB;

		public string LastPathLoadIPSPatchGBC;

		public string LastPathLoadIPSPatchGBA;

		public string LastPathLoadIPSPatchGEN;

		public static int PLATFORM_COUNT = 7;

		public int[] DefaultBannerFrameStyle = new int[PLATFORM_COUNT];

		public FitStyle[] DefaultBannerFit = new FitStyle[PLATFORM_COUNT];

		public Color[] DefaultBannerColor = new Color[PLATFORM_COUNT];

		public Font[] DefaultBannerFont1 = new Font[PLATFORM_COUNT];

		public Font[] DefaultBannerFont2 = new Font[PLATFORM_COUNT];

		public byte[] DefaultBannerTextBrightness = new byte[PLATFORM_COUNT];

		public IconFrameStyle[] DefaultIconFrameStyle = new IconFrameStyle[PLATFORM_COUNT];

		public FitStyle[] DefaultIconFit = new FitStyle[PLATFORM_COUNT];

		public int[] DefaultInjectionMethod = new int[PLATFORM_COUNT];

		public Size[] DefaultScreenSize = new Size[PLATFORM_COUNT];

		public bool[] DefaultEnableBilinearFilter = new bool[PLATFORM_COUNT];

		public bool[] DefaultDisableDarkFilter = new bool[PLATFORM_COUNT];

		public bool[] DefaultEnableSuspendPoint = new bool[PLATFORM_COUNT];

		public bool[] DefaultEnableRewindFeature = new bool[PLATFORM_COUNT];

		public Tuple<Bitmap, string>[] DefaultBottomScreenImage = new Tuple<Bitmap, string>[PLATFORM_COUNT];

		public Tuple<Bitmap, string>[] DefaultBorderImage = new Tuple<Bitmap, string>[PLATFORM_COUNT];

		public Mapping3DS[] DefaultButtonsLayout = new Mapping3DS[PLATFORM_COUNT];

		public CoreOptions[] DefaultCoreOptions = new CoreOptions[PLATFORM_COUNT];

		public Color DefaultCartColorNES;

		public bool DefaultEnableDownloadPlayNES;

		public OverscanCropInfo DefaultOverscanCropInfoNES;

		public Color DefaultCartColorFDS;

		public bool DefaultEnableDownloadPlayFDS;

		public OverscanCropInfo DefaultOverscanCropInfoFDS;

		public byte DefaultSoundVolumeSNES;

		public Color DefaultCartColorGB;

		public bool DefaultDisablePowerLedGB;

		public int DefaultSoundMultiSampleGB;

		public ContentOptions.ColorizationMode DefaultPaletteColorizationModeGB;

		public Palette DefaultDefaultPaletteGB;

		public Palette DefaultAlternativePaletteGB;

		public Palette DefaultBGPaletteGB;

		public Palette DefaultOBJ0PaletteGB;

		public Palette DefaultOBJ1PaletteGB;

		public Color DefaultBorderColorGBC;

		public bool DefaultDisablePowerLedGBC;

		public int DefaultSoundMultiSampleGBC;

		public byte DefaultGhostingAdjustmentGBA;

		public ContentOptions.ColorConfig DefaultScreenColorConfigGBA;

		public bool DefaultApplySleepPatchGBA;

		public bool DefaultApplyRebootPatchGBA;

		public PatchButtonCombo DefaultSleepButtonComboGBA;

		public PatchButtonCombo DefaultWakeUpButtonComboGBA;

		public PatchButtonCombo DefaultRebootButtonComboGBA;

		public ApplicationSettings(IniFile file)
		{
			for (int i = 0; i < PLATFORM_COUNT; i++)
			{
				DefaultCoreOptions[i] = new CoreOptions((Platform)i);
			}
			string text = file.Read("language", "settings");
			if (text == "")
			{
				text = Thread.CurrentThread.CurrentCulture.Name;
			}
			try
			{
				Language = new CultureInfo(text);
			}
			catch
			{
				Language = new CultureInfo("en");
			}
			text = file.Read("show_popup_when_finishing_cia", "settings");
			if (text == "")
			{
				text = "1";
			}
			ShowPopupDialogWhenFinishingCIA = text == "1";
			text = file.Read("make_sound_when_finishing_cia", "settings");
			if (text == "")
			{
				text = "1";
			}
			MakeSoundWhenFinishingCIA = text == "1";
			text = file.Read("open_cia_folder_when_finishing", "settings");
			if (text == "")
			{
				text = "0";
			}
			OpenCIAFolderWhenFinishingCIA = text == "1";
			text = file.Read("install_cia_when_finishing", "settings");
			if (text == "")
			{
				text = "0";
			}
			InstallCIAWhenFinishingCIA = text == "1";
			text = file.Read("3ds_ip", "settings");
			if (text == "")
			{
				text = "";
			}
			IP3DS = text;
			text = file.Read("show_tooltips", "settings");
			if (text == "")
			{
				text = "1";
			}
			ShowTooltips = text == "1";
			text = file.Read("autoupdate_databases", "settings");
			if (text == "")
			{
				text = "1";
			}
			AutoUpdateDatabases = text == "1";
			text = file.Read("gba_bios", "bios");
			if (text == "")
			{
				text = "";
			}
			GBABios = Utils.GetFullPath(text, Path.GetDirectoryName(Application.ExecutablePath));
			text = file.Read("fds_bios", "bios");
			if (text == "")
			{
				text = "";
			}
			FDSBios = Utils.GetFullPath(text, Path.GetDirectoryName(Application.ExecutablePath));
			text = file.Read("last_path_import_footer_banner", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportFooterBanner = text;
			text = file.Read("last_path_load_rom_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMNES = text;
			text = file.Read("last_path_load_rom_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMFDS = text;
			text = file.Read("last_path_load_rom_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMSNES = text;
			text = file.Read("last_path_load_rom_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMGB = text;
			text = file.Read("last_path_load_rom_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMGBC = text;
			text = file.Read("last_path_load_rom_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMGBA = text;
			text = file.Read("last_path_load_rom_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadROMGEN = text;
			text = file.Read("last_path_push_cia", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathPushCIA = text;
			text = file.Read("last_path_export_projects", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportProjects = text;
			text = file.Read("last_path_export_cia_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIANES = text;
			text = file.Read("last_path_export_cia_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAFDS = text;
			text = file.Read("last_path_export_cia_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIASNES = text;
			text = file.Read("last_path_export_cia_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAGB = text;
			text = file.Read("last_path_export_cia_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAGBC = text;
			text = file.Read("last_path_export_cia_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAGBA = text;
			text = file.Read("last_path_export_cia_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAGEN = text;
			text = file.Read("last_path_export_cia_from_library", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportCIAsFromLibrary = text;
			text = file.Read("last_path_bios_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathGBABios = text;
			text = file.Read("last_path_bios_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathFDSBios = text;
			text = file.Read("last_path_bottom_screen_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenNES = text;
			text = file.Read("last_path_bottom_screen_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenFDS = text;
			text = file.Read("last_path_bottom_screen_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenSNES = text;
			text = file.Read("last_path_bottom_screen_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenGB = text;
			text = file.Read("last_path_bottom_screen_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenGBC = text;
			text = file.Read("last_path_bottom_screen_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenGBA = text;
			text = file.Read("last_path_bottom_screen_gEN", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBottomScreenGEN = text;
			text = file.Read("last_path_border_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBorderNES = text;
			text = file.Read("last_path_border_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBorderFDS = text;
			text = file.Read("last_path_border_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBorderSNES = text;
			text = file.Read("last_path_border_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBorderGB = text;
			text = file.Read("last_path_border_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathBorderGBC = text;
			text = file.Read("last_path_load_palette_scheme_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadPaletteSchemeGB = text;
			text = file.Read("last_path_save_palette_scheme_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathSavePaletteSchemeGB = text;
			text = file.Read("last_path_load_icon_image_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageNES = text;
			text = file.Read("last_path_load_icon_image_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageFDS = text;
			text = file.Read("last_path_load_icon_image_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageSNES = text;
			text = file.Read("last_path_load_icon_image_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageGB = text;
			text = file.Read("last_path_load_icon_image_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageGBC = text;
			text = file.Read("last_path_load_icon_image_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageGBA = text;
			text = file.Read("last_path_load_icon_image_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIconImageGEN = text;
			text = file.Read("last_path_export_icon_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconNES = text;
			text = file.Read("last_path_export_icon_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconFDS = text;
			text = file.Read("last_path_export_icon_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconSNES = text;
			text = file.Read("last_path_export_icon_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconGB = text;
			text = file.Read("last_path_export_icon_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconGBC = text;
			text = file.Read("last_path_export_icon_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconGBA = text;
			text = file.Read("last_path_export_icon_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportIconGEN = text;
			text = file.Read("last_path_import_icon_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconNES = text;
			text = file.Read("last_path_import_icon_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconFDS = text;
			text = file.Read("last_path_import_icon_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconSNES = text;
			text = file.Read("last_path_import_icon_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconGB = text;
			text = file.Read("last_path_import_icon_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconGBC = text;
			text = file.Read("last_path_import_icon_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconGBA = text;
			text = file.Read("last_path_import_icon_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportIconGEN = text;
			text = file.Read("last_path_load_banner_image_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageNES = text;
			text = file.Read("last_path_load_banner_image_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageFDS = text;
			text = file.Read("last_path_load_banner_image_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageSNES = text;
			text = file.Read("last_path_load_banner_image_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageGB = text;
			text = file.Read("last_path_load_banner_image_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageGBC = text;
			text = file.Read("last_path_load_banner_image_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageGBA = text;
			text = file.Read("last_path_load_banner_image_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadBannerImageGEN = text;
			text = file.Read("last_path_export_banner_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerNES = text;
			text = file.Read("last_path_export_banner_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerFDS = text;
			text = file.Read("last_path_export_banner_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerSNES = text;
			text = file.Read("last_path_export_banner_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerGB = text;
			text = file.Read("last_path_export_banner_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerGBC = text;
			text = file.Read("last_path_export_banner_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerGBA = text;
			text = file.Read("last_path_export_banner_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathExportBannerGEN = text;
			text = file.Read("last_path_import_banner_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerNES = text;
			text = file.Read("last_path_import_banner_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerFDS = text;
			text = file.Read("last_path_import_banner_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerSNES = text;
			text = file.Read("last_path_import_banner_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerGB = text;
			text = file.Read("last_path_import_banner_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerGBC = text;
			text = file.Read("last_path_import_banner_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerGBA = text;
			text = file.Read("last_path_import_banner_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathImportBannerGEN = text;
			text = file.Read("last_path_load_vc_patch_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadVCPatchNES = text;
			text = file.Read("last_path_load_vc_patch_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadVCPatchFDS = text;
			text = file.Read("last_path_load_vc_patch_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadVCPatchGB = text;
			text = file.Read("last_path_load_vc_patch_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadVCPatchGBC = text;
			text = file.Read("last_path_load_ips_patch_nes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchNES = text;
			text = file.Read("last_path_load_ips_patch_fds", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchFDS = text;
			text = file.Read("last_path_load_ips_patch_snes", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchSNES = text;
			text = file.Read("last_path_load_ips_patch_gb", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchGB = text;
			text = file.Read("last_path_load_ips_patch_gbc", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchGBC = text;
			text = file.Read("last_path_load_ips_patch_gba", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchGBA = text;
			text = file.Read("last_path_load_ips_patch_gen", "paths");
			if (text == "")
			{
				text = "";
			}
			LastPathLoadIPSPatchGEN = text;
			text = file.Read("default_banner_style", "nes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[0] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[0] = 0;
			}
			text = file.Read("default_banner_fit", "nes");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[0] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "nes");
			string[] array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmNESInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmNESInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmNESInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[0] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[0] = frmNESInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_cart_color", "nes");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmNESInject.DEFAULT_CART_COLOR.R.ToString(),
					frmNESInject.DEFAULT_CART_COLOR.G.ToString(),
					frmNESInject.DEFAULT_CART_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultCartColorNES = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultCartColorNES = frmNESInject.DEFAULT_CART_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "nes");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			string text2 = file.Read("default_banner_font_size_1", "nes");
			if (text2 == "")
			{
				text2 = "18";
			}
			string text3 = file.Read("default_banner_font_style_1", "nes");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[0] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[0] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[0].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[0] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "nes");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "nes");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "nes");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[0] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[0] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[0].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[0] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "nes");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[0] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[0] = 32;
			}
			text = file.Read("default_icon_style", "nes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[0] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[0] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "nes");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[0] = ((!(text == "width")) ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "nes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[0] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[0] = 0;
			}
			text = file.Read("default_screen_size_width", "nes");
			if (text == "")
			{
				text = frmNESInject.PIXEL_PERFECT_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "nes");
			if (text2 == "")
			{
				text2 = frmNESInject.PIXEL_PERFECT_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[0] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[0] = new Size(frmNESInject.PIXEL_PERFECT_RESOLUTION.Width, frmNESInject.PIXEL_PERFECT_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "nes");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[0] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "nes");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[0] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "nes");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[0] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "nes");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[0] = text == "1";
			text = file.Read("default_bottom_screen_image", "nes");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[0] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_NES, DefaultInjectionMethod[0]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[0] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[0] = new Tuple<Bitmap, string>(null, null);
				}
			}
			text = file.Read("default_border_image", "nes");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBorderImage[0] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBorderBitmap(int.Parse(text), Color.Empty, Platform.PLATFORM_NES, DefaultInjectionMethod[0]), null);
			}
			catch
			{
				try
				{
					DefaultBorderImage[0] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBorderImage[0] = new Tuple<Bitmap, string>(null, null);
				}
			}
			Mapping3DS mapping3DS = new Mapping3DS(Platform.PLATFORM_NES);
			foreach (PropertyInfo item in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item.Name), "nes");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_NES))
				{
					item.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[0] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item2 in new CoreOptions(Platform.PLATFORM_NES))
			{
				text = file.Read("default_core_option_" + item2.Key, "nes");
				if (PlatformCommonUtils.CoreOptionsDictionary[item2.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[0][item2.Key] = text;
				}
			}
			text = file.Read("default_enable_download_play", "nes");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableDownloadPlayNES = ((!(text == "0")) ? true : false);
			text = file.Read("default_overscan_crop_enable", "nes");
			if (text == "")
			{
				text = "0";
			}
			text2 = file.Read("default_overscan_crop_h", "nes");
			if (text2 == "")
			{
				text2 = "0";
			}
			text3 = file.Read("default_overscan_crop_v", "nes");
			if (text3 == "")
			{
				text3 = "1";
			}
			string text4 = file.Read("default_overscan_crop_clip_up", "nes");
			if (text4 == "")
			{
				text4 = "8";
			}
			string text5 = file.Read("default_overscan_crop_clip_down", "nes");
			if (text5 == "")
			{
				text5 = "8";
			}
			string text6 = file.Read("default_overscan_crop_clip_left", "nes");
			if (text6 == "")
			{
				text6 = "0";
			}
			string text7 = file.Read("default_overscan_crop_clip_right", "nes");
			if (text7 == "")
			{
				text7 = "0";
			}
			string text8 = file.Read("default_overscan_crop_stretch_to_fill", "nes");
			if (text8 == "")
			{
				text8 = "0";
			}
			try
			{
				DefaultOverscanCropInfoNES = new OverscanCropInfo(text == "1", text2 == "1", text3 == "1", int.Parse(text4), int.Parse(text5), int.Parse(text6), int.Parse(text7), text8 == "1");
			}
			catch
			{
				DefaultOverscanCropInfoNES = new OverscanCropInfo();
			}
			text = file.Read("default_banner_style", "fds");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[1] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[1] = 0;
			}
			text = file.Read("default_banner_fit", "fds");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[1] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "fds");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmFDSInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmFDSInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmFDSInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[1] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[1] = frmFDSInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_cart_color", "fds");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmFDSInject.DEFAULT_CART_COLOR.R.ToString(),
					frmFDSInject.DEFAULT_CART_COLOR.G.ToString(),
					frmFDSInject.DEFAULT_CART_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultCartColorFDS = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultCartColorFDS = frmFDSInject.DEFAULT_CART_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "fds");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "fds");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "fds");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[1] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[1] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[1].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[1] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "fds");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "fds");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "fds");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[1] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[1] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[1].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[1] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "fds");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[1] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[1] = 32;
			}
			text = file.Read("default_icon_style", "fds");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[1] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[1] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "fds");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[1] = ((!(text == "width")) ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "fds");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[1] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[1] = 1;
			}
			text = file.Read("default_screen_size_width", "fds");
			if (text == "")
			{
				text = frmFDSInject.PIXEL_PERFECT_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "fds");
			if (text2 == "")
			{
				text2 = frmFDSInject.PIXEL_PERFECT_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[1] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[1] = new Size(frmFDSInject.PIXEL_PERFECT_RESOLUTION.Width, frmFDSInject.PIXEL_PERFECT_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "fds");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[1] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "fds");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[1] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "fds");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[1] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "fds");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[1] = text == "1";
			text = file.Read("default_bottom_screen_image", "fds");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[1] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_FDS, DefaultInjectionMethod[1]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[1] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[1] = new Tuple<Bitmap, string>(null, null);
				}
			}
			text = file.Read("default_border_image", "fds");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBorderImage[1] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBorderBitmap(int.Parse(text), Color.Empty, Platform.PLATFORM_FDS, DefaultInjectionMethod[1]), null);
			}
			catch
			{
				try
				{
					DefaultBorderImage[1] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBorderImage[1] = new Tuple<Bitmap, string>(null, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_FDS);
			foreach (PropertyInfo item3 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item3.Name), "fds");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_FDS))
				{
					item3.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[1] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item4 in new CoreOptions(Platform.PLATFORM_FDS))
			{
				text = file.Read("default_core_option_" + item4.Key, "fds");
				if (PlatformCommonUtils.CoreOptionsDictionary[item4.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[1][item4.Key] = text;
				}
			}
			text = file.Read("default_enable_download_play", "fds");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableDownloadPlayFDS = ((!(text == "0")) ? true : false);
			text = file.Read("default_overscan_crop_enable", "fds");
			if (text == "")
			{
				text = "0";
			}
			text2 = file.Read("default_overscan_crop_h", "fds");
			if (text2 == "")
			{
				text2 = "0";
			}
			text3 = file.Read("default_overscan_crop_v", "fds");
			if (text3 == "")
			{
				text3 = "1";
			}
			text4 = file.Read("default_overscan_crop_clip_up", "fds");
			if (text4 == "")
			{
				text4 = "8";
			}
			text5 = file.Read("default_overscan_crop_clip_down", "fds");
			if (text5 == "")
			{
				text5 = "8";
			}
			text6 = file.Read("default_overscan_crop_clip_left", "fds");
			if (text6 == "")
			{
				text6 = "0";
			}
			text7 = file.Read("default_overscan_crop_clip_right", "fds");
			if (text7 == "")
			{
				text7 = "0";
			}
			text8 = file.Read("default_overscan_crop_stretch_to_fill", "fds");
			if (text8 == "")
			{
				text8 = "0";
			}
			try
			{
				DefaultOverscanCropInfoFDS = new OverscanCropInfo(text == "1", text2 == "1", text3 == "1", int.Parse(text4), int.Parse(text5), int.Parse(text6), int.Parse(text7), text8 == "1");
			}
			catch
			{
				DefaultOverscanCropInfoFDS = new OverscanCropInfo();
			}
			text = file.Read("default_banner_style", "snes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[2] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[2] = 0;
			}
			text = file.Read("default_banner_fit", "snes");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[2] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "snes");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmSNESInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmSNESInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmSNESInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[2] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[2] = frmSNESInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "snes");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "snes");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "snes");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[2] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[2] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[2].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[2] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "snes");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "snes");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "snes");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[2] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[2] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[2].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[2] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "snes");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[2] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[2] = 32;
			}
			text = file.Read("default_icon_style", "snes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[2] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[2] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "snes");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[2] = ((!(text == "width")) ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "snes");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[2] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[2] = 0;
			}
			text = file.Read("default_sound_volume", "snes");
			if (text == "")
			{
				text = "100";
			}
			try
			{
				DefaultSoundVolumeSNES = byte.Parse(text);
			}
			catch
			{
				DefaultSoundVolumeSNES = 100;
			}
			text = file.Read("default_screen_size_width", "snes");
			if (text == "")
			{
				text = frmSNESInject.PIXEL_PERFECT_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "snes");
			if (text2 == "")
			{
				text2 = frmSNESInject.PIXEL_PERFECT_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[2] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[2] = new Size(frmSNESInject.PIXEL_PERFECT_RESOLUTION.Width, frmSNESInject.PIXEL_PERFECT_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "snes");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[2] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "snes");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[2] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "snes");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[2] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "snes");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[2] = text == "1";
			text = file.Read("default_bottom_screen_image", "snes");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[2] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_SNES, DefaultInjectionMethod[2]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[2] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[2] = new Tuple<Bitmap, string>(null, null);
				}
			}
			text = file.Read("default_border_image", "snes");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBorderImage[2] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBorderBitmap(int.Parse(text), Color.Empty, Platform.PLATFORM_SNES, DefaultInjectionMethod[2]), null);
			}
			catch
			{
				try
				{
					DefaultBorderImage[2] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBorderImage[2] = new Tuple<Bitmap, string>(null, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_SNES);
			foreach (PropertyInfo item5 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item5.Name), "snes");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_SNES))
				{
					item5.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[2] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item6 in new CoreOptions(Platform.PLATFORM_SNES))
			{
				text = file.Read("default_core_option_" + item6.Key, "snes");
				if (PlatformCommonUtils.CoreOptionsDictionary[item6.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[2][item6.Key] = text;
				}
			}
			text = file.Read("default_banner_style", "gb");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[3] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[3] = 0;
			}
			text = file.Read("default_banner_fit", "gb");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[3] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmGBInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmGBInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[3] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[3] = frmGBInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_cart_color", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.DEFAULT_CART_COLOR.R.ToString(),
					frmGBInject.DEFAULT_CART_COLOR.G.ToString(),
					frmGBInject.DEFAULT_CART_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultCartColorGB = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultCartColorGB = frmGBInject.DEFAULT_CART_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "gb");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "gb");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "gb");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[3] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[3] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[3].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[3] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "gb");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "gb");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "gb");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[3] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[3] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[3].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[3] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "gb");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[3] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[3] = 32;
			}
			text = file.Read("default_icon_style", "gb");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[3] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[3] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "gb");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[3] = ((!(text == "width")) ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "gb");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[3] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[3] = 0;
			}
			text = file.Read("default_screen_size_width", "gb");
			if (text == "")
			{
				text = frmGBInject.RECOMMENDED_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "gb");
			if (text2 == "")
			{
				text2 = frmGBInject.RECOMMENDED_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[3] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[3] = new Size(frmGBInject.PIXEL_PERFECT_RESOLUTION.Width, frmGBInject.PIXEL_PERFECT_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "gb");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[3] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "gb");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[3] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "gb");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[3] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "gb");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[3] = text == "1";
			text = file.Read("default_bottom_screen_image", "gb");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[3] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_GB, DefaultInjectionMethod[3]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[3] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[3] = new Tuple<Bitmap, string>(null, null);
				}
			}
			text = file.Read("default_border_image", "gb");
			if (text == "")
			{
				text = "1";
			}
			try
			{
				DefaultBorderImage[3] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBorderBitmap(int.Parse(text), Color.Empty, Platform.PLATFORM_GB, DefaultInjectionMethod[3]), null);
			}
			catch
			{
				try
				{
					DefaultBorderImage[3] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBorderImage[3] = new Tuple<Bitmap, string>(Resources.border_gb, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_GB);
			foreach (PropertyInfo item7 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item7.Name), "gb");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_GB))
				{
					item7.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[3] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item8 in new CoreOptions(Platform.PLATFORM_GB))
			{
				text = file.Read("default_core_option_" + item8.Key, "gb");
				if (PlatformCommonUtils.CoreOptionsDictionary[item8.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[3][item8.Key] = text;
				}
			}
			text = file.Read("default_disable_power_led", "gb");
			if (text == "")
			{
				text = "0";
			}
			DefaultDisablePowerLedGB = text == "1";
			text = file.Read("default_sound_multi_sample", "gb");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultSoundMultiSampleGB = int.Parse(text);
			}
			catch
			{
				DefaultSoundMultiSampleGB = 0;
			}
			text = file.Read("default_palette_colorization_mode", "gb");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultPaletteColorizationModeGB = (ContentOptions.ColorizationMode)int.Parse(text);
			}
			catch
			{
				DefaultPaletteColorizationModeGB = ContentOptions.ColorizationMode.MODE_OLD;
			}
			text = file.Read("default_default_palette_colorlcd", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.DEFAULT_PALETTE_COLORLCD.R.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLORLCD.G.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLORLCD.B.ToString()
				};
			}
			text = file.Read("default_default_palette_color0", "gb");
			string[] array2 = text.Split(',');
			if (array2.Length != 3)
			{
				array2 = new string[3]
				{
					frmGBInject.DEFAULT_PALETTE_COLOR0.R.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR0.G.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR0.B.ToString()
				};
			}
			text = file.Read("default_default_palette_color1", "gb");
			string[] array3 = text.Split(',');
			if (array3.Length != 3)
			{
				array3 = new string[3]
				{
					frmGBInject.DEFAULT_PALETTE_COLOR1.R.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR1.G.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR1.B.ToString()
				};
			}
			text = file.Read("default_default_palette_color2", "gb");
			string[] array4 = text.Split(',');
			if (array4.Length != 3)
			{
				array4 = new string[3]
				{
					frmGBInject.DEFAULT_PALETTE_COLOR2.R.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR2.G.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR2.B.ToString()
				};
			}
			text = file.Read("default_default_palette_color3", "gb");
			string[] array5 = text.Split(',');
			if (array5.Length != 3)
			{
				array5 = new string[3]
				{
					frmGBInject.DEFAULT_PALETTE_COLOR3.R.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR3.G.ToString(),
					frmGBInject.DEFAULT_PALETTE_COLOR3.B.ToString()
				};
			}
			try
			{
				DefaultDefaultPaletteGB = new Palette(Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2])), Color.FromArgb(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])), Color.FromArgb(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), Color.FromArgb(int.Parse(array4[0]), int.Parse(array4[1]), int.Parse(array4[2])), Color.FromArgb(int.Parse(array5[0]), int.Parse(array5[1]), int.Parse(array5[2])));
			}
			catch
			{
				DefaultDefaultPaletteGB = new Palette(frmGBInject.DEFAULT_PALETTE_COLORLCD, frmGBInject.DEFAULT_PALETTE_COLOR0, frmGBInject.DEFAULT_PALETTE_COLOR1, frmGBInject.DEFAULT_PALETTE_COLOR2, frmGBInject.DEFAULT_PALETTE_COLOR3);
			}
			text = file.Read("default_alternative_palette_colorlcd", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.ALTERNATIVE_PALETTE_COLORLCD.R.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLORLCD.G.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLORLCD.B.ToString()
				};
			}
			text = file.Read("default_alternative_palette_color0", "gb");
			array2 = text.Split(',');
			if (array2.Length != 3)
			{
				array2 = new string[3]
				{
					frmGBInject.ALTERNATIVE_PALETTE_COLOR0.R.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR0.G.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR0.B.ToString()
				};
			}
			text = file.Read("default_alternative_palette_color1", "gb");
			array3 = text.Split(',');
			if (array3.Length != 3)
			{
				array3 = new string[3]
				{
					frmGBInject.ALTERNATIVE_PALETTE_COLOR1.R.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR1.G.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR1.B.ToString()
				};
			}
			text = file.Read("default_alternative_palette_color2", "gb");
			array4 = text.Split(',');
			if (array4.Length != 3)
			{
				array4 = new string[3]
				{
					frmGBInject.ALTERNATIVE_PALETTE_COLOR2.R.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR2.G.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR2.B.ToString()
				};
			}
			text = file.Read("default_alternative_palette_color3", "gb");
			array5 = text.Split(',');
			if (array5.Length != 3)
			{
				array5 = new string[3]
				{
					frmGBInject.ALTERNATIVE_PALETTE_COLOR3.R.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR3.G.ToString(),
					frmGBInject.ALTERNATIVE_PALETTE_COLOR3.B.ToString()
				};
			}
			try
			{
				DefaultAlternativePaletteGB = new Palette(Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2])), Color.FromArgb(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])), Color.FromArgb(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), Color.FromArgb(int.Parse(array4[0]), int.Parse(array4[1]), int.Parse(array4[2])), Color.FromArgb(int.Parse(array5[0]), int.Parse(array5[1]), int.Parse(array5[2])));
			}
			catch
			{
				DefaultAlternativePaletteGB = new Palette(frmGBInject.ALTERNATIVE_PALETTE_COLORLCD, frmGBInject.ALTERNATIVE_PALETTE_COLOR0, frmGBInject.ALTERNATIVE_PALETTE_COLOR1, frmGBInject.ALTERNATIVE_PALETTE_COLOR2, frmGBInject.ALTERNATIVE_PALETTE_COLOR3);
			}
			text = file.Read("default_bg_palette_color0", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.BG_PALETTE_COLOR0.R.ToString(),
					frmGBInject.BG_PALETTE_COLOR0.G.ToString(),
					frmGBInject.BG_PALETTE_COLOR0.B.ToString()
				};
			}
			text = file.Read("default_bg_palette_color1", "gb");
			array2 = text.Split(',');
			if (array2.Length != 3)
			{
				array2 = new string[3]
				{
					frmGBInject.BG_PALETTE_COLOR1.R.ToString(),
					frmGBInject.BG_PALETTE_COLOR1.G.ToString(),
					frmGBInject.BG_PALETTE_COLOR1.B.ToString()
				};
			}
			text = file.Read("default_bg_palette_color2", "gb");
			array3 = text.Split(',');
			if (array3.Length != 3)
			{
				array3 = new string[3]
				{
					frmGBInject.BG_PALETTE_COLOR2.R.ToString(),
					frmGBInject.BG_PALETTE_COLOR2.G.ToString(),
					frmGBInject.BG_PALETTE_COLOR2.B.ToString()
				};
			}
			text = file.Read("default_bg_palette_color3", "gb");
			array4 = text.Split(',');
			if (array4.Length != 3)
			{
				array4 = new string[3]
				{
					frmGBInject.BG_PALETTE_COLOR3.R.ToString(),
					frmGBInject.BG_PALETTE_COLOR3.G.ToString(),
					frmGBInject.BG_PALETTE_COLOR3.B.ToString()
				};
			}
			try
			{
				DefaultBGPaletteGB = new Palette(Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2])), Color.FromArgb(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])), Color.FromArgb(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), Color.FromArgb(int.Parse(array4[0]), int.Parse(array4[1]), int.Parse(array4[2])));
			}
			catch
			{
				DefaultBGPaletteGB = new Palette(frmGBInject.BG_PALETTE_COLOR0, frmGBInject.BG_PALETTE_COLOR1, frmGBInject.BG_PALETTE_COLOR2, frmGBInject.BG_PALETTE_COLOR3);
			}
			text = file.Read("default_obj0_palette_color0", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.OBJ0_PALETTE_COLOR0.R.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR0.G.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR0.B.ToString()
				};
			}
			text = file.Read("default_obj0_palette_color1", "gb");
			array2 = text.Split(',');
			if (array2.Length != 3)
			{
				array2 = new string[3]
				{
					frmGBInject.OBJ0_PALETTE_COLOR1.R.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR1.G.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR1.B.ToString()
				};
			}
			text = file.Read("default_obj0_palette_color2", "gb");
			array3 = text.Split(',');
			if (array3.Length != 3)
			{
				array3 = new string[3]
				{
					frmGBInject.OBJ0_PALETTE_COLOR2.R.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR2.G.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR2.B.ToString()
				};
			}
			text = file.Read("default_obj0_palette_color3", "gb");
			array4 = text.Split(',');
			if (array4.Length != 3)
			{
				array4 = new string[3]
				{
					frmGBInject.OBJ0_PALETTE_COLOR3.R.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR3.G.ToString(),
					frmGBInject.OBJ0_PALETTE_COLOR3.B.ToString()
				};
			}
			try
			{
				DefaultOBJ0PaletteGB = new Palette(Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2])), Color.FromArgb(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])), Color.FromArgb(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), Color.FromArgb(int.Parse(array4[0]), int.Parse(array4[1]), int.Parse(array4[2])));
			}
			catch
			{
				DefaultOBJ0PaletteGB = new Palette(frmGBInject.OBJ0_PALETTE_COLOR0, frmGBInject.OBJ0_PALETTE_COLOR1, frmGBInject.OBJ0_PALETTE_COLOR2, frmGBInject.OBJ0_PALETTE_COLOR3);
			}
			text = file.Read("default_obj1_palette_color0", "gb");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBInject.OBJ1_PALETTE_COLOR0.R.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR0.G.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR0.B.ToString()
				};
			}
			text = file.Read("default_obj1_palette_color1", "gb");
			array2 = text.Split(',');
			if (array2.Length != 3)
			{
				array2 = new string[3]
				{
					frmGBInject.OBJ1_PALETTE_COLOR1.R.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR1.G.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR1.B.ToString()
				};
			}
			text = file.Read("default_obj1_palette_color2", "gb");
			array3 = text.Split(',');
			if (array3.Length != 3)
			{
				array3 = new string[3]
				{
					frmGBInject.OBJ1_PALETTE_COLOR2.R.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR2.G.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR2.B.ToString()
				};
			}
			text = file.Read("default_obj1_palette_color3", "gb");
			array4 = text.Split(',');
			if (array4.Length != 3)
			{
				array4 = new string[3]
				{
					frmGBInject.OBJ1_PALETTE_COLOR3.R.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR3.G.ToString(),
					frmGBInject.OBJ1_PALETTE_COLOR3.B.ToString()
				};
			}
			try
			{
				DefaultOBJ1PaletteGB = new Palette(Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2])), Color.FromArgb(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])), Color.FromArgb(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), Color.FromArgb(int.Parse(array4[0]), int.Parse(array4[1]), int.Parse(array4[2])));
			}
			catch
			{
				DefaultOBJ1PaletteGB = new Palette(frmGBInject.OBJ1_PALETTE_COLOR0, frmGBInject.OBJ1_PALETTE_COLOR1, frmGBInject.OBJ1_PALETTE_COLOR2, frmGBInject.OBJ1_PALETTE_COLOR3);
			}
			text = file.Read("default_banner_style", "gbc");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[4] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[4] = 0;
			}
			text = file.Read("default_banner_fit", "gbc");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[4] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "gbc");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBCInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmGBCInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmGBCInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[4] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[4] = frmGBCInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "gbc");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "gbc");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "gbc");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[4] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[4] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[4].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[4] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "gbc");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "gbc");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "gbc");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[4] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[4] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[4].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[4] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "gbc");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[4] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[4] = 32;
			}
			text = file.Read("default_icon_style", "gbc");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[4] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[4] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "gbc");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[4] = ((!(text == "width")) ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "gbc");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[4] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[4] = 0;
			}
			text = file.Read("default_screen_size_width", "gbc");
			if (text == "")
			{
				text = frmGBCInject.RECOMMENDED_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "gbc");
			if (text2 == "")
			{
				text2 = frmGBCInject.RECOMMENDED_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[4] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[4] = new Size(frmGBCInject.PIXEL_PERFECT_RESOLUTION.Width, frmGBCInject.PIXEL_PERFECT_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "gbc");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[4] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "gbc");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[4] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "gbc");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[4] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "gbc");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[4] = text == "1";
			text = file.Read("default_bottom_screen_image", "gbc");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[4] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_GBC, DefaultInjectionMethod[4]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[4] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[4] = new Tuple<Bitmap, string>(null, null);
				}
			}
			text = file.Read("default_border_color", "gbc");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBCInject.DEFAULT_BORDER_COLOR.R.ToString(),
					frmGBCInject.DEFAULT_BORDER_COLOR.G.ToString(),
					frmGBCInject.DEFAULT_BORDER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBorderColorGBC = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBorderColorGBC = frmGBCInject.DEFAULT_BORDER_COLOR;
			}
			text = file.Read("default_border_image", "gbc");
			if (text == "")
			{
				text = "1";
			}
			try
			{
				DefaultBorderImage[4] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBorderBitmap(int.Parse(text), DefaultBorderColorGBC, Platform.PLATFORM_GBC, DefaultInjectionMethod[4]), null);
			}
			catch
			{
				try
				{
					DefaultBorderImage[4] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBorderImage[4] = new Tuple<Bitmap, string>(Resources.border_gbc, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_GBC);
			foreach (PropertyInfo item9 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item9.Name), "gbc");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_GBC))
				{
					item9.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[4] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item10 in new CoreOptions(Platform.PLATFORM_GBC))
			{
				text = file.Read("default_core_option_" + item10.Key, "gbc");
				if (PlatformCommonUtils.CoreOptionsDictionary[item10.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[4][item10.Key] = text;
				}
			}
			text = file.Read("default_disable_power_led", "gbc");
			if (text == "")
			{
				text = "0";
			}
			DefaultDisablePowerLedGBC = text == "1";
			text = file.Read("default_sound_multi_sample", "gbc");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultSoundMultiSampleGBC = int.Parse(text);
			}
			catch
			{
				DefaultSoundMultiSampleGBC = 0;
			}
			text = file.Read("default_banner_style", "gba");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[5] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[5] = 0;
			}
			text = file.Read("default_banner_fit", "gba");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[5] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "gba");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGBAInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmGBAInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmGBAInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[5] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[5] = frmGBAInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "gba");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "gba");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "gba");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[5] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[5] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[5].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[5] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "gba");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "gba");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "gba");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[5] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[5] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[5].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[5] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "gba");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[5] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[5] = 32;
			}
			text = file.Read("default_icon_style", "gba");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[5] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[5] = IconFrameStyle.FRAME_NINTENDO;
			}
			text = file.Read("default_icon_fit", "gba");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[5] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "gba");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[5] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[5] = 0;
			}
			text = file.Read("default_screen_size_width", "gba");
			if (text == "")
			{
				text = frmGBAInject.RECOMMENDED_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "gba");
			if (text2 == "")
			{
				text2 = frmGBAInject.RECOMMENDED_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[5] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[5] = new Size(frmGBAInject.RECOMMENDED_RESOLUTION.Width, frmGBAInject.RECOMMENDED_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "gba");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[5] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "gba");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[5] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "gba");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[5] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "gba");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[5] = text == "1";
			text = file.Read("default_bottom_screen_image", "gba");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[5] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_GBA, DefaultInjectionMethod[5]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[5] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[5] = new Tuple<Bitmap, string>(null, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_GBA);
			foreach (PropertyInfo item11 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item11.Name), "gba");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_GBA))
				{
					item11.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[5] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item12 in new CoreOptions(Platform.PLATFORM_GBA))
			{
				text = file.Read("default_core_option_" + item12.Key, "gba");
				if (PlatformCommonUtils.CoreOptionsDictionary[item12.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[5][item12.Key] = text;
				}
			}
			text = file.Read("default_ghosting_adjustment", "gba");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultGhostingAdjustmentGBA = byte.Parse(text);
			}
			catch
			{
				DefaultGhostingAdjustmentGBA = 0;
			}
			text = file.Read("default_screen_color_config", "gba");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultScreenColorConfigGBA = (ContentOptions.ColorConfig)int.Parse(text);
			}
			catch
			{
				DefaultScreenColorConfigGBA = ContentOptions.ColorConfig.MODE_ORIGINAL;
			}
			text = file.Read("default_apply_sleep_patch", "gba");
			if (text == "")
			{
				text = "0";
			}
			DefaultApplySleepPatchGBA = text == "1";
			text = file.Read("default_apply_reset_patch", "gba");
			if (text == "")
			{
				text = "0";
			}
			DefaultApplyRebootPatchGBA = text == "1";
			text = file.Read("default_sleep_button_combo", "gba");
			if (text == "")
			{
				text = "select,l,r";
			}
			array = text.Split(',');
			try
			{
				DefaultSleepButtonComboGBA = new PatchButtonCombo(array.Contains("a"), array.Contains("b"), array.Contains("select"), array.Contains("start"), array.Contains("up"), array.Contains("down"), array.Contains("left"), array.Contains("right"), array.Contains("l"), array.Contains("r"));
			}
			catch
			{
				DefaultSleepButtonComboGBA = new PatchButtonCombo(frmGBAInject.PatchButtonComboType.BUTTON_COMBO_SLEEP);
			}
			text = file.Read("default_wakeup_button_combo", "gba");
			if (text == "")
			{
				text = "select,start";
			}
			array = text.Split(',');
			try
			{
				DefaultWakeUpButtonComboGBA = new PatchButtonCombo(array.Contains("a"), array.Contains("b"), array.Contains("select"), array.Contains("start"), array.Contains("up"), array.Contains("down"), array.Contains("left"), array.Contains("right"), array.Contains("l"), array.Contains("r"));
			}
			catch
			{
				DefaultWakeUpButtonComboGBA = new PatchButtonCombo(frmGBAInject.PatchButtonComboType.BUTTON_COMBO_WAKE_UP);
			}
			text = file.Read("default_reset_button_combo", "gba");
			if (text == "")
			{
				text = "select,start,l,r";
			}
			array = text.Split(',');
			try
			{
				DefaultRebootButtonComboGBA = new PatchButtonCombo(array.Contains("a"), array.Contains("b"), array.Contains("select"), array.Contains("start"), array.Contains("up"), array.Contains("down"), array.Contains("left"), array.Contains("right"), array.Contains("l"), array.Contains("r"));
			}
			catch
			{
				DefaultRebootButtonComboGBA = new PatchButtonCombo(frmGBAInject.PatchButtonComboType.BUTTON_COMBO_REBOOT);
			}
			text = file.Read("default_banner_style", "gen");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultBannerFrameStyle[6] = int.Parse(text);
			}
			catch
			{
				DefaultBannerFrameStyle[6] = 0;
			}
			text = file.Read("default_banner_fit", "gen");
			if (text == "")
			{
				text = "";
			}
			DefaultBannerFit[6] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_banner_color", "gen");
			array = text.Split(',');
			if (array.Length != 3)
			{
				array = new string[3]
				{
					frmGENInject.DEFAULT_BANNER_COLOR.R.ToString(),
					frmGENInject.DEFAULT_BANNER_COLOR.G.ToString(),
					frmGENInject.DEFAULT_BANNER_COLOR.B.ToString()
				};
			}
			try
			{
				DefaultBannerColor[6] = Color.FromArgb(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
			}
			catch
			{
				DefaultBannerColor[6] = frmGENInject.DEFAULT_BANNER_COLOR;
			}
			text = file.Read("default_banner_font_family_1", "gen");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_1", "gen");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_1", "gen");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont1[6] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont1[6] = new Font(constants.footer_banner_default_font_beautiful, 18f, FontStyle.Bold);
				if (DefaultBannerFont1[6].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont1[6] = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_font_family_2", "gen");
			if (text == "")
			{
				text = constants.footer_banner_default_font_beautiful;
			}
			text2 = file.Read("default_banner_font_size_2", "gen");
			if (text2 == "")
			{
				text2 = "18";
			}
			text3 = file.Read("default_banner_font_style_2", "gen");
			if (text3 == "")
			{
				text3 = "1";
			}
			try
			{
				DefaultBannerFont2[6] = new Font(text, float.Parse(text2), (FontStyle)int.Parse(text3));
			}
			catch
			{
				DefaultBannerFont2[6] = new Font(constants.footer_banner_default_font_beautiful, 13f, FontStyle.Bold);
				if (DefaultBannerFont2[6].Name != constants.footer_banner_default_font_beautiful)
				{
					DefaultBannerFont2[6] = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				}
			}
			text = file.Read("default_banner_text_brightness", "gen");
			if (text == "")
			{
				text = "32";
			}
			try
			{
				DefaultBannerTextBrightness[6] = byte.Parse(text);
			}
			catch
			{
				DefaultBannerTextBrightness[6] = 32;
			}
			text = file.Read("default_icon_style", "gen");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultIconFrameStyle[6] = (IconFrameStyle)int.Parse(text);
			}
			catch
			{
				DefaultIconFrameStyle[6] = IconFrameStyle.FRAME_SEGA;
			}
			text = file.Read("default_icon_fit", "gen");
			if (text == "")
			{
				text = "";
			}
			DefaultIconFit[6] = ((text == "height") ? FitStyle.FIT_HEIGHT : FitStyle.FIT_WIDTH);
			text = file.Read("default_injection_method", "gen");
			if (text == "")
			{
				text = "";
			}
			try
			{
				DefaultInjectionMethod[6] = int.Parse(text);
			}
			catch
			{
				DefaultInjectionMethod[6] = 0;
			}
			text = file.Read("default_screen_size_width", "gen");
			if (text == "")
			{
				text = frmGENInject.RECOMMENDED_RESOLUTION.Width.ToString();
			}
			text2 = file.Read("default_screen_size_height", "gen");
			if (text2 == "")
			{
				text2 = frmGENInject.RECOMMENDED_RESOLUTION.Height.ToString();
			}
			try
			{
				DefaultScreenSize[6] = new Size(int.Parse(text), int.Parse(text2));
			}
			catch
			{
				DefaultScreenSize[6] = new Size(frmGENInject.RECOMMENDED_RESOLUTION.Width, frmGENInject.RECOMMENDED_RESOLUTION.Height);
			}
			text = file.Read("default_enable_bilinear_filter", "gen");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableBilinearFilter[6] = ((!(text == "0")) ? true : false);
			text = file.Read("default_disable_dark_filter", "gen");
			if (text == "")
			{
				text = "1";
			}
			DefaultDisableDarkFilter[6] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_suspend_point", "gen");
			if (text == "")
			{
				text = "1";
			}
			DefaultEnableSuspendPoint[6] = ((!(text == "0")) ? true : false);
			text = file.Read("default_enable_rewind_feature", "gen");
			if (text == "")
			{
				text = "0";
			}
			DefaultEnableRewindFeature[6] = text == "1";
			text = file.Read("default_bottom_screen_image", "gen");
			if (text == "")
			{
				text = "0";
			}
			try
			{
				DefaultBottomScreenImage[6] = new Tuple<Bitmap, string>(frmSettings.GetAppropriateBottomScreenBitmap(int.Parse(text), Platform.PLATFORM_GEN, DefaultInjectionMethod[6]), null);
			}
			catch
			{
				try
				{
					DefaultBottomScreenImage[6] = new Tuple<Bitmap, string>(new Bitmap(text), text);
				}
				catch
				{
					DefaultBottomScreenImage[6] = new Tuple<Bitmap, string>(null, null);
				}
			}
			mapping3DS = new Mapping3DS(Platform.PLATFORM_GEN);
			foreach (PropertyInfo item13 in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				text = file.Read("default_buttons_layout" + Mapping3DS.GetInternalName(item13.Name), "gen");
				if (Mapping3DS.IsValid(text, Platform.PLATFORM_GEN))
				{
					item13.SetValue(mapping3DS, text, null);
				}
			}
			DefaultButtonsLayout[6] = new Mapping3DS(mapping3DS);
			foreach (KeyValuePair<string, string> item14 in new CoreOptions(Platform.PLATFORM_GEN))
			{
				text = file.Read("default_core_option_" + item14.Key, "gen");
				if (PlatformCommonUtils.CoreOptionsDictionary[item14.Key].Item2.Contains(text))
				{
					DefaultCoreOptions[6][item14.Key] = text;
				}
			}
			Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
		}

		public ApplicationSettings(ApplicationSettings original)
		{
			Language = original.Language;
			ShowPopupDialogWhenFinishingCIA = original.ShowPopupDialogWhenFinishingCIA;
			MakeSoundWhenFinishingCIA = original.MakeSoundWhenFinishingCIA;
			OpenCIAFolderWhenFinishingCIA = original.OpenCIAFolderWhenFinishingCIA;
			InstallCIAWhenFinishingCIA = original.InstallCIAWhenFinishingCIA;
			IP3DS = original.IP3DS;
			ShowTooltips = original.ShowTooltips;
			AutoUpdateDatabases = original.AutoUpdateDatabases;
			GBABios = original.GBABios;
			FDSBios = original.FDSBios;
			LastPathImportFooterBanner = original.LastPathImportFooterBanner;
			LastPathLoadROMNES = original.LastPathLoadROMNES;
			LastPathLoadROMFDS = original.LastPathLoadROMFDS;
			LastPathLoadROMSNES = original.LastPathLoadROMSNES;
			LastPathLoadROMGB = original.LastPathLoadROMGB;
			LastPathLoadROMGBC = original.LastPathLoadROMGBC;
			LastPathLoadROMGBA = original.LastPathLoadROMGBA;
			LastPathLoadROMGEN = original.LastPathLoadROMGEN;
			LastPathPushCIA = original.LastPathPushCIA;
			LastPathExportProjects = original.LastPathExportProjects;
			LastPathExportCIANES = original.LastPathExportCIANES;
			LastPathExportCIAFDS = original.LastPathExportCIAFDS;
			LastPathExportCIASNES = original.LastPathExportCIASNES;
			LastPathExportCIAGB = original.LastPathExportCIAGB;
			LastPathExportCIAGBC = original.LastPathExportCIAGBC;
			LastPathExportCIAGBA = original.LastPathExportCIAGBA;
			LastPathExportCIAGEN = original.LastPathExportCIAGEN;
			LastPathExportCIAsFromLibrary = original.LastPathExportCIAsFromLibrary;
			LastPathGBABios = original.LastPathGBABios;
			LastPathFDSBios = original.LastPathFDSBios;
			LastPathBottomScreenNES = original.LastPathBottomScreenNES;
			LastPathBottomScreenFDS = original.LastPathBottomScreenFDS;
			LastPathBottomScreenSNES = original.LastPathBottomScreenSNES;
			LastPathBottomScreenGB = original.LastPathBottomScreenGB;
			LastPathBottomScreenGBC = original.LastPathBottomScreenGBC;
			LastPathBottomScreenGBA = original.LastPathBottomScreenGBA;
			LastPathBottomScreenGEN = original.LastPathBottomScreenGEN;
			LastPathBorderNES = original.LastPathBorderNES;
			LastPathBorderFDS = original.LastPathBorderFDS;
			LastPathBorderSNES = original.LastPathBorderSNES;
			LastPathBorderGB = original.LastPathBorderGB;
			LastPathBorderGBC = original.LastPathBorderGBC;
			LastPathLoadPaletteSchemeGB = original.LastPathLoadPaletteSchemeGB;
			LastPathSavePaletteSchemeGB = original.LastPathSavePaletteSchemeGB;
			LastPathLoadIconImageNES = original.LastPathLoadIconImageNES;
			LastPathLoadIconImageFDS = original.LastPathLoadIconImageFDS;
			LastPathLoadIconImageSNES = original.LastPathLoadIconImageSNES;
			LastPathLoadIconImageGB = original.LastPathLoadIconImageGB;
			LastPathLoadIconImageGBC = original.LastPathLoadIconImageGBC;
			LastPathLoadIconImageGBA = original.LastPathLoadIconImageGBA;
			LastPathLoadIconImageGEN = original.LastPathLoadIconImageGEN;
			LastPathExportIconNES = original.LastPathExportIconNES;
			LastPathExportIconFDS = original.LastPathExportIconFDS;
			LastPathExportIconSNES = original.LastPathExportIconSNES;
			LastPathExportIconGB = original.LastPathExportIconGB;
			LastPathExportIconGBC = original.LastPathExportIconGBC;
			LastPathExportIconGBA = original.LastPathExportIconGBA;
			LastPathExportIconGEN = original.LastPathExportIconGEN;
			LastPathImportIconNES = original.LastPathImportIconNES;
			LastPathImportIconFDS = original.LastPathImportIconFDS;
			LastPathImportIconSNES = original.LastPathImportIconSNES;
			LastPathImportIconGB = original.LastPathImportIconGB;
			LastPathImportIconGBC = original.LastPathImportIconGBC;
			LastPathImportIconGBA = original.LastPathImportIconGBA;
			LastPathImportIconGEN = original.LastPathImportIconGEN;
			LastPathLoadBannerImageNES = original.LastPathLoadBannerImageNES;
			LastPathLoadBannerImageFDS = original.LastPathLoadBannerImageFDS;
			LastPathLoadBannerImageSNES = original.LastPathLoadBannerImageSNES;
			LastPathLoadBannerImageGB = original.LastPathLoadBannerImageGB;
			LastPathLoadBannerImageGBC = original.LastPathLoadBannerImageGBC;
			LastPathLoadBannerImageGBA = original.LastPathLoadBannerImageGBA;
			LastPathLoadBannerImageGEN = original.LastPathLoadBannerImageGEN;
			LastPathExportBannerNES = original.LastPathExportBannerNES;
			LastPathExportBannerFDS = original.LastPathExportBannerFDS;
			LastPathExportBannerSNES = original.LastPathExportBannerSNES;
			LastPathExportBannerGB = original.LastPathExportBannerGB;
			LastPathExportBannerGBC = original.LastPathExportBannerGBC;
			LastPathExportBannerGBA = original.LastPathExportBannerGBA;
			LastPathExportBannerGEN = original.LastPathExportBannerGEN;
			LastPathImportBannerNES = original.LastPathImportBannerNES;
			LastPathImportBannerFDS = original.LastPathImportBannerFDS;
			LastPathImportBannerSNES = original.LastPathImportBannerSNES;
			LastPathImportBannerGB = original.LastPathImportBannerGB;
			LastPathImportBannerGBC = original.LastPathImportBannerGBC;
			LastPathImportBannerGBA = original.LastPathImportBannerGBA;
			LastPathImportBannerGEN = original.LastPathImportBannerGEN;
			LastPathLoadVCPatchNES = original.LastPathLoadVCPatchNES;
			LastPathLoadVCPatchFDS = original.LastPathLoadVCPatchFDS;
			LastPathLoadVCPatchGB = original.LastPathLoadVCPatchGB;
			LastPathLoadVCPatchGBC = original.LastPathLoadVCPatchGBC;
			LastPathLoadIPSPatchNES = original.LastPathLoadIPSPatchNES;
			LastPathLoadIPSPatchFDS = original.LastPathLoadIPSPatchFDS;
			LastPathLoadIPSPatchSNES = original.LastPathLoadIPSPatchSNES;
			LastPathLoadIPSPatchGB = original.LastPathLoadIPSPatchGB;
			LastPathLoadIPSPatchGBC = original.LastPathLoadIPSPatchGBC;
			LastPathLoadIPSPatchGBA = original.LastPathLoadIPSPatchGBA;
			LastPathLoadIPSPatchGEN = original.LastPathLoadIPSPatchGEN;
			for (int i = 0; i < PLATFORM_COUNT; i++)
			{
				DefaultBannerFrameStyle[i] = original.DefaultBannerFrameStyle[i];
				DefaultBannerFit[i] = original.DefaultBannerFit[i];
				DefaultBannerColor[i] = Color.FromArgb(original.DefaultBannerColor[i].R, original.DefaultBannerColor[i].G, original.DefaultBannerColor[i].B);
				DefaultBannerFont1[i] = new Font(original.DefaultBannerFont1[i], original.DefaultBannerFont1[i].Style);
				DefaultBannerFont2[i] = new Font(original.DefaultBannerFont2[i], original.DefaultBannerFont2[i].Style);
				DefaultBannerTextBrightness[i] = original.DefaultBannerTextBrightness[i];
				DefaultIconFrameStyle[i] = original.DefaultIconFrameStyle[i];
				DefaultIconFit[i] = original.DefaultIconFit[i];
				DefaultInjectionMethod[i] = original.DefaultInjectionMethod[i];
				DefaultScreenSize[i] = new Size(original.DefaultScreenSize[i].Width, original.DefaultScreenSize[i].Height);
				DefaultEnableBilinearFilter[i] = original.DefaultEnableBilinearFilter[i];
				DefaultDisableDarkFilter[i] = original.DefaultDisableDarkFilter[i];
				DefaultEnableSuspendPoint[i] = original.DefaultEnableSuspendPoint[i];
				DefaultEnableRewindFeature[i] = original.DefaultEnableRewindFeature[i];
				if (original.DefaultBottomScreenImage[i].Item1 == null)
				{
					DefaultBottomScreenImage[i] = new Tuple<Bitmap, string>(null, original.DefaultBottomScreenImage[i].Item2);
				}
				else
				{
					DefaultBottomScreenImage[i] = new Tuple<Bitmap, string>((Bitmap)original.DefaultBottomScreenImage[i].Item1.Clone(), original.DefaultBottomScreenImage[i].Item2);
				}
				if (original.DefaultBorderImage[i] != null)
				{
					if (original.DefaultBorderImage[i].Item1 == null)
					{
						DefaultBorderImage[i] = new Tuple<Bitmap, string>(null, original.DefaultBorderImage[i].Item2);
					}
					else
					{
						DefaultBorderImage[i] = new Tuple<Bitmap, string>((Bitmap)original.DefaultBorderImage[i].Item1.Clone(), original.DefaultBorderImage[i].Item2);
					}
				}
				DefaultButtonsLayout[i] = new Mapping3DS(original.DefaultButtonsLayout[i]);
				DefaultCoreOptions[i] = new CoreOptions(original.DefaultCoreOptions[i]);
			}
			DefaultCartColorNES = Color.FromArgb(original.DefaultCartColorNES.R, original.DefaultCartColorNES.G, original.DefaultCartColorNES.B);
			DefaultEnableDownloadPlayNES = original.DefaultEnableDownloadPlayNES;
			DefaultOverscanCropInfoNES = new OverscanCropInfo(original.DefaultOverscanCropInfoNES);
			DefaultCartColorFDS = Color.FromArgb(original.DefaultCartColorFDS.R, original.DefaultCartColorFDS.G, original.DefaultCartColorFDS.B);
			DefaultEnableDownloadPlayFDS = original.DefaultEnableDownloadPlayFDS;
			DefaultOverscanCropInfoFDS = new OverscanCropInfo(original.DefaultOverscanCropInfoFDS);
			DefaultSoundVolumeSNES = original.DefaultSoundVolumeSNES;
			DefaultCartColorGB = Color.FromArgb(original.DefaultCartColorGB.R, original.DefaultCartColorGB.G, original.DefaultCartColorGB.B);
			DefaultDisablePowerLedGB = original.DefaultDisablePowerLedGB;
			DefaultSoundMultiSampleGB = original.DefaultSoundMultiSampleGB;
			DefaultPaletteColorizationModeGB = original.DefaultPaletteColorizationModeGB;
			DefaultDefaultPaletteGB = new Palette(original.DefaultDefaultPaletteGB);
			DefaultAlternativePaletteGB = new Palette(original.DefaultAlternativePaletteGB);
			DefaultBGPaletteGB = new Palette(original.DefaultBGPaletteGB);
			DefaultOBJ0PaletteGB = new Palette(original.DefaultOBJ0PaletteGB);
			DefaultOBJ1PaletteGB = new Palette(original.DefaultOBJ1PaletteGB);
			DefaultBorderColorGBC = original.DefaultBorderColorGBC;
			DefaultDisablePowerLedGBC = original.DefaultDisablePowerLedGBC;
			DefaultSoundMultiSampleGBC = original.DefaultSoundMultiSampleGBC;
			DefaultGhostingAdjustmentGBA = original.DefaultGhostingAdjustmentGBA;
			DefaultScreenColorConfigGBA = original.DefaultScreenColorConfigGBA;
			DefaultApplySleepPatchGBA = original.DefaultApplySleepPatchGBA;
			DefaultApplyRebootPatchGBA = original.DefaultApplyRebootPatchGBA;
			DefaultSleepButtonComboGBA = new PatchButtonCombo(original.DefaultSleepButtonComboGBA);
			DefaultWakeUpButtonComboGBA = new PatchButtonCombo(original.DefaultWakeUpButtonComboGBA);
			DefaultRebootButtonComboGBA = new PatchButtonCombo(original.DefaultRebootButtonComboGBA);
		}

		public void Save(IniFile file)
		{
			file.Write("language", Language.Name, "settings");
			file.Write("show_popup_when_finishing_cia", ShowPopupDialogWhenFinishingCIA ? "1" : "0", "settings");
			file.Write("make_sound_when_finishing_cia", MakeSoundWhenFinishingCIA ? "1" : "0", "settings");
			file.Write("open_cia_folder_when_finishing", OpenCIAFolderWhenFinishingCIA ? "1" : "0", "settings");
			file.Write("install_cia_when_finishing", InstallCIAWhenFinishingCIA ? "1" : "0", "settings");
			file.Write("3ds_ip", IP3DS, "settings");
			file.Write("show_tooltips", ShowTooltips ? "1" : "0", "settings");
			file.Write("autoupdate_databases", AutoUpdateDatabases ? "1" : "0", "settings");
			file.Write("gba_bios", Utils.GetRelativePath(GBABios, Path.GetDirectoryName(Application.ExecutablePath)), "bios");
			file.Write("fds_bios", Utils.GetRelativePath(FDSBios, Path.GetDirectoryName(Application.ExecutablePath)), "bios");
			file.Write("last_path_import_footer_banner", LastPathImportFooterBanner, "paths");
			file.Write("last_path_load_rom_nes", LastPathLoadROMNES, "paths");
			file.Write("last_path_load_rom_fds", LastPathLoadROMFDS, "paths");
			file.Write("last_path_load_rom_snes", LastPathLoadROMSNES, "paths");
			file.Write("last_path_load_rom_gb", LastPathLoadROMGB, "paths");
			file.Write("last_path_load_rom_gbc", LastPathLoadROMGBC, "paths");
			file.Write("last_path_load_rom_gba", LastPathLoadROMGBA, "paths");
			file.Write("last_path_load_rom_gen", LastPathLoadROMGEN, "paths");
			file.Write("last_path_push_cia", LastPathPushCIA, "paths");
			file.Write("last_path_export_projects", LastPathExportProjects, "paths");
			file.Write("last_path_export_cia_fds", LastPathExportCIAFDS, "paths");
			file.Write("last_path_export_cia_nes", LastPathExportCIANES, "paths");
			file.Write("last_path_export_cia_fds", LastPathExportCIAFDS, "paths");
			file.Write("last_path_export_cia_snes", LastPathExportCIASNES, "paths");
			file.Write("last_path_export_cia_gb", LastPathExportCIAGB, "paths");
			file.Write("last_path_export_cia_gbc", LastPathExportCIAGBC, "paths");
			file.Write("last_path_export_cia_gba", LastPathExportCIAGBA, "paths");
			file.Write("last_path_export_cia_gen", LastPathExportCIAGEN, "paths");
			file.Write("last_path_export_cia_from_library", LastPathExportCIAsFromLibrary, "paths");
			file.Write("last_path_bios_gba", LastPathGBABios, "paths");
			file.Write("last_path_bios_fds", LastPathFDSBios, "paths");
			file.Write("last_path_bottom_screen_nes", LastPathBottomScreenNES, "paths");
			file.Write("last_path_bottom_screen_fds", LastPathBottomScreenFDS, "paths");
			file.Write("last_path_bottom_screen_snes", LastPathBottomScreenSNES, "paths");
			file.Write("last_path_bottom_screen_gb", LastPathBottomScreenGB, "paths");
			file.Write("last_path_bottom_screen_gbc", LastPathBottomScreenGBC, "paths");
			file.Write("last_path_bottom_screen_gba", LastPathBottomScreenGBA, "paths");
			file.Write("last_path_bottom_screen_gen", LastPathBottomScreenGEN, "paths");
			file.Write("last_path_border_nes", LastPathBorderNES, "paths");
			file.Write("last_path_border_fds", LastPathBorderFDS, "paths");
			file.Write("last_path_border_snes", LastPathBorderSNES, "paths");
			file.Write("last_path_border_gb", LastPathBorderGB, "paths");
			file.Write("last_path_border_gbc", LastPathBorderGBC, "paths");
			file.Write("last_path_load_palette_scheme_gb", LastPathLoadPaletteSchemeGB, "paths");
			file.Write("last_path_save_palette_scheme_gb", LastPathSavePaletteSchemeGB, "paths");
			file.Write("last_path_load_icon_image_nes", LastPathLoadIconImageNES, "paths");
			file.Write("last_path_load_icon_image_fds", LastPathLoadIconImageFDS, "paths");
			file.Write("last_path_load_icon_image_snes", LastPathLoadIconImageSNES, "paths");
			file.Write("last_path_load_icon_image_gb", LastPathLoadIconImageGB, "paths");
			file.Write("last_path_load_icon_image_gbc", LastPathLoadIconImageGBC, "paths");
			file.Write("last_path_load_icon_image_gba", LastPathLoadIconImageGBA, "paths");
			file.Write("last_path_load_icon_image_gen", LastPathLoadIconImageGEN, "paths");
			file.Write("last_path_export_icon_nes", LastPathExportIconNES, "paths");
			file.Write("last_path_export_icon_fds", LastPathExportIconFDS, "paths");
			file.Write("last_path_export_icon_snes", LastPathExportIconSNES, "paths");
			file.Write("last_path_export_icon_gb", LastPathExportIconGB, "paths");
			file.Write("last_path_export_icon_gbc", LastPathExportIconGBC, "paths");
			file.Write("last_path_export_icon_gba", LastPathExportIconGBA, "paths");
			file.Write("last_path_export_icon_gen", LastPathExportIconGEN, "paths");
			file.Write("last_path_import_icon_nes", LastPathImportIconNES, "paths");
			file.Write("last_path_import_icon_fds", LastPathImportIconFDS, "paths");
			file.Write("last_path_import_icon_snes", LastPathImportIconSNES, "paths");
			file.Write("last_path_import_icon_gb", LastPathImportIconGB, "paths");
			file.Write("last_path_import_icon_gbc", LastPathImportIconGBC, "paths");
			file.Write("last_path_import_icon_gba", LastPathImportIconGBA, "paths");
			file.Write("last_path_import_icon_gen", LastPathImportIconGEN, "paths");
			file.Write("last_path_load_banner_image_nes", LastPathLoadBannerImageNES, "paths");
			file.Write("last_path_load_banner_image_fds", LastPathLoadBannerImageFDS, "paths");
			file.Write("last_path_load_banner_image_snes", LastPathLoadBannerImageSNES, "paths");
			file.Write("last_path_load_banner_image_gb", LastPathLoadBannerImageGB, "paths");
			file.Write("last_path_load_banner_image_gbc", LastPathLoadBannerImageGBC, "paths");
			file.Write("last_path_load_banner_image_gba", LastPathLoadBannerImageGBA, "paths");
			file.Write("last_path_load_banner_image_gen", LastPathLoadBannerImageGEN, "paths");
			file.Write("last_path_export_banner_nes", LastPathExportBannerNES, "paths");
			file.Write("last_path_export_banner_fds", LastPathExportBannerFDS, "paths");
			file.Write("last_path_export_banner_snes", LastPathExportBannerSNES, "paths");
			file.Write("last_path_export_banner_gb", LastPathExportBannerGB, "paths");
			file.Write("last_path_export_banner_gbc", LastPathExportBannerGBC, "paths");
			file.Write("last_path_export_banner_gba", LastPathExportBannerGBA, "paths");
			file.Write("last_path_export_banner_gen", LastPathExportBannerGEN, "paths");
			file.Write("last_path_import_banner_nes", LastPathImportBannerNES, "paths");
			file.Write("last_path_import_banner_fds", LastPathImportBannerFDS, "paths");
			file.Write("last_path_import_banner_snes", LastPathImportBannerSNES, "paths");
			file.Write("last_path_import_banner_gb", LastPathImportBannerGB, "paths");
			file.Write("last_path_import_banner_gbc", LastPathImportBannerGBC, "paths");
			file.Write("last_path_import_banner_gba", LastPathImportBannerGBA, "paths");
			file.Write("last_path_import_banner_gen", LastPathImportBannerGEN, "paths");
			file.Write("last_path_load_vc_patch_nes", LastPathLoadVCPatchNES, "paths");
			file.Write("last_path_load_vc_patch_fds", LastPathLoadVCPatchFDS, "paths");
			file.Write("last_path_load_vc_patch_gb", LastPathLoadVCPatchGB, "paths");
			file.Write("last_path_load_vc_patch_gbc", LastPathLoadVCPatchGBC, "paths");
			file.Write("last_path_load_ips_patch_nes", LastPathLoadIPSPatchNES, "paths");
			file.Write("last_path_load_ips_patch_fds", LastPathLoadIPSPatchFDS, "paths");
			file.Write("last_path_load_ips_patch_snes", LastPathLoadIPSPatchSNES, "paths");
			file.Write("last_path_load_ips_patch_gb", LastPathLoadIPSPatchGB, "paths");
			file.Write("last_path_load_ips_patch_gbc", LastPathLoadIPSPatchGBC, "paths");
			file.Write("last_path_load_ips_patch_gba", LastPathLoadIPSPatchGBA, "paths");
			file.Write("last_path_load_ips_patch_gen", LastPathLoadIPSPatchGEN, "paths");
			string[] array = new string[10] { "nes", "fds", "snes", "gb", "gbc", "gba", "gen", "gg", "pce", "web" };
			int num;
			for (int i = 0; i < PLATFORM_COUNT; i++)
			{
				string section = array[i];
				file.Write("default_banner_style", DefaultBannerFrameStyle[i].ToString(), section);
				file.Write("default_banner_fit", (DefaultBannerFit[i] == FitStyle.FIT_HEIGHT) ? "height" : "width", section);
				file.Write("default_banner_color", DefaultBannerColor[i].R + "," + DefaultBannerColor[i].G + "," + DefaultBannerColor[i].B, section);
				file.Write("default_banner_font_family_1", DefaultBannerFont1[i].Name, section);
				file.Write("default_banner_font_size_1", DefaultBannerFont1[i].Size.ToString(), section);
				file.Write("default_banner_font_style_1", ((int)DefaultBannerFont1[i].Style).ToString(), section);
				file.Write("default_banner_font_family_2", DefaultBannerFont2[i].Name, section);
				file.Write("default_banner_font_size_2", DefaultBannerFont2[i].Size.ToString(), section);
				file.Write("default_banner_font_style_2", ((int)DefaultBannerFont2[i].Style).ToString(), section);
				file.Write("default_banner_text_brightness", DefaultBannerTextBrightness[i].ToString(), section);
				num = (int)DefaultIconFrameStyle[i];
				file.Write("default_icon_style", num.ToString(), section);
				file.Write("default_icon_fit", (DefaultIconFit[i] == FitStyle.FIT_WIDTH) ? "width" : "height", section);
				file.Write("default_injection_method", DefaultInjectionMethod[i].ToString(), section);
				file.Write("default_screen_size_width", DefaultScreenSize[i].Width.ToString(), section);
				file.Write("default_screen_size_height", DefaultScreenSize[i].Height.ToString(), section);
				file.Write("default_enable_bilinear_filter", DefaultEnableBilinearFilter[i] ? "1" : "0", section);
				file.Write("default_disable_dark_filter", DefaultDisableDarkFilter[i] ? "1" : "0", section);
				file.Write("default_enable_suspend_point", DefaultEnableSuspendPoint[i] ? "1" : "0", section);
				file.Write("default_enable_rewind_feature", DefaultEnableRewindFeature[i] ? "1" : "0", section);
				int appropriateBottomScreenIndex = frmSettings.GetAppropriateBottomScreenIndex(DefaultBottomScreenImage[i].Item1, (Platform)i, DefaultInjectionMethod[i]);
				file.Write("default_bottom_screen_image", (appropriateBottomScreenIndex == -1) ? DefaultBottomScreenImage[i].Item2 : appropriateBottomScreenIndex.ToString(), section);
				if (DefaultBorderImage[i] != null)
				{
					appropriateBottomScreenIndex = frmSettings.GetAppropriateBorderIndex(DefaultBorderImage[i].Item1, DefaultBorderColorGBC, (Platform)i, DefaultInjectionMethod[i]);
					file.Write("default_border_image", (appropriateBottomScreenIndex == -1) ? DefaultBorderImage[i].Item2 : appropriateBottomScreenIndex.ToString(), section);
				}
				foreach (PropertyInfo item in from p in DefaultButtonsLayout[i].GetType().GetProperties()
					where !p.GetGetMethod().GetParameters().Any()
					select p)
				{
					file.Write("default_buttons_layout" + Mapping3DS.GetInternalName(item.Name), item.GetValue(DefaultButtonsLayout[i], null).ToString(), section);
				}
				foreach (KeyValuePair<string, string> item2 in DefaultCoreOptions[i])
				{
					file.Write("default_core_option_" + item2.Key, item2.Value, section);
				}
			}
			file.Write("default_cart_color", DefaultCartColorNES.R + "," + DefaultCartColorNES.G + "," + DefaultCartColorNES.B, "nes");
			file.Write("default_enable_download_play", DefaultEnableDownloadPlayNES ? "1" : "0", "nes");
			file.Write("default_overscan_crop_enable", DefaultOverscanCropInfoNES.Enable ? "1" : "0", "nes");
			file.Write("default_overscan_crop_h", DefaultOverscanCropInfoNES.OverscanH ? "1" : "0", "nes");
			file.Write("default_overscan_crop_v", DefaultOverscanCropInfoNES.OverscanV ? "1" : "0", "nes");
			file.Write("default_overscan_crop_clip_up", DefaultOverscanCropInfoNES.ClipUp.ToString(), "nes");
			file.Write("default_overscan_crop_clip_down", DefaultOverscanCropInfoNES.ClipDown.ToString(), "nes");
			file.Write("default_overscan_crop_clip_left", DefaultOverscanCropInfoNES.ClipLeft.ToString(), "nes");
			file.Write("default_overscan_crop_clip_right", DefaultOverscanCropInfoNES.ClipRight.ToString(), "nes");
			file.Write("default_overscan_crop_stretch_to_fill", DefaultOverscanCropInfoNES.StretchToFill ? "1" : "0", "nes");
			file.Write("default_cart_color", DefaultCartColorFDS.R + "," + DefaultCartColorFDS.G + "," + DefaultCartColorFDS.B, "fds");
			file.Write("default_enable_download_play", DefaultEnableDownloadPlayFDS ? "1" : "0", "fds");
			file.Write("default_overscan_crop_enable", DefaultOverscanCropInfoFDS.Enable ? "1" : "0", "fds");
			file.Write("default_overscan_crop_h", DefaultOverscanCropInfoFDS.OverscanH ? "1" : "0", "fds");
			file.Write("default_overscan_crop_v", DefaultOverscanCropInfoFDS.OverscanV ? "1" : "0", "fds");
			file.Write("default_overscan_crop_clip_up", DefaultOverscanCropInfoFDS.ClipUp.ToString(), "fds");
			file.Write("default_overscan_crop_clip_down", DefaultOverscanCropInfoFDS.ClipDown.ToString(), "fds");
			file.Write("default_overscan_crop_clip_left", DefaultOverscanCropInfoFDS.ClipLeft.ToString(), "fds");
			file.Write("default_overscan_crop_clip_right", DefaultOverscanCropInfoFDS.ClipRight.ToString(), "fds");
			file.Write("default_overscan_crop_stretch_to_fill", DefaultOverscanCropInfoFDS.StretchToFill ? "1" : "0", "fds");
			file.Write("default_sound_volume", DefaultSoundVolumeSNES.ToString(), "snes");
			file.Write("default_cart_color", DefaultCartColorGB.R + "," + DefaultCartColorGB.G + "," + DefaultCartColorGB.B, "gb");
			file.Write("default_disable_power_led", DefaultDisablePowerLedGB ? "1" : "0", "gb");
			file.Write("default_sound_multi_sample", DefaultSoundMultiSampleGB.ToString(), "gb");
			num = (int)DefaultPaletteColorizationModeGB;
			file.Write("default_palette_colorization_mode", num.ToString(), "gb");
			file.Write("default_default_palette_colorlcd", DefaultDefaultPaletteGB.ColorLCD.R + "," + DefaultDefaultPaletteGB.ColorLCD.G + "," + DefaultDefaultPaletteGB.ColorLCD.B, "gb");
			file.Write("default_default_palette_color0", DefaultDefaultPaletteGB.Color0.R + "," + DefaultDefaultPaletteGB.Color0.G + "," + DefaultDefaultPaletteGB.Color0.B, "gb");
			file.Write("default_default_palette_color1", DefaultDefaultPaletteGB.Color1.R + "," + DefaultDefaultPaletteGB.Color1.G + "," + DefaultDefaultPaletteGB.Color1.B, "gb");
			file.Write("default_default_palette_color2", DefaultDefaultPaletteGB.Color2.R + "," + DefaultDefaultPaletteGB.Color2.G + "," + DefaultDefaultPaletteGB.Color2.B, "gb");
			file.Write("default_default_palette_color3", DefaultDefaultPaletteGB.Color3.R + "," + DefaultDefaultPaletteGB.Color3.G + "," + DefaultDefaultPaletteGB.Color3.B, "gb");
			file.Write("default_alternative_palette_colorlcd", DefaultAlternativePaletteGB.ColorLCD.R + "," + DefaultAlternativePaletteGB.ColorLCD.G + "," + DefaultAlternativePaletteGB.ColorLCD.B, "gb");
			file.Write("default_alternative_palette_color0", DefaultAlternativePaletteGB.Color0.R + "," + DefaultAlternativePaletteGB.Color0.G + "," + DefaultAlternativePaletteGB.Color0.B, "gb");
			file.Write("default_alternative_palette_color1", DefaultAlternativePaletteGB.Color1.R + "," + DefaultAlternativePaletteGB.Color1.G + "," + DefaultAlternativePaletteGB.Color1.B, "gb");
			file.Write("default_alternative_palette_color2", DefaultAlternativePaletteGB.Color2.R + "," + DefaultAlternativePaletteGB.Color2.G + "," + DefaultAlternativePaletteGB.Color2.B, "gb");
			file.Write("default_alternative_palette_color3", DefaultAlternativePaletteGB.Color3.R + "," + DefaultAlternativePaletteGB.Color3.G + "," + DefaultAlternativePaletteGB.Color3.B, "gb");
			file.Write("default_bg_palette_color0", DefaultBGPaletteGB.Color0.R + "," + DefaultBGPaletteGB.Color0.G + "," + DefaultBGPaletteGB.Color0.B, "gb");
			file.Write("default_bg_palette_color1", DefaultBGPaletteGB.Color1.R + "," + DefaultBGPaletteGB.Color1.G + "," + DefaultBGPaletteGB.Color1.B, "gb");
			file.Write("default_bg_palette_color2", DefaultBGPaletteGB.Color2.R + "," + DefaultBGPaletteGB.Color2.G + "," + DefaultBGPaletteGB.Color2.B, "gb");
			file.Write("default_bg_palette_color3", DefaultBGPaletteGB.Color3.R + "," + DefaultBGPaletteGB.Color3.G + "," + DefaultBGPaletteGB.Color3.B, "gb");
			file.Write("default_obj0_palette_color0", DefaultOBJ0PaletteGB.Color0.R + "," + DefaultOBJ0PaletteGB.Color0.G + "," + DefaultOBJ0PaletteGB.Color0.B, "gb");
			file.Write("default_obj0_palette_color1", DefaultOBJ0PaletteGB.Color1.R + "," + DefaultOBJ0PaletteGB.Color1.G + "," + DefaultOBJ0PaletteGB.Color1.B, "gb");
			file.Write("default_obj0_palette_color2", DefaultOBJ0PaletteGB.Color2.R + "," + DefaultOBJ0PaletteGB.Color2.G + "," + DefaultOBJ0PaletteGB.Color2.B, "gb");
			file.Write("default_obj0_palette_color3", DefaultOBJ0PaletteGB.Color3.R + "," + DefaultOBJ0PaletteGB.Color3.G + "," + DefaultOBJ0PaletteGB.Color3.B, "gb");
			file.Write("default_obj1_palette_color0", DefaultOBJ1PaletteGB.Color0.R + "," + DefaultOBJ1PaletteGB.Color0.G + "," + DefaultOBJ1PaletteGB.Color0.B, "gb");
			file.Write("default_obj1_palette_color1", DefaultOBJ1PaletteGB.Color1.R + "," + DefaultOBJ1PaletteGB.Color1.G + "," + DefaultOBJ1PaletteGB.Color1.B, "gb");
			file.Write("default_obj1_palette_color2", DefaultOBJ1PaletteGB.Color2.R + "," + DefaultOBJ1PaletteGB.Color2.G + "," + DefaultOBJ1PaletteGB.Color2.B, "gb");
			file.Write("default_obj1_palette_color3", DefaultOBJ1PaletteGB.Color3.R + "," + DefaultOBJ1PaletteGB.Color3.G + "," + DefaultOBJ1PaletteGB.Color3.B, "gb");
			file.Write("default_disable_power_led", DefaultDisablePowerLedGBC ? "1" : "0", "gbc");
			file.Write("default_border_color", DefaultBorderColorGBC.R + "," + DefaultBorderColorGBC.G + "," + DefaultBorderColorGBC.B, "gbc");
			file.Write("default_sound_multi_sample", DefaultSoundMultiSampleGBC.ToString(), "gbc");
			file.Write("default_ghosting_adjustment", DefaultGhostingAdjustmentGBA.ToString(), "gba");
			num = (int)DefaultScreenColorConfigGBA;
			file.Write("default_screen_color_config", num.ToString(), "gba");
			file.Write("default_apply_sleep_patch", DefaultApplySleepPatchGBA ? "1" : "0", "gba");
			file.Write("default_apply_reset_patch", DefaultApplyRebootPatchGBA ? "1" : "0", "gba");
			file.Write("default_sleep_button_combo", (DefaultSleepButtonComboGBA.UsingA ? "a" : "") + "," + (DefaultSleepButtonComboGBA.UsingB ? "b" : "") + "," + (DefaultSleepButtonComboGBA.UsingSelect ? "select" : "") + "," + (DefaultSleepButtonComboGBA.UsingStart ? "start" : "") + "," + (DefaultSleepButtonComboGBA.UsingUp ? "up" : "") + "," + (DefaultSleepButtonComboGBA.UsingDown ? "down" : "") + "," + (DefaultSleepButtonComboGBA.UsingLeft ? "left" : "") + "," + (DefaultSleepButtonComboGBA.UsingRight ? "right" : "") + "," + (DefaultSleepButtonComboGBA.UsingL ? "l" : "") + "," + (DefaultSleepButtonComboGBA.UsingR ? "r" : ""), "gba");
			file.Write("default_wakeup_button_combo", (DefaultWakeUpButtonComboGBA.UsingA ? "a" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingB ? "b" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingSelect ? "select" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingStart ? "start" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingUp ? "up" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingDown ? "down" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingLeft ? "left" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingRight ? "right" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingL ? "l" : "") + "," + (DefaultWakeUpButtonComboGBA.UsingR ? "r" : ""), "gba");
			file.Write("default_reset_button_combo", (DefaultRebootButtonComboGBA.UsingA ? "a" : "") + "," + (DefaultRebootButtonComboGBA.UsingB ? "b" : "") + "," + (DefaultRebootButtonComboGBA.UsingSelect ? "select" : "") + "," + (DefaultRebootButtonComboGBA.UsingStart ? "start" : "") + "," + (DefaultRebootButtonComboGBA.UsingUp ? "up" : "") + "," + (DefaultRebootButtonComboGBA.UsingDown ? "down" : "") + "," + (DefaultRebootButtonComboGBA.UsingLeft ? "left" : "") + "," + (DefaultRebootButtonComboGBA.UsingRight ? "right" : "") + "," + (DefaultRebootButtonComboGBA.UsingL ? "l" : "") + "," + (DefaultRebootButtonComboGBA.UsingR ? "r" : ""), "gba");
		}
	}
}
