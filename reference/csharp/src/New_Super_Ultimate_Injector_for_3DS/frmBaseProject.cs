using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Library;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmBaseProject : Form
	{
		private struct ICONINFO
		{
			public bool fIcon;

			public int xHotspot;

			public int yHotspot;

			public IntPtr hbmMask;

			public IntPtr hbmColor;
		}

		private struct POINT
		{
			public int x;

			public int y;
		}

		private struct CURSORINFO
		{
			public int cbSize;

			public int flags;

			public IntPtr hCursor;

			public POINT ptScreenPos;
		}

		private const int CURSOR_SHOWING = 1;

		public ProjectProperties ProjectProperties = new ProjectProperties();

		private bool _madeChanges;

		private IContainer components;

		public bool MadeChanges
		{
			get
			{
				return _madeChanges;
			}
			set
			{
				_madeChanges = value;
				if (PlatformCommonUtils.MainForm.GetCurrentTabForm() == this)
				{
					PlatformCommonUtils.MainForm.saveToolStripMenuItem.Enabled = value;
				}
				PlatformCommonUtils.MainForm.RefreshSaveAllMenuItem();
			}
		}

		public Game GameOnLibrary { get; set; }

		[DllImport("user32.dll")]
		private static extern bool GetCursorInfo(out CURSORINFO pci);

		[DllImport("user32.dll")]
		private static extern IntPtr CopyIcon(IntPtr hIcon);

		[DllImport("user32.dll")]
		private static extern bool GetIconInfo(IntPtr hIcon, out ICONINFO piconinfo);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool DestroyIcon(IntPtr hIcon);

		public frmBaseProject()
		{
			InitializeComponent();
		}

		private void frmBaseProject_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (MadeChanges)
			{
				switch (NsuiMessageBox.Show(string.Format(strings.exiting_save_changes, Text), constants.app_name, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation))
				{
				default:
					_ = 7;
					break;
				case DialogResult.Yes:
					RequestSave();
					break;
				case DialogResult.Cancel:
					e.Cancel = true;
					break;
				}
			}
		}

		public virtual bool RequestSave()
		{
			throw new Exception("Not implemented.");
		}

		public virtual PlatformCommonUtils.ExportCIAResult RequestExportCIA()
		{
			throw new Exception("Not implemented.");
		}

		private void frmBaseProject_FormClosed(object sender, FormClosedEventArgs e)
		{
			PlatformCommonUtils.MainForm.CloseProject(this);
		}

		public virtual int LoadROM(string fileName)
		{
			throw new Exception("Not implemented.");
		}

		public virtual void TryImportIconBinary()
		{
			throw new Exception("Not implemented.");
		}

		public virtual void TryImportBannerBinary()
		{
			throw new Exception("Not implemented.");
		}

		public virtual int ExportIconBinary()
		{
			throw new Exception("Not implemented.");
		}

		public virtual int ExportBannerBinary()
		{
			throw new Exception("Not implemented.");
		}

		public virtual bool CanExportCIA()
		{
			throw new Exception("Not implemented.");
		}

		public static string GetRetroArchConfig(ContentOptions contentOptions, string internalName, Size platformPixelPerfectResolution, Platform platform, bool checkOverscan = false)
		{
			string retroarch_cfg = Resources.retroarch_cfg;
			retroarch_cfg = retroarch_cfg.Replace("libretro_info_path = \"sdmc:/retroarch/forwarders/ABCD\"", "libretro_info_path = \"sdmc:/nsui_formwarders_data/" + internalName + "\"");
			retroarch_cfg = retroarch_cfg.Replace("savefile_directory = \"sdmc:/retroarch/forwarders/ABCD/savefiles\"", "savefile_directory = \"sdmc:/nsui_formwarders_data/" + internalName + "/savefiles\"");
			retroarch_cfg = retroarch_cfg.Replace("savestate_directory = \"sdmc:/retroarch/forwarders/ABCD/savestates\"", "savestate_directory = \"sdmc:/nsui_formwarders_data/" + internalName + "/savestates\"");
			if (contentOptions.ScreenSize.Width == platformPixelPerfectResolution.Width && contentOptions.ScreenSize.Height == platformPixelPerfectResolution.Height)
			{
				retroarch_cfg = retroarch_cfg.Replace("aspect_ratio_index = \"22\"", "aspect_ratio_index = \"20\"");
			}
			else
			{
				int num = contentOptions.ScreenSize.Width;
				int num2 = contentOptions.ScreenSize.Height;
				bool flag = false;
				if (checkOverscan && (uint)platform <= 1u)
				{
					flag = (contentOptions.ScreenSize.Width != frmNESInject.PIXEL_PERFECT_RESOLUTION.Width || contentOptions.ScreenSize.Height != frmNESInject.PIXEL_PERFECT_RESOLUTION.Height) && ((contentOptions.ScreenSize.Width == frmNESInject.RECOMMENDED_RESOLUTION.Width && contentOptions.ScreenSize.Height == frmNESInject.RECOMMENDED_RESOLUTION.Height) || ((contentOptions.ScreenSize.Width == 400 && contentOptions.ScreenSize.Height == 240) ? true : false));
					if (flag && contentOptions.OverscanCropInfo.StretchToFill)
					{
						num = contentOptions.ScreenSize.Width;
						num2 = contentOptions.ScreenSize.Height;
					}
					else
					{
						num = contentOptions.ScreenSize.Width - ((contentOptions.OverscanCropInfo.Enable && contentOptions.OverscanCropInfo.OverscanH) ? ((int)(16f * ((float)contentOptions.ScreenSize.Width / (float)platformPixelPerfectResolution.Width))) : 0);
						num2 = contentOptions.ScreenSize.Height - ((contentOptions.OverscanCropInfo.Enable && contentOptions.OverscanCropInfo.OverscanV) ? ((int)(16f * ((float)contentOptions.ScreenSize.Height / (float)platformPixelPerfectResolution.Height))) : 0);
					}
				}
				retroarch_cfg = retroarch_cfg.Replace("custom_viewport_width = \"400\"", "custom_viewport_width = \"" + num + "\"");
				retroarch_cfg = retroarch_cfg.Replace("custom_viewport_height = \"240\"", "custom_viewport_height = \"" + num2 + "\"");
				int num3 = 200 - num / 2;
				int num4 = 120 - num2 / 2;
				retroarch_cfg = retroarch_cfg.Replace("custom_viewport_x = \"0\"", "custom_viewport_x = \"" + num3 + "\"");
				retroarch_cfg = retroarch_cfg.Replace("custom_viewport_y = \"0\"", "custom_viewport_y = \"" + num4 + "\"");
			}
			retroarch_cfg = retroarch_cfg.Replace("video_smooth = \"true\"", "video_smooth = \"" + (contentOptions.BilinearFilter ? "true" : "false") + "\"");
			retroarch_cfg = retroarch_cfg.Replace("rewind_enable = \"true\"", "rewind_enable = \"" + (contentOptions.RewindFeature ? "true" : "false") + "\"");
			retroarch_cfg = retroarch_cfg.Replace("savestate_auto_save = \"false\"", "savestate_auto_save = \"" + (contentOptions.AutomaticSaveAndLoad ? "true" : "false") + "\"");
			retroarch_cfg = retroarch_cfg.Replace("savestate_auto_load = \"false\"", "savestate_auto_load = \"" + (contentOptions.AutomaticSaveAndLoad ? "true" : "false") + "\"");
			Mapping3DS mapping3DS = Mapping3DS.RemoveInvalidMappingsForRetroArch(contentOptions.ButtonsLayout);
			string buttonB = mapping3DS.ButtonB;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"0\"");
			}
			buttonB = mapping3DS.ButtonY;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"1\"");
			}
			buttonB = mapping3DS.ButtonSelect;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"2\"");
			}
			buttonB = mapping3DS.ButtonStart;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"3\"");
			}
			buttonB = mapping3DS.DPadUp;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"4\"");
			}
			buttonB = mapping3DS.DPadDown;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"5\"");
			}
			buttonB = mapping3DS.DPadLeft;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"6\"");
			}
			buttonB = mapping3DS.DPadRight;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"7\"");
			}
			buttonB = mapping3DS.ButtonA;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"8\"");
			}
			buttonB = mapping3DS.ButtonX;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"9\"");
			}
			buttonB = mapping3DS.ButtonL;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"10\"");
			}
			buttonB = mapping3DS.ButtonR;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"11\"");
			}
			buttonB = mapping3DS.ButtonZL;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"12\"");
			}
			buttonB = mapping3DS.ButtonZR;
			if (buttonB != "nul")
			{
				buttonB += "btn";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"13\"");
			}
			buttonB = mapping3DS.CirclePadUp;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"-1\"");
			}
			buttonB = mapping3DS.CirclePadDown;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"+1\"");
			}
			buttonB = mapping3DS.CirclePadLeft;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"-0\"");
			}
			buttonB = mapping3DS.CirclePadRight;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"+0\"");
			}
			buttonB = mapping3DS.CStickUp;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"-3\"");
			}
			buttonB = mapping3DS.CStickDown;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"+3\"");
			}
			buttonB = mapping3DS.CStickLeft;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"-2\"");
			}
			buttonB = mapping3DS.CStickRight;
			if (buttonB != "nul")
			{
				buttonB += "axis";
				retroarch_cfg = retroarch_cfg.Replace(buttonB + " = \"nul\"", buttonB + " = \"+2\"");
			}
			return retroarch_cfg;
		}

		public static string GetCoreOptions(CoreOptions coreOptions, List<string> theImportantOnes)
		{
			string text = "";
			foreach (KeyValuePair<string, string> coreOption in coreOptions)
			{
				if (theImportantOnes.Contains(coreOption.Key))
				{
					text = text + coreOption.Key + " = \"" + coreOption.Value + "\"\n";
				}
			}
			return text.Trim() + "\n";
		}

		public virtual void RefreshParentMenus()
		{
			throw new Exception("Not implemented.");
		}

		public int TrySetFooterBannerFont(out Font font1, out Font font2, string fontName1, float fontSize1, FontStyle fontStyle1, string fontName2, float fontSize2, FontStyle fontStyle2)
		{
			font1 = new Font(fontName1, fontSize1, fontStyle1);
			font2 = new Font(fontName2, fontSize2, fontStyle2);
			if (font1.Name != fontName1)
			{
				font1 = new Font(constants.footer_banner_default_font, 16f, FontStyle.Bold);
				font2 = new Font(constants.footer_banner_default_font, 13f, FontStyle.Bold);
				return -1;
			}
			return 0;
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
			base.SuspendLayout();
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(284, 261);
			base.Name = "frmBaseProject";
			this.Text = "frmBaseProject";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmBaseProject_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(frmBaseProject_FormClosed);
			base.ResumeLayout(false);
		}
	}
}
