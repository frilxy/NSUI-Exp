using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class ContentOptions
	{
		public enum ColorizationMode
		{
			MODE_OLD,
			MODE_BOOTSTRAP1,
			MODE_BOOTSTRAP2
		}

		public enum ColorConfig
		{
			MODE_ORIGINAL,
			MODE_DARKER_1,
			MODE_DARKER_2
		}

		public Size ScreenSize { get; set; }

		public Mapping3DS ButtonsLayout { get; set; }

		public Bitmap BottomScreenImage { get; set; }

		public bool RewindFeature { get; set; }

		public bool AutomaticSaveAndLoad { get; set; }

		public bool BilinearFilter { get; set; }

		public bool DarkFilter { get; set; }

		public CoreOptions CoreOptions { get; set; }

		public int SoundMultiSample { get; set; }

		public Bitmap BorderImage { get; set; }

		public ColorizationMode PaletteColorizationMode { get; set; }

		public Palette DefaultPalette { get; set; }

		public Palette AlternativePalette { get; set; }

		public Palette BGPalette { get; set; }

		public Palette OBJ0Palette { get; set; }

		public Palette OBJ1Palette { get; set; }

		public bool ShowPowerLED { get; set; }

		public Color BorderColor { get; set; }

		public byte ScreenGhostingMode { get; set; }

		public ColorConfig ScreenColorConfig { get; set; }

		public byte SoundVolume { get; set; }

		public bool ApplySleepPatch { get; set; }

		public bool ApplyRebootPatch { get; set; }

		public PatchButtonCombo SleepButtonCombo { get; set; }

		public PatchButtonCombo WakeUpButtonCombo { get; set; }

		public PatchButtonCombo RebootButtonCombo { get; set; }

		public OverscanCropInfo OverscanCropInfo { get; set; }

		public ContentOptions(ContentOptions original)
		{
			ScreenSize = original.ScreenSize;
			ButtonsLayout = original.ButtonsLayout;
			if (original.BottomScreenImage == null)
			{
				BottomScreenImage = null;
			}
			else
			{
				BottomScreenImage = new Bitmap(320, 240, PixelFormat.Format24bppRgb);
				using (Graphics graphics = Graphics.FromImage(BottomScreenImage))
				{
					graphics.DrawImage(original.BottomScreenImage, new Rectangle(0, 0, BottomScreenImage.Width, BottomScreenImage.Height));
				}
			}
			RewindFeature = original.RewindFeature;
			AutomaticSaveAndLoad = original.AutomaticSaveAndLoad;
			BilinearFilter = original.BilinearFilter;
			DarkFilter = original.DarkFilter;
			CoreOptions = ((original.CoreOptions != null) ? new CoreOptions(original.CoreOptions) : null);
			SoundMultiSample = original.SoundMultiSample;
			if (original.BorderImage == null)
			{
				BorderImage = null;
			}
			else
			{
				BorderImage = (Bitmap)original.BorderImage.Clone();
			}
			PaletteColorizationMode = original.PaletteColorizationMode;
			DefaultPalette = ((original.DefaultPalette != null) ? new Palette(original.DefaultPalette) : null);
			AlternativePalette = ((original.AlternativePalette != null) ? new Palette(original.AlternativePalette) : null);
			BGPalette = ((original.BGPalette != null) ? new Palette(original.BGPalette) : null);
			OBJ0Palette = ((original.OBJ0Palette != null) ? new Palette(original.OBJ0Palette) : null);
			OBJ1Palette = ((original.OBJ1Palette != null) ? new Palette(original.OBJ1Palette) : null);
			ShowPowerLED = original.ShowPowerLED;
			BorderColor = original.BorderColor;
			ScreenGhostingMode = original.ScreenGhostingMode;
			ScreenColorConfig = original.ScreenColorConfig;
			SoundVolume = original.SoundVolume;
			ApplySleepPatch = original.ApplySleepPatch;
			ApplyRebootPatch = original.ApplyRebootPatch;
			SleepButtonCombo = ((original.SleepButtonCombo != null) ? new PatchButtonCombo(original.SleepButtonCombo) : null);
			WakeUpButtonCombo = ((original.WakeUpButtonCombo != null) ? new PatchButtonCombo(original.WakeUpButtonCombo) : null);
			RebootButtonCombo = ((original.RebootButtonCombo != null) ? new PatchButtonCombo(original.RebootButtonCombo) : null);
			OverscanCropInfo = ((original.OverscanCropInfo != null) ? new OverscanCropInfo(original.OverscanCropInfo) : null);
		}

		public ContentOptions(Size screenSize, Mapping3DS buttonsLayout, Bitmap bottomScreenImage, bool rewindFeature, bool automaticSaveAndLoad, bool bilinearFilter, bool darkFilter, CoreOptions coreOptions, int soundMultiSample, Bitmap borderImage, ColorizationMode paletteColorizationMode, Palette defaultPalette, Palette alternativePalette, Palette bgPalette, Palette obj0Palette, Palette obj1Palette, bool showPowerLED, Color borderColor, byte screenGhostingMode, ColorConfig screenColorConfig, byte soundVolume, bool applySleepPatch, bool applyRebootPatch, PatchButtonCombo sleepButtonCombo, PatchButtonCombo wakeUpButtonCombo, PatchButtonCombo rebootButtonCombo, OverscanCropInfo overScanCropInfo)
		{
			ScreenSize = screenSize;
			ButtonsLayout = buttonsLayout;
			if (bottomScreenImage == null)
			{
				BottomScreenImage = null;
			}
			else
			{
				BottomScreenImage = new Bitmap(320, 240, PixelFormat.Format24bppRgb);
				using (Graphics graphics = Graphics.FromImage(BottomScreenImage))
				{
					graphics.DrawImage(bottomScreenImage, new Rectangle(0, 0, BottomScreenImage.Width, BottomScreenImage.Height));
				}
			}
			RewindFeature = rewindFeature;
			AutomaticSaveAndLoad = automaticSaveAndLoad;
			BilinearFilter = bilinearFilter;
			DarkFilter = darkFilter;
			CoreOptions = coreOptions;
			SoundMultiSample = soundMultiSample;
			BorderImage = borderImage;
			PaletteColorizationMode = paletteColorizationMode;
			DefaultPalette = defaultPalette;
			AlternativePalette = alternativePalette;
			BGPalette = bgPalette;
			OBJ0Palette = obj0Palette;
			OBJ1Palette = obj1Palette;
			ShowPowerLED = showPowerLED;
			BorderColor = borderColor;
			ScreenGhostingMode = screenGhostingMode;
			ScreenColorConfig = screenColorConfig;
			SoundVolume = soundVolume;
			ApplySleepPatch = applySleepPatch;
			ApplyRebootPatch = applyRebootPatch;
			SleepButtonCombo = sleepButtonCombo;
			WakeUpButtonCombo = wakeUpButtonCombo;
			RebootButtonCombo = rebootButtonCombo;
			OverscanCropInfo = overScanCropInfo;
		}

		internal void Dispose()
		{
			if (BottomScreenImage != null)
			{
				BottomScreenImage.Dispose();
			}
			if (BorderImage != null)
			{
				BorderImage.Dispose();
			}
		}
	}
}
