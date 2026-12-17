using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Media;
using System.Net;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using Ionic.Zip;
using MdiTabControl;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.Library;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.SNES;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmMain : Form
	{
		public List<Form> openProjectsForms = new List<Form>();

		private LinkLabel[] recentProjectLinks = new LinkLabel[4];

		private ContextMenuStrip TabContextMenu = new ContextMenuStrip();

		private ToolStripMenuItem[] TabContextMenuItems = new ToolStripMenuItem[4];

		public List<Game> SelectedGames = new List<Game>();

		public frmEditCIA EditCIAForm;

		public frmDatabaseSearch GamesDatabaseForm;

		private IContainer components;

		public MenuStrip mnuMainMenu;

		private ToolStripMenuItem fileToolStripMenuItem;

		private ToolStripMenuItem newToolStripMenuItem;

		private ToolStripMenuItem famicomNESInjectToolStripMenuItem;

		private ToolStripMenuItem superFamicomToolStripMenuItem;

		private ToolStripMenuItem gameBoyCIAToolStripMenuItem;

		private ToolStripMenuItem gameBoyColorCIAToolStripMenuItem;

		private ToolStripMenuItem gameBoyAdvanceCIAToolStripMenuItem;

		private ToolStripSeparator toolStripMenuItem1;

		private ToolStripMenuItem megaDriveGenesisCIAToolStripMenuItem;

		private ToolStripMenuItem gameGearCIAToolStripMenuItem;

		private ToolStripSeparator toolStripMenuItem2;

		private ToolStripMenuItem pCEngineToolStripMenuItem;

		private ToolStripSeparator toolStripMenuItem3;

		private ToolStripMenuItem webPageCIAToolStripMenuItem;

		private ToolStripMenuItem toolsToolStripMenuItem;

		private ToolStripMenuItem optionsToolStripMenuItem;

		private ToolStripMenuItem helpToolStripMenuItem;

		private ToolStripMenuItem aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem;

		private MdiTabControl.TabControl tabControl1;

		private ToolStripMenuItem exitToolStripMenuItem;

		private ToolStripMenuItem openToolStripMenuItem;

		private ToolStripMenuItem closeToolStripMenuItem;

		public ToolStripMenuItem saveToolStripMenuItem;

		public ToolStripMenuItem saveAsToolStripMenuItem;

		private ToolStripMenuItem saveAllToolStripMenuItem;

		private ToolStripMenuItem closeAllToolStripMenuItem;

		private ToolStripSeparator toolStripMenuItem5;

		private ToolStripMenuItem loadROMToolStripMenuItem;

		private ToolStripMenuItem cIAEditorToolStripMenuItem;

		private ToolStripSeparator toolStripMenuItem6;

		private ToolStripSeparator toolStripMenuItem7;

		private ToolStripSeparator toolStripMenuItem4;

		private ToolStripSeparator toolStripMenuItem9;

		private ToolStripSeparator toolStripMenuItem10;

		public ToolStripMenuItem rOMToolStripMenuItem;

		public ToolStripMenuItem exportIconbinToolStripMenuItem;

		public ToolStripMenuItem exportBannerbinToolStripMenuItem;

		public ToolStripMenuItem exportCIAToolStripMenuItem;

		public ToolStripMenuItem importIconbinToolStripMenuItem;

		public ToolStripMenuItem importBannerbinToolStripMenuItem;

		private ToolStripSeparator toolStripSeparator1;

		private Panel panelHomePage;

		private ToolStripMenuItem installCIATo3DSToolStripMenuItem;

		private Label lblLibraryTitle;

		private Label lblSearch;

		private TextBox txtSearchBox;

		private ToolStripMenuItem importToolstripButton;

		public TableLayoutPanel LibraryTableLayout;

		private ToolStripMenuItem videoCIAToolStripMenuItem;

		private Panel panel1;

		public Button btnInstallOn3DS;

		public Button btnGenerateCia;

		public Button btnDeleteProjects;

		public Button btnOpenProjects;

		public Button btnExportProjects;

		private LinkLabel lblSelectAllLibrary;

		private ToolStripSeparator toolStripMenuItem8;

		private ToolStripMenuItem famicomDiskSystemInjectToolStripMenuItem;

		private ToolStripMenuItem gamesDatabaseToolStripMenuItem;

		public frmMain(ApplicationSettings applicationSettings)
		{
			PlatformCommonUtils.MainForm = this;
			InitializeComponent();
			base.ClientSize = new Size(1024, 680);
			MinimumSize = base.Size;
			Text = constants.app_name;
			fileToolStripMenuItem.Text = strings.main_menu_file;
			newToolStripMenuItem.Text = strings.main_menu_new;
			famicomNESInjectToolStripMenuItem.Text = strings.main_menu_new_nes_cia;
			famicomDiskSystemInjectToolStripMenuItem.Text = strings.main_menu_new_fds_cia;
			superFamicomToolStripMenuItem.Text = strings.main_menu_new_snes_cia;
			gameBoyCIAToolStripMenuItem.Text = strings.main_menu_new_gb_cia;
			gameBoyColorCIAToolStripMenuItem.Text = strings.main_menu_new_gbc_cia;
			gameBoyAdvanceCIAToolStripMenuItem.Text = strings.main_menu_new_gba_cia;
			megaDriveGenesisCIAToolStripMenuItem.Text = strings.main_menu_new_gen_cia;
			gameGearCIAToolStripMenuItem.Text = strings.main_menu_new_gg_cia;
			pCEngineToolStripMenuItem.Text = strings.main_menu_new_pce_cia;
			webPageCIAToolStripMenuItem.Text = strings.main_menu_new_web_cia;
			videoCIAToolStripMenuItem.Text = strings.main_menu_new_video_cia;
			importToolstripButton.Text = strings.main_menu_import_project_into_library + "...";
			openToolStripMenuItem.Text = strings.main_menu_open;
			closeToolStripMenuItem.Text = strings.main_menu_close;
			closeAllToolStripMenuItem.Text = strings.main_menu_close_all;
			saveToolStripMenuItem.Text = strings.main_menu_save;
			saveAsToolStripMenuItem.Text = strings.main_menu_save_as;
			saveAllToolStripMenuItem.Text = strings.main_menu_save_all;
			exitToolStripMenuItem.Text = strings.main_menu_exit;
			rOMToolStripMenuItem.Text = strings.main_menu_project;
			loadROMToolStripMenuItem.Text = strings.main_menu_load_rom;
			importIconbinToolStripMenuItem.Text = strings.main_menu_import_icon_binary;
			importBannerbinToolStripMenuItem.Text = strings.main_menu_import_banner_binary;
			exportIconbinToolStripMenuItem.Text = strings.main_menu_export_icon_binary;
			exportBannerbinToolStripMenuItem.Text = strings.main_menu_export_banner_binary;
			exportCIAToolStripMenuItem.Text = strings.main_menu_export_cia;
			toolsToolStripMenuItem.Text = strings.main_menu_tools;
			cIAEditorToolStripMenuItem.Text = strings.main_menu_cia_extractor;
			installCIATo3DSToolStripMenuItem.Text = strings.main_menu_install_cias_to_3ds;
			gamesDatabaseToolStripMenuItem.Text = strings.main_menu_games_database;
			optionsToolStripMenuItem.Text = strings.settings_form_title + "...";
			helpToolStripMenuItem.Text = strings.main_menu_help;
			lblSearch.Text = strings.library_lbl_search;
			lblLibraryTitle.Text = strings.library_lbl_title;
			aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem.Text = strings.main_menu_about_injector;
			btnDeleteProjects.Text = strings.library_btn_delete_project;
			btnGenerateCia.Text = strings.library_btn_generate_cia;
			btnInstallOn3DS.Text = strings.library_btn_install_on_3ds;
			btnOpenProjects.Text = strings.library_btn_open_project;
			btnExportProjects.Text = strings.library_btn_export_project;
			lblSelectAllLibrary.Text = strings.library_lbl_select_all;
			Thread thread = new Thread(reloadLibrary);
			thread.IsBackground = true;
			thread.Start();
			TabContextMenu.RenderMode = ToolStripRenderMode.System;
			PlatformCommonUtils.ApplicationSettings = new ApplicationSettings(applicationSettings);
			ToggleUI(activate: false);
			if (PlatformCommonUtils.ApplicationSettings.AutoUpdateDatabases)
			{
				Thread thread2 = new Thread(UpdateDatabases);
				thread2.IsBackground = true;
				thread2.Start();
			}
		}

		private void TxtSearchBox_TextChanged(object sender, EventArgs e)
		{
		}

		public string GetFreeName(frmBaseProject projectForm, string projectName)
		{
			bool flag = false;
			uint num = 0u;
			List<Form> list = new List<Form>();
			foreach (Form openProjectsForm in openProjectsForms)
			{
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmNESInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmFDSInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmSNESInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmGBInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmGBCInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmGBAInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
						continue;
					}
				}
				catch
				{
				}
				try
				{
					if (PlatformCommonUtils.GetProjectName(((frmGENInject)openProjectsForm).ProjectProperties) == projectName)
					{
						list.Add(openProjectsForm);
					}
				}
				catch
				{
				}
			}
			foreach (frmBaseProject item in list)
			{
				if (item.Equals(projectForm))
				{
					continue;
				}
				flag = true;
				if (item.Text.IndexOf(projectName) > 0)
				{
					flag = true;
					uint num2 = Convert.ToUInt32(item.Text.Substring(1, item.Text.IndexOf(")") - 1));
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			if (flag)
			{
				return "(" + ++num + ") " + projectName;
			}
			return projectName;
		}

		private void famicomNESInjectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmNESInject newMDIChild = new frmNESInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_NES);
		}

		private void famicomDiskSystemInjectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmFDSInject newMDIChild = new frmFDSInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_FDS);
		}

		private void superFamicomToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmSNESInject newMDIChild = new frmSNESInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_SNES);
		}

		private void gameBoyCIAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmGBInject newMDIChild = new frmGBInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_GB);
		}

		private void gameBoyColorCIAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmGBCInject newMDIChild = new frmGBCInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_GBC);
		}

		private void gameBoyAdvanceCIAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmGBAInject newMDIChild = new frmGBAInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_GBA);
		}

		private void megaDriveGenesisCIAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmGENInject newMDIChild = new frmGENInject();
			PrepareNewProject(newMDIChild, Platform.PLATFORM_GEN);
		}

		public void PrepareNewProject(frmBaseProject newMDIChild, Platform platform)
		{
			tabControl1.TabPages.Add(newMDIChild).MouseClick += TabClick;
			tabControl1.TabPages[0].Click += TabChange;
			newMDIChild.TextChanged += ProjectNameChanged;
			newMDIChild.GameOnLibrary = null;
			openProjectsForms.Add(newMDIChild);
			Text = constants.app_name + " - " + newMDIChild.Text;
			ToggleUI(activate: true);
			importBannerbinToolStripMenuItem.Enabled = false;
			importIconbinToolStripMenuItem.Enabled = false;
			exportBannerbinToolStripMenuItem.Enabled = false;
			exportIconbinToolStripMenuItem.Enabled = false;
			exportCIAToolStripMenuItem.Enabled = false;
			newMDIChild.ProjectProperties.Platform = platform;
			foreach (Control control3 in PlatformCommonUtils.MainForm.LibraryTableLayout.Controls)
			{
				if (!(control3 is ConsolePanel))
				{
					continue;
				}
				foreach (Control control4 in ((ConsolePanel)control3).GamesTableLayout.Controls)
				{
					if (control4 is GamePanel)
					{
						((GamePanel)control4).selected = false;
					}
				}
			}
		}

		internal void RefreshSaveAllMenuItem()
		{
			bool enabled = false;
			foreach (frmBaseProject openProjectsForm in openProjectsForms)
			{
				if (openProjectsForm.MadeChanges)
				{
					enabled = true;
					break;
				}
			}
			saveAllToolStripMenuItem.Enabled = enabled;
		}

		private void ProjectNameChanged(object sender, EventArgs e)
		{
			frmBaseProject frmBaseProject2 = (frmBaseProject)sender;
			if (((frmBaseProject)tabControl1.SelectedForm).Equals(frmBaseProject2))
			{
				Text = constants.app_name + " - " + frmBaseProject2.Text;
			}
		}

		private void TabChange(object sender, EventArgs e)
		{
			frmBaseProject frmBaseProject2 = (frmBaseProject)((MdiTabControl.TabPage)sender).Form;
			Text = constants.app_name + " - " + frmBaseProject2.Text;
			frmBaseProject2.RefreshParentMenus();
			saveToolStripMenuItem.Enabled = frmBaseProject2.MadeChanges;
		}

		public void CloseProject(frmBaseProject projectForm)
		{
			openProjectsForms.Remove(projectForm);
			if (openProjectsForms.Count == 0)
			{
				ToggleUI(activate: false);
				saveToolStripMenuItem.Enabled = false;
				saveAsToolStripMenuItem.Enabled = false;
				Text = constants.app_name;
			}
			RefreshSaveAllMenuItem();
		}

		private void TabClick(object sender, MouseEventArgs e)
		{
			frmBaseProject form = (frmBaseProject)((MdiTabControl.TabPage)sender).Form;
			if (e.Button == MouseButtons.Middle)
			{
				form.Close();
			}
			else if (e.Button == MouseButtons.Right)
			{
				TabContextMenuItems[0] = new ToolStripMenuItem(strings.main_menu_save);
				TabContextMenuItems[0].Enabled = form.MadeChanges;
				TabContextMenuItems[0].Image = Resources.menu_save_image;
				TabContextMenuItems[0].Click += delegate
				{
					form.RequestSave();
					TabContextMenuItems[0].Dispose();
				};
				TabContextMenuItems[1] = new ToolStripMenuItem(strings.main_menu_load_rom);
				TabContextMenuItems[1].Image = Resources.menu_load_rom_image;
				TabContextMenuItems[1].Click += delegate
				{
					TryLoadROM(form);
					TabContextMenuItems[1].Dispose();
				};
				TabContextMenuItems[2] = new ToolStripMenuItem(strings.main_menu_export_cia);
				TabContextMenuItems[2].Enabled = form.CanExportCIA();
				TabContextMenuItems[2].Image = Resources.menu_export_cia_image;
				TabContextMenuItems[2].Click += delegate
				{
					form.RequestExportCIA();
					TabContextMenuItems[2].Dispose();
				};
				TabContextMenuItems[3] = new ToolStripMenuItem(strings.main_menu_close);
				TabContextMenuItems[3].Click += delegate
				{
					form.Close();
					TabContextMenuItems[3].Dispose();
				};
				TabContextMenu.Items.Clear();
				TabContextMenu.Items.Add(TabContextMenuItems[0]);
				TabContextMenu.Items.Add(new ToolStripSeparator());
				TabContextMenu.Items.Add(TabContextMenuItems[1]);
				TabContextMenu.Items.Add(TabContextMenuItems[2]);
				TabContextMenu.Items.Add(new ToolStripSeparator());
				TabContextMenu.Items.Add(TabContextMenuItems[3]);
				TabContextMenu.Show(this, PointToClient(Cursor.Position));
			}
		}

		private void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new frmAbout().ShowDialog();
		}

		public int TryOpenProject(Game projectFile)
		{
			if (Path.GetExtension(projectFile.UIPFile).ToLower() == ".uip")
			{
				try
				{
					ResourceReader resourceReader = new ResourceReader(projectFile.UIPFile);
					resourceReader.GetResourceData("Platform", out var resourceType, out var resourceData);
					Platform platform = Utils.FromByteArray<Platform>(resourceData);
					frmBaseProject frmBaseProject2 = null;
					switch (platform)
					{
					case Platform.PLATFORM_NES:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<NESProjectProperties>(resourceData);
						frmBaseProject2 = new frmNESInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmNESInject)frmBaseProject2).ProjectProperties = new NESProjectProperties((frmNESInject)frmBaseProject2, (NESProjectProperties)projectProperties);
						((frmNESInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_FDS:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<FDSProjectProperties>(resourceData);
						frmBaseProject2 = new frmFDSInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmFDSInject)frmBaseProject2).ProjectProperties = new FDSProjectProperties((frmFDSInject)frmBaseProject2, (FDSProjectProperties)projectProperties);
						((frmFDSInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_SNES:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<SNESProjectProperties>(resourceData);
						frmBaseProject2 = new frmSNESInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmSNESInject)frmBaseProject2).ProjectProperties = new SNESProjectProperties((frmSNESInject)frmBaseProject2, (SNESProjectProperties)projectProperties);
						((frmSNESInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_GB:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<GBProjectProperties>(resourceData);
						frmBaseProject2 = new frmGBInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmGBInject)frmBaseProject2).ProjectProperties = new GBProjectProperties((frmGBInject)frmBaseProject2, (GBProjectProperties)projectProperties);
						((frmGBInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_GBC:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<GBCProjectProperties>(resourceData);
						frmBaseProject2 = new frmGBCInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmGBCInject)frmBaseProject2).ProjectProperties = new GBCProjectProperties((frmGBCInject)frmBaseProject2, (GBCProjectProperties)projectProperties);
						((frmGBCInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_GBA:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<GBAProjectProperties>(resourceData);
						frmBaseProject2 = new frmGBAInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmGBAInject)frmBaseProject2).ProjectProperties = new GBAProjectProperties((frmGBAInject)frmBaseProject2, (GBAProjectProperties)projectProperties);
						((frmGBAInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					case Platform.PLATFORM_GEN:
					{
						resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
						ProjectProperties projectProperties = Utils.FromByteArray<GENProjectProperties>(resourceData);
						frmBaseProject2 = new frmGENInject();
						frmBaseProject2.ProjectProperties.Platform = platform;
						frmBaseProject2.GameOnLibrary = projectFile;
						((frmGENInject)frmBaseProject2).ProjectProperties = new GENProjectProperties((frmGENInject)frmBaseProject2, (GENProjectProperties)projectProperties);
						((frmGENInject)frmBaseProject2).RefreshParentMenus();
						frmBaseProject2.TextChanged += ProjectNameChanged;
						break;
					}
					default:
						throw new Exception("Not implemented.");
					}
					tabControl1.TabPages.Add(frmBaseProject2).MouseClick += TabClick;
					tabControl1.TabPages[0].Click += TabChange;
					openProjectsForms.Add(frmBaseProject2);
					Text = constants.app_name + " - " + frmBaseProject2.Text;
					resourceReader.Close();
					ToggleUI(activate: true);
					return 1;
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					return -1;
				}
			}
			return -1;
		}

		private void closeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().Close();
		}

		private void ToggleUI(bool activate)
		{
			closeToolStripMenuItem.Enabled = activate;
			closeAllToolStripMenuItem.Enabled = activate;
			rOMToolStripMenuItem.Enabled = activate;
			tabControl1.Visible = activate;
			panelHomePage.Visible = !activate;
			base.MaximizeBox = !activate;
			base.FormBorderStyle = (activate ? FormBorderStyle.FixedSingle : FormBorderStyle.Sizable);
			importToolstripButton.Enabled = !activate;
			if (activate)
			{
				base.WindowState = FormWindowState.Normal;
				base.ClientSize = new Size(1024, 680);
			}
		}

		public frmBaseProject GetCurrentTabForm()
		{
			return (frmBaseProject)tabControl1.TabPages.SelectedTab().Form;
		}

		private void loadROMToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmBaseProject currentTabForm = GetCurrentTabForm();
			TryLoadROM(currentTabForm);
		}

		private int TryLoadROM(frmBaseProject form)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			int num = -1;
			switch (form.ProjectProperties.Platform)
			{
			case Platform.PLATFORM_NES:
				openFileDialog.Filter = strings.dialog_filter_nes;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMNES;
				}
				break;
			case Platform.PLATFORM_FDS:
				openFileDialog.Filter = strings.dialog_filter_fds;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMFDS))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMFDS;
				}
				break;
			case Platform.PLATFORM_SNES:
				openFileDialog.Filter = strings.dialog_filter_snes;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMSNES))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMSNES;
				}
				break;
			case Platform.PLATFORM_GB:
				openFileDialog.Filter = strings.dialog_filter_gb;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGB))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGB;
				}
				break;
			case Platform.PLATFORM_GBC:
				openFileDialog.Filter = strings.dialog_filter_gbc;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBC))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBC;
				}
				break;
			case Platform.PLATFORM_GBA:
				openFileDialog.Filter = strings.dialog_filter_gba;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBA))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBA;
				}
				break;
			case Platform.PLATFORM_GEN:
				openFileDialog.Filter = strings.dialog_filter_gen;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGEN))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGEN;
				}
				break;
			default:
				throw new Exception("Not implemented.");
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = openFileDialog.FileName;
				num = form.LoadROM(fileName);
				if (num == 1)
				{
					switch (form.ProjectProperties.Platform)
					{
					case Platform.PLATFORM_NES:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMNES = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_FDS:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMFDS = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_SNES:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMSNES = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_GB:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGB = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_GBC:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBC = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_GBA:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGBA = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					case Platform.PLATFORM_GEN:
						PlatformCommonUtils.ApplicationSettings.LastPathLoadROMGEN = Path.GetDirectoryName(openFileDialog.FileName);
						break;
					default:
						throw new Exception("Not implemented.");
					}
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
			return num;
		}

		private void importIconbinToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().TryImportIconBinary();
		}

		private void importBannerbinToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().TryImportBannerBinary();
		}

		private void exportIconbinToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().ExportIconBinary();
		}

		private void exportBannerbinToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().ExportBannerBinary();
		}

		private void exportCIAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().RequestExportCIA();
		}

		private void saveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			GetCurrentTabForm().RequestSave();
		}

		private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CloseAllProjects();
		}

		private bool CloseAllProjects()
		{
			bool result = true;
			foreach (frmBaseProject item in new List<Form>(openProjectsForms))
			{
				item.Close();
				if (!item.IsDisposed)
				{
					result = false;
				}
			}
			return result;
		}

		private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			List<CultureInfo> appLanguages = GetAppLanguages();
			frmSettings frmSettings2 = new frmSettings(PlatformCommonUtils.ApplicationSettings, appLanguages);
			if (frmSettings2.ShowDialog(this) == DialogResult.OK)
			{
				PlatformCommonUtils.ApplicationSettings = new ApplicationSettings(frmSettings2.FinalApplicationSettings);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				if (openProjectsForms.Count > 0)
				{
					GetCurrentTabForm().RefreshParentMenus();
				}
				if (frmSettings2.NeedRestart && NsuiMessageBox.Show(strings.prompt_language_changed_restart_app, constants.app_name, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes && CloseAllProjects())
				{
					Application.Restart();
				}
			}
			frmSettings2.Dispose();
		}

		private List<CultureInfo> GetAppLanguages()
		{
			List<CultureInfo> list = new List<CultureInfo>();
			ResourceManager resourceManager = new ResourceManager(typeof(strings));
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
			foreach (CultureInfo cultureInfo in cultures)
			{
				try
				{
					if (resourceManager.GetResourceSet(cultureInfo, createIfNotExists: true, tryParents: false) != null)
					{
						if (cultureInfo.Name == "")
						{
							list.Add(new CultureInfo("en"));
						}
						else
						{
							list.Add(cultureInfo);
						}
					}
				}
				catch
				{
				}
			}
			return list;
		}

		private void frmMain_DragDrop(object sender, DragEventArgs e)
		{
			string[] obj = (string[])e.Data.GetData(DataFormats.FileDrop);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			string[] array = obj;
			foreach (string text in array)
			{
				string text2 = Path.GetExtension(text).ToLower();
				if (!(text2 == ".cia"))
				{
					if (text2 == ".uip")
					{
						list2.Add(text);
					}
					else
					{
						list3.Add(text);
					}
				}
				else
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				PlatformCommonUtils.TryToPushCIAToConsole(list.ToArray(), PlatformCommonUtils.ApplicationSettings.IP3DS, checkFiles: true);
			}
			foreach (string item in list2)
			{
				OpenProjectFile(item);
			}
			foreach (string item2 in list3)
			{
				OpenAnyFile(item2);
			}
		}

		// ===== NSUI-exp: Abrir / Ctrl+O con autodeteccion de plataforma =====
		private static Platform? DetectPlatformFromExtension(string path)
		{
			switch (Path.GetExtension(path).ToLowerInvariant())
			{
			case ".nes": case ".unf": case ".unif": return Platform.PLATFORM_NES;
			case ".fds": return Platform.PLATFORM_FDS;
			case ".sfc": case ".smc": return Platform.PLATFORM_SNES;
			case ".gb": return Platform.PLATFORM_GB;
			case ".gbc": return Platform.PLATFORM_GBC;
			case ".gba": return Platform.PLATFORM_GBA;
			case ".md": case ".gen": case ".smd": case ".bin": case ".rom": return Platform.PLATFORM_GEN;
			default: return null;
			}
		}

		private bool CreateProjectForPlatform(Platform platform)
		{
			switch (platform)
			{
			case Platform.PLATFORM_NES: famicomNESInjectToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_FDS: famicomDiskSystemInjectToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_SNES: superFamicomToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_GB: gameBoyCIAToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_GBC: gameBoyColorCIAToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_GBA: gameBoyAdvanceCIAToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			case Platform.PLATFORM_GEN: megaDriveGenesisCIAToolStripMenuItem_Click(this, EventArgs.Empty); return true;
			default: return false;
			}
		}

		private void OpenProjectFile(string uipPath)
		{
			Game game = LibraryHelper.loadUIPFile(uipPath, out _);
			if (game == null)
			{
				NsuiMessageBox.Show("No se pudo leer el proyecto:" + Environment.NewLine + uipPath, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			foreach (New_Super_Ultimate_Injector_for_3DS.Library.Console console in LibraryHelper.datafile.Consoles)
			{
				foreach (Game existing in console.Games)
				{
					if (existing.TitleID == game.TitleID)
					{
						NsuiMessageBox.Show("Ese proyecto (Title ID " + game.TitleID + ") ya esta en la Biblioteca. Se abrira la version de la Biblioteca.", constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Information);
						TryOpenProject(existing);
						return;
					}
				}
			}
			Game added = LibraryHelper.addProject(uipPath);
			reloadLibrary();
			if (added != null)
			{
				TryOpenProject(added);
			}
		}

		public void OpenAnyFile(string path)
		{
			string ext = Path.GetExtension(path).ToLowerInvariant();
			if (ext == ".uip")
			{
				OpenProjectFile(path);
				return;
			}
			if (ext == ".cia")
			{
				PlatformCommonUtils.TryToPushCIAToConsole(new string[1] { path }, PlatformCommonUtils.ApplicationSettings.IP3DS, checkFiles: true);
				return;
			}
			Platform? platform = DetectPlatformFromExtension(path);
			if (platform.HasValue && CreateProjectForPlatform(platform.Value))
			{
				GetCurrentTabForm().LoadROM(path);
			}
			else if (openProjectsForms.Count > 0)
			{
				GetCurrentTabForm().LoadROM(path);
			}
			else
			{
				NsuiMessageBox.Show("No se reconoce el tipo de archivo:" + Environment.NewLine + path, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void openToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenFileDialog dlg = new OpenFileDialog();
			dlg.Multiselect = true;
			dlg.Filter = "Todos los compatibles|*.nes;*.unf;*.unif;*.fds;*.sfc;*.smc;*.gb;*.gbc;*.gba;*.md;*.gen;*.smd;*.bin;*.rom;*.uip"
				+ "|Proyectos NSUI (*.uip)|*.uip|NES (*.nes)|*.nes;*.unf;*.unif|Famicom Disk System (*.fds)|*.fds|SNES (*.sfc, *.smc)|*.sfc;*.smc"
				+ "|Game Boy (*.gb)|*.gb|Game Boy Color (*.gbc)|*.gbc|Game Boy Advance (*.gba)|*.gba|Mega Drive / Genesis|*.md;*.gen;*.smd;*.bin;*.rom|Todos los archivos|*.*";
			if (dlg.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			foreach (string fileName in dlg.FileNames)
			{
				OpenAnyFile(fileName);
			}
		}

		private void frmMain_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.All;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}

		private void importToolstripButton_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_project;
			openFileDialog.Multiselect = true;
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			List<Tuple<Game, Game>> list = new List<Tuple<Game, Game>>();
			string[] fileNames = openFileDialog.FileNames;
			foreach (string uIPFile in fileNames)
			{
				Bitmap projectIcon;
				Game game = LibraryHelper.loadUIPFile(uIPFile, out projectIcon);
				game.UIPFile = uIPFile;
				game.IconFile = "";
				bool flag = false;
				foreach (New_Super_Ultimate_Injector_for_3DS.Library.Console console in LibraryHelper.datafile.Consoles)
				{
					foreach (Game game2 in console.Games)
					{
						if (game.TitleID == game2.TitleID)
						{
							list.Add(new Tuple<Game, Game>(game, game2));
							flag = true;
						}
						if (flag)
						{
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					LibraryHelper.addProject(uIPFile);
				}
			}
			reloadLibrary();
			if (list.Count <= 0)
			{
				return;
			}
			string text = "Warning! The following files could not be added due to a conflict (repeated Title IDs):" + Environment.NewLine;
			int num = 1;
			foreach (Tuple<Game, Game> item in list)
			{
				text = text + "----------" + Environment.NewLine;
				text = text + "Conflict #" + num + ":" + Environment.NewLine;
				text = text + "File: " + item.Item1.UIPFile + Environment.NewLine;
				text = text + "Project name: " + item.Item1.Name + Environment.NewLine;
				text = string.Concat(text, "Game platform: ", item.Item1.Platform, Environment.NewLine);
				text = text + "Title ID: " + item.Item1.TitleID + Environment.NewLine;
				text = text + "This file has a conflict with the following game in Library: " + Environment.NewLine;
				text = text + "Project name: " + item.Item2.Name + Environment.NewLine;
				text = string.Concat(text, "Game platform: ", item.Item2.Platform, Environment.NewLine);
				text = text + "Title ID: " + item.Item2.TitleID + Environment.NewLine;
				num++;
			}
			NsuiMessageBox.Show(text, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		public void reloadLibrary()
		{
			LibraryTableLayout.Controls.Clear();
			foreach (RowStyle item in (IEnumerable)LibraryTableLayout.RowStyles)
			{
				item.Height = 70f;
			}
			LibraryTableLayout.RowCount = 0;
			new LibraryGui().drawGui();
		}

		private void installCIATo3DSToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_cia;
			openFileDialog.Multiselect = true;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathPushCIA))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathPushCIA;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				PlatformCommonUtils.TryToPushCIAToConsole(openFileDialog.FileNames, PlatformCommonUtils.ApplicationSettings.IP3DS, checkFiles: true);
				PlatformCommonUtils.ApplicationSettings.LastPathPushCIA = Path.GetDirectoryName(openFileDialog.FileNames[0]);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
			}
		}

		private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (CloseAllProjects())
			{
				Utils.DeleteAllTempFolders();
				Application.Exit();
			}
			else
			{
				e.Cancel = true;
			}
		}

		private void btnOpenProjects_Click(object sender, EventArgs e)
		{
			foreach (Game selectedGame in SelectedGames)
			{
				PlatformCommonUtils.MainForm.TryOpenProject(selectedGame);
			}
			foreach (Control control3 in PlatformCommonUtils.MainForm.LibraryTableLayout.Controls)
			{
				if (!(control3 is ConsolePanel))
				{
					continue;
				}
				foreach (Control control4 in ((ConsolePanel)control3).GamesTableLayout.Controls)
				{
					if (control4 is GamePanel)
					{
						((GamePanel)control4).selected = false;
					}
				}
			}
		}

		private void btnDeleteProjects_Click(object sender, EventArgs e)
		{
			if (NsuiMessageBox.Show("Do you want to remove these projects from your library?", "Remove from library", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
			{
				return;
			}
			foreach (Game selectedGame in SelectedGames)
			{
				LibraryHelper.removeProject(selectedGame);
			}
			if (NsuiMessageBox.Show("Do you also want to remove the projects from your computer?", "Remove projects", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
			{
				foreach (Game selectedGame2 in SelectedGames)
				{
					File.Delete(selectedGame2.UIPFile);
					if (File.Exists(selectedGame2.IconFile))
					{
						File.Delete(selectedGame2.IconFile);
					}
				}
			}
			PlatformCommonUtils.MainForm.reloadLibrary();
		}

		private void btnExportProject_Click(object sender, EventArgs e)
		{
			if (SelectedGames.Count > 1)
			{
				FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportProjects))
				{
					folderBrowserDialog.SelectedPath = PlatformCommonUtils.ApplicationSettings.LastPathExportProjects;
				}
				if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				try
				{
					foreach (Game selectedGame in SelectedGames)
					{
						File.Copy(selectedGame.UIPFile, folderBrowserDialog.SelectedPath + "\\" + Path.GetFileName(selectedGame.UIPFile));
					}
				}
				catch (Exception ex)
				{
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				PlatformCommonUtils.ApplicationSettings.LastPathExportProjects = Path.GetDirectoryName(folderBrowserDialog.SelectedPath);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
			}
			else
			{
				if (SelectedGames.Count != 1)
				{
					return;
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = strings.dialog_filter_project;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportProjects))
				{
					saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportProjects;
				}
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						File.Copy(SelectedGames[0].UIPFile, saveFileDialog.FileName);
					}
					catch (Exception ex2)
					{
						NsuiMessageBox.Show(ex2.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
					PlatformCommonUtils.ApplicationSettings.LastPathExportProjects = Path.GetDirectoryName(saveFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
		}

		private void btnGenerateCia_Click(object sender, EventArgs e)
		{
			List<Tuple<Game, PlatformCommonUtils.ExportCIAResult>> list = new List<Tuple<Game, PlatformCommonUtils.ExportCIAResult>>();
			if (SelectedGames.Count > 1)
			{
				FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary))
				{
					folderBrowserDialog.SelectedPath = PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary;
				}
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						foreach (Game selectedGame in SelectedGames)
						{
							PlatformCommonUtils.ExportCIAResult exportCIAResult = PlatformCommonUtils.SaveCIAFromProject(selectedGame, folderBrowserDialog.SelectedPath + "\\" + Path.GetFileNameWithoutExtension(selectedGame.UIPFile) + ".cia");
							if (exportCIAResult != 0)
							{
								list.Add(new Tuple<Game, PlatformCommonUtils.ExportCIAResult>(selectedGame, exportCIAResult));
							}
						}
					}
					catch (Exception ex)
					{
						NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
					PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary = Path.GetDirectoryName(folderBrowserDialog.SelectedPath);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
			else if (SelectedGames.Count == 1)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = strings.dialog_filter_cia;
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary))
				{
					saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary;
				}
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						PlatformCommonUtils.ExportCIAResult exportCIAResult2 = PlatformCommonUtils.SaveCIAFromProject(SelectedGames[0], saveFileDialog.FileName);
						if (exportCIAResult2 != 0)
						{
							list.Add(new Tuple<Game, PlatformCommonUtils.ExportCIAResult>(SelectedGames[0], exportCIAResult2));
						}
					}
					catch (Exception ex2)
					{
						NsuiMessageBox.Show(ex2.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
					PlatformCommonUtils.ApplicationSettings.LastPathExportCIAsFromLibrary = Path.GetDirectoryName(saveFileDialog.FileName);
					PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			string text = "Warning! Unable to create a CIA file of the following games:" + Environment.NewLine;
			foreach (Tuple<Game, PlatformCommonUtils.ExportCIAResult> item in list)
			{
				text = text + "----------" + Environment.NewLine;
				text = text + "Project name: " + item.Item1.Name + Environment.NewLine;
				text = text + "Reason: " + item.Item2;
			}
			NsuiMessageBox.Show(text, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		private void btnInstallOn3DS_Click(object sender, EventArgs e)
		{
			string text = Utils.PrepareAndGetTempFolder();
			List<string> list = new List<string>();
			List<Tuple<Game, PlatformCommonUtils.ExportCIAResult>> list2 = new List<Tuple<Game, PlatformCommonUtils.ExportCIAResult>>();
			try
			{
				foreach (Game selectedGame in SelectedGames)
				{
					PlatformCommonUtils.ExportCIAResult exportCIAResult = PlatformCommonUtils.SaveCIAFromProject(selectedGame, text + "\\" + Path.GetFileNameWithoutExtension(selectedGame.UIPFile) + ".cia");
					if (exportCIAResult == PlatformCommonUtils.ExportCIAResult.RESULT_OK)
					{
						list.Add(text + "\\" + Path.GetFileNameWithoutExtension(selectedGame.UIPFile) + ".cia");
					}
					else
					{
						list2.Add(new Tuple<Game, PlatformCommonUtils.ExportCIAResult>(selectedGame, exportCIAResult));
					}
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (list2.Count > 0)
			{
				string text2 = "Warning! Unable to create a CIA file of the following games:" + Environment.NewLine;
				foreach (Tuple<Game, PlatformCommonUtils.ExportCIAResult> item in list2)
				{
					text2 = text2 + "----------" + Environment.NewLine;
					text2 = text2 + "Project name: " + item.Item1.Name + Environment.NewLine;
					text2 = text2 + "Reason: " + item.Item2;
				}
				NsuiMessageBox.Show(text2, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			if (list.Count > 0)
			{
				PlatformCommonUtils.TryToPushCIAToConsole(list.ToArray(), PlatformCommonUtils.ApplicationSettings.IP3DS);
			}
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
		}

		private void lblSelectAllLibrary_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			foreach (Control control3 in LibraryTableLayout.Controls)
			{
				if (!(control3 is ConsolePanel))
				{
					continue;
				}
				foreach (Control control4 in ((ConsolePanel)control3).GamesTableLayout.Controls)
				{
					if (control4 is GamePanel)
					{
						((GamePanel)control4).selected = true;
					}
				}
			}
		}

		public static void UpdateDatabases()
		{
			string text = Utils.PrepareAndGetTempFolder();
			WebClient webClient = new WebClient();
			try
			{
				string text2 = Path.GetDirectoryName(Application.ExecutablePath) + "\\databases";
				List<Tuple<string, string, string>> obj = new List<Tuple<string, string, string>>
				{
					new Tuple<string, string, string>("db_tid_3ds.xml", "http://3dsdb.com/xml.php", null),
					new Tuple<string, string, string>("db_homebrew_3ds.xml", "http://3ds.titledb.com/v0", null)
				};
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				foreach (Tuple<string, string, string> item in obj)
				{
					if (item.Item3 == null)
					{
						webClient.DownloadFile(new Uri(item.Item2), text + "\\" + item.Item1);
						webClient.Dispose();
					}
					else
					{
						Utils.DownloadFromPOSTRequest(item.Item2, item.Item3, text + "\\" + item.Item1);
						ZipFile zipFile = new ZipFile(text + "\\" + item.Item1);
						foreach (ZipEntry entry in zipFile.Entries)
						{
							if (Path.GetExtension(entry.FileName).ToLower() == ".dat")
							{
								entry.Extract(text);
								File.Move(text + "\\" + entry.FileName, text + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml");
								break;
							}
						}
						zipFile.Dispose();
						File.Delete(text + "\\" + item.Item1);
					}
					if (File.Exists(text + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml"))
					{
						PlatformCommonUtils.DatabaseFilesSemaphore.WaitOne();
						if (File.Exists(text2 + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml"))
						{
							File.Delete(text2 + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml");
						}
						File.Move(text + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml", text2 + "\\" + Path.GetFileNameWithoutExtension(item.Item1) + ".xml");
						PlatformCommonUtils.DatabaseFilesSemaphore.Release();
					}
				}
			}
			catch (Exception)
			{
				webClient.Dispose();
			}
			webClient.Dispose();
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
		}

		private void cIAEditorToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (EditCIAForm == null)
			{
				EditCIAForm = new frmEditCIA();
				EditCIAForm.Show();
			}
			else
			{
				EditCIAForm.Focus();
				SystemSounds.Beep.Play();
			}
		}

		private void gamesDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (GamesDatabaseForm == null)
			{
				GamesDatabaseForm = new frmDatabaseSearch(Platform.PLATFORM_NES, frmDatabaseSearch.DatabaseSearchMode.MODE_STANDALONE);
				GamesDatabaseForm.Show();
			}
			else
			{
				GamesDatabaseForm.Focus();
				SystemSounds.Beep.Play();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmMain));
			this.mnuMainMenu = new System.Windows.Forms.MenuStrip();
			this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.famicomNESInjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.superFamicomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.gameBoyCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.gameBoyColorCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.gameBoyAdvanceCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
			this.megaDriveGenesisCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.gameGearCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
			this.pCEngineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
			this.webPageCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.videoCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripSeparator();
			this.famicomDiskSystemInjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.importToolstripButton = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripSeparator();
			this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.closeAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
			this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.saveAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.rOMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.loadROMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
			this.importIconbinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.importBannerbinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripSeparator();
			this.exportIconbinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.exportBannerbinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripSeparator();
			this.exportCIAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.cIAEditorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.installCIATo3DSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.gamesDatabaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
			this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.tabControl1 = new MdiTabControl.TabControl();
			this.panelHomePage = new System.Windows.Forms.Panel();
			this.LibraryTableLayout = new System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblSelectAllLibrary = new System.Windows.Forms.LinkLabel();
			this.btnExportProjects = new System.Windows.Forms.Button();
			this.btnInstallOn3DS = new System.Windows.Forms.Button();
			this.btnGenerateCia = new System.Windows.Forms.Button();
			this.btnDeleteProjects = new System.Windows.Forms.Button();
			this.btnOpenProjects = new System.Windows.Forms.Button();
			this.txtSearchBox = new System.Windows.Forms.TextBox();
			this.lblSearch = new System.Windows.Forms.Label();
			this.lblLibraryTitle = new System.Windows.Forms.Label();
			this.mnuMainMenu.SuspendLayout();
			this.panelHomePage.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.mnuMainMenu.AllowDrop = true;
			this.mnuMainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.fileToolStripMenuItem, this.rOMToolStripMenuItem, this.toolsToolStripMenuItem, this.helpToolStripMenuItem });
			resources.ApplyResources(this.mnuMainMenu, "mnuMainMenu");
			this.mnuMainMenu.Name = "mnuMainMenu";
			this.mnuMainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[12]
			{
				this.newToolStripMenuItem, this.openToolStripMenuItem, this.importToolstripButton, this.toolStripMenuItem7, this.closeToolStripMenuItem, this.closeAllToolStripMenuItem, this.toolStripMenuItem5, this.saveToolStripMenuItem, this.saveAsToolStripMenuItem, this.saveAllToolStripMenuItem,
				this.toolStripSeparator1, this.exitToolStripMenuItem
			});
			this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			resources.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
			this.newToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[15]
			{
				this.famicomNESInjectToolStripMenuItem, this.superFamicomToolStripMenuItem, this.gameBoyCIAToolStripMenuItem, this.gameBoyColorCIAToolStripMenuItem, this.gameBoyAdvanceCIAToolStripMenuItem, this.toolStripMenuItem1, this.megaDriveGenesisCIAToolStripMenuItem, this.gameGearCIAToolStripMenuItem, this.toolStripMenuItem2, this.pCEngineToolStripMenuItem,
				this.toolStripMenuItem3, this.webPageCIAToolStripMenuItem, this.videoCIAToolStripMenuItem, this.toolStripMenuItem8, this.famicomDiskSystemInjectToolStripMenuItem
			});
			this.newToolStripMenuItem.Name = "newToolStripMenuItem";
			resources.ApplyResources(this.newToolStripMenuItem, "newToolStripMenuItem");
			this.famicomNESInjectToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_nes_image;
			this.famicomNESInjectToolStripMenuItem.Name = "famicomNESInjectToolStripMenuItem";
			resources.ApplyResources(this.famicomNESInjectToolStripMenuItem, "famicomNESInjectToolStripMenuItem");
			this.famicomNESInjectToolStripMenuItem.Click += new System.EventHandler(famicomNESInjectToolStripMenuItem_Click);
			this.superFamicomToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_snes_image;
			this.superFamicomToolStripMenuItem.Name = "superFamicomToolStripMenuItem";
			resources.ApplyResources(this.superFamicomToolStripMenuItem, "superFamicomToolStripMenuItem");
			this.superFamicomToolStripMenuItem.Click += new System.EventHandler(superFamicomToolStripMenuItem_Click);
			this.gameBoyCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_game_boy_image;
			this.gameBoyCIAToolStripMenuItem.Name = "gameBoyCIAToolStripMenuItem";
			resources.ApplyResources(this.gameBoyCIAToolStripMenuItem, "gameBoyCIAToolStripMenuItem");
			this.gameBoyCIAToolStripMenuItem.Click += new System.EventHandler(gameBoyCIAToolStripMenuItem_Click);
			this.gameBoyColorCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_game_boy_color_image;
			this.gameBoyColorCIAToolStripMenuItem.Name = "gameBoyColorCIAToolStripMenuItem";
			resources.ApplyResources(this.gameBoyColorCIAToolStripMenuItem, "gameBoyColorCIAToolStripMenuItem");
			this.gameBoyColorCIAToolStripMenuItem.Click += new System.EventHandler(gameBoyColorCIAToolStripMenuItem_Click);
			this.gameBoyAdvanceCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_game_boy_advance_image;
			this.gameBoyAdvanceCIAToolStripMenuItem.Name = "gameBoyAdvanceCIAToolStripMenuItem";
			resources.ApplyResources(this.gameBoyAdvanceCIAToolStripMenuItem, "gameBoyAdvanceCIAToolStripMenuItem");
			this.gameBoyAdvanceCIAToolStripMenuItem.Click += new System.EventHandler(gameBoyAdvanceCIAToolStripMenuItem_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			resources.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
			this.megaDriveGenesisCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_sega_genesis_image;
			this.megaDriveGenesisCIAToolStripMenuItem.Name = "megaDriveGenesisCIAToolStripMenuItem";
			resources.ApplyResources(this.megaDriveGenesisCIAToolStripMenuItem, "megaDriveGenesisCIAToolStripMenuItem");
			this.megaDriveGenesisCIAToolStripMenuItem.Click += new System.EventHandler(megaDriveGenesisCIAToolStripMenuItem_Click);
			resources.ApplyResources(this.gameGearCIAToolStripMenuItem, "gameGearCIAToolStripMenuItem");
			this.gameGearCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_sega_game_gear_image;
			this.gameGearCIAToolStripMenuItem.Name = "gameGearCIAToolStripMenuItem";
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			resources.ApplyResources(this.toolStripMenuItem2, "toolStripMenuItem2");
			resources.ApplyResources(this.pCEngineToolStripMenuItem, "pCEngineToolStripMenuItem");
			this.pCEngineToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nec_turbografx_16_image;
			this.pCEngineToolStripMenuItem.Name = "pCEngineToolStripMenuItem";
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			resources.ApplyResources(this.toolStripMenuItem3, "toolStripMenuItem3");
			resources.ApplyResources(this.webPageCIAToolStripMenuItem, "webPageCIAToolStripMenuItem");
			this.webPageCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_web_image;
			this.webPageCIAToolStripMenuItem.Name = "webPageCIAToolStripMenuItem";
			resources.ApplyResources(this.videoCIAToolStripMenuItem, "videoCIAToolStripMenuItem");
			this.videoCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_video_image;
			this.videoCIAToolStripMenuItem.Name = "videoCIAToolStripMenuItem";
			this.toolStripMenuItem8.Name = "toolStripMenuItem8";
			resources.ApplyResources(this.toolStripMenuItem8, "toolStripMenuItem8");
			this.famicomDiskSystemInjectToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_nintendo_fds_image;
			this.famicomDiskSystemInjectToolStripMenuItem.Name = "famicomDiskSystemInjectToolStripMenuItem";
			resources.ApplyResources(this.famicomDiskSystemInjectToolStripMenuItem, "famicomDiskSystemInjectToolStripMenuItem");
			this.famicomDiskSystemInjectToolStripMenuItem.Click += new System.EventHandler(famicomDiskSystemInjectToolStripMenuItem_Click);
			this.openToolStripMenuItem.Name = "openToolStripMenuItem";
			this.openToolStripMenuItem.Click += new System.EventHandler(openToolStripMenuItem_Click);
			resources.ApplyResources(this.openToolStripMenuItem, "openToolStripMenuItem");
			this.importToolstripButton.Name = "importToolstripButton";
			resources.ApplyResources(this.importToolstripButton, "importToolstripButton");
			this.importToolstripButton.Click += new System.EventHandler(importToolstripButton_Click);
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			resources.ApplyResources(this.toolStripMenuItem7, "toolStripMenuItem7");
			resources.ApplyResources(this.closeToolStripMenuItem, "closeToolStripMenuItem");
			this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
			this.closeToolStripMenuItem.Click += new System.EventHandler(closeToolStripMenuItem_Click);
			resources.ApplyResources(this.closeAllToolStripMenuItem, "closeAllToolStripMenuItem");
			this.closeAllToolStripMenuItem.Name = "closeAllToolStripMenuItem";
			this.closeAllToolStripMenuItem.Click += new System.EventHandler(closeAllToolStripMenuItem_Click);
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			resources.ApplyResources(this.toolStripMenuItem5, "toolStripMenuItem5");
			resources.ApplyResources(this.saveToolStripMenuItem, "saveToolStripMenuItem");
			this.saveToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_save_image;
			this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			this.saveToolStripMenuItem.Click += new System.EventHandler(saveToolStripMenuItem_Click);
			resources.ApplyResources(this.saveAsToolStripMenuItem, "saveAsToolStripMenuItem");
			this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
			resources.ApplyResources(this.saveAllToolStripMenuItem, "saveAllToolStripMenuItem");
			this.saveAllToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_save_all_image;
			this.saveAllToolStripMenuItem.Name = "saveAllToolStripMenuItem";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			resources.ApplyResources(this.exitToolStripMenuItem, "exitToolStripMenuItem");
			this.exitToolStripMenuItem.Click += new System.EventHandler(exitToolStripMenuItem_Click);
			this.rOMToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.loadROMToolStripMenuItem, this.toolStripMenuItem4, this.importIconbinToolStripMenuItem, this.importBannerbinToolStripMenuItem, this.toolStripMenuItem9, this.exportIconbinToolStripMenuItem, this.exportBannerbinToolStripMenuItem, this.toolStripMenuItem10, this.exportCIAToolStripMenuItem });
			resources.ApplyResources(this.rOMToolStripMenuItem, "rOMToolStripMenuItem");
			this.rOMToolStripMenuItem.Name = "rOMToolStripMenuItem";
			this.loadROMToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_load_rom_image;
			this.loadROMToolStripMenuItem.Name = "loadROMToolStripMenuItem";
			resources.ApplyResources(this.loadROMToolStripMenuItem, "loadROMToolStripMenuItem");
			this.loadROMToolStripMenuItem.Click += new System.EventHandler(loadROMToolStripMenuItem_Click);
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			resources.ApplyResources(this.toolStripMenuItem4, "toolStripMenuItem4");
			this.importIconbinToolStripMenuItem.Name = "importIconbinToolStripMenuItem";
			resources.ApplyResources(this.importIconbinToolStripMenuItem, "importIconbinToolStripMenuItem");
			this.importIconbinToolStripMenuItem.Click += new System.EventHandler(importIconbinToolStripMenuItem_Click);
			this.importBannerbinToolStripMenuItem.Name = "importBannerbinToolStripMenuItem";
			resources.ApplyResources(this.importBannerbinToolStripMenuItem, "importBannerbinToolStripMenuItem");
			this.importBannerbinToolStripMenuItem.Click += new System.EventHandler(importBannerbinToolStripMenuItem_Click);
			this.toolStripMenuItem9.Name = "toolStripMenuItem9";
			resources.ApplyResources(this.toolStripMenuItem9, "toolStripMenuItem9");
			this.exportIconbinToolStripMenuItem.Name = "exportIconbinToolStripMenuItem";
			resources.ApplyResources(this.exportIconbinToolStripMenuItem, "exportIconbinToolStripMenuItem");
			this.exportIconbinToolStripMenuItem.Click += new System.EventHandler(exportIconbinToolStripMenuItem_Click);
			this.exportBannerbinToolStripMenuItem.Name = "exportBannerbinToolStripMenuItem";
			resources.ApplyResources(this.exportBannerbinToolStripMenuItem, "exportBannerbinToolStripMenuItem");
			this.exportBannerbinToolStripMenuItem.Click += new System.EventHandler(exportBannerbinToolStripMenuItem_Click);
			this.toolStripMenuItem10.Name = "toolStripMenuItem10";
			resources.ApplyResources(this.toolStripMenuItem10, "toolStripMenuItem10");
			this.exportCIAToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_export_cia_image;
			this.exportCIAToolStripMenuItem.Name = "exportCIAToolStripMenuItem";
			resources.ApplyResources(this.exportCIAToolStripMenuItem, "exportCIAToolStripMenuItem");
			this.exportCIAToolStripMenuItem.Click += new System.EventHandler(exportCIAToolStripMenuItem_Click);
			this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.cIAEditorToolStripMenuItem, this.installCIATo3DSToolStripMenuItem, this.gamesDatabaseToolStripMenuItem, this.toolStripMenuItem6, this.optionsToolStripMenuItem });
			this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
			resources.ApplyResources(this.toolsToolStripMenuItem, "toolsToolStripMenuItem");
			this.cIAEditorToolStripMenuItem.Name = "cIAEditorToolStripMenuItem";
			resources.ApplyResources(this.cIAEditorToolStripMenuItem, "cIAEditorToolStripMenuItem");
			this.cIAEditorToolStripMenuItem.Click += new System.EventHandler(cIAEditorToolStripMenuItem_Click);
			this.installCIATo3DSToolStripMenuItem.Name = "installCIATo3DSToolStripMenuItem";
			resources.ApplyResources(this.installCIATo3DSToolStripMenuItem, "installCIATo3DSToolStripMenuItem");
			this.installCIATo3DSToolStripMenuItem.Click += new System.EventHandler(installCIATo3DSToolStripMenuItem_Click);
			this.gamesDatabaseToolStripMenuItem.Name = "gamesDatabaseToolStripMenuItem";
			resources.ApplyResources(this.gamesDatabaseToolStripMenuItem, "gamesDatabaseToolStripMenuItem");
			this.gamesDatabaseToolStripMenuItem.Click += new System.EventHandler(gamesDatabaseToolStripMenuItem_Click);
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			resources.ApplyResources(this.toolStripMenuItem6, "toolStripMenuItem6");
			this.optionsToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_options_image;
			this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
			resources.ApplyResources(this.optionsToolStripMenuItem, "optionsToolStripMenuItem");
			this.optionsToolStripMenuItem.Click += new System.EventHandler(optionsToolStripMenuItem_Click);
			this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem });
			this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
			resources.ApplyResources(this.helpToolStripMenuItem, "helpToolStripMenuItem");
			this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.menu_about_image;
			this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem.Name = "aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem";
			resources.ApplyResources(this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem, "aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem");
			this.aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem.Click += new System.EventHandler(aboutNewSuperUltimateInjectorFor3DSToolStripMenuItem_Click);
			this.tabControl1.ControlButtonBackHighColor = System.Drawing.SystemColors.GradientActiveCaption;
			resources.ApplyResources(this.tabControl1, "tabControl1");
			this.tabControl1.FontBoldOnSelect = false;
			this.tabControl1.MenuRenderer = null;
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
			this.tabControl1.TabBorderEnhanced = true;
			this.tabControl1.TabBorderEnhanceWeight = MdiTabControl.TabControl.Weight.Strongest;
			this.tabControl1.TabCloseButtonImage = null;
			this.tabControl1.TabCloseButtonImageDisabled = null;
			this.tabControl1.TabCloseButtonImageHot = null;
			this.tabControl1.TabCloseButtonSize = new System.Drawing.Size(12, 12);
			this.tabControl1.TabCloseButtonVisible = false;
			this.tabControl1.TabHeight = 22;
			this.panelHomePage.BackColor = System.Drawing.Color.WhiteSmoke;
			this.panelHomePage.Controls.Add(this.LibraryTableLayout);
			this.panelHomePage.Controls.Add(this.panel1);
			resources.ApplyResources(this.panelHomePage, "panelHomePage");
			this.panelHomePage.Name = "panelHomePage";
			resources.ApplyResources(this.LibraryTableLayout, "LibraryTableLayout");
			this.LibraryTableLayout.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.LibraryTableLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
			this.LibraryTableLayout.Name = "LibraryTableLayout";
			this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
			this.panel1.Controls.Add(this.lblSelectAllLibrary);
			this.panel1.Controls.Add(this.btnExportProjects);
			this.panel1.Controls.Add(this.btnInstallOn3DS);
			this.panel1.Controls.Add(this.btnGenerateCia);
			this.panel1.Controls.Add(this.btnDeleteProjects);
			this.panel1.Controls.Add(this.btnOpenProjects);
			this.panel1.Controls.Add(this.txtSearchBox);
			this.panel1.Controls.Add(this.lblSearch);
			this.panel1.Controls.Add(this.lblLibraryTitle);
			resources.ApplyResources(this.panel1, "panel1");
			this.panel1.Name = "panel1";
			resources.ApplyResources(this.lblSelectAllLibrary, "lblSelectAllLibrary");
			this.lblSelectAllLibrary.Cursor = System.Windows.Forms.Cursors.Hand;
			this.lblSelectAllLibrary.Name = "lblSelectAllLibrary";
			this.lblSelectAllLibrary.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblSelectAllLibrary_LinkClicked);
			resources.ApplyResources(this.btnExportProjects, "btnExportProjects");
			this.btnExportProjects.Name = "btnExportProjects";
			this.btnExportProjects.UseVisualStyleBackColor = true;
			this.btnExportProjects.Click += new System.EventHandler(btnExportProject_Click);
			resources.ApplyResources(this.btnInstallOn3DS, "btnInstallOn3DS");
			this.btnInstallOn3DS.Name = "btnInstallOn3DS";
			this.btnInstallOn3DS.UseVisualStyleBackColor = true;
			this.btnInstallOn3DS.Click += new System.EventHandler(btnInstallOn3DS_Click);
			resources.ApplyResources(this.btnGenerateCia, "btnGenerateCia");
			this.btnGenerateCia.Name = "btnGenerateCia";
			this.btnGenerateCia.UseVisualStyleBackColor = true;
			this.btnGenerateCia.Click += new System.EventHandler(btnGenerateCia_Click);
			resources.ApplyResources(this.btnDeleteProjects, "btnDeleteProjects");
			this.btnDeleteProjects.Name = "btnDeleteProjects";
			this.btnDeleteProjects.UseVisualStyleBackColor = true;
			this.btnDeleteProjects.Click += new System.EventHandler(btnDeleteProjects_Click);
			resources.ApplyResources(this.btnOpenProjects, "btnOpenProjects");
			this.btnOpenProjects.Name = "btnOpenProjects";
			this.btnOpenProjects.UseVisualStyleBackColor = true;
			this.btnOpenProjects.Click += new System.EventHandler(btnOpenProjects_Click);
			resources.ApplyResources(this.txtSearchBox, "txtSearchBox");
			this.txtSearchBox.Name = "txtSearchBox";
			resources.ApplyResources(this.lblSearch, "lblSearch");
			this.lblSearch.BackColor = System.Drawing.Color.Transparent;
			this.lblSearch.Name = "lblSearch";
			resources.ApplyResources(this.lblLibraryTitle, "lblLibraryTitle");
			this.lblLibraryTitle.BackColor = System.Drawing.Color.Transparent;
			this.lblLibraryTitle.Name = "lblLibraryTitle";
			this.AllowDrop = true;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.tabControl1);
			base.Controls.Add(this.mnuMainMenu);
			base.Controls.Add(this.panelHomePage);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.IsMdiContainer = true;
			base.KeyPreview = true;
			base.MainMenuStrip = this.mnuMainMenu;
			base.MaximizeBox = false;
			base.Name = "frmMain";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmMain_FormClosing);
			base.DragDrop += new System.Windows.Forms.DragEventHandler(frmMain_DragDrop);
			base.DragEnter += new System.Windows.Forms.DragEventHandler(frmMain_DragEnter);
			this.mnuMainMenu.ResumeLayout(false);
			this.mnuMainMenu.PerformLayout();
			this.panelHomePage.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
