using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS.GB
{
	[Serializable]
	public class GBProjectProperties : ProjectProperties
	{
		[NonSerialized]
		private frmGBInject _projectForm;

		private string _romFilePath;

		private string _lastCIAExportName;

		private string _gameName;

		private string _gameYear;

		private string _gamePublisher;

		private string _ciaLongName;

		private string _ciaShortName;

		private string _ciaPublisher;

		private string _titleScreenFullURL;

		private string _boxArtFullURL;

		private bool _usingImportedIconBinary;

		private byte[] _importedIconBinary;

		private IconFrameStyle _iconFrameStyle;

		private bool _fitIconByHeight;

		private Bitmap _iconInnerBitmap;

		private bool _usingImportedBannerBinary;

		private byte[] _importedBannerBinary;

		private GBBannerFrameStyle _bannerFrameStyle;

		private Color _bannerFrameColor;

		private Color _bannerCartColor;

		private bool _fitBannerByHeight;

		private Bitmap _bannerInnerBitmap;

		private bool _usingImportedFooterBanner;

		private Bitmap _importedFooterBanner;

		private string _footerBannerText1;

		private string _footerBannerText2;

		private Font _footerBannerFont1;

		private Font _footerBannerFont2;

		private byte _footerBannerTextBrightness;

		private ContentOptions _contentOptions;

		private string _ciaTitleID;

		private string _ciaProductCode;

		private GBInjectionMethod _injectionMethod;

		private List<string> _ipsFilePaths;

		private bool _usingIPSPatch;

		private List<byte[]> _ipsPatches;

		private int _bannerOffsetX;

		private int _bannerOffsetY;

		private uint _ciaMinorVersion;

		private uint _ciaMicroVersion;

		private bool _hideFromActivityLog;

		private string _vcPatchFilePath;

		private bool _usingVCPatch;

		private byte[] _vcPatch;

		public string ROMFilePath
		{
			get
			{
				return _romFilePath;
			}
			set
			{
				_romFilePath = value;
				if (_projectForm != null)
				{
					_projectForm.lblCurrentROM.Text = string.Format(strings.current_rom_template, Path.GetFileName(value));
					_projectForm.groupGameInformation.Enabled = !string.IsNullOrEmpty(value);
					_projectForm.groupCIAHeaderOptions.Enabled = !string.IsNullOrEmpty(value);
					_projectForm.groupCIAIconAndName.Enabled = !string.IsNullOrEmpty(value);
					_projectForm.groupCIABanner.Enabled = !string.IsNullOrEmpty(value);
					_projectForm.groupContentOptions.Enabled = !string.IsNullOrEmpty(value);
					_projectForm.groupGamePatches.Enabled = !string.IsNullOrEmpty(value);
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public string LastCIAExportName
		{
			get
			{
				return _lastCIAExportName;
			}
			set
			{
				_lastCIAExportName = value;
			}
		}

		public byte[] ROMFileRaw { get; set; }

		public string GameName
		{
			get
			{
				return _gameName;
			}
			set
			{
				if (!(_romFilePath == ""))
				{
					_gameName = value;
					if (_projectForm != null)
					{
						_projectForm.lblGameName.Text = string.Format(strings.game_name_info_template, (value == "") ? strings.unknown : value);
						_projectForm.Text = PlatformCommonUtils.GetProjectName(this);
					}
				}
			}
		}

		public string GameYear
		{
			get
			{
				return _gameYear;
			}
			set
			{
				if (!(_romFilePath == ""))
				{
					_gameYear = value;
					if (_projectForm != null)
					{
						_projectForm.lblGameYear.Text = string.Format(strings.game_year_info_template, (value == "" || value == "0000") ? strings.unknown : value);
					}
				}
			}
		}

		public string GamePublisher
		{
			get
			{
				return _gamePublisher;
			}
			set
			{
				if (!(_romFilePath == ""))
				{
					_gamePublisher = value;
					if (_projectForm != null)
					{
						_projectForm.lblGameDeveloperPublisher.Text = string.Format(strings.game_publisher_info_template, (value == "") ? strings.unknown : value);
					}
				}
			}
		}

		public string CIALongName
		{
			get
			{
				return _ciaLongName;
			}
			set
			{
				_ciaLongName = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIALongName.Text = value;
					_projectForm.DoRefresh = true;
					_projectForm.Text = PlatformCommonUtils.GetProjectName(this);
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public string CIAShortName
		{
			get
			{
				return _ciaShortName;
			}
			set
			{
				_ciaShortName = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIAShortName.Text = value;
					_projectForm.DoRefresh = true;
					_projectForm.Text = PlatformCommonUtils.GetProjectName(this);
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public string CIAPublisher
		{
			get
			{
				return _ciaPublisher;
			}
			set
			{
				_ciaPublisher = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIAPublisher.Text = value;
					_projectForm.DoRefresh = true;
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public string TitleScreenFullURL
		{
			get
			{
				return _titleScreenFullURL;
			}
			set
			{
				_titleScreenFullURL = value;
				if (_projectForm != null)
				{
					_projectForm.btnDownloadTitleScreenIcon.Enabled = ((value != "") ? true : false);
					_projectForm.btnDownloadTitleScreenBanner.Enabled = ((value != "") ? true : false);
				}
			}
		}

		public string BoxArtFullURL
		{
			get
			{
				return _boxArtFullURL;
			}
			set
			{
				_boxArtFullURL = value;
				if (_projectForm != null)
				{
					_projectForm.btnDownloadBoxArtIcon.Enabled = ((value != "") ? true : false);
					_projectForm.btnDownloadBoxArtBanner.Enabled = ((value != "") ? true : false);
				}
			}
		}

		public bool UsingImportedIconBinary
		{
			get
			{
				return _usingImportedIconBinary;
			}
			set
			{
				_usingImportedIconBinary = value;
				if (_projectForm == null)
				{
					return;
				}
				if (_usingImportedIconBinary)
				{
					_projectForm.lblCIALongName.Enabled = false;
					_projectForm.lblCIAShortName.Enabled = false;
					_projectForm.lblCIAPublisher.Enabled = false;
					_projectForm.lblCIAIcon.Enabled = false;
					_projectForm.txtCIALongName.Enabled = false;
					_projectForm.txtCIAShortName.Enabled = false;
					_projectForm.txtCIAPublisher.Enabled = false;
					_projectForm.picIcon48.Enabled = false;
					_projectForm.picIcon24.Enabled = false;
					_projectForm.btnLoadIcon.Enabled = false;
					_projectForm.btnDownloadTitleScreenIcon.Enabled = false;
					_projectForm.btnDownloadBoxArtIcon.Enabled = false;
					_projectForm.radFitIconByHeight.Enabled = false;
					_projectForm.radFitIconByWidth.Enabled = false;
					_projectForm.DoRefresh = false;
					_projectForm.radImportIconBinary.Checked = true;
					_projectForm.DoRefresh = true;
				}
				else
				{
					_importedIconBinary = null;
					_projectForm.lblCIALongName.Enabled = true;
					_projectForm.lblCIAShortName.Enabled = true;
					_projectForm.lblCIAPublisher.Enabled = true;
					_projectForm.lblCIAIcon.Enabled = true;
					_projectForm.txtCIALongName.Enabled = true;
					_projectForm.txtCIAShortName.Enabled = true;
					_projectForm.txtCIAPublisher.Enabled = true;
					_projectForm.picIcon48.Enabled = true;
					_projectForm.picIcon24.Enabled = true;
					_projectForm.btnLoadIcon.Enabled = true;
					if (_projectForm != null)
					{
						_projectForm.btnDownloadTitleScreenIcon.Enabled = ((_titleScreenFullURL != "") ? true : false);
					}
					if (_projectForm != null)
					{
						_projectForm.btnDownloadBoxArtIcon.Enabled = ((_boxArtFullURL != "") ? true : false);
					}
					_projectForm.radFitIconByHeight.Enabled = true;
					_projectForm.radFitIconByWidth.Enabled = true;
					_projectForm.DoRefresh = false;
					_projectForm.txtCIALongName.Text = _ciaLongName;
					_projectForm.txtCIAShortName.Text = _ciaShortName;
					_projectForm.txtCIAPublisher.Text = _ciaPublisher;
					_projectForm.DoRefresh = true;
					RefreshIconPreviews();
					_projectForm.DoRefresh = false;
					_projectForm.radCreateIcon.Checked = true;
					_projectForm.DoRefresh = true;
				}
				if (PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public byte[] ImportedIconBinary
		{
			get
			{
				return _importedIconBinary;
			}
			set
			{
				if (value != null)
				{
					_importedIconBinary = new byte[value.Length];
					value.CopyTo(_importedIconBinary, 0);
				}
				if (_projectForm != null && PlatformCommonUtils.MainForm == null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public IconFrameStyle IconFrameStyle
		{
			get
			{
				return _iconFrameStyle;
			}
			set
			{
				_iconFrameStyle = value;
				RefreshIconPreviews();
			}
		}

		public bool FitIconByHeight
		{
			get
			{
				return _fitIconByHeight;
			}
			set
			{
				_fitIconByHeight = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.radFitIconByHeight.Checked = value;
					_projectForm.radFitIconByWidth.Checked = !value;
					_projectForm.DoRefresh = true;
					RefreshIconPreviews();
				}
			}
		}

		public Bitmap IconInnerBitmap
		{
			get
			{
				return _iconInnerBitmap;
			}
			set
			{
				if (_iconInnerBitmap != null)
				{
					_iconInnerBitmap.Dispose();
				}
				_iconInnerBitmap = ((value != null) ? new Bitmap(value) : null);
				RefreshIconPreviews();
				if (_projectForm != null && PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public bool UsingImportedBannerBinary
		{
			get
			{
				return _usingImportedBannerBinary;
			}
			set
			{
				_usingImportedBannerBinary = value;
				if (_projectForm == null)
				{
					return;
				}
				if (_usingImportedBannerBinary)
				{
					_projectForm.comboBannerStyle.Enabled = false;
					_projectForm.btnLoadBanner.Enabled = false;
					_projectForm.btnDownloadTitleScreenBanner.Enabled = false;
					_projectForm.btnDownloadBoxArtBanner.Enabled = false;
					_projectForm.radFitBannerByWidth.Enabled = false;
					_projectForm.radFitBannerByHeight.Enabled = false;
					_projectForm.trkBannerOffsetX.Visible = false;
					_projectForm.trkBannerOffsetY.Visible = false;
					_projectForm.panel3DGBBanner.Visible = false;
					_projectForm.panel3DColoredFrameBanner.Visible = false;
					_projectForm.btnChangeFrameColor.Visible = false;
					_projectForm.btnChangeCartColor.Visible = false;
					_projectForm.picFooterBanner.Visible = false;
					_projectForm.panelFlat2DImageBanner.Visible = false;
					_projectForm.panelImportedBanner.Visible = true;
					_projectForm.panelImportedBanner.Visible = true;
					_projectForm.DoRefresh = false;
					_projectForm.radImportBannerBinary.Checked = true;
					_projectForm.DoRefresh = true;
				}
				else
				{
					BannerFrameStyle = _bannerFrameStyle;
					_importedBannerBinary = null;
					_projectForm.comboBannerStyle.Enabled = true;
					_projectForm.btnLoadBanner.Enabled = true;
					if (_projectForm != null)
					{
						_projectForm.btnDownloadTitleScreenBanner.Enabled = ((_titleScreenFullURL != "") ? true : false);
					}
					if (_projectForm != null)
					{
						_projectForm.btnDownloadBoxArtBanner.Enabled = ((_boxArtFullURL != "") ? true : false);
					}
					_projectForm.radFitBannerByWidth.Enabled = true;
					_projectForm.radFitBannerByHeight.Enabled = true;
					_projectForm.trkBannerOffsetX.Visible = true;
					_projectForm.trkBannerOffsetY.Visible = true;
					_projectForm.panelImportedBanner.Visible = false;
					_projectForm.DoRefresh = false;
					_projectForm.radCreateBanner.Checked = true;
					_projectForm.DoRefresh = true;
				}
				if (PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public byte[] ImportedBannerBinary
		{
			get
			{
				return _importedBannerBinary;
			}
			set
			{
				if (value != null)
				{
					_importedBannerBinary = new byte[value.Length];
					value.CopyTo(_importedBannerBinary, 0);
				}
				if (_projectForm != null && PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public GBBannerFrameStyle BannerFrameStyle
		{
			get
			{
				return _bannerFrameStyle;
			}
			set
			{
				_bannerFrameStyle = value;
				if (_projectForm == null)
				{
					return;
				}
				_projectForm.DoRefresh = false;
				_projectForm.comboBannerStyle.SelectedIndex = (int)value;
				_projectForm.DoRefresh = true;
				if (!_usingImportedBannerBinary)
				{
					_projectForm.panel3DGBBanner.Visible = false;
					_projectForm.panel3DColoredFrameBanner.Visible = false;
					_projectForm.panelFlat2DImageBanner.Visible = false;
					_projectForm.btnChangeFrameColor.Visible = false;
					_projectForm.btnChangeCartColor.Visible = false;
					switch (_bannerFrameStyle)
					{
					case GBBannerFrameStyle.BANNER_3D_GB:
						_projectForm.panel3DGBBanner.Visible = true;
						_projectForm.btnChangeFrameColor.Visible = false;
						_projectForm.btnChangeCartColor.Visible = true;
						_projectForm.picFooterBanner.Visible = true;
						break;
					case GBBannerFrameStyle.BANNER_3D_COLORED_FRAME:
						_projectForm.panel3DColoredFrameBanner.Visible = true;
						_projectForm.btnChangeFrameColor.Visible = true;
						_projectForm.picFooterBanner.Visible = true;
						break;
					case GBBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
						_projectForm.panelFlat2DImageBanner.Visible = true;
						_projectForm.btnChangeFrameColor.Visible = false;
						_projectForm.picFooterBanner.Visible = false;
						break;
					}
				}
			}
		}

		public Color BannerFrameColor
		{
			get
			{
				return _bannerFrameColor;
			}
			set
			{
				_bannerFrameColor = value;
				RefreshBannerViews(_3DGB: false, _3DGBBack: false, _3DColoredFrame: true, _Flat2DImage: false);
			}
		}

		public Color BannerCartColor
		{
			get
			{
				return _bannerCartColor;
			}
			set
			{
				_bannerCartColor = value;
				RefreshBannerViews(_3DGB: false, _3DGBBack: true, _3DColoredFrame: false, _Flat2DImage: false);
			}
		}

		public bool FitBannerByHeight
		{
			get
			{
				return _fitBannerByHeight;
			}
			set
			{
				_fitBannerByHeight = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.radFitBannerByHeight.Checked = value;
					_projectForm.radFitBannerByWidth.Checked = !value;
					_projectForm.DoRefresh = true;
					_projectForm.trkBannerOffsetX.Visible = value;
					_projectForm.trkBannerOffsetY.Visible = !value;
					RefreshBannerViews(_3DGB: true, _3DGBBack: false, _3DColoredFrame: true, _Flat2DImage: true);
				}
			}
		}

		public Bitmap BannerInnerBitmap
		{
			get
			{
				return _bannerInnerBitmap;
			}
			set
			{
				if (_bannerInnerBitmap != null)
				{
					_bannerInnerBitmap.Dispose();
				}
				_bannerInnerBitmap = ((value != null) ? new Bitmap(value) : null);
				RefreshBannerViews(_3DGB: true, _3DGBBack: true, _3DColoredFrame: true, _Flat2DImage: true);
				if (_projectForm != null && PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public bool UsingImportedFooterBanner
		{
			get
			{
				return _usingImportedFooterBanner;
			}
			set
			{
				_usingImportedFooterBanner = value;
				if (!_usingImportedFooterBanner && _importedFooterBanner != null)
				{
					_importedFooterBanner.Dispose();
				}
			}
		}

		public Bitmap ImportedFooterBanner
		{
			get
			{
				return _importedFooterBanner;
			}
			set
			{
				if (_importedFooterBanner != null)
				{
					_importedFooterBanner.Dispose();
				}
				_importedFooterBanner = ((value != null) ? new Bitmap(value) : null);
				RefreshFooterBannerView();
			}
		}

		public string FooterBannerText1
		{
			get
			{
				return _footerBannerText1;
			}
			set
			{
				_footerBannerText1 = value;
				RefreshFooterBannerView();
			}
		}

		public string FooterBannerText2
		{
			get
			{
				return _footerBannerText2;
			}
			set
			{
				_footerBannerText2 = value;
				RefreshFooterBannerView();
			}
		}

		public Font FooterBannerFont1
		{
			get
			{
				return _footerBannerFont1;
			}
			set
			{
				_footerBannerFont1 = value;
				RefreshFooterBannerView();
			}
		}

		public Font FooterBannerFont2
		{
			get
			{
				return _footerBannerFont2;
			}
			set
			{
				_footerBannerFont2 = value;
				RefreshFooterBannerView();
			}
		}

		public byte FooterBannerTextBrightness
		{
			get
			{
				return _footerBannerTextBrightness;
			}
			set
			{
				_footerBannerTextBrightness = value;
				RefreshFooterBannerView();
			}
		}

		public bool VirtualConsoleInjectable { get; set; }

		public ContentOptions ContentOptions
		{
			get
			{
				return _contentOptions;
			}
			set
			{
				if (value != null)
				{
					if (_contentOptions != null)
					{
						_contentOptions.Dispose();
					}
					_contentOptions = new ContentOptions(value);
				}
			}
		}

		public string CIATitleID
		{
			get
			{
				return _ciaTitleID;
			}
			set
			{
				_ciaTitleID = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIATitleID.Text = _ciaTitleID;
					_projectForm.DoRefresh = true;
					if (PlatformCommonUtils.IsValidTitleID(_ciaTitleID, _projectForm.GameOnLibrary))
					{
						_projectForm.txtCIATitleID.BackColor = SystemColors.Window;
					}
					else
					{
						_projectForm.txtCIATitleID.BackColor = Color.FromArgb(255, 128, 128);
					}
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public string CIAProductCode
		{
			get
			{
				return _ciaProductCode;
			}
			set
			{
				_ciaProductCode = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIAProductCode.Text = _ciaProductCode;
					_projectForm.DoRefresh = true;
					if (PlatformCommonUtils.MainForm != null)
					{
						_projectForm.RefreshParentMenus();
					}
				}
			}
		}

		public GBInjectionMethod InjectionMethod
		{
			get
			{
				return _injectionMethod;
			}
			set
			{
				GBInjectionMethod injectionMethod = _injectionMethod;
				_injectionMethod = value;
				if (_projectForm == null)
				{
					return;
				}
				_projectForm.DoRefresh = false;
				_projectForm.comboInjectionMethod.SelectedIndex = (int)value;
				_projectForm.DoRefresh = true;
				_projectForm.chkVCPatch.Visible = false;
				_projectForm.lblCurrentVCPatchFile.Visible = false;
				Color backColor = _projectForm.BackColor;
				string text = "";
				switch (_injectionMethod)
				{
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					if (VirtualConsoleInjectable)
					{
						text += strings.info_injection_method_gb_vc;
						_projectForm.chkVCPatch.Visible = true;
						_projectForm.lblCurrentVCPatchFile.Visible = true;
						break;
					}
					NsuiMessageBox.Show(strings.error_cant_inject_into_vc, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					InjectionMethod = injectionMethod;
					return;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_LINKING:
					if (VirtualConsoleInjectable)
					{
						text += strings.info_injection_method_gb_vc_linking;
						_projectForm.chkVCPatch.Visible = true;
						_projectForm.lblCurrentVCPatchFile.Visible = true;
						break;
					}
					NsuiMessageBox.Show(strings.error_cant_inject_into_vc, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					InjectionMethod = injectionMethod;
					return;
				case GBInjectionMethod.METHOD_VIRTUAL_CONSOLE_ALTERNATIVE:
					if (VirtualConsoleInjectable)
					{
						text += strings.info_injection_method_gb_vc_alternative;
						_projectForm.chkVCPatch.Visible = true;
						_projectForm.lblCurrentVCPatchFile.Visible = true;
						break;
					}
					NsuiMessageBox.Show(strings.error_cant_inject_into_vc, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					InjectionMethod = injectionMethod;
					return;
				case GBInjectionMethod.METHOD_RETROARCH_GAMBATTE_FORWARDER:
					text += strings.info_injection_method_gb_retroarch_gambatte_forwarder;
					break;
				case GBInjectionMethod.METHOD_RETROARCH_TGB_DUAL_FORWARDER:
					text += strings.info_injection_method_gb_retroarch_tgb_dual_forwarder;
					break;
				}
				_projectForm.webInjectionMethodDescription.Navigate("about:blank");
				_projectForm.webInjectionMethodDescription.Document.Write(string.Empty);
				_projectForm.webInjectionMethodDescription.DocumentText = PlatformCommonUtils.GetFormattedInjectionMethodInfo(text, backColor);
				if (PlatformCommonUtils.MainForm != null)
				{
					_projectForm.RefreshParentMenus();
				}
			}
		}

		public List<string> IPSFilePaths
		{
			get
			{
				return _ipsFilePaths;
			}
			set
			{
				if (value != null)
				{
					_ipsFilePaths = new List<string>(value);
				}
			}
		}

		public bool UsingIPSPatch
		{
			get
			{
				return _usingIPSPatch;
			}
			set
			{
				_usingIPSPatch = value;
				if (_projectForm != null)
				{
					if (_usingIPSPatch)
					{
						_projectForm.lblCurrentIPSFile.Font = new Font(_projectForm.lblCurrentIPSFile.Font, FontStyle.Bold);
						_projectForm.lblCurrentIPSFile.ForeColor = Color.Green;
						_projectForm.lblCurrentIPSFile.Text = ((_ipsPatches.Count > 1) ? string.Format(strings.current_multiple_ips_file_template, _ipsPatches.Count) : string.Format(strings.current_single_ips_file_template, Path.GetFileName(_ipsFilePaths[0])));
						_projectForm.DoRefresh = false;
						_projectForm.chkIPSPatch.Checked = true;
						_projectForm.DoRefresh = true;
					}
					else
					{
						_projectForm.lblCurrentIPSFile.Font = new Font(_projectForm.lblCurrentIPSFile.Font, FontStyle.Regular);
						_projectForm.lblCurrentIPSFile.ForeColor = Color.Black;
						_projectForm.lblCurrentIPSFile.Text = strings.none;
						_projectForm.DoRefresh = false;
						_projectForm.chkIPSPatch.Checked = false;
						_projectForm.DoRefresh = true;
					}
				}
			}
		}

		public List<byte[]> IPSPatches
		{
			get
			{
				return _ipsPatches;
			}
			set
			{
				if (value != null)
				{
					_ipsPatches = new List<byte[]>(value);
				}
			}
		}

		public int BannerOffsetX
		{
			get
			{
				return _bannerOffsetX;
			}
			set
			{
				_bannerOffsetX = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.trkBannerOffsetX.Value = value;
					_projectForm.DoRefresh = true;
					RefreshBannerViews(_3DGB: true, _3DGBBack: false, _3DColoredFrame: true, _Flat2DImage: true);
				}
			}
		}

		public int BannerOffsetY
		{
			get
			{
				return _bannerOffsetY;
			}
			set
			{
				_bannerOffsetY = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.trkBannerOffsetY.Value = value;
					_projectForm.DoRefresh = true;
					RefreshBannerViews(_3DGB: true, _3DGBBack: false, _3DColoredFrame: true, _Flat2DImage: true);
				}
			}
		}

		public uint CIAMinorVersion
		{
			get
			{
				return _ciaMinorVersion;
			}
			set
			{
				_ciaMinorVersion = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIAMinorVersion.Text = value.ToString();
					_projectForm.DoRefresh = true;
				}
			}
		}

		public uint CIAMicroVersion
		{
			get
			{
				return _ciaMicroVersion;
			}
			set
			{
				_ciaMicroVersion = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.txtCIAMicroVersion.Text = value.ToString();
					_projectForm.DoRefresh = true;
				}
			}
		}

		public bool HideFromActivityLog
		{
			get
			{
				return _hideFromActivityLog;
			}
			set
			{
				_hideFromActivityLog = value;
				if (_projectForm != null)
				{
					_projectForm.DoRefresh = false;
					_projectForm.chkHideFromActivityLog.Checked = value;
					_projectForm.DoRefresh = true;
				}
			}
		}

		public string VCPatchFilePath
		{
			get
			{
				return _vcPatchFilePath;
			}
			set
			{
				_vcPatchFilePath = value;
			}
		}

		public bool UsingVCPatch
		{
			get
			{
				return _usingVCPatch;
			}
			set
			{
				_usingVCPatch = value;
				if (_projectForm != null)
				{
					if (_usingVCPatch)
					{
						_projectForm.lblCurrentVCPatchFile.Font = new Font(_projectForm.lblCurrentVCPatchFile.Font, FontStyle.Bold);
						_projectForm.lblCurrentVCPatchFile.ForeColor = Color.Green;
						_projectForm.lblCurrentVCPatchFile.Text = string.Format(strings.current_vc_patch_file_template, Path.GetFileName(_vcPatchFilePath));
						_projectForm.DoRefresh = false;
						_projectForm.chkVCPatch.Checked = true;
						_projectForm.DoRefresh = true;
					}
					else
					{
						_projectForm.lblCurrentVCPatchFile.Font = new Font(_projectForm.lblCurrentVCPatchFile.Font, FontStyle.Regular);
						_projectForm.lblCurrentVCPatchFile.ForeColor = Color.Black;
						_projectForm.lblCurrentVCPatchFile.Text = strings.none;
						_projectForm.DoRefresh = false;
						_projectForm.chkVCPatch.Checked = false;
						_projectForm.DoRefresh = true;
					}
				}
			}
		}

		public byte[] VCPatch
		{
			get
			{
				return _vcPatch;
			}
			set
			{
				if (value != null)
				{
					_vcPatch = new byte[value.Length];
					value.CopyTo(_vcPatch, 0);
				}
			}
		}

		public GBProjectProperties()
		{
		}

		public GBProjectProperties(frmGBInject projectForm, GBProjectProperties original)
		{
			_projectForm = projectForm;
			base.Platform = original.Platform;
			ROMFilePath = original.ROMFilePath;
			LastCIAExportName = original.LastCIAExportName;
			ROMFileRaw = original.ROMFileRaw;
			GameName = original.GameName;
			GameYear = original.GameYear;
			GamePublisher = original.GamePublisher;
			CIALongName = original.CIALongName;
			CIAShortName = original.CIAShortName;
			CIAPublisher = original.CIAPublisher;
			TitleScreenFullURL = original.TitleScreenFullURL;
			BoxArtFullURL = original.BoxArtFullURL;
			ImportedIconBinary = original.ImportedIconBinary;
			UsingImportedIconBinary = original.UsingImportedIconBinary;
			IconFrameStyle = original.IconFrameStyle;
			FitIconByHeight = original.FitIconByHeight;
			IconInnerBitmap = original.IconInnerBitmap;
			ImportedBannerBinary = original.ImportedBannerBinary;
			UsingImportedBannerBinary = original.UsingImportedBannerBinary;
			BannerFrameStyle = original.BannerFrameStyle;
			BannerFrameColor = original.BannerFrameColor;
			BannerCartColor = original.BannerCartColor;
			FitBannerByHeight = original.FitBannerByHeight;
			BannerInnerBitmap = original.BannerInnerBitmap;
			ImportedFooterBanner = original.ImportedFooterBanner;
			UsingImportedFooterBanner = original.UsingImportedFooterBanner;
			FooterBannerText1 = original.FooterBannerText1;
			FooterBannerText2 = original.FooterBannerText2;
			FooterBannerFont1 = original.FooterBannerFont1;
			FooterBannerFont2 = original.FooterBannerFont2;
			FooterBannerTextBrightness = original.FooterBannerTextBrightness;
			VirtualConsoleInjectable = original.VirtualConsoleInjectable;
			ContentOptions = original.ContentOptions;
			CIATitleID = original.CIATitleID;
			CIAProductCode = original.CIAProductCode;
			InjectionMethod = original.InjectionMethod;
			IPSPatches = original.IPSPatches;
			IPSFilePaths = original.IPSFilePaths;
			UsingIPSPatch = original.UsingIPSPatch;
			BannerOffsetX = original.BannerOffsetX;
			BannerOffsetY = original.BannerOffsetY;
			CIAMinorVersion = original.CIAMinorVersion;
			CIAMicroVersion = original.CIAMicroVersion;
			HideFromActivityLog = original.HideFromActivityLog;
			VCPatch = original.VCPatch;
			VCPatchFilePath = original.VCPatchFilePath;
			UsingVCPatch = original.UsingVCPatch;
		}

		internal void SetProjectForm(frmGBInject form)
		{
			_projectForm = form;
		}

		private void RefreshIconPreviews()
		{
			if (_projectForm != null)
			{
				_projectForm.picIcon24.Image = PlatformCommonUtils.CreateIcon24FromBitmap(_iconInnerBitmap, _iconFrameStyle, _fitIconByHeight, base.Platform);
				_projectForm.picIcon48.Image = PlatformCommonUtils.CreateIcon48FromBitmap(_iconInnerBitmap, _iconFrameStyle, _fitIconByHeight, base.Platform);
			}
		}

		private void RefreshBannerViews(bool _3DGB, bool _3DGBBack, bool _3DColoredFrame, bool _Flat2DImage)
		{
			if (_projectForm != null)
			{
				if (_3DGB)
				{
					_projectForm.pic3DGBBannerPreview.Image = (string.IsNullOrEmpty(_romFilePath) ? Utils.MakeGrayscale3((Bitmap)_projectForm.Create3DGBBannerPreviewFromBitmap(_bannerInnerBitmap, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY)) : _projectForm.Create3DGBBannerPreviewFromBitmap(_bannerInnerBitmap, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY));
				}
				if (_3DGBBack)
				{
					_projectForm.pic3DGBBackBannerPreview.Image = (string.IsNullOrEmpty(_romFilePath) ? Utils.MakeGrayscale3((Bitmap)_projectForm.Create3DGBBannerBackPreviewFromBitmap(_bannerCartColor)) : _projectForm.Create3DGBBannerBackPreviewFromBitmap(_bannerCartColor));
				}
				if (_3DColoredFrame)
				{
					_projectForm.pic3DColoredFrameBannerPreview.Image = (string.IsNullOrEmpty(_romFilePath) ? Utils.MakeGrayscale3((Bitmap)_projectForm.Create3DColoredFrameBannerPreviewFromBitmap(_bannerInnerBitmap, _bannerFrameColor, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY)) : _projectForm.Create3DColoredFrameBannerPreviewFromBitmap(_bannerInnerBitmap, _bannerFrameColor, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY));
				}
				if (_Flat2DImage)
				{
					_projectForm.picFlat2DImageBannerPreview.Image = (string.IsNullOrEmpty(_romFilePath) ? Utils.MakeGrayscale3((Bitmap)_projectForm.CreateFlat2DImageBannerPreviewFromBitmap(_bannerInnerBitmap, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY)) : _projectForm.CreateFlat2DImageBannerPreviewFromBitmap(_bannerInnerBitmap, _fitBannerByHeight, _bannerOffsetX, _bannerOffsetY));
				}
			}
		}

		private void RefreshFooterBannerView()
		{
			if (_projectForm != null)
			{
				if (_usingImportedFooterBanner)
				{
					_projectForm.picFooterBanner.Image = _importedFooterBanner;
				}
				else
				{
					_projectForm.picFooterBanner.Image = frmEditFooterBanner.GetBanner(_footerBannerFont1, _footerBannerFont2, _footerBannerText1, _footerBannerText2, _footerBannerTextBrightness);
				}
			}
		}
	}
}
