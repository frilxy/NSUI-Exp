using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmDatabaseSearch : Form
	{
		public enum DatabaseSearchMode
		{
			MODE_SEARCH_METADATA,
			MODE_SEARCH_IMAGES,
			MODE_SEARCH_BOTH,
			MODE_STANDALONE
		}

		private List<Tuple<GameMetadata, string, bool>> CurrentGamesList = new List<Tuple<GameMetadata, string, bool>>();

		public GameMetadata FinalGameMetadata;

		public Platform Platform;

		public DatabaseSearchMode SearchMode;

		private IContainer components;

		private Button btnCancel;

		private Button btnOk;

		private Label lblPlatform;

		public ComboBox comboPlatform;

		private Label lblGamesList;

		private Label lblGamesCount;

		private ListBox lstGames;

		private Label lblGameName;

		private Label lblGamePublisher;

		private Label lblGameYear;

		private Label lblGameCRC;

		private PictureBoxWithInterpolationMode picTitleScreen;

		private PictureBoxWithInterpolationMode picBoxArt;

		private Panel panelPictureBoxes;

		private Label lblSearch;

		private TextBox txtSearch;

		public frmDatabaseSearch(Platform platform, DatabaseSearchMode searchMode)
		{
			InitializeComponent();
			Text = strings.database_search_title;
			btnCancel.Text = strings.dialog_cancel;
			btnOk.Text = ((searchMode == DatabaseSearchMode.MODE_STANDALONE) ? strings.dialog_close : strings.database_search_games_fill_info_button);
			lblPlatform.Text = strings.database_search_platform_label;
			lblGamesList.Text = strings.database_search_games_list_label;
			lblSearch.Text = strings.library_lbl_search;
			picTitleScreen.InterpolationMode = InterpolationMode.HighQualityBicubic;
			picBoxArt.InterpolationMode = InterpolationMode.HighQualityBicubic;
			btnCancel.Visible = searchMode != DatabaseSearchMode.MODE_STANDALONE;
			foreach (Platform value in Enum.GetValues(typeof(Platform)))
			{
				comboPlatform.Items.Add(PlatformCommonUtils.GetConsoleNameFromPlatform(value));
			}
			FinalGameMetadata = new GameMetadata();
			Platform = platform;
			SearchMode = searchMode;
			lstGames.DisplayMember = "Item1";
			comboPlatform.SelectedIndex = (int)platform;
			frmDatabaseSearch_SizeChanged(this, new EventArgs());
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void frmDatabaseSearch_SizeChanged(object sender, EventArgs e)
		{
			lstGames.Width = (int)((double)base.ClientSize.Width / 2.08);
			lstGames.Height = base.ClientSize.Height - 182;
			lblGameName.Left = lstGames.Width + lstGames.Left + 6;
			lblGameName.Width = base.ClientSize.Width - lblGameName.Left - 12;
			lblGameName.Height = ((lblGameName.PreferredWidth > lblGameName.Width) ? 36 : 18);
			lblGamePublisher.Left = lblGameName.Left;
			lblGamePublisher.Top = lblGameName.Top + lblGameName.Height + 3;
			lblGamePublisher.Width = lblGameName.Width;
			lblGameYear.Left = lblGameName.Left;
			lblGameYear.Top = lblGamePublisher.Top + lblGamePublisher.Height + 3;
			lblGameYear.Width = lblGameName.Width;
			lblGameCRC.Left = lblGameName.Left;
			lblGameCRC.Top = lblGameYear.Top + lblGameYear.Height + 3;
			lblGameCRC.Width = lblGameName.Width;
			lblGamesCount.Width = base.ClientSize.Width - lblGamesCount.Left - lblGameName.Width - 12 - 6;
			panelPictureBoxes.Left = lblGameName.Left;
			panelPictureBoxes.Top = lblGameCRC.Top + lblGameCRC.Height + 3;
			panelPictureBoxes.Width = lblGameName.Width;
			panelPictureBoxes.Height = base.ClientSize.Height - panelPictureBoxes.Top - 42;
		}

		private void comboPlatform_SelectedIndexChanged(object sender, EventArgs e)
		{
			lstGames.Items.Clear();
			Platform consolePlatformFromName = PlatformCommonUtils.GetConsolePlatformFromName(comboPlatform.SelectedItem.ToString());
			List<string> list = new List<string>();
			CurrentGamesList.Clear();
			string crc;
			switch (consolePlatformFromName)
			{
			case Platform.PLATFORM_NES:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item15 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_nes")).Elements("game").ToList())
					{
						crc = item15.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata3 = new GameMetadata();
						gameMetadata3.platform = Platform.PLATFORM_NES;
						gameMetadata3.description = "";
						gameMetadata3.publisher = "";
						gameMetadata3.year = "";
						gameMetadata3.img_database_entry = item15.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata3, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item16 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_nes")).Elements("game").ToList())
				{
					crc = item16.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item5 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item5.platform = Platform.PLATFORM_NES;
						item5.description = item16.Element("description").Value;
						item5.publisher = item16.Element("manufacturer").Value;
						item5.year = item16.Element("year").Value;
					}
					else
					{
						GameMetadata item5 = new GameMetadata();
						item5.platform = Platform.PLATFORM_NES;
						item5.description = item16.Element("description").Value;
						item5.publisher = item16.Element("manufacturer").Value;
						item5.year = item16.Element("year").Value;
						item5.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item5, crc, item3: false));
					}
				}
				foreach (XElement item17 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_nes")).Elements("software").ToList())
				{
					try
					{
						crc = item17.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item6 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item6.platform = Platform.PLATFORM_NES;
							item6.description = item17.Element("description").Value;
							item6.publisher = item17.Element("publisher").Value;
							item6.year = item17.Element("year").Value;
						}
						else
						{
							GameMetadata item6 = new GameMetadata();
							item6.platform = Platform.PLATFORM_NES;
							item6.description = item17.Element("description").Value;
							item6.publisher = item17.Element("publisher").Value;
							item6.year = item17.Element("year").Value;
							item6.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item6, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_FDS:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item18 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_fds")).Elements("game").ToList())
					{
						crc = item18.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata7 = new GameMetadata();
						gameMetadata7.platform = Platform.PLATFORM_FDS;
						gameMetadata7.description = "";
						gameMetadata7.publisher = "";
						gameMetadata7.year = "";
						gameMetadata7.img_database_entry = item18.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata7, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item19 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_fds")).Elements("game").ToList())
				{
					crc = item19.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item13 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item13.platform = Platform.PLATFORM_FDS;
						item13.description = item19.Element("description").Value;
						item13.publisher = item19.Element("manufacturer").Value;
						item13.year = item19.Element("year").Value;
					}
					else
					{
						GameMetadata item13 = new GameMetadata();
						item13.platform = Platform.PLATFORM_FDS;
						item13.description = item19.Element("description").Value;
						item13.publisher = item19.Element("manufacturer").Value;
						item13.year = item19.Element("year").Value;
						item13.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item13, crc, item3: false));
					}
				}
				foreach (XElement item20 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_fds")).Elements("software").ToList())
				{
					try
					{
						crc = item20.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item14 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item14.platform = Platform.PLATFORM_FDS;
							item14.description = item20.Element("description").Value;
							item14.publisher = item20.Element("publisher").Value;
							item14.year = item20.Element("year").Value;
						}
						else
						{
							GameMetadata item14 = new GameMetadata();
							item14.platform = Platform.PLATFORM_FDS;
							item14.description = item20.Element("description").Value;
							item14.publisher = item20.Element("publisher").Value;
							item14.year = item20.Element("year").Value;
							item14.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item14, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_SNES:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item21 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_snes")).Elements("game").ToList())
					{
						crc = item21.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata4 = new GameMetadata();
						gameMetadata4.platform = Platform.PLATFORM_SNES;
						gameMetadata4.description = "";
						gameMetadata4.publisher = "";
						gameMetadata4.year = "";
						gameMetadata4.img_database_entry = item21.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata4, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item22 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_snes")).Elements("game").ToList())
				{
					crc = item22.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item7 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item7.platform = Platform.PLATFORM_SNES;
						item7.description = item22.Element("description").Value;
						item7.publisher = item22.Element("manufacturer").Value;
						item7.year = item22.Element("year").Value;
					}
					else
					{
						GameMetadata item7 = new GameMetadata();
						item7.platform = Platform.PLATFORM_SNES;
						item7.description = item22.Element("description").Value;
						item7.publisher = item22.Element("manufacturer").Value;
						item7.year = item22.Element("year").Value;
						item7.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item7, crc, item3: false));
					}
				}
				foreach (XElement item23 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_snes")).Elements("software").ToList())
				{
					try
					{
						crc = item23.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item8 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item8.platform = Platform.PLATFORM_SNES;
							item8.description = item23.Element("description").Value;
							item8.publisher = item23.Element("publisher").Value;
							item8.year = item23.Element("year").Value;
						}
						else
						{
							GameMetadata item8 = new GameMetadata();
							item8.platform = Platform.PLATFORM_SNES;
							item8.description = item23.Element("description").Value;
							item8.publisher = item23.Element("publisher").Value;
							item8.year = item23.Element("year").Value;
							item8.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item8, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_GB:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item24 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_gb")).Elements("game").ToList())
					{
						crc = item24.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata6 = new GameMetadata();
						gameMetadata6.platform = Platform.PLATFORM_GB;
						gameMetadata6.description = "";
						gameMetadata6.publisher = "";
						gameMetadata6.year = "";
						gameMetadata6.img_database_entry = item24.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata6, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item25 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_gb")).Elements("game").ToList())
				{
					crc = item25.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item11 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item11.platform = Platform.PLATFORM_GB;
						item11.description = item25.Element("description").Value;
						item11.publisher = item25.Element("manufacturer").Value;
						item11.year = item25.Element("year").Value;
					}
					else
					{
						GameMetadata item11 = new GameMetadata();
						item11.platform = Platform.PLATFORM_GB;
						item11.description = item25.Element("description").Value;
						item11.publisher = item25.Element("manufacturer").Value;
						item11.year = item25.Element("year").Value;
						item11.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item11, crc, item3: false));
					}
				}
				foreach (XElement item26 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_gb")).Elements("software").ToList())
				{
					try
					{
						crc = item26.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item12 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item12.platform = Platform.PLATFORM_GB;
							item12.description = item26.Element("description").Value;
							item12.publisher = item26.Element("publisher").Value;
							item12.year = item26.Element("year").Value;
						}
						else
						{
							GameMetadata item12 = new GameMetadata();
							item12.platform = Platform.PLATFORM_GB;
							item12.description = item26.Element("description").Value;
							item12.publisher = item26.Element("publisher").Value;
							item12.year = item26.Element("year").Value;
							item12.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item12, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_GBC:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item27 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_gbc")).Elements("game").ToList())
					{
						crc = item27.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata5 = new GameMetadata();
						gameMetadata5.platform = Platform.PLATFORM_GBC;
						gameMetadata5.description = "";
						gameMetadata5.publisher = "";
						gameMetadata5.year = "";
						gameMetadata5.img_database_entry = item27.Element("description").Value;
						if (gameMetadata5.img_database_entry.IndexOf("(GB Compatible)") > 0)
						{
							gameMetadata5.img_database_entry = gameMetadata5.img_database_entry.Remove(gameMetadata5.img_database_entry.IndexOf("(GB Compatible)")).Trim();
						}
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata5, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item28 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_gbc")).Elements("game").ToList())
				{
					crc = item28.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item9 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item9.platform = Platform.PLATFORM_GBC;
						item9.description = item28.Element("description").Value;
						item9.publisher = item28.Element("manufacturer").Value;
						item9.year = item28.Element("year").Value;
					}
					else
					{
						GameMetadata item9 = new GameMetadata();
						item9.platform = Platform.PLATFORM_GBC;
						item9.description = item28.Element("description").Value;
						item9.publisher = item28.Element("manufacturer").Value;
						item9.year = item28.Element("year").Value;
						item9.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item9, crc, item3: false));
					}
				}
				foreach (XElement item29 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_gbc")).Elements("software").ToList())
				{
					try
					{
						crc = item29.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item10 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item10.platform = Platform.PLATFORM_GBC;
							item10.description = item29.Element("description").Value;
							item10.publisher = item29.Element("publisher").Value;
							item10.year = item29.Element("year").Value;
						}
						else
						{
							GameMetadata item10 = new GameMetadata();
							item10.platform = Platform.PLATFORM_GBC;
							item10.description = item29.Element("description").Value;
							item10.publisher = item29.Element("publisher").Value;
							item10.year = item29.Element("year").Value;
							item10.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item10, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_GBA:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item30 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_gba")).Elements("game").ToList())
					{
						crc = item30.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata2 = new GameMetadata();
						gameMetadata2.platform = Platform.PLATFORM_GBA;
						gameMetadata2.description = "";
						gameMetadata2.publisher = "";
						gameMetadata2.year = "";
						gameMetadata2.img_database_entry = item30.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata2, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item31 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_gba")).Elements("game").ToList())
				{
					crc = item31.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item3 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item3.platform = Platform.PLATFORM_GBA;
						item3.description = item31.Element("description").Value;
						item3.publisher = item31.Element("manufacturer").Value;
						item3.year = item31.Element("year").Value;
					}
					else
					{
						GameMetadata item3 = new GameMetadata();
						item3.platform = Platform.PLATFORM_GBA;
						item3.description = item31.Element("description").Value;
						item3.publisher = item31.Element("manufacturer").Value;
						item3.year = item31.Element("year").Value;
						item3.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item3, crc, item3: false));
					}
				}
				foreach (XElement item32 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_gba")).Elements("software").ToList())
				{
					try
					{
						crc = item32.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item4 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item4.platform = Platform.PLATFORM_GBA;
							item4.description = item32.Element("description").Value;
							item4.publisher = item32.Element("publisher").Value;
							item4.year = item32.Element("year").Value;
						}
						else
						{
							GameMetadata item4 = new GameMetadata();
							item4.platform = Platform.PLATFORM_GBA;
							item4.description = item32.Element("description").Value;
							item4.publisher = item32.Element("publisher").Value;
							item4.year = item32.Element("year").Value;
							item4.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item4, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			case Platform.PLATFORM_GEN:
				if (SearchMode == DatabaseSearchMode.MODE_SEARCH_IMAGES || SearchMode == DatabaseSearchMode.MODE_SEARCH_BOTH || SearchMode == DatabaseSearchMode.MODE_STANDALONE)
				{
					foreach (XElement item33 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_images_gen")).Elements("game").ToList())
					{
						crc = item33.Element("rom").Attribute("crc").Value.ToLower();
						GameMetadata gameMetadata = new GameMetadata();
						gameMetadata.platform = Platform.PLATFORM_GEN;
						gameMetadata.description = "";
						gameMetadata.publisher = "";
						gameMetadata.year = "";
						gameMetadata.img_database_entry = item33.Element("description").Value;
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(gameMetadata, crc, item3: true));
					}
				}
				if (SearchMode != 0 && SearchMode != DatabaseSearchMode.MODE_SEARCH_BOTH && SearchMode != DatabaseSearchMode.MODE_STANDALONE)
				{
					break;
				}
				foreach (XElement item34 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_hyperspin_gen")).Elements("game").ToList())
				{
					crc = item34.Element("crc").Value.ToLower();
					if (list.Contains(crc))
					{
						GameMetadata item = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
						item.platform = Platform.PLATFORM_GEN;
						item.description = item34.Element("description").Value;
						item.publisher = item34.Element("manufacturer").Value;
						item.year = item34.Element("year").Value;
					}
					else
					{
						GameMetadata item = new GameMetadata();
						item.platform = Platform.PLATFORM_GEN;
						item.description = item34.Element("description").Value;
						item.publisher = item34.Element("manufacturer").Value;
						item.year = item34.Element("year").Value;
						item.img_database_entry = "";
						list.Add(crc);
						CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item, crc, item3: false));
					}
				}
				foreach (XElement item35 in XElement.Parse(PlatformCommonUtils.GetDatabase("db_mame_gen")).Elements("software").ToList())
				{
					try
					{
						crc = item35.Element("part").Element("dataarea").Element("rom")
							.Attribute("crc")
							.Value.ToLower();
						if (list.Contains(crc))
						{
							GameMetadata item2 = CurrentGamesList.Where((Tuple<GameMetadata, string, bool> t) => t.Item2 == crc).ElementAt(0).Item1;
							item2.platform = Platform.PLATFORM_GEN;
							item2.description = item35.Element("description").Value;
							item2.publisher = item35.Element("publisher").Value;
							item2.year = item35.Element("year").Value;
						}
						else
						{
							GameMetadata item2 = new GameMetadata();
							item2.platform = Platform.PLATFORM_GEN;
							item2.description = item35.Element("description").Value;
							item2.publisher = item35.Element("publisher").Value;
							item2.year = item35.Element("year").Value;
							item2.img_database_entry = "";
							list.Add(crc);
							CurrentGamesList.Add(new Tuple<GameMetadata, string, bool>(item2, crc, item3: false));
						}
					}
					catch
					{
					}
				}
				break;
			default:
				throw new Exception("Not implemented.");
			case Platform.PLATFORM_WEB:
			case Platform.PLATFORM_VIDEO:
				break;
			}
			txtSearch_TextChanged(sender, e);
			lblGameName.Text = "";
			lblGamePublisher.Text = "";
			lblGameYear.Text = "";
			lblGameCRC.Text = "";
			picTitleScreen.Image = null;
			picBoxArt.Image = null;
		}

		private void lstGames_SelectedIndexChanged(object sender, EventArgs e)
		{
			Tuple<GameMetadata, string, bool> tuple = (Tuple<GameMetadata, string, bool>)lstGames.SelectedItem;
			ApplyValuesToInterface(tuple.Item1, tuple.Item2, PlatformCommonUtils.GetConsolePlatformFromName(comboPlatform.SelectedItem.ToString()));
			FinalGameMetadata = tuple.Item1;
		}

		private void ApplyValuesToInterface(GameMetadata gameMetadata, string crc, Platform platform)
		{
			string pattern = "(\\[.*\\])|(\".*\")|('.*')|(\\(.*\\))";
			string description = gameMetadata.description;
			string year = gameMetadata.year;
			string publisher = gameMetadata.publisher;
			string uriString = "";
			string uriString2 = "";
			string text = null;
			string text2 = null;
			switch (platform)
			{
			case Platform.PLATFORM_GB:
				text = constants.url_prefix_titlescreen_gb;
				text2 = constants.url_prefix_boxart_gb;
				break;
			case Platform.PLATFORM_GBC:
				text = constants.url_prefix_titlescreen_gbc;
				text2 = constants.url_prefix_boxart_gbc;
				break;
			case Platform.PLATFORM_GBA:
				text = constants.url_prefix_titlescreen_gba;
				text2 = constants.url_prefix_boxart_gba;
				break;
			case Platform.PLATFORM_NES:
				text = constants.url_prefix_titlescreen_nes;
				text2 = constants.url_prefix_boxart_nes;
				break;
			case Platform.PLATFORM_FDS:
				text = constants.url_prefix_titlescreen_fds;
				text2 = constants.url_prefix_boxart_fds;
				break;
			case Platform.PLATFORM_SNES:
				text = constants.url_prefix_titlescreen_snes;
				text2 = constants.url_prefix_boxart_snes;
				break;
			case Platform.PLATFORM_GEN:
				text = constants.url_prefix_titlescreen_gen;
				text2 = constants.url_prefix_boxart_gen;
				break;
			default:
				throw new Exception("Not implemented.");
			}
			if (gameMetadata.img_database_entry != "")
			{
				string text3 = Uri.EscapeUriString(gameMetadata.img_database_entry).Replace("&", "_").Replace("*", "_")
					.Replace("/", "_")
					.Replace(":", "_")
					.Replace("`", "_")
					.Replace("<", "_")
					.Replace(">", "_")
					.Replace("?", "_")
					.Replace("\\", "_")
					.Replace("|", "_");
				uriString = text + text3 + ".png";
				uriString2 = text2 + text3 + ".png";
			}
			description = Regex.Replace(description, pattern, "");
			int num = description.IndexOf(", The");
			if (num > -1)
			{
				description = "The " + description.Substring(0, num) + description.Substring(num + 5);
			}
			num = description.IndexOf(", An");
			if (num > -1)
			{
				description = "An " + description.Substring(0, num) + description.Substring(num + 4);
			}
			num = description.IndexOf(", La");
			if (num > -1)
			{
				description = "La " + description.Substring(0, num) + description.Substring(num + 4);
			}
			num = description.IndexOf(", A");
			if (num > -1)
			{
				description = "A " + description.Substring(0, num) + description.Substring(num + 3);
			}
			description = description.Replace(" - ", ": ").Trim();
			lblGameName.Text = string.Format(strings.game_name_info_template, description);
			lblGamePublisher.Text = string.Format(strings.game_publisher_info_template, publisher);
			lblGameYear.Text = string.Format(strings.game_year_info_template, year);
			lblGameCRC.Text = $"CRC: {crc}";
			string text4 = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			try
			{
				WebClient webClient = new WebClient();
				webClient.DownloadFile(new Uri(uriString), text4);
				webClient.Dispose();
				using (Bitmap original = new Bitmap(text4))
				{
					picTitleScreen.Image = new Bitmap(original);
				}
				File.Delete(text4);
			}
			catch
			{
				picTitleScreen.Image = null;
			}
			string text5 = Path.GetTempPath() + Guid.NewGuid().ToString() + ".png";
			try
			{
				WebClient webClient2 = new WebClient();
				webClient2.DownloadFile(new Uri(uriString2), text5);
				webClient2.Dispose();
				using (Bitmap original2 = new Bitmap(text5))
				{
					picBoxArt.Image = new Bitmap(original2);
				}
				File.Delete(text5);
			}
			catch
			{
				picBoxArt.Image = null;
			}
			panelPictureBoxes_SizeChanged(this, new EventArgs());
		}

		private void panelPictureBoxes_SizeChanged(object sender, EventArgs e)
		{
			picTitleScreen.Height = ((picTitleScreen.Image != null) ? Math.Min((panelPictureBoxes.Height - 6) / 2, picTitleScreen.Image.Height) : ((panelPictureBoxes.Height - 6) / 2));
			picBoxArt.Height = panelPictureBoxes.Height - picTitleScreen.Height - 10;
		}

		private void frmDatabaseSearch_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (SearchMode == DatabaseSearchMode.MODE_STANDALONE)
			{
				PlatformCommonUtils.MainForm.GamesDatabaseForm = null;
			}
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			string filter = Utils.RemoveDiacritics(txtSearch.Text).ToLower();
			lstGames.Items.Clear();
			foreach (Tuple<GameMetadata, string, bool> item in CurrentGamesList.Where((Tuple<GameMetadata, string, bool> g) => Utils.RemoveDiacritics(g.Item1.ToString()).ToLower().Contains(filter)))
			{
				lstGames.Items.Add(item);
			}
			lblGamesCount.Text = ((CurrentGamesList.Count > 0) ? string.Format(strings.database_search_games_count_label, CurrentGamesList.Count) : strings.database_search_no_games_label);
			if (string.IsNullOrEmpty(filter))
			{
				txtSearch.BackColor = SystemColors.Window;
				return;
			}
			Label label = lblGamesCount;
			label.Text = label.Text + " " + ((lstGames.Items.Count > 0) ? string.Format(strings.database_search_games_filter_label, lstGames.Items.Count) : strings.database_search_no_games_filter_label);
			txtSearch.BackColor = ((lstGames.Items.Count > 0) ? Color.LightGreen : Color.FromArgb(255, 128, 128));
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmDatabaseSearch));
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.lblPlatform = new System.Windows.Forms.Label();
			this.comboPlatform = new System.Windows.Forms.ComboBox();
			this.lblGamesList = new System.Windows.Forms.Label();
			this.lblGamesCount = new System.Windows.Forms.Label();
			this.lstGames = new System.Windows.Forms.ListBox();
			this.lblGameName = new System.Windows.Forms.Label();
			this.lblGamePublisher = new System.Windows.Forms.Label();
			this.lblGameYear = new System.Windows.Forms.Label();
			this.lblGameCRC = new System.Windows.Forms.Label();
			this.picTitleScreen = new PictureBoxWithInterpolationMode();
			this.picBoxArt = new PictureBoxWithInterpolationMode();
			this.panelPictureBoxes = new System.Windows.Forms.Panel();
			this.lblSearch = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)this.picTitleScreen).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picBoxArt).BeginInit();
			this.panelPictureBoxes.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			this.lblPlatform.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblPlatform, "lblPlatform");
			this.lblPlatform.Name = "lblPlatform";
			this.lblPlatform.UseMnemonic = false;
			this.comboPlatform.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboPlatform.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.comboPlatform, "comboPlatform");
			this.comboPlatform.Name = "comboPlatform";
			this.comboPlatform.SelectedIndexChanged += new System.EventHandler(comboPlatform_SelectedIndexChanged);
			this.lblGamesList.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGamesList, "lblGamesList");
			this.lblGamesList.Name = "lblGamesList";
			this.lblGamesList.UseMnemonic = false;
			this.lblGamesCount.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGamesCount, "lblGamesCount");
			this.lblGamesCount.Name = "lblGamesCount";
			this.lblGamesCount.UseMnemonic = false;
			this.lstGames.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.lstGames, "lstGames");
			this.lstGames.Name = "lstGames";
			this.lstGames.Sorted = true;
			this.lstGames.SelectedIndexChanged += new System.EventHandler(lstGames_SelectedIndexChanged);
			this.lblGameName.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGameName, "lblGameName");
			this.lblGameName.Name = "lblGameName";
			this.lblGameName.UseMnemonic = false;
			this.lblGamePublisher.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGamePublisher, "lblGamePublisher");
			this.lblGamePublisher.Name = "lblGamePublisher";
			this.lblGamePublisher.UseMnemonic = false;
			this.lblGameYear.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGameYear, "lblGameYear");
			this.lblGameYear.Name = "lblGameYear";
			this.lblGameYear.UseMnemonic = false;
			this.lblGameCRC.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblGameCRC, "lblGameCRC");
			this.lblGameCRC.Name = "lblGameCRC";
			this.lblGameCRC.UseMnemonic = false;
			this.picTitleScreen.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.picTitleScreen, "picTitleScreen");
			this.picTitleScreen.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picTitleScreen.Name = "picTitleScreen";
			this.picTitleScreen.TabStop = false;
			this.picBoxArt.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.picBoxArt, "picBoxArt");
			this.picBoxArt.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picBoxArt.Name = "picBoxArt";
			this.picBoxArt.TabStop = false;
			this.panelPictureBoxes.BackColor = System.Drawing.Color.Transparent;
			this.panelPictureBoxes.Controls.Add(this.picBoxArt);
			this.panelPictureBoxes.Controls.Add(this.picTitleScreen);
			componentResourceManager.ApplyResources(this.panelPictureBoxes, "panelPictureBoxes");
			this.panelPictureBoxes.Name = "panelPictureBoxes";
			this.panelPictureBoxes.SizeChanged += new System.EventHandler(panelPictureBoxes_SizeChanged);
			this.lblSearch.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblSearch, "lblSearch");
			this.lblSearch.Name = "lblSearch";
			this.lblSearch.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.txtSearch, "txtSearch");
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.TextChanged += new System.EventHandler(txtSearch_TextChanged);
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.txtSearch);
			base.Controls.Add(this.lblSearch);
			base.Controls.Add(this.lblGameCRC);
			base.Controls.Add(this.lblGameYear);
			base.Controls.Add(this.lblGamePublisher);
			base.Controls.Add(this.lblGameName);
			base.Controls.Add(this.lstGames);
			base.Controls.Add(this.lblGamesList);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.lblGamesCount);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.lblPlatform);
			base.Controls.Add(this.comboPlatform);
			base.Controls.Add(this.panelPictureBoxes);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmDatabaseSearch";
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(frmDatabaseSearch_FormClosed);
			base.SizeChanged += new System.EventHandler(frmDatabaseSearch_SizeChanged);
			((System.ComponentModel.ISupportInitialize)this.picTitleScreen).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picBoxArt).EndInit();
			this.panelPictureBoxes.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
