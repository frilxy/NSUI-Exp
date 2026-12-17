using System;
using System.Drawing;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.SNES;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	internal class LibraryGui
	{
		private TableLayoutPanel libraryPanel;

		public void drawGui()
		{
			libraryPanel = PlatformCommonUtils.MainForm.LibraryTableLayout;
			LibraryHelper.loadLibrary();
			loadConsoles();
		}

		public void loadConsoles()
		{
			libraryPanel.RowStyles[0].Height = 70f;
			int num = 0;
			foreach (Console console in LibraryHelper.datafile.Consoles)
			{
				AddConsoleToTable(console, num);
				num++;
			}
		}

		private Bitmap GetConsoleIcon(Platform platform)
		{
			switch (platform)
			{
			case Platform.PLATFORM_GB:
				return Resources.menu_nintendo_game_boy_image;
			case Platform.PLATFORM_GBC:
				return Resources.menu_nintendo_game_boy_color_image;
			case Platform.PLATFORM_GBA:
				return Resources.menu_nintendo_game_boy_advance_image;
			case Platform.PLATFORM_NES:
				return Resources.menu_nintendo_nes_image;
			case Platform.PLATFORM_FDS:
				return Resources.menu_nintendo_fds_image;
			case Platform.PLATFORM_SNES:
				return Resources.menu_nintendo_snes_image;
			case Platform.PLATFORM_GEN:
				return Resources.menu_sega_genesis_image;
			case Platform.PLATFORM_GG:
				return Resources.menu_sega_game_gear_image;
			case Platform.PLATFORM_PCE:
				return Resources.menu_nec_turbografx_16_image;
			case Platform.PLATFORM_WEB:
				return Resources.menu_web_image;
			case Platform.PLATFORM_VIDEO:
				return Resources.menu_video_image;
			default:
				throw new Exception("Not implemented.");
			}
		}

		private void AddConsoleToTable(Console console, int row)
		{
			PlatformCommonUtils.MainForm.BeginInvoke((Action)delegate
			{
				libraryPanel.RowCount++;
				libraryPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));
			});
			ConsolePanel tempPanel = new ConsolePanel();
			tempPanel.setName(console.Name + "    -    " + console.Games.Count + " " + strings.library_consolepanel_projects);
			tempPanel.setIcon(GetConsoleIcon(console.Platform));
			tempPanel.picIcon.Click += delegate
			{
				frmBaseProject frmBaseProject = null;
				switch (console.Platform)
				{
				case Platform.PLATFORM_GB:
					frmBaseProject = new frmGBInject();
					break;
				case Platform.PLATFORM_GBC:
					frmBaseProject = new frmGBCInject();
					break;
				case Platform.PLATFORM_GBA:
					frmBaseProject = new frmGBAInject();
					break;
				case Platform.PLATFORM_NES:
					frmBaseProject = new frmNESInject();
					break;
				case Platform.PLATFORM_FDS:
					frmBaseProject = new frmFDSInject();
					break;
				case Platform.PLATFORM_SNES:
					frmBaseProject = new frmSNESInject();
					break;
				case Platform.PLATFORM_GEN:
					frmBaseProject = new frmGENInject();
					break;
				default:
					throw new Exception("Not implemented.");
				}
				PlatformCommonUtils.MainForm.PrepareNewProject(frmBaseProject, console.Platform);
			};
			tempPanel.parentPanel = libraryPanel;
			tempPanel.Dock = DockStyle.Fill;
			tempPanel.projects = console.Games;
			tempPanel.rownumber = row;
			tempPanel.loadGames();
			PlatformCommonUtils.MainForm.BeginInvoke((Action)delegate
			{
				libraryPanel.Controls.Add(tempPanel, 0, row);
			});
		}
	}
}
