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

namespace New_Super_Ultimate_Injector_for_3DS.GEN
{
	public class frmGENContentOptionsEditor : Form
	{
		private GENInjectionMethod InjectionMethod;

		private bool DoRefresh = true;

		private IContainer components;

		private PictureBox picBottomScreenPreview;

		private Button btnEditCoreOptions;

		private Label lblWarningRewind;

		private RadioButton radRecommendedResolution;

		private Label lblCustomHeight;

		private TextBox txtCustomResolutionHeight;

		private RadioButton radFullScreenResolution;

		private TextBox txtCustomResolutionWidth;

		private PictureBoxWithInterpolationMode picScreenPreview;

		private PictureBox pic3DSBackground;

		private Label lblCustomWidth;

		private CheckBox chkAutoSaveLoadState;

		private CheckBox chkEnableRewind;

		public ComboBox comboBottomScreen;

		private Label lblBottomScreen;

		private RadioButton radPixelPerfectResolution;

		private RadioButton radCustomResolution;

		private CheckBox chkEnableBilinearFilter;

		private Button btnEditButtonsLayout;

		private Button btnOk;

		private Button btnCancel;

		private GroupBox groupScreenSize;

		private GroupBox groupEmulatorSettings;

		public ContentOptions FinalContentOptions { get; set; }

		public frmGENContentOptionsEditor(GENInjectionMethod injectionMethod, ContentOptions contentOptions)
		{
			InitializeComponent();
			bool flag = injectionMethod == GENInjectionMethod.METHOD_RETROARCH_GENESIS_PLUS_GX_FORWARDER || injectionMethod == GENInjectionMethod.METHOD_RETROARCH_PICODRIVE_FORWARDER;
			Text = strings.content_options_editor_title;
			btnCancel.Text = strings.dialog_cancel;
			btnEditButtonsLayout.Text = strings.content_options_edit_buttons_layout_button;
			btnEditCoreOptions.Text = strings.content_options_edit_core_options_button;
			btnOk.Text = strings.dialog_ok;
			PlatformCommonUtils.RegisterTooltip(chkAutoSaveLoadState, strings.tooltip_content_options_auto_save_load_checkbox).Text = strings.content_options_auto_save_load_checkbox;
			chkEnableBilinearFilter.Text = strings.content_options_enable_bilinear_filter_checkbox;
			chkEnableRewind.Text = strings.content_options_enable_rewind_checkbox;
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
			if (!flag)
			{
				throw new Exception("Not implemented.");
			}
			groupBox.Text = strings.content_options_retroarch_settings_groupbox;
			groupScreenSize.Text = strings.content_options_screen_size_groupbox;
			lblBottomScreen.Text = strings.content_options_bottom_screen_label;
			lblCustomHeight.Text = strings.content_options_height_label;
			lblCustomWidth.Text = strings.content_options_width_label;
			lblWarningRewind.Text = strings.content_options_warning_rewind_lag_label;
			radCustomResolution.Text = strings.content_options_screen_custom_size_radiobutton;
			radFullScreenResolution.Text = $"{strings.content_options_fullscreen_resolution_radiobutton} (400x240)";
			radPixelPerfectResolution.Text = strings.content_options_pixel_perfect_resolution_radiobutton;
			radRecommendedResolution.Text = string.Format("{0} (" + frmGENInject.RECOMMENDED_RESOLUTION.Width + "x" + frmGENInject.RECOMMENDED_RESOLUTION.Height + ")", strings.content_options_recommended_resolution_radiobutton);
			txtCustomResolutionWidth.Text = "400";
			txtCustomResolutionHeight.Text = "240";
			InjectionMethod = injectionMethod;
			FinalContentOptions = new ContentOptions(contentOptions);
			if ((uint)injectionMethod <= 1u)
			{
				base.ClientSize = new Size(898, 412);
				chkEnableBilinearFilter.Visible = true;
				chkEnableBilinearFilter.Checked = contentOptions.BilinearFilter;
				SelectAppropriateBottomScreen();
				chkAutoSaveLoadState.Checked = contentOptions.AutomaticSaveAndLoad;
				chkEnableRewind.Checked = contentOptions.RewindFeature;
			}
			int width = contentOptions.ScreenSize.Width;
			int height = contentOptions.ScreenSize.Height;
			if (width == frmGENInject.PIXEL_PERFECT_RESOLUTION.Width && height == frmGENInject.PIXEL_PERFECT_RESOLUTION.Height)
			{
				radPixelPerfectResolution.Checked = true;
				return;
			}
			if (width == frmGENInject.RECOMMENDED_RESOLUTION.Width && height == frmGENInject.RECOMMENDED_RESOLUTION.Height)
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
				picScreenPreview.Width = frmGENInject.PIXEL_PERFECT_RESOLUTION.Width;
				picScreenPreview.Height = frmGENInject.PIXEL_PERFECT_RESOLUTION.Height;
				picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
				picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
				FinalContentOptions.ScreenSize = new Size(picScreenPreview.Width, picScreenPreview.Height);
			}
		}

