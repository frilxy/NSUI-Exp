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
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DamienG.Security.Cryptography;
using New_Super_Ultimate_Injector_for_3DS.CTR_Graphics;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.YLScsDrawing.Imaging.Filters;

namespace New_Super_Ultimate_Injector_for_3DS.FDS
{
	public class frmFDSInject : frmBaseProject
	{
		public static class FTXT
		{
			public static readonly Encoding E = Encoding.GetEncoding("ISO-8859-1");
		}

		public class FDSFile
		{
			private static byte[] Check = FTXT.E.GetBytes("FDS\u001a");

			private static byte[] CheckAlt = FTXT.E.GetBytes("\u0001*NI");

			public List<FDSDisk> Disks = new List<FDSDisk>();

			public byte[] ExtraData;

			public FDSFile(BinaryReader r)
			{
				byte[] first = r.ReadBytes(4);
				int num;
				if (first.SequenceEqual(Check))
				{
					num = r.ReadByte();
					ExtraData = r.ReadBytes(11);
				}
				else
				{
					if (!first.SequenceEqual(CheckAlt))
					{
						throw new InvalidOperationException("Bad Header!");
					}
					r.BaseStream.Seek(0L, SeekOrigin.Begin);
					num = (int)(r.BaseStream.Length / 65500);
					ExtraData = new byte[11];
				}
				if (r.BaseStream.Length - r.BaseStream.Position != num * 65500)
				{
					throw new InvalidOperationException("Bad File Length!");
				}
				while (num > 0)
				{
					Disks.Add(new FDSDisk(r));
					num--;
				}
			}

			public void Write(BinaryWriter w)
			{
				foreach (FDSDisk disk in Disks)
				{
					disk.Write(w);
				}
			}
		}

		public class FDSDisk
		{
			private static byte[] Check = FTXT.E.GetBytes("*NINTENDO-HVC*");

			public List<FDSChunk> Chunks = new List<FDSChunk>();

			public byte[] HeaderData;

			public byte[] ExtraData;

			public FDSDisk(BinaryReader r)
			{
				long num = r.BaseStream.Position + 65500;
				if (r.ReadByte() != 1)
				{
					throw new InvalidOperationException("Bad Block Code");
				}
				if (!r.ReadBytes(14).SequenceEqual(Check))
				{
					throw new InvalidOperationException("Bad Verification Code");
				}
				HeaderData = r.ReadBytes(41);
				if (r.ReadByte() != 2)
				{
					throw new InvalidOperationException("Bad Block Code");
				}
				for (int num2 = r.ReadByte(); num2 > 0; num2--)
				{
					Chunks.Add(new FDSChunk(r));
				}
				if (r.BaseStream.Position > num)
				{
					throw new InvalidOperationException("Disk too long");
				}
				long position = r.BaseStream.Position;
				while (true)
				{
					try
					{
						FDSChunk item = new FDSChunk(r)
						{
							Hidden = true
						};
						if (r.BaseStream.Position <= num)
						{
							Chunks.Add(item);
							position = r.BaseStream.Position;
							continue;
						}
					}
					catch
					{
					}
					break;
				}
				r.BaseStream.Seek(position, SeekOrigin.Begin);
				ExtraData = r.ReadBytes((int)(num - position));
			}

			public void Write(BinaryWriter w)
			{
				w.Write((byte)1);
				w.Write(Check);
				w.Write(HeaderData);
				w.Write(FTXT.E.GetBytes("??"));
				w.Write((byte)2);
				w.Write((byte)Chunks.Count((FDSChunk c) => !c.Hidden));
				ushort num = fds_crc(new byte[2]
				{
					2,
					(byte)Chunks.Count((FDSChunk c) => !c.Hidden)
				});
				w.Write((byte)(num & 0xFFu));
				w.Write((byte)((uint)(num >> 8) & 0xFFu));
				foreach (FDSChunk chunk in Chunks)
				{
					byte[] rawData = chunk.GetRawData();
					w.Write(rawData);
				}
				w.Write(ExtraData);
			}
		}

		public class FDSChunk
		{
			public enum FileKindE : byte
			{
				PRAM,
				CRAM,
				VRAM
			}

			public bool Hidden;

			public byte Number;

			public byte ID;

			public string Name;

			public ushort Address;

			public FileKindE FileKind;

			public byte[] Data;

			public FDSChunk(BinaryReader r)
			{
				if (r.ReadByte() != 3)
				{
					throw new InvalidOperationException("Bad Block Code");
				}
				Number = r.ReadByte();
				ID = r.ReadByte();
				Name = FTXT.E.GetString(r.ReadBytes(8));
				Address = r.ReadUInt16();
				int count = r.ReadUInt16();
				FileKind = (FileKindE)r.ReadByte();
				if (r.ReadByte() != 4)
				{
					throw new InvalidOperationException("Bad Block Code");
				}
				Data = r.ReadBytes(count);
			}

			public byte[] GetRawData()
			{
				List<byte> list = new List<byte>();
				list.Add(3);
				list.Add(Number);
				list.Add(ID);
				list.AddRange(FTXT.E.GetBytes(Name));
				list.Add((byte)(Address & 0xFFu));
				list.Add((byte)((uint)(Address >> 8) & 0xFFu));
				list.Add((byte)((uint)Data.Length & 0xFFu));
				list.Add((byte)((uint)(Data.Length >> 8) & 0xFFu));
				list.Add((byte)FileKind);
				ushort num = fds_crc(list.ToArray());
				list.Add((byte)(num & 0xFFu));
				list.Add((byte)((uint)(num >> 8) & 0xFFu));
				byte[] array = new byte[1 + Data.Length];
				array[0] = 4;
				array = Utils.ReplaceByOffset(array, Data, 1);
				list.AddRange(array);
				num = fds_crc(array);
				list.Add((byte)(num & 0xFFu));
				list.Add((byte)((uint)(num >> 8) & 0xFFu));
				return list.ToArray();
			}
		}

		public class FDSInspector
		{
		}

		public static readonly Color DEFAULT_BANNER_COLOR = Color.FromArgb(192, 192, 192);

		public static readonly Color DEFAULT_CART_COLOR = Color.FromArgb(229, 26, 26);

		public static readonly Size PIXEL_PERFECT_RESOLUTION = new Size(256, 240);

		public static readonly Size RECOMMENDED_RESOLUTION = new Size(284, 240);

		public new FDSProjectProperties ProjectProperties = new FDSProjectProperties();

		public static string[] CoreOptionsFCEUMM = new string[13]
		{
			"fceumm_region", "fceumm_aspect", "fceumm_palette", "fceumm_use_ntsc", "fceumm_nospritelimit", "fceumm_sndvolume", "fceumm_sndquality", "fceumm_swapduty", "fceumm_turbo_enable", "fceumm_turbo_delay",
			"fceumm_zapper_mode", "fceumm_show_crosshair", "fceumm_overclocking"
		};

		public static string[] CoreOptionsNestopia = new string[10] { "nestopia_blargg_ntsc_filter", "nestopia_palette", "nestopia_nospritelimit", "nestopia_overclock", "nestopia_fds_auto_insert", "nestopia_aspect", "nestopia_genie_distortion", "nestopia_favored_system", "nestopia_ram_power_state", "nestopia_turbo_pulse" };

		public static string[] CoreOptionsVirtuaNES3DS = new string[5] { "virtuanes_font", "virtuanes_vol", "virtuanes_frameskips", "virtuanes_framerate", "virtuanes_allSprites" };

		public bool DoRefresh = true;

		private IContainer components;

		public GroupBox groupCIAIconAndName;

		public GroupBox groupGameInformation;

		public Label lblGameYear;

		public Label lblGameDeveloperPublisher;

		public Label lblGameName;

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

		public Panel panelImportedBanner;

		public Label lblImportedBanner;

		public Panel panel3DNESBanner;

		public Panel panel3DFamicomBanner;

		public Panel panel3DFamicomDiskSystemBanner;

		public Panel panel3DColoredFrameBanner;

		public Panel panelFlat2DImageBanner;

		public PictureBox pic3DNESBannerPreview;

		public Button btnDownloadTitleScreenBanner;

		public Button btnLoadBanner;

		public Panel panel3;

		public RadioButton radFitBannerByHeight;

		public RadioButton radFitBannerByWidth;

		public PictureBox picFooterBanner;

		public PictureBox pic3DFamicomBannerPreview;

		public PictureBox pic3DFamicomDiskSystemBannerPreview;

		public PictureBox picFlat2DImageBannerPreview;

		public PictureBox pic3DColoredFrameBannerPreview;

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

		public TrackBar trkBannerOffsetY;

		public TrackBar trkBannerOffsetX;

		public Label lblCIAMinorVersion;

		public Label lblCIAMicroVersion;

		public TextBox txtCIAMicroVersion;

		public TextBox txtCIAMinorVersion;

		public Label lblCurrentROM;

		public Label lblCurrentVCPatchFile;

		public CheckBox chkVCPatch;

		public CheckBox chkHideFromActivityLog;

		public Button btnChangeCartColor;

		public CheckBox chkEnableDownloadPlay;

		public static ushort fds_crc(byte[] data)
		{
			ushort num = 32768;
			for (int i = 0; i < data.Length + 2; i++)
			{
				uint num2 = (uint)((i < data.Length) ? data[i] : 0);
				for (int j = 0; j < 8; j++)
				{
					uint num3 = (num2 >> j) & 1u;
					int num4 = num & 1;
					num = (ushort)((num >> 1) | (num3 << 15));
					if (num4 != 0)
					{
						num = (ushort)(num ^ 0x8408u);
					}
				}
			}
			return num;
		}

