using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Windows.Forms;
using System.Xml.Serialization;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.SNES;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	public static class LibraryHelper
	{
		public static LibraryDatafile datafile;

		public static void loadLibrary()
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(LibraryDatafile));
				if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\Library\\Library.xml"))
				{
					StreamReader streamReader = new StreamReader(Path.GetDirectoryName(Application.ExecutablePath) + "\\Library\\Library.xml");
					datafile = (LibraryDatafile)xmlSerializer.Deserialize(streamReader);
					streamReader.Close();
					datafile.FixConsolesPlatform();
					datafile.CompleteStructure();
					List<Game> list = new List<Game>();
					foreach (Console console in datafile.Consoles)
					{
						foreach (Game game in console.Games)
						{
							game.UIPFile = PlatformCommonUtils.BuildGameLibraryPath(console.Platform, game.TitleID.ToLower(), PlatformCommonUtils.GetSafeGameName(game.Name), "") + ".uip";
							game.Platform = console.Platform;
							if (!File.Exists(game.UIPFile))
							{
								list.Add(game);
								continue;
							}
							game.IconFile = PlatformCommonUtils.BuildGameLibraryPath(console.Platform, game.TitleID.ToLower(), PlatformCommonUtils.GetSafeGameName(game.Name), "") + ".png";
							game.Size = Utils.FileSizeToHumanReadable(game.UIPFile);
						}
					}
					{
						foreach (Game item in list)
						{
							removeProject(item);
						}
						return;
					}
				}
				datafile = new LibraryDatafile(initialize: true);
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		public static bool saveLibrary()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(LibraryDatafile));
			TextWriter textWriter = new StreamWriter(Path.GetDirectoryName(Application.ExecutablePath) + "\\Library\\Library.xml");
			xmlSerializer.Serialize(textWriter, datafile);
			textWriter.Close();
			return true;
		}

		public static Game addProject(string UIPFile)
		{
			Game game = null;
			try
			{
				game = loadUIPFile(UIPFile, out var projectIcon);
				if (game != null)
				{
					if (File.Exists(game.UIPFile))
					{
						File.Delete(game.UIPFile);
					}
					Directory.CreateDirectory(Path.GetDirectoryName(game.UIPFile));
					File.Copy(UIPFile, game.UIPFile, overwrite: true);
					if (File.Exists(game.IconFile))
					{
						File.Delete(game.IconFile);
					}
					if (!string.IsNullOrEmpty(game.IconFile))
					{
						projectIcon?.Save(game.IconFile);
					}
					if (0 == 0)
					{
						foreach (Console console in datafile.Consoles)
						{
							if (console.Platform == game.Platform)
							{
								console.Games.Add(game);
								break;
							}
						}
					}
					saveLibrary();
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			return game;
		}

		public static void removeProject(Game project)
		{
			foreach (Console console in datafile.Consoles)
			{
				if (console.Platform == project.Platform)
				{
					console.Games.Remove(project);
					break;
				}
			}
			saveLibrary();
		}

		public static Game loadUIPFile(string UIPFile, out Bitmap projectIcon)
		{
			Game game = new Game();
			projectIcon = null;
			try
			{
				ResourceReader resourceReader = new ResourceReader(UIPFile);
				resourceReader.GetResourceData("Platform", out var resourceType, out var resourceData);
				switch (game.Platform = Utils.FromByteArray<Platform>(resourceData))
				{
				case Platform.PLATFORM_GB:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					GBProjectProperties gBProjectProperties = Utils.FromByteArray<GBProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(gBProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(gBProjectProperties.CIAPublisher)) ? gBProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(gBProjectProperties.GamePublisher)) ? gBProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(gBProjectProperties.GameYear)) ? gBProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(gBProjectProperties) + ".uip";
					if (gBProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(gBProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (gBProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(gBProjectProperties.IconInnerBitmap, gBProjectProperties.IconFrameStyle, gBProjectProperties.FitIconByHeight, gBProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(gBProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBProjectProperties) ? (constants.product_code_prefix_gb + gBProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBProjectProperties) ? gBProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_GBC:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					GBCProjectProperties gBCProjectProperties = Utils.FromByteArray<GBCProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(gBCProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(gBCProjectProperties.CIAPublisher)) ? gBCProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(gBCProjectProperties.GamePublisher)) ? gBCProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(gBCProjectProperties.GameYear)) ? gBCProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(gBCProjectProperties) + ".uip";
					if (gBCProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(gBCProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (gBCProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(gBCProjectProperties.IconInnerBitmap, gBCProjectProperties.IconFrameStyle, gBCProjectProperties.FitIconByHeight, gBCProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(gBCProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBCProjectProperties) ? (constants.product_code_prefix_gbc + gBCProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBCProjectProperties) ? gBCProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_GBA:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					GBAProjectProperties gBAProjectProperties = Utils.FromByteArray<GBAProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(gBAProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(gBAProjectProperties.CIAPublisher)) ? gBAProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(gBAProjectProperties.GamePublisher)) ? gBAProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(gBAProjectProperties.GameYear)) ? gBAProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(gBAProjectProperties) + ".uip";
					if (gBAProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(gBAProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (gBAProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(gBAProjectProperties.IconInnerBitmap, gBAProjectProperties.IconFrameStyle, gBAProjectProperties.FitIconByHeight, gBAProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(gBAProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBAProjectProperties) ? (constants.product_code_prefix_gba + gBAProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gBAProjectProperties) ? gBAProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_NES:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					NESProjectProperties nESProjectProperties = Utils.FromByteArray<NESProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(nESProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(nESProjectProperties.CIAPublisher)) ? nESProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(nESProjectProperties.GamePublisher)) ? nESProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(nESProjectProperties.GameYear)) ? nESProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(nESProjectProperties) + ".uip";
					if (nESProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(nESProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (nESProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(nESProjectProperties.IconInnerBitmap, nESProjectProperties.IconFrameStyle, nESProjectProperties.FitIconByHeight, nESProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(nESProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(nESProjectProperties) ? (constants.product_code_prefix_nes + nESProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(nESProjectProperties) ? nESProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_FDS:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					FDSProjectProperties fDSProjectProperties = Utils.FromByteArray<FDSProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(fDSProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(fDSProjectProperties.CIAPublisher)) ? fDSProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(fDSProjectProperties.GamePublisher)) ? fDSProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(fDSProjectProperties.GameYear)) ? fDSProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(fDSProjectProperties) + ".uip";
					if (fDSProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(fDSProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (fDSProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(fDSProjectProperties.IconInnerBitmap, fDSProjectProperties.IconFrameStyle, fDSProjectProperties.FitIconByHeight, fDSProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(fDSProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(fDSProjectProperties) ? (constants.product_code_prefix_fds + fDSProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(fDSProjectProperties) ? fDSProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_SNES:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					SNESProjectProperties sNESProjectProperties = Utils.FromByteArray<SNESProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(sNESProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(sNESProjectProperties.CIAPublisher)) ? sNESProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(sNESProjectProperties.GamePublisher)) ? sNESProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(sNESProjectProperties.GameYear)) ? sNESProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(sNESProjectProperties) + ".uip";
					if (sNESProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(sNESProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (sNESProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(sNESProjectProperties.IconInnerBitmap, sNESProjectProperties.IconFrameStyle, sNESProjectProperties.FitIconByHeight, sNESProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(sNESProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(sNESProjectProperties) ? (constants.product_code_prefix_snes + sNESProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(sNESProjectProperties) ? sNESProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				case Platform.PLATFORM_GEN:
				{
					resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
					GENProjectProperties gENProjectProperties = Utils.FromByteArray<GENProjectProperties>(resourceData);
					game.Name = PlatformCommonUtils.GetProjectName(gENProjectProperties);
					game.Publisher = ((!string.IsNullOrEmpty(gENProjectProperties.CIAPublisher)) ? gENProjectProperties.CIAPublisher : ((!string.IsNullOrEmpty(gENProjectProperties.GamePublisher)) ? gENProjectProperties.GamePublisher : strings.unknown));
					game.Year = ((!string.IsNullOrEmpty(gENProjectProperties.GameYear)) ? gENProjectProperties.GameYear : strings.unknown);
					game.UIPFile = PlatformCommonUtils.GetGamePathInLibrary(gENProjectProperties) + ".uip";
					if (gENProjectProperties.UsingImportedIconBinary)
					{
						projectIcon = Textures.ToBitmap(Utils.GetSubArray(gENProjectProperties.ImportedIconBinary, 9408L, 4608L), 48, 48, Textures.ImageFormat.RGB565, ExactSize: true);
					}
					else if (gENProjectProperties.IconInnerBitmap != null)
					{
						projectIcon = PlatformCommonUtils.CreateIcon48FromBitmap(gENProjectProperties.IconInnerBitmap, gENProjectProperties.IconFrameStyle, gENProjectProperties.FitIconByHeight, gENProjectProperties.Platform);
						game.IconFile = PlatformCommonUtils.GetGamePathInLibrary(gENProjectProperties) + ".png";
					}
					game.ProductCode = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gENProjectProperties) ? (constants.product_code_prefix_snes + gENProjectProperties.CIAProductCode) : "");
					game.TitleID = (PlatformCommonUtils.HasValidProductCodeAndTitleID(gENProjectProperties) ? gENProjectProperties.CIATitleID : "");
					resourceReader.Close();
					break;
				}
				default:
					resourceReader.Close();
					projectIcon = null;
					throw new Exception("Not implemented.");
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				projectIcon = null;
				return null;
			}
			return game;
		}
	}
}