		private void radRecommendedResolution_CheckedChanged(object sender, EventArgs e)
		{
			if (radRecommendedResolution.Checked)
			{
				picScreenPreview.Width = frmGENInject.RECOMMENDED_RESOLUTION.Width;
				picScreenPreview.Height = frmGENInject.RECOMMENDED_RESOLUTION.Height;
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
			frmButtonRemapper frmButtonRemapper = new frmButtonRemapper(FinalContentOptions.ButtonsLayout, Platform.PLATFORM_GEN);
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
				if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN))
				{
					openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN;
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
					PlatformCommonUtils.ApplicationSettings.LastPathBottomScreenGEN = Path.GetDirectoryName(openFileDialog.FileName);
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

		private void frmGENContentOptionsEditor_Load(object sender, EventArgs e)
		{
			picScreenPreview.Left = pic3DSBackground.Left + pic3DSBackground.Width / 2 - picScreenPreview.Width / 2;
			picScreenPreview.Top = pic3DSBackground.Top + pic3DSBackground.Height / 2 - picScreenPreview.Height / 2;
		}

		private void btnEditCoreOptions_Click(object sender, EventArgs e)
		{
			List<string> theImportantOnes = new List<string>();
			switch (InjectionMethod)
			{
			case GENInjectionMethod.METHOD_RETROARCH_PICODRIVE_FORWARDER:
				theImportantOnes = frmGENInject.CoreOptionsPicodrive.ToList();
				break;
			case GENInjectionMethod.METHOD_RETROARCH_GENESIS_PLUS_GX_FORWARDER:
				theImportantOnes = frmGENInject.CoreOptionsGenesisPlusGX.ToList();
				break;
			}
			frmCoreOptionsEditor frmCoreOptionsEditor = new frmCoreOptionsEditor(FinalContentOptions.CoreOptions, theImportantOnes);
			if (frmCoreOptionsEditor.ShowDialog() == DialogResult.OK)
			{
				FinalContentOptions.CoreOptions = frmCoreOptionsEditor.FinalCoreOptions;
			}
			frmCoreOptionsEditor.Dispose();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.GEN.frmGENContentOptionsEditor));
			this.picBottomScreenPreview = new System.Windows.Forms.PictureBox();
			this.btnEditCoreOptions = new System.Windows.Forms.Button();
			this.lblWarningRewind = new System.Windows.Forms.Label();
			this.radRecommendedResolution = new System.Windows.Forms.RadioButton();
			this.lblCustomHeight = new System.Windows.Forms.Label();
			this.txtCustomResolutionHeight = new System.Windows.Forms.TextBox();
			this.radFullScreenResolution = new System.Windows.Forms.RadioButton();
			this.txtCustomResolutionWidth = new System.Windows.Forms.TextBox();
			this.picScreenPreview = new PictureBoxWithInterpolationMode();
			this.pic3DSBackground = new System.Windows.Forms.PictureBox();
			this.lblCustomWidth = new System.Windows.Forms.Label();
			this.chkAutoSaveLoadState = new System.Windows.Forms.CheckBox();
			this.chkEnableRewind = new System.Windows.Forms.CheckBox();
			this.comboBottomScreen = new System.Windows.Forms.ComboBox();
			this.lblBottomScreen = new System.Windows.Forms.Label();
			this.radPixelPerfectResolution = new System.Windows.Forms.RadioButton();
			this.radCustomResolution = new System.Windows.Forms.RadioButton();
			this.chkEnableBilinearFilter = new System.Windows.Forms.CheckBox();
			this.btnEditButtonsLayout = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.groupScreenSize = new System.Windows.Forms.GroupBox();
			this.groupEmulatorSettings = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).BeginInit();
			this.groupScreenSize.SuspendLayout();
			this.groupEmulatorSettings.SuspendLayout();
			base.SuspendLayout();
			this.picBottomScreenPreview.BackColor = System.Drawing.Color.Black;
			componentResourceManager.ApplyResources(this.picBottomScreenPreview, "picBottomScreenPreview");
			this.picBottomScreenPreview.Name = "picBottomScreenPreview";
			this.picBottomScreenPreview.TabStop = false;
			componentResourceManager.ApplyResources(this.btnEditCoreOptions, "btnEditCoreOptions");
			this.btnEditCoreOptions.Name = "btnEditCoreOptions";
			this.btnEditCoreOptions.UseMnemonic = false;
			this.btnEditCoreOptions.UseVisualStyleBackColor = true;
			this.btnEditCoreOptions.Click += new System.EventHandler(btnEditCoreOptions_Click);
			componentResourceManager.ApplyResources(this.lblWarningRewind, "lblWarningRewind");
			this.lblWarningRewind.ForeColor = System.Drawing.Color.Red;
			this.lblWarningRewind.Name = "lblWarningRewind";
			this.lblWarningRewind.UseMnemonic = false;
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
			this.picScreenPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.screen_preview_image_gen;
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
			componentResourceManager.ApplyResources(this.btnEditButtonsLayout, "btnEditButtonsLayout");
			this.btnEditButtonsLayout.Name = "btnEditButtonsLayout";
			this.btnEditButtonsLayout.UseMnemonic = false;
			this.btnEditButtonsLayout.UseVisualStyleBackColor = true;
			this.btnEditButtonsLayout.Click += new System.EventHandler(btnEditButtonsLayout_Click);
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
			this.groupScreenSize.Name = "groupScreenSize";
			this.groupScreenSize.TabStop = false;
			componentResourceManager.ApplyResources(this.groupEmulatorSettings, "groupEmulatorSettings");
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
			base.Name = "frmGENContentOptionsEditor";
			base.Load += new System.EventHandler(frmGENContentOptionsEditor_Load);
			((System.ComponentModel.ISupportInitialize)this.picBottomScreenPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picScreenPreview).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DSBackground).EndInit();
			this.groupScreenSize.ResumeLayout(false);
			this.groupScreenSize.PerformLayout();
			this.groupEmulatorSettings.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