		private static byte[] FDSToQD(byte[] romFile)
		{
			MemoryStream memoryStream = new MemoryStream();
			FDSFile fDSFile = new FDSFile(new BinaryReader(new MemoryStream(romFile)));
			BinaryWriter w = new BinaryWriter(memoryStream);
			fDSFile.Write(w);
			return memoryStream.ToArray();
		}

		private static byte[] GetDLPChild(byte[] romBinary, byte[] iconBinary, string titleID, string productCode, FDSProjectProperties projectProperties)
		{
			if (romBinary == null)
			{
				return null;
			}
			string text = Utils.PrepareAndGetTempFolder();
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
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
			File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_nes_vc_dlp_child);
			Directory.CreateDirectory(text + "\\extracted");
			Process process = Process.Start(new ProcessStartInfo(text + "\\ctrtool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text,
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "--content=DecryptedApp \"base.cia\""
			});
			process.WaitForExit();
			process.StandardError.ReadToEnd();
			_ = process.ExitCode;
			process.Close();
			File.Move(directoryInfo.GetFiles("DecryptedApp.0000.*")[0].FullName, text + "\\extracted\\DecryptedPartition0.bin");
			Process process2 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf cxi DecryptedPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs DecryptedExeFS.bin --romfs DecryptedRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin"
			});
			process2.WaitForExit();
			process2.StandardError.ReadToEnd();
			_ = process2.ExitCode;
			process2.Close();
			File.Delete(text + "\\base.cia");
			File.Delete(text + "\\extracted\\DecryptedPartition0.bin");
			Process process3 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xutf exefs DecryptedExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin"
			});
			process3.WaitForExit();
			process3.StandardError.ReadToEnd();
			_ = process3.ExitCode;
			process3.Close();
			Process process4 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-xtf romfs DecryptedRomFS.bin --romfs-dir ExtractedRomFS"
			});
			process4.WaitForExit();
			process4.StandardError.ReadToEnd();
			_ = process4.ExitCode;
			process4.Close();
			byte[] destinationArray = new byte[Resources.rom_bin_fds_qd.Length + romBinary.Length];
			Array.Copy(Resources.rom_bin_fds_qd, destinationArray, Resources.rom_bin_fds_qd.Length);
			Array.Copy(romBinary, 0, destinationArray, Resources.rom_bin_fds_qd.Length, romBinary.Length);
			File.Delete(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin");
			File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin", romBinary);
			int width = projectProperties.ContentOptions.ScreenSize.Width;
			int height = projectProperties.ContentOptions.ScreenSize.Height;
			string config_ini_nes_vc_new = Resources.config_ini_nes_vc_new;
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("Width = XXX", "Width = " + width);
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("Height = XXX", "Height = " + height);
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("DarkEnable0 = X", "DarkEnable0 = " + (projectProperties.ContentOptions.DarkFilter ? "1" : "0"));
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("ClipUp = X", "ClipUp = " + ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 1 : projectProperties.ContentOptions.OverscanCropInfo.ClipUp));
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("ClipDown = X", "ClipDown = " + ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 1 : projectProperties.ContentOptions.OverscanCropInfo.ClipDown));
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("ClipLeft = X", "ClipLeft = " + (projectProperties.ContentOptions.OverscanCropInfo.Enable ? projectProperties.ContentOptions.OverscanCropInfo.ClipLeft : 0));
			config_ini_nes_vc_new = config_ini_nes_vc_new.Replace("ClipRight = X", "ClipRight = " + (projectProperties.ContentOptions.OverscanCropInfo.Enable ? projectProperties.ContentOptions.OverscanCropInfo.ClipRight : 0));
			File.Delete(text + "\\extracted\\ExtractedRomFS\\config.ini");
			File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\config.ini", config_ini_nes_vc_new);
			byte[] dataToModify = File.ReadAllBytes(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc");
			float value = Math.Max((float)(width + 58) / 2f, 172f);
			dataToModify = Utils.ReplaceByOffset(dataToModify, BitConverter.GetBytes(value), 16372);
			File.Delete(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc");
			File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc", dataToModify);
			byte[] dataToModify2 = File.ReadAllBytes(text + "\\extracted\\ExtractedExeFS\\code.bin");
			byte[] dataWithReplacer = new byte[10] { 46, 98, 99, 108, 105, 109, 0, 0, 0, 0 };
			dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 84178);
			dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 84217);
			dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 84242);
			dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 84281);
			File.Delete(text + "\\extracted\\ExtractedExeFS\\code.bin");
			File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\code.bin", dataToModify2);
			File.Delete(text + "\\extracted\\ExtractedExeFS\\icon.icn");
			File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\icon.icn", iconBinary);
			byte[] array = Utils.StringToByteArray("0" + titleID);
			byte[] bytes = Encoding.ASCII.GetBytes(constants.product_code_prefix_fds + productCode);
			array = new byte[3]
			{
				array[2],
				array[1],
				array[0]
			};
			byte[] dataToModify3 = File.ReadAllBytes(text + "\\extracted\\DecryptedExHeader.bin");
			dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array, 457);
			dataToModify3[459] &= 15;
			dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array, 513);
			dataToModify3[515] &= 15;
			File.WriteAllBytes(text + "\\extracted\\DecryptedExHeader.bin", dataToModify3);
			dataToModify3 = File.ReadAllBytes(text + "\\extracted\\HeaderNCCH0.bin");
			dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array, 265);
			dataToModify3[267] &= 15;
			dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array, 281);
			dataToModify3[283] &= 15;
			dataToModify3 = Utils.ReplaceByOffset(dataToModify3, bytes, 336);
			File.WriteAllBytes(text + "\\extracted\\HeaderNCCH0.bin", dataToModify3);
			Process process5 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf romfs CustomRomFS.bin --romfs-dir ExtractedRomFS"
			});
			process5.WaitForExit();
			process5.StandardError.ReadToEnd();
			_ = process5.ExitCode;
			process5.Close();
			Process process6 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf exefs CustomExeFS.bin --exefs-dir ExtractedExeFS --header HeaderExeFS.bin"
			});
			process6.WaitForExit();
			process6.StandardError.ReadToEnd();
			_ = process6.ExitCode;
			process6.Close();
			Process process7 = Process.Start(new ProcessStartInfo(text + "\\3dstool.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-ctf cxi CustomPartition0.bin --header HeaderNCCH0.bin --exh DecryptedExHeader.bin --exefs CustomExeFS.bin --romfs CustomRomFS.bin --logo LogoLZ.bin --plain PlainRGN.bin"
			});
			process7.WaitForExit();
			process7.StandardError.ReadToEnd();
			_ = process7.ExitCode;
			process7.Close();
			Process process8 = Process.Start(new ProcessStartInfo(text + "\\makerom.exe")
			{
				CreateNoWindow = true,
				WorkingDirectory = text + "\\extracted",
				UseShellExecute = false,
				RedirectStandardError = true,
				Arguments = "-f cia -content CustomPartition0.bin:0:0x00 -o child.cia"
			});
			process8.WaitForExit();
			process8.StandardError.ReadToEnd();
			_ = process8.ExitCode;
			process8.Close();
			byte[] result = File.ReadAllBytes(text + "\\extracted\\child.cia");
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

		public override bool RequestSave()
		{
			return PlatformCommonUtils.SaveProjectIntoLibrary(this);
		}

		public override PlatformCommonUtils.ExportCIAResult RequestExportCIA()
		{
			if (PlatformCommonUtils.CheckBios(ProjectProperties))
			{
				PlatformCommonUtils.ExportCIAResult exportCIAResult = PlatformCommonUtils.ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = strings.dialog_filter_cia;
				saveFileDialog.InitialDirectory = ((!string.IsNullOrEmpty(ProjectProperties.LastCIAExportName)) ? Path.GetDirectoryName(ProjectProperties.LastCIAExportName) : (string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportCIAFDS) ? "" : PlatformCommonUtils.ApplicationSettings.LastPathExportCIAFDS));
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
						PlatformCommonUtils.ApplicationSettings.LastPathExportCIAFDS = Path.GetDirectoryName(saveFileDialog.FileName);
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
			NsuiMessageBox.Show(string.Format(strings.error_bios_not_specified, PlatformCommonUtils.GetConsoleNameFromPlatform(ProjectProperties.Platform)), constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			return PlatformCommonUtils.ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
		}

		public override bool CanExportCIA()
		{
			return PlatformCommonUtils.CanExportCIA(ProjectProperties);
		}

		public frmFDSInject()
		{
			InitializeComponent();
			Text = strings.default_project_name_fds;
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
			chkEnableDownloadPlay.Text = strings.injector_enable_download_play_checkbox;
			chkIPSPatch.Text = strings.injector_apply_ips_patch_checkbox;
			chkVCPatch.Text = strings.injector_apply_vc_patch_checkbox;
			comboBannerStyle.Items.Add(strings.banner_style_famicom_disk_system_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_famicom_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_usa_nes_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_3d_frame_with_color_listitem);
			comboBannerStyle.Items.Add(strings.banner_style_flat_image_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_fds_vc_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_nes_virtuanes_for_3ds_forwarder);
			comboInjectionMethod.Items.Add(strings.injection_method_nes_retroarch_fceumm_forwarder_listitem);
			comboInjectionMethod.Items.Add(strings.injection_method_nes_retroarch_nestopia_forwarder_listitem);
			groupCIABanner.Text = strings.injector_cia_banner_groupbox;
			groupCIAHeaderOptions.Text = strings.injector_cia_header_groupbox;
			groupCIAIconAndName.Text = strings.injector_cia_metadata_groupbox;
			groupContentOptions.Text = strings.injector_content_options_groupbox;
			groupGameInformation.Text = strings.injector_game_information_groupbox;
			groupGamePatches.Text = strings.injector_game_patches_groupbox;
			label1.Text = constants.product_code_prefix_fds;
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
			ProjectProperties.Platform = Platform.PLATFORM_FDS;
			if (base.GameOnLibrary == null)
			{
				TrySetFooterBannerFont(out var font, out var font2, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[1].Name, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[1].Size, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont1[1].Style, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[1].Name, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[1].Size, PlatformCommonUtils.ApplicationSettings.DefaultBannerFont2[1].Style);
				_ = -1;
				ProjectProperties.ROMFilePath = "";
				ProjectProperties.LastCIAExportName = "";
				ProjectProperties.ROMFileRaw = null;
				ProjectProperties.ImportedIconBinary = null;
				ProjectProperties.UsingImportedIconBinary = false;
				ProjectProperties.IconFrameStyle = PlatformCommonUtils.ApplicationSettings.DefaultIconFrameStyle[1];
				ProjectProperties.FitIconByHeight = PlatformCommonUtils.ApplicationSettings.DefaultIconFit[1] == ApplicationSettings.FitStyle.FIT_HEIGHT;
				ProjectProperties.IconInnerBitmap = null;
				ProjectProperties.ImportedBannerBinary = null;
				ProjectProperties.UsingImportedBannerBinary = false;
				ProjectProperties.BannerFrameStyle = (FDSBannerFrameStyle)PlatformCommonUtils.ApplicationSettings.DefaultBannerFrameStyle[1];
				ProjectProperties.BannerFrameColor = PlatformCommonUtils.ApplicationSettings.DefaultBannerColor[1];
				ProjectProperties.BannerCartColor = PlatformCommonUtils.ApplicationSettings.DefaultCartColorFDS;
				ProjectProperties.FitBannerByHeight = PlatformCommonUtils.ApplicationSettings.DefaultBannerFit[1] == ApplicationSettings.FitStyle.FIT_HEIGHT;
				ProjectProperties.BannerInnerBitmap = null;
				ProjectProperties.ImportedFooterBanner = null;
				ProjectProperties.UsingImportedFooterBanner = false;
				ProjectProperties.FooterBannerText1 = "";
				ProjectProperties.FooterBannerText2 = "";
				ProjectProperties.FooterBannerFont1 = font;
				ProjectProperties.FooterBannerFont2 = font2;
				ProjectProperties.FooterBannerTextBrightness = PlatformCommonUtils.ApplicationSettings.DefaultBannerTextBrightness[1];
				ProjectProperties.VirtualConsoleInjectable = true;
				ProjectProperties.ContentOptions = new ContentOptions(PlatformCommonUtils.ApplicationSettings.DefaultScreenSize[1], new Mapping3DS(PlatformCommonUtils.ApplicationSettings.DefaultButtonsLayout[1]), PlatformCommonUtils.ApplicationSettings.DefaultBottomScreenImage[1].Item1, PlatformCommonUtils.ApplicationSettings.DefaultEnableRewindFeature[1], PlatformCommonUtils.ApplicationSettings.DefaultEnableSuspendPoint[1], PlatformCommonUtils.ApplicationSettings.DefaultEnableBilinearFilter[1], !PlatformCommonUtils.ApplicationSettings.DefaultDisableDarkFilter[1], new CoreOptions(PlatformCommonUtils.ApplicationSettings.DefaultCoreOptions[1]), 0, PlatformCommonUtils.ApplicationSettings.DefaultBorderImage[1].Item1, ContentOptions.ColorizationMode.MODE_OLD, null, null, null, null, null, showPowerLED: true, Color.Empty, byte.MaxValue, ContentOptions.ColorConfig.MODE_ORIGINAL, 0, applySleepPatch: false, applyRebootPatch: false, null, null, null, PlatformCommonUtils.ApplicationSettings.DefaultOverscanCropInfoFDS);
				ProjectProperties.InjectionMethod = (FDSInjectionMethod)PlatformCommonUtils.ApplicationSettings.DefaultInjectionMethod[1];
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
				ProjectProperties.EnableDownloadPlay = PlatformCommonUtils.ApplicationSettings.DefaultEnableDownloadPlayFDS;
			}
		}

		public override int LoadROM(string fileName)
		{
			bool flag = CheckROMVCCompatibility(fileName);
			ProjectProperties.VirtualConsoleInjectable = flag;
			if (!flag)
			{
				if (ProjectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE)
				{
					ProjectProperties.InjectionMethod = FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER;
				}
				NsuiMessageBox.Show(strings.warning_rom_not_supported_by_vc, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				NsuiMessageBox.Show(strings.send_rom_info_for_better_vc_compatibility, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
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
			return 1;
		}

		public static PlatformCommonUtils.ExportCIAResult ExportCIA(FDSProjectProperties projectProperties, string pathCIA)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(pathCIA);
				string text = Utils.PrepareAndGetTempFolder();
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				FDSInjectionMethod injectionMethod = projectProperties.InjectionMethod;
				bool flag = false;
				bool disableSaveDataBackups = false;
				switch (injectionMethod)
				{
				case FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					flag = true;
					break;
				case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
					flag = projectProperties.ContentOptions.AutomaticSaveAndLoad;
					disableSaveDataBackups = true;
					break;
				default:
					throw new Exception("Not implemented.");
				}
				byte[] array = (projectProperties.UsingImportedIconBinary ? PlatformCommonUtils.ApplyFlags(projectProperties.ImportedIconBinary, flag, !projectProperties.HideFromActivityLog, disableSaveDataBackups, new3DSExclusive: false) : PlatformCommonUtils.CreateIconBinary(projectProperties.CIALongName, projectProperties.CIAShortName, projectProperties.CIAPublisher, PlatformCommonUtils.CreateIcon24FromBitmap(projectProperties.IconInnerBitmap, projectProperties.IconFrameStyle, projectProperties.FitIconByHeight, projectProperties.Platform), PlatformCommonUtils.CreateIcon48FromBitmap(projectProperties.IconInnerBitmap, projectProperties.IconFrameStyle, projectProperties.FitIconByHeight, projectProperties.Platform), flag, !projectProperties.HideFromActivityLog, disableSaveDataBackups, new3DSExclusive: false));
				byte[] bytes = (projectProperties.UsingImportedBannerBinary ? projectProperties.ImportedBannerBinary : CreateBannerBinary(projectProperties));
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
				case FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE:
					File.WriteAllBytes(text + "\\base.cia", projectProperties.EnableDownloadPlay ? Resources.base_cia_nes_vc_dlp_parent : Resources.base_cia_nes_vc);
					break;
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_nes_fceumm);
					break;
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_nes_nestopia);
					break;
				case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
					File.WriteAllBytes(text + "\\base.cia", Resources.base_cia_nes_virtuanes_for_3ds);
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
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					File.Move(directoryInfo.GetFiles("DecryptedApp.0002.*")[0].FullName, text + "\\extracted\\DecryptedPartition2.bin");
				}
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
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
					processStartInfo.CreateNoWindow = true;
					processStartInfo.WorkingDirectory = text + "\\extracted";
					processStartInfo.UseShellExecute = false;
					processStartInfo.RedirectStandardError = true;
					processStartInfo.Arguments = "-xtf cfa DecryptedPartition2.bin --header HeaderNCCH2.bin --romfs DecryptedDownloadPlay.bin";
					process = Process.Start(processStartInfo);
					text2 = process.StandardError.ReadToEnd();
					process.WaitForExit();
					ToolLog.Record(process, text2);
					exitCode = process.ExitCode;
					process.Close();
				}
				File.Delete(text + "\\base.cia");
				File.Delete(text + "\\extracted\\DecryptedPartition0.bin");
				if (File.Exists(text + "\\extracted\\DecryptedPartition2.bin"))
				{
					File.Delete(text + "\\extracted\\DecryptedPartition2.bin");
				}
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
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
					processStartInfo.CreateNoWindow = true;
					processStartInfo.WorkingDirectory = text + "\\extracted";
					processStartInfo.UseShellExecute = false;
					processStartInfo.RedirectStandardError = true;
					processStartInfo.Arguments = "-xtf romfs DecryptedDownloadPlay.bin --romfs-dir ExtractedDownloadPlay";
					process = Process.Start(processStartInfo);
					text2 = process.StandardError.ReadToEnd();
					process.WaitForExit();
					ToolLog.Record(process, text2);
					exitCode = process.ExitCode;
					process.Close();
				}
				byte[] array2 = new byte[projectProperties.ROMFileRaw.Length];
				Array.Copy(projectProperties.ROMFileRaw, array2, projectProperties.ROMFileRaw.Length);
				if (projectProperties.UsingIPSPatch)
				{
					foreach (byte[] iPSPatch in projectProperties.IPSPatches)
					{
						File.WriteAllBytes(text + "\\uips.exe", Resources.tool_uips);
						File.WriteAllBytes(text + "\\rom.bin", array2);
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
						array2 = File.ReadAllBytes(text + "\\rom.bin");
						File.Delete(text + "\\rom.bin");
						File.Delete(text + "\\uips.exe");
					}
				}
				switch (injectionMethod)
				{
				case FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				{
					array2 = FDSToQD(array2);
					byte[] array3 = new byte[Resources.rom_bin_fds_qd.Length + array2.Length];
					Array.Copy(Resources.rom_bin_fds_qd, array3, Resources.rom_bin_fds_qd.Length);
					Array.Copy(array2, 0, array3, Resources.rom_bin_fds_qd.Length, array2.Length);
					File.Delete(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin");
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom\\rom.bin", array3);
					if (projectProperties.UsingVCPatch)
					{
						File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom.bin.patch", projectProperties.VCPatch);
					}
					break;
				}
				case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\rom" + Path.GetExtension(projectProperties.ROMFilePath).ToLower(), array2);
					break;
				}
				if ((uint)(injectionMethod - 1) <= 2u)
				{
					File.Copy(PlatformCommonUtils.ApplicationSettings.FDSBios, text + "\\extracted\\ExtractedRomFS\\disksys.rom");
				}
				if ((uint)(injectionMethod - 1) <= 2u && projectProperties.ContentOptions.BottomScreenImage != null)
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
				string text3 = "fds_" + projectProperties.CIATitleID.ToLower() + "_" + PlatformCommonUtils.GetSafeGameName(projectProperties.CIAShortName);
				int width = projectProperties.ContentOptions.ScreenSize.Width;
				int height = projectProperties.ContentOptions.ScreenSize.Height;
				switch (injectionMethod)
				{
				case FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE:
				{
					string template_virtuanes_3ds_cfg = Resources.config_ini_nes_vc_new;
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("Width = XXX", "Width = " + width);
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("Height = XXX", "Height = " + height);
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("DarkEnable0 = X", "DarkEnable0 = " + (projectProperties.ContentOptions.DarkFilter ? "1" : "0"));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ClipUp = X", "ClipUp = " + ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 1 : projectProperties.ContentOptions.OverscanCropInfo.ClipUp));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ClipDown = X", "ClipDown = " + ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 1 : projectProperties.ContentOptions.OverscanCropInfo.ClipDown));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ClipLeft = X", "ClipLeft = " + (projectProperties.ContentOptions.OverscanCropInfo.Enable ? projectProperties.ContentOptions.OverscanCropInfo.ClipLeft : 0));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ClipRight = X", "ClipRight = " + (projectProperties.ContentOptions.OverscanCropInfo.Enable ? projectProperties.ContentOptions.OverscanCropInfo.ClipRight : 0));
					File.Delete(text + "\\extracted\\ExtractedRomFS\\config.ini");
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\config.ini", template_virtuanes_3ds_cfg);
					byte[] dataToModify = File.ReadAllBytes(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc");
					float value = Math.Max((float)(width + 58) / 2f, 172f);
					dataToModify = Utils.ReplaceByOffset(dataToModify, BitConverter.GetBytes(value), 16372);
					File.Delete(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc");
					File.WriteAllBytes(text + "\\extracted\\ExtractedRomFS\\VCM\\HVCVCM\\ctrl_change\\layout.arc", dataToModify);
					break;
				}
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
				{
					string template_virtuanes_3ds_cfg = frmBaseProject.GetRetroArchConfig(projectProperties.ContentOptions, text3, PIXEL_PERFECT_RESOLUTION, Platform.PLATFORM_FDS, checkOverscan: true);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch.cfg", template_virtuanes_3ds_cfg);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\internal_name.txt", text3);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\rom_path.txt", "romfs:/rom" + Path.GetExtension(projectProperties.ROMFilePath).ToLower());
					break;
				}
				case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
				{
					string template_virtuanes_3ds_cfg = Resources.template_virtuanes_3ds_cfg;
					string template_virtuanes_rom_cfg = Resources.template_virtuanes_rom_cfg;
					bool flag2 = false;
					width = projectProperties.ContentOptions.ScreenSize.Width;
					height = projectProperties.ContentOptions.ScreenSize.Height;
					if ((width != PIXEL_PERFECT_RESOLUTION.Width || height != PIXEL_PERFECT_RESOLUTION.Height) && (width != RECOMMENDED_RESOLUTION.Width || height != RECOMMENDED_RESOLUTION.Height) && (width != 400 || height != 240))
					{
						width = RECOMMENDED_RESOLUTION.Width;
						height = RECOMMENDED_RESOLUTION.Height;
					}
					flag2 = (width != PIXEL_PERFECT_RESOLUTION.Width || height != PIXEL_PERFECT_RESOLUTION.Height) && ((width == RECOMMENDED_RESOLUTION.Width && height == RECOMMENDED_RESOLUTION.Height) || ((width == 400 && height == 240) ? true : false));
					int num = ((width == PIXEL_PERFECT_RESOLUTION.Width && height == PIXEL_PERFECT_RESOLUTION.Height) ? (projectProperties.ContentOptions.OverscanCropInfo.Enable ? ((projectProperties.ContentOptions.OverscanCropInfo.OverscanH && projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 3 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? 2 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanV ? 1 : 0))) : 0) : ((width == RECOMMENDED_RESOLUTION.Width && height == RECOMMENDED_RESOLUTION.Height) ? ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 4 : ((flag2 && projectProperties.ContentOptions.OverscanCropInfo.StretchToFill) ? ((projectProperties.ContentOptions.OverscanCropInfo.OverscanH && projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 10 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? 8 : ((!projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 4 : 6))) : ((projectProperties.ContentOptions.OverscanCropInfo.OverscanH && projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 9 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? 7 : ((!projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 4 : 5))))) : ((width == 400 && height == 240) ? ((!projectProperties.ContentOptions.OverscanCropInfo.Enable) ? 11 : ((flag2 && projectProperties.ContentOptions.OverscanCropInfo.StretchToFill) ? ((projectProperties.ContentOptions.OverscanCropInfo.OverscanH && projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 17 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? 15 : ((!projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 11 : 13))) : ((projectProperties.ContentOptions.OverscanCropInfo.OverscanH && projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 16 : (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? 14 : ((!projectProperties.ContentOptions.OverscanCropInfo.OverscanV) ? 11 : 12))))) : 0)));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ScreenStretch=X", "ScreenStretch=" + num);
					num = 0;
					switch (projectProperties.ContentOptions.CoreOptions["virtuanes_font"])
					{
					case "Tempesta":
						num = 0;
						break;
					case "Ronda":
						num = 1;
						break;
					case "Arial":
						num = 2;
						break;
					}
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("Font=X", "Font=" + num);
					num = 4;
					switch (projectProperties.ContentOptions.CoreOptions["virtuanes_vol"])
					{
					case "100% Default volume":
						num = 0;
						break;
					case "125%":
						num = 1;
						break;
					case "150%":
						num = 2;
						break;
					case "175%":
						num = 3;
						break;
					case "200%":
						num = 4;
						break;
					case "225%":
						num = 5;
						break;
					case "250%":
						num = 6;
						break;
					case "275%":
						num = 7;
						break;
					case "300%":
						num = 8;
						break;
					}
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("Vol=X", "Vol=" + num);
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("Vol=X", "Vol=" + num);
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("AutoSavestate=X", "AutoSavestate=" + (projectProperties.ContentOptions.AutomaticSaveAndLoad ? 1 : 0));
					Mapping3DS mapping3DS = Mapping3DS.RemoveInvalidMappingsForVirtuaNES(projectProperties.ContentOptions.ButtonsLayout);
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapA_0=X", "ButtonMapA_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonA));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapA_0=X", "ButtonMapA_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonA));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapB_0=X", "ButtonMapB_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonB));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapB_0=X", "ButtonMapB_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonB));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapX_0=X", "ButtonMapX_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonX));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapX_0=X", "ButtonMapX_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonX));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapY_0=X", "ButtonMapY_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonY));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapY_0=X", "ButtonMapY_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonY));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapL_0=X", "ButtonMapL_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonL));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapL_0=X", "ButtonMapL_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonL));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapR_0=X", "ButtonMapR_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonR));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapR_0=X", "ButtonMapR_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonR));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapZL_0=X", "ButtonMapZL_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonZL));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapZL_0=X", "ButtonMapZL_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonZL));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapZR_0=X", "ButtonMapZR_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonZR));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapZR_0=X", "ButtonMapZR_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonZR));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapSELECT_0=X", "ButtonMapSELECT_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonSelect));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapSELECT_0=X", "ButtonMapSELECT_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonSelect));
					template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMapSTART_0=X", "ButtonMapSTART_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonStart));
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMapSTART_0=X", "ButtonMapSTART_0=" + Mapping3DS.RetroArchMappingToVirtuaNES(mapping3DS.ButtonStart));
					bool flag3 = false;
					foreach (PropertyInfo item in from p in mapping3DS.GetType().GetProperties()
						where !p.GetGetMethod().GetParameters().Any()
						select p)
					{
						if ((string)item.GetValue(mapping3DS, null) == "ButtonMappingDisableFramelimitHold")
						{
							flag3 = true;
							template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingDisableFramelimitHold_0=X", "ButtonMappingDisableFramelimitHold_0=" + Mapping3DS.ButtonTo3DSBitmask(item.Name));
							template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingDisableFramelimitHold=X", "ButtonMappingDisableFramelimitHold=" + Mapping3DS.ButtonTo3DSBitmask(item.Name));
							break;
						}
					}
					if (!flag3)
					{
						template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingDisableFramelimitHold_0=X", "ButtonMappingDisableFramelimitHold_0=" + 0);
					}
					if (!flag3)
					{
						template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingDisableFramelimitHold=X", "ButtonMappingDisableFramelimitHold=" + 0);
					}
					flag3 = false;
					foreach (PropertyInfo item2 in from p in mapping3DS.GetType().GetProperties()
						where !p.GetGetMethod().GetParameters().Any()
						select p)
					{
						if ((string)item2.GetValue(mapping3DS, null) == "ButtonMappingOpenEmulatorMenu")
						{
							flag3 = true;
							template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingOpenEmulatorMenu_0=X", "ButtonMappingOpenEmulatorMenu_0=" + Mapping3DS.ButtonTo3DSBitmask(item2.Name));
							template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingOpenEmulatorMenu=X", "ButtonMappingOpenEmulatorMenu=" + Mapping3DS.ButtonTo3DSBitmask(item2.Name));
							break;
						}
					}
					if (!flag3)
					{
						template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingOpenEmulatorMenu_0=X", "ButtonMappingOpenEmulatorMenu_0=" + 0);
					}
					if (!flag3)
					{
						template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingOpenEmulatorMenu=X", "ButtonMappingOpenEmulatorMenu=" + 0);
					}
					flag3 = false;
					foreach (PropertyInfo item3 in from p in mapping3DS.GetType().GetProperties()
						where !p.GetGetMethod().GetParameters().Any()
						select p)
					{
						if ((string)item3.GetValue(mapping3DS, null) == "ButtonMappingInsertCoin1")
						{
							flag3 = true;
							template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingInsertCoin1=X", "ButtonMappingInsertCoin1=" + Mapping3DS.ButtonTo3DSBitmask(item3.Name));
							template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingInsertCoin1=X", "ButtonMappingInsertCoin1=" + Mapping3DS.ButtonTo3DSBitmask(item3.Name));
							break;
						}
					}
					if (!flag3)
					{
						template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingInsertCoin1=X", "ButtonMappingInsertCoin1=" + 0);
					}
					if (!flag3)
					{
						template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingInsertCoin1=X", "ButtonMappingInsertCoin1=" + 0);
					}
					flag3 = false;
					foreach (PropertyInfo item4 in from p in mapping3DS.GetType().GetProperties()
						where !p.GetGetMethod().GetParameters().Any()
						select p)
					{
						if ((string)item4.GetValue(mapping3DS, null) == "ButtonMappingInsertCoin2")
						{
							flag3 = true;
							template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingInsertCoin2=X", "ButtonMappingInsertCoin2=" + Mapping3DS.ButtonTo3DSBitmask(item4.Name));
							template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingInsertCoin2=X", "ButtonMappingInsertCoin2=" + Mapping3DS.ButtonTo3DSBitmask(item4.Name));
							break;
						}
					}
					if (!flag3)
					{
						template_virtuanes_3ds_cfg = template_virtuanes_3ds_cfg.Replace("ButtonMappingInsertCoin2=X", "ButtonMappingInsertCoin2=" + 0);
					}
					if (!flag3)
					{
						template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("ButtonMappingInsertCoin2=X", "ButtonMappingInsertCoin2=" + 0);
					}
					num = 1;
					switch (projectProperties.ContentOptions.CoreOptions["virtuanes_frameskips"])
					{
					case "disable":
						num = 0;
						break;
					case "max 1 consecutive skipped frame":
						num = 1;
						break;
					case "max 2 consecutive skipped frames":
						num = 2;
						break;
					case "max 3 consecutive skipped frames":
						num = 3;
						break;
					case "max 4 consecutive skipped frames":
						num = 4;
						break;
					}
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("Frameskips=X", "Frameskips=" + num);
					num = 0;
					switch (projectProperties.ContentOptions.CoreOptions["virtuanes_framerate"])
					{
					case "Default based on ROM":
						num = 0;
						break;
					case "50 FPS":
						num = 1;
						break;
					case "60 FPS":
						num = 2;
						break;
					}
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("Framerate=X", "Framerate=" + num);
					num = 0;
					string text4 = projectProperties.ContentOptions.CoreOptions["virtuanes_allSprites"];
					if (!(text4 == "Hardware Accurate"))
					{
						if (text4 == "Better Visuals")
						{
							num = 1;
						}
					}
					else
					{
						num = 0;
					}
					template_virtuanes_rom_cfg = template_virtuanes_rom_cfg.Replace("AllSprites=X", "AllSprites=" + num);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\virtuanes_3ds.cfg", template_virtuanes_3ds_cfg.Replace("\r\n", "\n"));
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\rom.cfg", template_virtuanes_rom_cfg.Replace("\r\n", "\n"));
					if (projectProperties.ContentOptions.BorderImage != null)
					{
						projectProperties.ContentOptions.BorderImage.Save(text + "\\extracted\\ExtractedRomFS\\border.png");
					}
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\internal_name.txt", text3);
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\rom_path.txt", "romfs:/rom" + Path.GetExtension(projectProperties.ROMFilePath).ToLower());
					break;
				}
				}
				List<string> list = new List<string>();
				switch (injectionMethod)
				{
				case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
				{
					list = CoreOptionsFCEUMM.ToList();
					string coreOptions = frmBaseProject.GetCoreOptions(projectProperties.ContentOptions.CoreOptions, list);
					if (projectProperties.ContentOptions.OverscanCropInfo.Enable)
					{
						coreOptions = coreOptions + "fceumm_overscan_h = \"" + (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? "enabled" : "disabled") + "\"\n";
						coreOptions = coreOptions + "fceumm_overscan_v = \"" + (projectProperties.ContentOptions.OverscanCropInfo.OverscanV ? "enabled" : "disabled") + "\"\n";
					}
					else
					{
						coreOptions += "fceumm_overscan_h = \"disabled\"\n";
						coreOptions += "fceumm_overscan_v = \"disabled\"\n";
					}
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch-core-options.cfg", coreOptions);
					break;
				}
				case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
				{
					list = CoreOptionsNestopia.ToList();
					string coreOptions = frmBaseProject.GetCoreOptions(projectProperties.ContentOptions.CoreOptions, list);
					if (projectProperties.ContentOptions.OverscanCropInfo.Enable)
					{
						coreOptions = coreOptions + "nestopia_overscan_h = \"" + (projectProperties.ContentOptions.OverscanCropInfo.OverscanH ? "enabled" : "disabled") + "\"\n";
						coreOptions = coreOptions + "nestopia_overscan_v = \"" + (projectProperties.ContentOptions.OverscanCropInfo.OverscanV ? "enabled" : "disabled") + "\"\n";
					}
					else
					{
						coreOptions += "nestopia_overscan_h = \"disabled\"\n";
						coreOptions += "nestopia_overscan_v = \"disabled\"\n";
					}
					File.WriteAllText(text + "\\extracted\\ExtractedRomFS\\retroarch-core-options.cfg", coreOptions);
					break;
				}
				}
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					byte[] dLPChild = GetDLPChild(array2, array, projectProperties.CIATitleID, projectProperties.CIAProductCode, projectProperties);
					File.Delete(text + "\\extracted\\ExtractedDownloadPlay\\00040001000d3700.cia");
					File.WriteAllBytes(text + "\\extracted\\ExtractedDownloadPlay\\000400010" + projectProperties.CIATitleID.ToLower() + "00.cia", dLPChild);
				}
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE)
				{
					byte[] dataToModify2 = File.ReadAllBytes(text + "\\extracted\\ExtractedExeFS\\code.bin");
					byte[] dataWithReplacer = new byte[10] { 46, 98, 99, 108, 105, 109, 0, 0, 0, 0 };
					if (projectProperties.EnableDownloadPlay)
					{
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57870);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57909);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57934);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57973);
					}
					else
					{
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57882);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57921);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57946);
						dataToModify2 = Utils.ReplaceByOffset(dataToModify2, dataWithReplacer, 57985);
					}
					File.Delete(text + "\\extracted\\ExtractedExeFS\\code.bin");
					File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\code.bin", dataToModify2);
				}
				File.Delete(text + "\\extracted\\ExtractedExeFS\\icon.icn");
				File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\icon.icn", array);
				File.Delete(text + "\\extracted\\ExtractedExeFS\\banner.bnr");
				File.WriteAllBytes(text + "\\extracted\\ExtractedExeFS\\banner.bnr", bytes);
				byte[] array4 = Utils.StringToByteArray("0" + projectProperties.CIATitleID);
				byte[] bytes2 = Encoding.ASCII.GetBytes(constants.product_code_prefix_fds + projectProperties.CIAProductCode);
				array4 = new byte[3]
				{
					array4[2],
					array4[1],
					array4[0]
				};
				byte[] dataToModify3 = File.ReadAllBytes(text + "\\extracted\\DecryptedExHeader.bin");
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 457);
				dataToModify3[459] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 513);
				dataToModify3[515] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 1537);
				dataToModify3[1539] &= 15;
				File.WriteAllBytes(text + "\\extracted\\DecryptedExHeader.bin", dataToModify3);
				dataToModify3 = File.ReadAllBytes(text + "\\extracted\\HeaderNCCH0.bin");
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 265);
				dataToModify3[267] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 281);
				dataToModify3[283] &= 15;
				dataToModify3 = Utils.ReplaceByOffset(dataToModify3, bytes2, 336);
				File.WriteAllBytes(text + "\\extracted\\HeaderNCCH0.bin", dataToModify3);
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					dataToModify3 = File.ReadAllBytes(text + "\\extracted\\HeaderNCCH2.bin");
					dataToModify3 = Utils.ReplaceByOffset(dataToModify3, array4, 281);
					dataToModify3[283] &= 15;
					dataToModify3 = Utils.ReplaceByOffset(dataToModify3, bytes2, 336);
					File.WriteAllBytes(text + "\\extracted\\HeaderNCCH2.bin", dataToModify3);
				}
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
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
					processStartInfo.CreateNoWindow = true;
					processStartInfo.WorkingDirectory = text + "\\extracted";
					processStartInfo.UseShellExecute = false;
					processStartInfo.RedirectStandardError = true;
					processStartInfo.Arguments = "-ctf romfs CustomDownloadPlay.bin --romfs-dir ExtractedDownloadPlay";
					process = Process.Start(processStartInfo);
					text2 = process.StandardError.ReadToEnd();
					process.WaitForExit();
					ToolLog.Record(process, text2);
					exitCode = process.ExitCode;
					process.Close();
				}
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
				if (projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay)
				{
					processStartInfo = new ProcessStartInfo(text + "\\3dstool.exe");
					processStartInfo.CreateNoWindow = true;
					processStartInfo.WorkingDirectory = text + "\\extracted";
					processStartInfo.UseShellExecute = false;
					processStartInfo.RedirectStandardError = true;
					processStartInfo.Arguments = "-ctf cfa CustomPartition2.bin --header HeaderNCCH2.bin --romfs CustomDownloadPlay.bin";
					process = Process.Start(processStartInfo);
					text2 = process.StandardError.ReadToEnd();
					process.WaitForExit();
					ToolLog.Record(process, text2);
					exitCode = process.ExitCode;
					process.Close();
				}
				if (File.Exists(fileInfo.FullName))
				{
					File.Delete(fileInfo.FullName);
				}
				processStartInfo = new ProcessStartInfo(text + "\\makerom.exe");
				processStartInfo.CreateNoWindow = true;
				processStartInfo.WorkingDirectory = text + "\\extracted";
				processStartInfo.UseShellExecute = false;
				processStartInfo.RedirectStandardError = true;
				processStartInfo.Arguments = "-f cia -minor " + projectProperties.CIAMinorVersion + " -micro " + projectProperties.CIAMicroVersion + " -content CustomPartition0.bin:0:0x00 " + ((projectProperties.InjectionMethod == FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE && projectProperties.EnableDownloadPlay) ? "-content CustomPartition2.bin:2:0x02" : "") + " -o \"" + fileInfo.FullName + "\"";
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

		private static byte[] CreateBannerBinary(FDSProjectProperties projectProperties)
		{
			FDSBannerFrameStyle bannerFrameStyle = projectProperties.BannerFrameStyle;
			bool fitBannerByHeight = projectProperties.FitBannerByHeight;
			Bitmap bitmap = projectProperties.BannerInnerBitmap;
			int bannerOffsetX = projectProperties.BannerOffsetX;
			int bannerOffsetY = projectProperties.BannerOffsetY;
			Color bannerFrameColor = projectProperties.BannerFrameColor;
			Color bannerCartColor = projectProperties.BannerCartColor;
			Bitmap bitmap2 = null;
			Bitmap picture = null;
			switch (bannerFrameStyle)
			{
			case FDSBannerFrameStyle.BANNER_3D_FAMICOM_DISK_SYSTEM:
			case FDSBannerFrameStyle.BANNER_3D_FAMICOM:
			case FDSBannerFrameStyle.BANNER_3D_NES:
			{
				bitmap2 = Resources.banner_cgfx_inner_png_nes;
				Bitmap bitmap4 = Utils.FillColor(new Bitmap(122, 103), Color.Black, new Rectangle(0, 0, 122, 103));
				if (bitmap == null)
				{
					bitmap = bitmap4;
				}
				int num;
				int num2;
				if (fitBannerByHeight)
				{
					num = bitmap4.Height;
					num2 = bitmap.Width * bitmap4.Height / bitmap.Height;
				}
				else
				{
					num = bitmap.Height * bitmap4.Width / bitmap.Width;
					num2 = bitmap4.Width;
				}
				Bitmap bitmap3 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				Graphics graphics2 = Graphics.FromImage(bitmap4);
				bannerOffsetX = bannerOffsetX * (bitmap4.Width - bitmap3.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap4.Height - bitmap3.Height) / 2 / 100;
				graphics2.DrawImage(bitmap3, new Rectangle((bitmap4.Width - bitmap3.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap4.Height - bitmap3.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
				Graphics.FromImage(bitmap2).DrawImage(bitmap4, 3, 5);
				break;
			}
			case FDSBannerFrameStyle.BANNER_3D_COLORED_FRAME:
			{
				bitmap2 = new Bitmap(Resources.banner_cgfx_inner_png_gba_mask.Width, Resources.banner_cgfx_inner_png_gba_mask.Height);
				Bitmap bitmap4 = Utils.FillColor(new Bitmap(116, 78), Color.Black, new Rectangle(0, 0, 116, 78));
				if (bitmap == null)
				{
					bitmap = bitmap4;
				}
				int num;
				int num2;
				if (fitBannerByHeight)
				{
					num = bitmap4.Height;
					num2 = bitmap.Width * bitmap4.Height / bitmap.Height;
				}
				else
				{
					num = bitmap.Height * bitmap4.Width / bitmap.Width;
					num2 = bitmap4.Width;
				}
				Bitmap bitmap3 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				Graphics graphics3 = Graphics.FromImage(bitmap4);
				bannerOffsetX = bannerOffsetX * (bitmap4.Width - bitmap3.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap4.Height - bitmap3.Height) / 2 / 100;
				graphics3.DrawImage(bitmap3, new Rectangle((bitmap4.Width - bitmap3.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap4.Height - bitmap3.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
				Graphics graphics4 = Graphics.FromImage(bitmap2);
				graphics4.DrawImage(bitmap4, 6, 25);
				Bitmap image = Utils.ApplyColorBlend(Resources.banner_cgfx_inner_png_gba_mask, bannerFrameColor);
				picture = Utils.ApplyColorBlend(Resources.banner_cgfx_frame_color_gba_mask, bannerFrameColor);
				graphics4.DrawImage(image, 0, 0);
				break;
			}
			case FDSBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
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
				Bitmap bitmap3 = Utils.ResizeBitmap(bitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: true);
				Graphics graphics = Graphics.FromImage(bitmap2);
				bannerOffsetX = bannerOffsetX * (bitmap2.Width - bitmap3.Width) / 2 / 100;
				bannerOffsetY = bannerOffsetY * (bitmap2.Height - bitmap3.Height) / 2 / 100;
				graphics.DrawImage(bitmap3, new Rectangle((bitmap2.Width - bitmap3.Width) / 2 + (fitBannerByHeight ? bannerOffsetX : 0), (bitmap2.Height - bitmap3.Height) / 2 + ((!fitBannerByHeight) ? bannerOffsetY : 0), bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
				break;
			}
			}
			Bitmap picture2 = ((!projectProperties.UsingImportedFooterBanner) ? ((Bitmap)frmEditFooterBanner.GetBanner(projectProperties.FooterBannerFont1, projectProperties.FooterBannerFont2, projectProperties.FooterBannerText1, projectProperties.FooterBannerText2, projectProperties.FooterBannerTextBrightness)) : projectProperties.ImportedFooterBanner);
			string text = Utils.PrepareAndGetTempFolder();
			Directory.CreateDirectory(text + "\\banner_dir");
			switch (bannerFrameStyle)
			{
			case FDSBannerFrameStyle.BANNER_3D_NES:
			{
				byte[] banner_cgfx_gba = Resources.banner_cgfx_nes;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 61824);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 94592);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 102784);
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", banner_cgfx_gba);
				banner_cgfx_gba = Resources.banner_bcmdl_nes;
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 384);
				for (int i = 1; i <= 16; i++)
				{
					File.WriteAllBytes(text + "\\banner_dir\\banner" + i + ".bcmdl", banner_cgfx_gba);
				}
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_nes);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_nes);
				break;
			}
			case FDSBannerFrameStyle.BANNER_3D_FAMICOM:
			{
				byte[] banner_cgfx_gba = Resources.banner_cgfx_famicom;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 98816);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 131584);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 139776);
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 141824);
				banner_cgfx_gba[12736] = bannerCartColor.R;
				banner_cgfx_gba[12737] = bannerCartColor.G;
				banner_cgfx_gba[12738] = bannerCartColor.B;
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", banner_cgfx_gba);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_famicom);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_famicom);
				break;
			}
			case FDSBannerFrameStyle.BANNER_3D_FAMICOM_DISK_SYSTEM:
			{
				byte[] banner_cgfx_gba = Resources.banner_cgfx_famicom_disk_system;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 112896);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 145664);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGB565);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 153856);
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 155904);
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", banner_cgfx_gba);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_famicom_disk_system);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_famicom_disk_system);
				break;
			}
			case FDSBannerFrameStyle.BANNER_3D_COLORED_FRAME:
			{
				byte[] banner_cgfx_gba = Resources.banner_cgfx_gba;
				byte[] dataWithReplacer = Textures.FromBitmap(bitmap2, Textures.ImageFormat.RGBA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 22656);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 64, 64, transparency: false), Textures.ImageFormat.RGBA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 88192);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 32, 32, transparency: false), Textures.ImageFormat.RGBA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 104576);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 16, 16, transparency: false), Textures.ImageFormat.RGBA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 108672);
				dataWithReplacer = Textures.FromBitmap(Utils.ResizeBitmap(bitmap2, 8, 8, transparency: false), Textures.ImageFormat.RGBA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 109696);
				dataWithReplacer = Textures.FromBitmap(picture2, Textures.ImageFormat.LA8);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 109952);
				dataWithReplacer = Textures.FromBitmap(picture, Textures.ImageFormat.ETC1);
				banner_cgfx_gba = Utils.ReplaceByOffset(banner_cgfx_gba, dataWithReplacer, 142720);
				File.WriteAllBytes(text + "\\banner_dir\\banner0.bcmdl", banner_cgfx_gba);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_nes);
				File.WriteAllBytes(text + "\\banner_dir\\banner.cbmd", Resources.banner_cbmd_gba);
				break;
			}
			case FDSBannerFrameStyle.BANNER_FLAT_2D_IMAGE:
			{
				File.WriteAllBytes(text + "\\banner_dir\\bannertool.exe", Resources.tool_bannertool);
				File.WriteAllBytes(text + "\\banner_dir\\banner.bcwav", Resources.banner_bcwav_nes);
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
			if (bannerFrameStyle != FDSBannerFrameStyle.BANNER_FLAT_2D_IMAGE)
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
			GameMetadata gameMetadata = PlatformCommonUtils.GetGameMetadata(ProjectProperties.Platform, text.ToLower(), PlatformCommonUtils.GetDatabase("db_mame_fds"), "crc=\",\"", "<description>,</description>", "<publisher>,</publisher>", "<year>,</year>");
			if (gameMetadata.description == "")
			{
				gameMetadata = PlatformCommonUtils.GetGameMetadata(ProjectProperties.Platform, text.ToUpper(), PlatformCommonUtils.GetDatabase("db_hyperspin_fds"), "<crc>,</crc>", "<description>,</description>", "<manufacturer>,</manufacturer>", "<year>,</year>");
			}
			gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_fds"), "crc=\",\"", "<description>,</description>");
			if (gameMetadata.img_database_entry == "")
			{
				gameMetadata.img_database_entry = PlatformCommonUtils.GetImageDatabaseEntry(text2.ToUpper(), PlatformCommonUtils.GetDatabase("db_images_fds"), "sha1=\",\"", "<description>,</description>");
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

		public Image Create3DNESBannerPreviewFromBitmap(Bitmap sourceBitmap, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap banner_3d_nes_preview = Resources.banner_3d_nes_preview;
			Bitmap bitmap = Utils.FillColor(new Bitmap(122, 103), Color.Black, new Rectangle(0, 0, 122, 103));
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
				FreeTransform freeTransform = new FreeTransform();
				freeTransform.Bitmap = bitmap;
				freeTransform.FourCorners = new PointF[4]
				{
					new PointF(0f, 5f),
					new PointF(67f, 0f),
					new PointF(67f, 65f),
					new PointF(0f, 65f)
				};
				freeTransform.IsBilinearInterpolation = true;
				graphics = Graphics.FromImage(banner_3d_nes_preview);
				graphics.DrawImage(freeTransform.Bitmap, new Rectangle(115, 14, freeTransform.Bitmap.Width, freeTransform.Bitmap.Height));
			}
			return banner_3d_nes_preview;
		}

		public Image Create3DFamicomBannerPreviewFromBitmap(Bitmap sourceBitmap, Color cartColor, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap banner_3d_famicom_preview = Resources.banner_3d_famicom_preview;
			Bitmap bitmap = Utils.ApplyColorBlend(Resources.banner_3d_famicom_cart_preview_mask, cartColor);
			Graphics graphics = Graphics.FromImage(banner_3d_famicom_preview);
			graphics.DrawImage(bitmap, new Rectangle(18, 58, bitmap.Width, bitmap.Height));
			Bitmap bitmap2 = Utils.FillColor(new Bitmap(122, 103), Color.Black, new Rectangle(0, 0, 122, 103));
			graphics = Graphics.FromImage(bitmap2);
			if (sourceBitmap != null)
			{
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
				diffX = diffX * (bitmap2.Width - bitmap3.Width) / 2 / 100;
				diffY = diffY * (bitmap2.Height - bitmap3.Height) / 2 / 100;
				graphics.DrawImage(bitmap3, new Rectangle((bitmap2.Width - bitmap3.Width) / 2 + (stretchByHeight ? diffX : 0), (bitmap2.Height - bitmap3.Height) / 2 + ((!stretchByHeight) ? diffY : 0), bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
				FreeTransform freeTransform = new FreeTransform();
				freeTransform.Bitmap = bitmap2;
				freeTransform.FourCorners = new PointF[4]
				{
					new PointF(0f, 5f),
					new PointF(67f, 0f),
					new PointF(67f, 65f),
					new PointF(0f, 65f)
				};
				freeTransform.IsBilinearInterpolation = true;
				graphics = Graphics.FromImage(banner_3d_famicom_preview);
				graphics.DrawImage(freeTransform.Bitmap, new Rectangle(90, 14, freeTransform.Bitmap.Width, freeTransform.Bitmap.Height));
			}
			return banner_3d_famicom_preview;
		}

		public Image Create3DFamicomDiskSystemBannerPreviewFromBitmap(Bitmap sourceBitmap, bool stretchByHeight, int diffX, int diffY)
		{
			Bitmap banner_3d_famicom_disk_system_preview = Resources.banner_3d_famicom_disk_system_preview;
			Bitmap bitmap = Utils.FillColor(new Bitmap(122, 103), Color.Black, new Rectangle(0, 0, 122, 103));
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
				FreeTransform freeTransform = new FreeTransform();
				freeTransform.Bitmap = bitmap;
				freeTransform.FourCorners = new PointF[4]
				{
					new PointF(0f, 5f),
					new PointF(68f, 0f),
					new PointF(68f, 66f),
					new PointF(0f, 66f)
				};
				freeTransform.IsBilinearInterpolation = true;
				graphics = Graphics.FromImage(banner_3d_famicom_disk_system_preview);
				graphics.DrawImage(freeTransform.Bitmap, new Rectangle(106, 14, freeTransform.Bitmap.Width, freeTransform.Bitmap.Height));
			}
			return banner_3d_famicom_disk_system_preview;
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageFDS))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageFDS;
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
					PlatformCommonUtils.ApplicationSettings.LastPathLoadIconImageFDS = Path.GetDirectoryName(openFileDialog.FileName);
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathImportIconFDS))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathImportIconFDS;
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
					PlatformCommonUtils.ApplicationSettings.LastPathImportIconFDS = Path.GetDirectoryName(openFileDialog.FileName);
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportIconFDS))
			{
				saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportIconFDS;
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
					case FDSInjectionMethod.METHOD_VIRTUAL_CONSOLE:
						flag = true;
						break;
					case FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER:
					case FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER:
					case FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER:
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
				PlatformCommonUtils.ApplicationSettings.LastPathExportIconFDS = Path.GetDirectoryName(saveFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			return -1;
		}

		public override int ExportBannerBinary()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = strings.dialog_filter_banner_binary;
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathExportBannerFDS))
			{
				saveFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathExportBannerFDS;
			}
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return -1;
			}
			File.WriteAllBytes(bytes: ProjectProperties.UsingImportedBannerBinary ? ProjectProperties.ImportedBannerBinary : CreateBannerBinary(ProjectProperties), path: saveFileDialog.FileName);
			PlatformCommonUtils.ApplicationSettings.LastPathExportBannerFDS = Path.GetDirectoryName(saveFileDialog.FileName);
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathImportBannerFDS))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathImportBannerFDS;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] array = File.ReadAllBytes(openFileDialog.FileName);
				if (array[0] == 67 && array[1] == 66 && array[2] == 77 && array[3] == 68)
				{
					ProjectProperties.ImportedBannerBinary = array;
					PlatformCommonUtils.ApplicationSettings.LastPathImportBannerFDS = Path.GetDirectoryName(openFileDialog.FileName);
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
				if (ProjectProperties.BannerFrameStyle != (FDSBannerFrameStyle)comboBannerStyle.SelectedIndex)
				{
					base.MadeChanges = true;
				}
				ProjectProperties.BannerFrameStyle = (FDSBannerFrameStyle)comboBannerStyle.SelectedIndex;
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageFDS))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageFDS;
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
					PlatformCommonUtils.ApplicationSettings.LastPathLoadBannerImageFDS = Path.GetDirectoryName(openFileDialog.FileName);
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
				if (ProjectProperties.InjectionMethod != (FDSInjectionMethod)comboInjectionMethod.SelectedIndex)
				{
					base.MadeChanges = true;
				}
				ProjectProperties.InjectionMethod = (FDSInjectionMethod)comboInjectionMethod.SelectedIndex;
			}
		}

		private void btnEditContentOptions_Click(object sender, EventArgs e)
		{
			frmFDSContentOptionsEditor frmFDSContentOptionsEditor2 = new frmFDSContentOptionsEditor(ProjectProperties.InjectionMethod, ProjectProperties.ContentOptions, ProjectProperties.ROMFileRaw);
			if (frmFDSContentOptionsEditor2.ShowDialog(this) == DialogResult.OK)
			{
				ProjectProperties.ContentOptions = new ContentOptions(frmFDSContentOptionsEditor2.FinalContentOptions);
				base.MadeChanges = true;
			}
			frmFDSContentOptionsEditor2.Dispose();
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
			if (!string.IsNullOrEmpty(PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchFDS))
			{
				openFileDialog.InitialDirectory = PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchFDS;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				byte[] vCPatch = File.ReadAllBytes(openFileDialog.FileName);
				ProjectProperties.VCPatch = vCPatch;
				ProjectProperties.VCPatchFilePath = openFileDialog.FileName;
				PlatformCommonUtils.ApplicationSettings.LastPathLoadVCPatchFDS = Path.GetDirectoryName(openFileDialog.FileName);
				PlatformCommonUtils.ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			return -1;
		}

		private void chkEnableDownloadPlay_CheckedChanged(object sender, EventArgs e)
		{
			if (DoRefresh)
			{
				ProjectProperties.EnableDownloadPlay = chkEnableDownloadPlay.Checked;
				base.MadeChanges = true;
			}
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.FDS.frmFDSInject));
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
			this.panel3DNESBanner = new System.Windows.Forms.Panel();
			this.pic3DNESBannerPreview = new System.Windows.Forms.PictureBox();
			this.panel3DFamicomBanner = new System.Windows.Forms.Panel();
			this.pic3DFamicomBannerPreview = new System.Windows.Forms.PictureBox();
			this.panelFlat2DImageBanner = new System.Windows.Forms.Panel();
			this.picFlat2DImageBannerPreview = new System.Windows.Forms.PictureBox();
			this.panel3DFamicomDiskSystemBanner = new System.Windows.Forms.Panel();
			this.pic3DFamicomDiskSystemBannerPreview = new System.Windows.Forms.PictureBox();
			this.panelImportedBanner = new System.Windows.Forms.Panel();
			this.lblImportedBanner = new System.Windows.Forms.Label();
			this.panel3DColoredFrameBanner = new System.Windows.Forms.Panel();
			this.pic3DColoredFrameBannerPreview = new System.Windows.Forms.PictureBox();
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
			this.groupGameInformation = new System.Windows.Forms.GroupBox();
			this.lblCurrentROM = new System.Windows.Forms.Label();
			this.lblGameYear = new System.Windows.Forms.Label();
			this.lblGameDeveloperPublisher = new System.Windows.Forms.Label();
			this.lblGameName = new System.Windows.Forms.Label();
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
			this.chkEnableDownloadPlay = new System.Windows.Forms.CheckBox();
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
			this.panel3DNESBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DNESBannerPreview).BeginInit();
			this.panel3DFamicomBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DFamicomBannerPreview).BeginInit();
			this.panelFlat2DImageBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picFlat2DImageBannerPreview).BeginInit();
			this.panel3DFamicomDiskSystemBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DFamicomDiskSystemBannerPreview).BeginInit();
			this.panelImportedBanner.SuspendLayout();
			this.panel3DColoredFrameBanner.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pic3DColoredFrameBannerPreview).BeginInit();
			this.groupCIAIconAndName.SuspendLayout();
			this.panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon24).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon48).BeginInit();
			this.groupGameInformation.SuspendLayout();
			this.groupContentOptions.SuspendLayout();
			this.groupCIAHeaderOptions.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIATitleID).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIAProductCode).BeginInit();
			this.groupGamePatches.SuspendLayout();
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
			this.groupCIABanner.Controls.Add(this.panel3DNESBanner);
			this.groupCIABanner.Controls.Add(this.panel3DFamicomBanner);
			this.groupCIABanner.Controls.Add(this.panelFlat2DImageBanner);
			this.groupCIABanner.Controls.Add(this.panel3DFamicomDiskSystemBanner);
			this.groupCIABanner.Controls.Add(this.panelImportedBanner);
			this.groupCIABanner.Controls.Add(this.panel3DColoredFrameBanner);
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
			this.radFitBannerByHeight.BackColor = System.Drawing.SystemColors.Control;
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
			this.panel3DNESBanner.Controls.Add(this.pic3DNESBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DNESBanner, "panel3DNESBanner");
			this.panel3DNESBanner.Name = "panel3DNESBanner";
			this.pic3DNESBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_nes_preview;
			componentResourceManager.ApplyResources(this.pic3DNESBannerPreview, "pic3DNESBannerPreview");
			this.pic3DNESBannerPreview.Name = "pic3DNESBannerPreview";
			this.pic3DNESBannerPreview.TabStop = false;
			this.panel3DFamicomBanner.Controls.Add(this.pic3DFamicomBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DFamicomBanner, "panel3DFamicomBanner");
			this.panel3DFamicomBanner.Name = "panel3DFamicomBanner";
			this.pic3DFamicomBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_famicom_preview;
			componentResourceManager.ApplyResources(this.pic3DFamicomBannerPreview, "pic3DFamicomBannerPreview");
			this.pic3DFamicomBannerPreview.Name = "pic3DFamicomBannerPreview";
			this.pic3DFamicomBannerPreview.TabStop = false;
			this.panelFlat2DImageBanner.Controls.Add(this.picFlat2DImageBannerPreview);
			componentResourceManager.ApplyResources(this.panelFlat2DImageBanner, "panelFlat2DImageBanner");
			this.panelFlat2DImageBanner.Name = "panelFlat2DImageBanner";
			componentResourceManager.ApplyResources(this.picFlat2DImageBannerPreview, "picFlat2DImageBannerPreview");
			this.picFlat2DImageBannerPreview.Name = "picFlat2DImageBannerPreview";
			this.picFlat2DImageBannerPreview.TabStop = false;
			this.panel3DFamicomDiskSystemBanner.BackColor = System.Drawing.SystemColors.Control;
			this.panel3DFamicomDiskSystemBanner.Controls.Add(this.pic3DFamicomDiskSystemBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DFamicomDiskSystemBanner, "panel3DFamicomDiskSystemBanner");
			this.panel3DFamicomDiskSystemBanner.Name = "panel3DFamicomDiskSystemBanner";
			this.pic3DFamicomDiskSystemBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_famicom_disk_system_preview;
			componentResourceManager.ApplyResources(this.pic3DFamicomDiskSystemBannerPreview, "pic3DFamicomDiskSystemBannerPreview");
			this.pic3DFamicomDiskSystemBannerPreview.Name = "pic3DFamicomDiskSystemBannerPreview";
			this.pic3DFamicomDiskSystemBannerPreview.TabStop = false;
			this.panelImportedBanner.Controls.Add(this.lblImportedBanner);
			componentResourceManager.ApplyResources(this.panelImportedBanner, "panelImportedBanner");
			this.panelImportedBanner.Name = "panelImportedBanner";
			componentResourceManager.ApplyResources(this.lblImportedBanner, "lblImportedBanner");
			this.lblImportedBanner.ForeColor = System.Drawing.Color.Red;
			this.lblImportedBanner.Name = "lblImportedBanner";
			this.lblImportedBanner.UseMnemonic = false;
			this.panel3DColoredFrameBanner.Controls.Add(this.pic3DColoredFrameBannerPreview);
			componentResourceManager.ApplyResources(this.panel3DColoredFrameBanner, "panel3DColoredFrameBanner");
			this.panel3DColoredFrameBanner.Name = "panel3DColoredFrameBanner";
			this.pic3DColoredFrameBannerPreview.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.banner_3d_colored_frame_preview_mask;
			componentResourceManager.ApplyResources(this.pic3DColoredFrameBannerPreview, "pic3DColoredFrameBannerPreview");
			this.pic3DColoredFrameBannerPreview.Name = "pic3DColoredFrameBannerPreview";
			this.pic3DColoredFrameBannerPreview.TabStop = false;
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
			this.groupGamePatches.Controls.Add(this.chkEnableDownloadPlay);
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
			componentResourceManager.ApplyResources(this.chkEnableDownloadPlay, "chkEnableDownloadPlay");
			this.chkEnableDownloadPlay.Name = "chkEnableDownloadPlay";
			this.chkEnableDownloadPlay.UseMnemonic = false;
			this.chkEnableDownloadPlay.UseVisualStyleBackColor = true;
			this.chkEnableDownloadPlay.CheckedChanged += new System.EventHandler(chkEnableDownloadPlay_CheckedChanged);
			componentResourceManager.ApplyResources(this, "$this");
			this.BackColor = System.Drawing.SystemColors.Control;
			base.Controls.Add(this.groupGamePatches);
			base.Controls.Add(this.groupCIAHeaderOptions);
			base.Controls.Add(this.groupContentOptions);
			base.Controls.Add(this.groupCIABanner);
			base.Controls.Add(this.groupCIAIconAndName);
			base.Controls.Add(this.groupGameInformation);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frmFDSInject";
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
			this.panel3DNESBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DNESBannerPreview).EndInit();
			this.panel3DFamicomBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DFamicomBannerPreview).EndInit();
			this.panelFlat2DImageBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.picFlat2DImageBannerPreview).EndInit();
			this.panel3DFamicomDiskSystemBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DFamicomDiskSystemBannerPreview).EndInit();
			this.panelImportedBanner.ResumeLayout(false);
			this.panel3DColoredFrameBanner.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pic3DColoredFrameBannerPreview).EndInit();
			this.groupCIAIconAndName.ResumeLayout(false);
			this.groupCIAIconAndName.PerformLayout();
			this.panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon24).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picIcon48).EndInit();
			this.groupGameInformation.ResumeLayout(false);
			this.groupGameInformation.PerformLayout();
			this.groupContentOptions.ResumeLayout(false);
			this.groupCIAHeaderOptions.ResumeLayout(false);
			this.groupCIAHeaderOptions.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIATitleID).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picShuffleCIAProductCode).EndInit();
			this.groupGamePatches.ResumeLayout(false);
			this.groupGamePatches.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
