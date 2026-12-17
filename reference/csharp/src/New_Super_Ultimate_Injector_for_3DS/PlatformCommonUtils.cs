using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.Library;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.SNES;
using rmortega77.CsHTTPServer;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public static class PlatformCommonUtils
	{
		public enum ExportCIAResult
		{
			RESULT_OK,
			RESULT_INVALID_BANNER,
			RESULT_INVALID_ICON,
			RESULT_INVALID_PRODUCT_CODE_OR_TITLEID,
			RESULT_NULL_PROJECT,
			RESULT_ERROR_DURING_PROCESS
		}

		public static frmMain MainForm;

		public static ApplicationSettings ApplicationSettings;

		public static List<frmHelpPopup> TooltipList = new List<frmHelpPopup>();

		private static CsHTTPServer HTTPServer;

		private static Socket s;

		public static Semaphore DatabaseFilesSemaphore = new Semaphore(1, 1);

		public static Dictionary<string, Tuple<string, List<string>>> CoreOptionsDictionary;

		public static string GetCoreOptionDescriptionFromKey(string key)
		{
			return CoreOptionsDictionary[key].Item1;
		}

		public static string GetCoreOptionKeyFromDescription(string description)
		{
			foreach (KeyValuePair<string, Tuple<string, List<string>>> item in CoreOptionsDictionary)
			{
				if (item.Value.Item1 == description)
				{
					return item.Key;
				}
			}
			return null;
		}

		public static List<string> GetCoreOptionsListFromKey(string key)
		{
			return CoreOptionsDictionary[key].Item2;
		}

		public static List<string> GetCoreOptionsListFromDescription(string description)
		{
			return GetCoreOptionsListFromKey(GetCoreOptionKeyFromDescription(description));
		}

		public static string GetFormattedInjectionMethodInfo(string info, Color backgroundColor)
		{
			string text = info;
			string text2 = "<style>" + $"body, table {{ margin:0; padding:0; background-color: rgb({backgroundColor.R},{backgroundColor.G},{backgroundColor.B}); font-family: sans-serif; font-size:8pt;}} " + "table { margin-left:20pt; } table, th, td { border: 1px solid black; border-collapse: collapse;} </style>";
			int num = Utils.StringCount(text, "<th>");
			text = text.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n<table>", "<table>")
				.Replace("\n<tr>", "<tr>")
				.Replace("\n<th>", "<th>")
				.Replace("<th>", (num != 0) ? ("<th style=\"width: " + 100 / num + "%;\">") : "<th>")
				.Replace("\n<td>", "<td>")
				.Replace("\n</table>", "</table>")
				.Replace("\n</tr>", "</tr>")
				.Replace("\n <ul>", "<ul>")
				.Replace("\n</ul>", "</ul>")
				.Replace("\n<li>", "<li>")
				.Replace("</ul>\n\n", "</ul>\n")
				.Replace("</ul>\n", "</ul>")
				.Replace("<ul>", "<ul style=\"margin-top:0px;\">")
				.Replace("<table>", "<table style=\"width: 90%\" cellpadding=\"3\">")
				.Replace("<hr/>\n", "<hr color=\"black\" size=\"1px\"/>")
				.Replace("\n", "<br/>")
				.Replace("\t", "&emsp;&emsp;");
			return text2 + Environment.NewLine + "<body>" + Environment.NewLine + text + Environment.NewLine + "</body>";
		}

		public static Platform GetConsolePlatformFromName(string name)
		{
			if (name == constants.library_platform_name_gb)
			{
				return Platform.PLATFORM_GB;
			}
			if (name == constants.library_platform_name_gbc)
			{
				return Platform.PLATFORM_GBC;
			}
			if (name == constants.library_platform_name_gba)
			{
				return Platform.PLATFORM_GBA;
			}
			if (name == constants.library_platform_name_nes)
			{
				return Platform.PLATFORM_NES;
			}
			if (name == constants.library_platform_name_fds)
			{
				return Platform.PLATFORM_FDS;
			}
			if (name == constants.library_platform_name_snes)
			{
				return Platform.PLATFORM_SNES;
			}
			if (name == constants.library_platform_name_gen)
			{
				return Platform.PLATFORM_GEN;
			}
			if (name == constants.library_platform_name_gg)
			{
				return Platform.PLATFORM_GG;
			}
			if (name == constants.library_platform_name_pce)
			{
				return Platform.PLATFORM_PCE;
			}
			if (name == constants.library_platform_name_web)
			{
				return Platform.PLATFORM_WEB;
			}
			if (name == constants.library_platform_name_video)
			{
				return Platform.PLATFORM_VIDEO;
			}
			throw new Exception("Not implemented.");
		}

		public static string GetConsoleNameFromPlatform(Platform platform)
		{
			switch (platform)
			{
			case Platform.PLATFORM_GB:
				return constants.library_platform_name_gb;
			case Platform.PLATFORM_GBC:
				return constants.library_platform_name_gbc;
			case Platform.PLATFORM_GBA:
				return constants.library_platform_name_gba;
			case Platform.PLATFORM_NES:
				return constants.library_platform_name_nes;
			case Platform.PLATFORM_FDS:
				return constants.library_platform_name_fds;
			case Platform.PLATFORM_SNES:
				return constants.library_platform_name_snes;
			case Platform.PLATFORM_GEN:
				return constants.library_platform_name_gen;
			case Platform.PLATFORM_GG:
				return constants.library_platform_name_gg;
			case Platform.PLATFORM_PCE:
				return constants.library_platform_name_pce;
			case Platform.PLATFORM_WEB:
				return constants.library_platform_name_web;
			case Platform.PLATFORM_VIDEO:
				return constants.library_platform_name_video;
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static void InitializeCoreOptionsDictionary()
		{
			CoreOptionsDictionary = new Dictionary<string, Tuple<string, List<string>>>();
			CoreOptionsDictionary.Add("gambatte_gb_colorization", new Tuple<string, List<string>>("Gambatte: GB Colorization", new List<string> { "disabled", "auto", "internal", "custom" }));
			CoreOptionsDictionary.Add("gambatte_gb_internal_palette", new Tuple<string, List<string>>("Gambatte: Internal Palette", new List<string>
			{
				"GBC - Blue", "GBC - Brown", "GBC - Dark Blue", "GBC - Dark Brown", "GBC - Dark Green", "GBC - Grayscale", "GBC - Green", "GBC - Inverted", "GBC - Orange", "GBC - Pastel Mix",
				"GBC - Red", "GBC - Yellow", "Special 1", "Special 2", "Special 3"
			}));
			CoreOptionsDictionary.Add("gambatte_gbc_color_correction", new Tuple<string, List<string>>("Gambatte: Color correction", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("gambatte_gb_hwmode", new Tuple<string, List<string>>("Gambatte: Emulated hardware", new List<string> { "Auto", "GB", "GBA" }));
			CoreOptionsDictionary.Add("gambatte_gb_link_mode", new Tuple<string, List<string>>("Gambatte: GameBoy Link Mode", new List<string> { "Not Connected", "Network Server", "Network Client" }));
			CoreOptionsDictionary.Add("gambatte_gb_link_network_port", new Tuple<string, List<string>>("Gambatte: Network Link Port", new List<string>
			{
				"56400", "56401", "56402", "56403", "56404", "56405", "56406", "56407", "56408", "56409",
				"56410", "56411", "56412", "56413", "56414", "56415", "56416", "56417", "56418", "56419",
				"56420"
			}));
			CoreOptionsDictionary.Add("gambatte_gb_link_network_server_ip_octet1", new Tuple<string, List<string>>("Gambatte: Network link server address part 1 (client only)", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
				"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
				"40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
				"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
				"60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
				"70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
				"80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
				"90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
				"100", "101", "102", "103", "104", "105", "106", "107", "108", "109",
				"110", "111", "112", "113", "114", "115", "116", "117", "118", "119",
				"120", "121", "122", "123", "124", "125", "126", "127", "128", "129",
				"130", "131", "132", "133", "134", "135", "136", "137", "138", "139",
				"140", "141", "142", "143", "144", "145", "146", "147", "148", "149",
				"150", "151", "152", "153", "154", "155", "156", "157", "158", "159",
				"160", "161", "162", "163", "164", "165", "166", "167", "168", "169",
				"170", "171", "172", "173", "174", "175", "176", "177", "178", "179",
				"180", "181", "182", "183", "184", "185", "186", "187", "188", "189",
				"190", "191", "192", "193", "194", "195", "196", "197", "198", "199",
				"200", "201", "202", "203", "204", "205", "206", "207", "208", "209",
				"210", "211", "212", "213", "214", "215", "216", "217", "218", "219",
				"220", "221", "222", "223", "224", "225", "226", "227", "228", "229",
				"230", "231", "232", "233", "234", "235", "236", "237", "238", "239",
				"240", "241", "242", "243", "244", "245", "246", "247", "248", "249",
				"250", "251", "252", "253", "254", "255"
			}));
			CoreOptionsDictionary.Add("gambatte_gb_link_network_server_ip_octet2", new Tuple<string, List<string>>("Gambatte: Network link server address part 2 (client only)", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
				"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
				"40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
				"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
				"60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
				"70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
				"80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
				"90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
				"100", "101", "102", "103", "104", "105", "106", "107", "108", "109",
				"110", "111", "112", "113", "114", "115", "116", "117", "118", "119",
				"120", "121", "122", "123", "124", "125", "126", "127", "128", "129",
				"130", "131", "132", "133", "134", "135", "136", "137", "138", "139",
				"140", "141", "142", "143", "144", "145", "146", "147", "148", "149",
				"150", "151", "152", "153", "154", "155", "156", "157", "158", "159",
				"160", "161", "162", "163", "164", "165", "166", "167", "168", "169",
				"170", "171", "172", "173", "174", "175", "176", "177", "178", "179",
				"180", "181", "182", "183", "184", "185", "186", "187", "188", "189",
				"190", "191", "192", "193", "194", "195", "196", "197", "198", "199",
				"200", "201", "202", "203", "204", "205", "206", "207", "208", "209",
				"210", "211", "212", "213", "214", "215", "216", "217", "218", "219",
				"220", "221", "222", "223", "224", "225", "226", "227", "228", "229",
				"230", "231", "232", "233", "234", "235", "236", "237", "238", "239",
				"240", "241", "242", "243", "244", "245", "246", "247", "248", "249",
				"250", "251", "252", "253", "254", "255"
			}));
			CoreOptionsDictionary.Add("gambatte_gb_link_network_server_ip_octet3", new Tuple<string, List<string>>("Gambatte: Network link server address part 3 (client only)", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
				"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
				"40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
				"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
				"60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
				"70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
				"80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
				"90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
				"100", "101", "102", "103", "104", "105", "106", "107", "108", "109",
				"110", "111", "112", "113", "114", "115", "116", "117", "118", "119",
				"120", "121", "122", "123", "124", "125", "126", "127", "128", "129",
				"130", "131", "132", "133", "134", "135", "136", "137", "138", "139",
				"140", "141", "142", "143", "144", "145", "146", "147", "148", "149",
				"150", "151", "152", "153", "154", "155", "156", "157", "158", "159",
				"160", "161", "162", "163", "164", "165", "166", "167", "168", "169",
				"170", "171", "172", "173", "174", "175", "176", "177", "178", "179",
				"180", "181", "182", "183", "184", "185", "186", "187", "188", "189",
				"190", "191", "192", "193", "194", "195", "196", "197", "198", "199",
				"200", "201", "202", "203", "204", "205", "206", "207", "208", "209",
				"210", "211", "212", "213", "214", "215", "216", "217", "218", "219",
				"220", "221", "222", "223", "224", "225", "226", "227", "228", "229",
				"230", "231", "232", "233", "234", "235", "236", "237", "238", "239",
				"240", "241", "242", "243", "244", "245", "246", "247", "248", "249",
				"250", "251", "252", "253", "254", "255"
			}));
			CoreOptionsDictionary.Add("gambatte_gb_link_network_server_ip_octet4", new Tuple<string, List<string>>("Gambatte: Network link server address part 4 (client only)", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
				"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
				"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
				"40", "41", "42", "43", "44", "45", "46", "47", "48", "49",
				"50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
				"60", "61", "62", "63", "64", "65", "66", "67", "68", "69",
				"70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
				"80", "81", "82", "83", "84", "85", "86", "87", "88", "89",
				"90", "91", "92", "93", "94", "95", "96", "97", "98", "99",
				"100", "101", "102", "103", "104", "105", "106", "107", "108", "109",
				"110", "111", "112", "113", "114", "115", "116", "117", "118", "119",
				"120", "121", "122", "123", "124", "125", "126", "127", "128", "129",
				"130", "131", "132", "133", "134", "135", "136", "137", "138", "139",
				"140", "141", "142", "143", "144", "145", "146", "147", "148", "149",
				"150", "151", "152", "153", "154", "155", "156", "157", "158", "159",
				"160", "161", "162", "163", "164", "165", "166", "167", "168", "169",
				"170", "171", "172", "173", "174", "175", "176", "177", "178", "179",
				"180", "181", "182", "183", "184", "185", "186", "187", "188", "189",
				"190", "191", "192", "193", "194", "195", "196", "197", "198", "199",
				"200", "201", "202", "203", "204", "205", "206", "207", "208", "209",
				"210", "211", "212", "213", "214", "215", "216", "217", "218", "219",
				"220", "221", "222", "223", "224", "225", "226", "227", "228", "229",
				"230", "231", "232", "233", "234", "235", "236", "237", "238", "239",
				"240", "241", "242", "243", "244", "245", "246", "247", "248", "249",
				"250", "251", "252", "253", "254", "255"
			}));
			CoreOptionsDictionary.Add("tgbdual_gblink_enable", new Tuple<string, List<string>>("TGB Dual: GB Link Enable", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("tgbdual_screen_placement", new Tuple<string, List<string>>("TGB Dual: Screen placement", new List<string> { "horizontal", "vertical" }));
			CoreOptionsDictionary.Add("tgbdual_switch_screens", new Tuple<string, List<string>>("TGB Dual: Switch player screens", new List<string> { "normal", "switched" }));
			CoreOptionsDictionary.Add("tgbdual_single_screen_mp", new Tuple<string, List<string>>("TGB Dual: Show player screens", new List<string> { "both players", "player 1 only", "player 2 only" }));
			CoreOptionsDictionary.Add("mgba_solar_sensor_level", new Tuple<string, List<string>>("mGBA: Solar sensor level", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10"
			}));
			CoreOptionsDictionary.Add("mgba_allow_opposing_directions", new Tuple<string, List<string>>("mGBA: Allow opposing directional input", new List<string> { "OFF", "ON" }));
			CoreOptionsDictionary.Add("mgba_use_bios", new Tuple<string, List<string>>("mGBA: Use BIOS file if found", new List<string> { "ON", "OFF" }));
			CoreOptionsDictionary.Add("mgba_skip_bios", new Tuple<string, List<string>>("mGBA: Skip BIOS intro", new List<string> { "OFF", "ON" }));
			CoreOptionsDictionary.Add("mgba_idle_optimization", new Tuple<string, List<string>>("mGBA: Idle loop removal", new List<string> { "Remove Known", "Detect and Remove", "Don't Remove" }));
			CoreOptionsDictionary.Add("mgba_frameskip", new Tuple<string, List<string>>("mGBA: Frameskip", new List<string>
			{
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				"10"
			}));
			CoreOptionsDictionary.Add("gpsp_drc", new Tuple<string, List<string>>("gpSP: Dynamic recompiler", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("fceumm_region", new Tuple<string, List<string>>("FCEUmm: Region Override", new List<string> { "Auto", "NTSC", "PAL", "Dendy" }));
			CoreOptionsDictionary.Add("fceumm_aspect", new Tuple<string, List<string>>("FCEUmm: Preferred aspect ratio", new List<string> { "8:7 PAR", "4:3" }));
			CoreOptionsDictionary.Add("fceumm_palette", new Tuple<string, List<string>>("FCEUmm: Color Palette", new List<string>
			{
				"default", "asqrealc", "nintendo-vc", "rgb", "yuv-v3", "unsaturated-final", "sony-cxa2025as-us", "pal", "bmf-final2", "bmf-final3",
				"smooth-fbx", "composite-direct-fbx", "pvm-style-d93-fbx", "ntsc-hardware-fbx", "nes-classic-fbx-fs", "nescap", "wavebeam", "raw", "custom"
			}));
			CoreOptionsDictionary.Add("fceumm_use_ntsc", new Tuple<string, List<string>>("FCEUmm: Use NTSC Palette", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("fceumm_nospritelimit", new Tuple<string, List<string>>("FCEUmm: No Sprite Limit", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("fceumm_sndvolume", new Tuple<string, List<string>>("FCEUmm: Sound Volume", new List<string>
			{
				"150", "160", "170", "180", "190", "200", "210", "220", "230", "240",
				"250", "0", "10", "20", "30", "40", "50", "60", "70", "80",
				"90", "100", "110", "120", "130", "140"
			}));
			CoreOptionsDictionary.Add("fceumm_sndquality", new Tuple<string, List<string>>("FCEUmm: Sound Quality", new List<string> { "Low", "High", "Very High" }));
			CoreOptionsDictionary.Add("fceumm_swapduty", new Tuple<string, List<string>>("FCEUmm: Swap Duty Cycles", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("fceumm_turbo_enable", new Tuple<string, List<string>>("FCEUmm: Turbo Enable", new List<string> { "None", "Player 1", "Player 2", "Both" }));
			CoreOptionsDictionary.Add("fceumm_turbo_delay", new Tuple<string, List<string>>("FCEUmm: Turbo Delay (in frames)", new List<string> { "3", "5", "10", "15", "30", "60", "1", "2" }));
			CoreOptionsDictionary.Add("fceumm_zapper_mode", new Tuple<string, List<string>>("FCEUmm: Zapper Mode", new List<string> { "pointer", "mouse" }));
			CoreOptionsDictionary.Add("fceumm_show_crosshair", new Tuple<string, List<string>>("FCEUmm: Show Crosshair", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("fceumm_overclocking", new Tuple<string, List<string>>("FCEUmm: Overclocking", new List<string> { "disabled", "2x-Postrender", "2x-VBlank" }));
			CoreOptionsDictionary.Add("nestopia_blargg_ntsc_filter", new Tuple<string, List<string>>("Nestopia: Blargg NTSC filter", new List<string> { "disabled", "composite", "svideo", "rgb", "monochrome" }));
			CoreOptionsDictionary.Add("nestopia_palette", new Tuple<string, List<string>>("Nestopia: Palette", new List<string>
			{
				"cxa2025as", "consumer", "canonical", "alternative", "rgb", "pal", "composite-direct-fbx", "pvm-style-d93-fbx", "ntsc-hardware-fbx", "nes-classic-fbx-fs",
				"raw", "custom"
			}));
			CoreOptionsDictionary.Add("nestopia_nospritelimit", new Tuple<string, List<string>>("Nestopia: Remove 8-sprites-per-scanline hardware limit", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("nestopia_overclock", new Tuple<string, List<string>>("Nestopia: CPU Speed (Overclock)", new List<string> { "1x", "2x" }));
			CoreOptionsDictionary.Add("nestopia_fds_auto_insert", new Tuple<string, List<string>>("Nestopia: Automatically insert first FDS disk on reset", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("nestopia_aspect", new Tuple<string, List<string>>("Nestopia: Preferred aspect ratio", new List<string> { "auto", "ntsc", "pal", "4:3" }));
			CoreOptionsDictionary.Add("nestopia_genie_distortion", new Tuple<string, List<string>>("Nestopia: Game Genie Sound Distortion", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("nestopia_favored_system", new Tuple<string, List<string>>("Nestopia: Favored System", new List<string> { "auto", "ntsc", "pal", "famicom", "dendy" }));
			CoreOptionsDictionary.Add("nestopia_ram_power_state", new Tuple<string, List<string>>("Nestopia: RAM Power-on State", new List<string> { "0x00", "0xFF", "random" }));
			CoreOptionsDictionary.Add("nestopia_turbo_pulse", new Tuple<string, List<string>>("Nestopia: Turbo Pulse Speed", new List<string> { "2", "3", "4", "5", "6", "7", "8", "9" }));
			CoreOptionsDictionary.Add("virtuanes_font", new Tuple<string, List<string>>("VirtuaNES 3ds: Font", new List<string> { "Tempesta", "Ronda", "Arial" }));
			CoreOptionsDictionary.Add("virtuanes_vol", new Tuple<string, List<string>>("VirtuaNES 3ds: Volume Amplification", new List<string> { "100% Default volume", "125%", "150%", "175%", "200%", "225%", "250%", "275%", "300%" }));
			CoreOptionsDictionary.Add("virtuanes_frameskips", new Tuple<string, List<string>>("VirtuaNES 3ds: Frameskip", new List<string> { "disable", "max 1 consecutive skipped frame", "max 2 consecutive skipped frames", "max 3 consecutive skipped frames", "max 4 consecutive skipped frames" }));
			CoreOptionsDictionary.Add("virtuanes_framerate", new Tuple<string, List<string>>("VirtuaNES 3ds: Framerate", new List<string> { "Default based on ROM", "50 FPS", "60 FPS" }));
			CoreOptionsDictionary.Add("virtuanes_allSprites", new Tuple<string, List<string>>("VirtuaNES 3ds: Flickering Sprites", new List<string> { "Hardware Accurate", "Better Visuals" }));
			CoreOptionsDictionary.Add("catsfc_VideoMode", new Tuple<string, List<string>>("CATSFC/CATSFC Plus: Video Mode", new List<string> { "auto", "NTSC", "PAL" }));
			CoreOptionsDictionary.Add("snes9x_font", new Tuple<string, List<string>>("Snes9x 3ds: Font", new List<string> { "Tempesta", "Ronda", "Arial" }));
			CoreOptionsDictionary.Add("snes9x_frameskips", new Tuple<string, List<string>>("Snes9x 3ds: Frameskip", new List<string> { "disable", "max 1 consecutive skipped frame", "max 2 consecutive skipped frames", "max 3 consecutive skipped frames", "max 4 consecutive skipped frames" }));
			CoreOptionsDictionary.Add("snes9x_framerate", new Tuple<string, List<string>>("Snes9x 3ds: Framerate", new List<string> { "Default based on ROM region", "50 FPS", "60 FPS", "Match 3DS refresh rate" }));
			CoreOptionsDictionary.Add("snes9x_vol", new Tuple<string, List<string>>("Snes9x 3ds: Volume Amplification", new List<string> { "100% Default volume", "125%", "150%", "175%", "200%", "225%", "250%", "275%", "300%" }));
			CoreOptionsDictionary.Add("snes9x_palFix", new Tuple<string, List<string>>("Snes9x 3ds: In-Frame Palette Changes", new List<string> { "Enabled - Best (not 100% accurate); slower", "Disabled Style 1 - Faster than \"Enabled\"", "Disabled Style 2 - Faster than \"Enabled\"" }));
			CoreOptionsDictionary.Add("snes9x_sram_interval", new Tuple<string, List<string>>("Snes9x 3ds: SRAM Auto-Save Delay", new List<string> { "1 second", "10 seconds", "60 seconds", "Never" }));
			CoreOptionsDictionary.Add("snes9x_force_sram_write", new Tuple<string, List<string>>("Snes9x 3ds: Force SRAM Write on Pause", new List<string> { "Disabled", "Enabled" }));
			CoreOptionsDictionary.Add("picodrive_input1", new Tuple<string, List<string>>("PicoDrive: Input device 1", new List<string> { "3 button pad", "6 button pad", "None" }));
			CoreOptionsDictionary.Add("picodrive_input2", new Tuple<string, List<string>>("PicoDrive: Input device 2", new List<string> { "3 button pad", "6 button pad", "None" }));
			CoreOptionsDictionary.Add("picodrive_sprlim", new Tuple<string, List<string>>("PicoDrive: No sprite limit", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("picodrive_ramcart", new Tuple<string, List<string>>("PicoDrive: MegaCD RAM cart", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("picodrive_region", new Tuple<string, List<string>>("PicoDrive: Region", new List<string> { "Auto", "Japan NTSC", "Japan PAL", "US", "Europe" }));
			CoreOptionsDictionary.Add("picodrive_region_fps", new Tuple<string, List<string>>("PicoDrive: Region FPS", new List<string> { "Auto", "NTSC", "PAL" }));
			CoreOptionsDictionary.Add("picodrive_aspect", new Tuple<string, List<string>>("PicoDrive: Core-provided aspect ratio", new List<string> { "PAR", "4/3", "CRT" }));
			CoreOptionsDictionary.Add("picodrive_drc", new Tuple<string, List<string>>("PicoDrive: Dynamic recompilers", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_system_hw", new Tuple<string, List<string>>("Genesis Plus GX: System hardware", new List<string> { "auto", "sg-1000", "sg-1000 II", "mark-III", "master system", "master system II", "game gear", "mega drive / genesis" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_region_detect", new Tuple<string, List<string>>("Genesis Plus GX: System region", new List<string> { "auto", "ntsc-u", "pal", "ntsc-j" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_force_dtack", new Tuple<string, List<string>>("Genesis Plus GX: System lockups", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_bios", new Tuple<string, List<string>>("Genesis Plus GX: System bootrom", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_bram", new Tuple<string, List<string>>("Genesis Plus GX: CD System BRAM", new List<string> { "per bios", "per game" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_addr_error", new Tuple<string, List<string>>("Genesis Plus GX: 68k address error", new List<string> { "enabled", "disabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_lock_on", new Tuple<string, List<string>>("Genesis Plus GX: Cartridge lock-on", new List<string> { "disabled", "game genie", "action replay (pro)", "sonic & knuckles" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_ym2413", new Tuple<string, List<string>>("Genesis Plus GX: Master System FM", new List<string> { "auto", "disabled", "enabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_dac_bits", new Tuple<string, List<string>>("Genesis Plus GX: YM2612 DAC quantization", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_blargg_ntsc_filter", new Tuple<string, List<string>>("Genesis Plus GX: Blargg NTSC filter", new List<string> { "disabled", "monochrome", "composite", "svideo", "rgb" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_lcd_filter", new Tuple<string, List<string>>("Genesis Plus GX: LCD Ghosting filter", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_overscan", new Tuple<string, List<string>>("Genesis Plus GX: Borders", new List<string> { "disabled", "top/bottom", "left/right", "full" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_gg_extra", new Tuple<string, List<string>>("Genesis Plus GX: Game Gear extended screen", new List<string> { "disabled", "enabled" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_aspect_ratio", new Tuple<string, List<string>>("Genesis Plus GX: Core-provided aspect ratio", new List<string> { "auto", "NTSC PAR", "PAL PAR" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_render", new Tuple<string, List<string>>("Genesis Plus GX: Interlaced mode 2 output", new List<string> { "single field", "double field" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_gun_cursor", new Tuple<string, List<string>>("Genesis Plus GX: Show Lightgun crosshair", new List<string> { "no", "yes" }));
			CoreOptionsDictionary.Add("genesis_plus_gx_invert_mouse", new Tuple<string, List<string>>("Genesis Plus GX: Invert Mouse Y-axis", new List<string> { "no", "yes" }));
		}

		public static Control RegisterTooltip(Control control, string helpText)
		{
			control.MouseHover += delegate
			{
				bool flag = false;
				foreach (frmHelpPopup item in Enumerable.Reverse(TooltipList))
				{
					if (item.AssociatedControl == control)
					{
						flag = true;
					}
					else
					{
						item.Close();
						TooltipList.Remove(item);
					}
				}
				if (!flag && ApplicationSettings.ShowTooltips)
				{
					Rectangle cursorRectangle = Utils.GetCursorRectangle(control.Cursor);
					frmHelpPopup frmHelpPopup2 = new frmHelpPopup(control, Cursor.Position.X + (cursorRectangle.Right + 1 - control.Cursor.HotSpot.X) + 1, Cursor.Position.Y + (cursorRectangle.Bottom + 1 - control.Cursor.HotSpot.Y) + 1, 300, 1, helpText);
					TooltipList.Add(frmHelpPopup2);
					frmHelpPopup2.Show();
				}
			};
			control.MouseLeave += delegate
			{
				foreach (frmHelpPopup item2 in Enumerable.Reverse(TooltipList))
				{
					if (item2.AssociatedControl == control)
					{
						item2.Close();
						TooltipList.Remove(item2);
					}
				}
			};
			return control;
		}

		private static void GotData(IAsyncResult result)
		{
			DeletePushFiles((int)result.AsyncState);
			s.Close();
			HTTPServer.Stop();
		}

		// NSUI-exp: carpeta exclusiva para los CIAs que se envían al 3DS (antes se compartía todo %TEMP%).
		private static string PushFolder
		{
			get
			{
				string text = Path.Combine(Path.GetTempPath(), "nsui-push");
				Directory.CreateDirectory(text);
				return text;
			}
		}

		private static void DeletePushFiles(int filesCount)
		{
			try
			{
				for (int i = 1; i <= filesCount; i++)
				{
					if (File.Exists(PushFolder + "\\push" + i + ".cia"))
					{
						File.Delete(PushFolder + "\\push" + i + ".cia");
					}
				}
			}
			catch
			{
			}
		}

		public static int TryToPushCIAToConsole(string[] possibleCIAs, string ip3DS, bool checkFiles = false)
		{
			int num = 0;
			if (possibleCIAs.Length != 0)
			{
				try
				{
					List<string> list = new List<string>();
					foreach (string text in possibleCIAs)
					{
						if (!checkFiles || Path.GetExtension(text).ToLower() == ".cia")
						{
							num++;
							list.Add(text);
							if (File.Exists(PushFolder + "\\push" + num + ".cia"))
							{
								File.Delete(PushFolder + "\\push" + num + ".cia");
							}
							File.Copy(text, PushFolder + "\\push" + num + ".cia");
						}
					}
					HTTPServer = new MyServer(8080, PushFolder);
					HTTPServer.Start();
					Thread.Sleep(100);
					s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
					s.BeginConnect(ip3DS, 5000, null, null).AsyncWaitHandle.WaitOne(5000, exitContext: true);
					if (!s.Connected)
					{
						s.Close();
						HTTPServer.Stop();
						DeletePushFiles(num);
						if (NsuiMessageBox.Show(string.Format(strings.error_push_cia_failed, ip3DS), constants.app_name, MessageBoxButtons.RetryCancel, MessageBoxIcon.Error) == DialogResult.Retry)
						{
							return TryToPushCIAToConsole(possibleCIAs, ip3DS, checkFiles);
						}
						DeletePushFiles(num);
						return -1;
					}
					string text2 = "";
					for (int j = 1; j <= num; j++)
					{
						text2 = text2 + Utils.GetLocalIPFor(ip3DS) + ":8080/push" + j + ".cia\n";
					}
					byte[] bytes = BitConverter.GetBytes((uint)Encoding.ASCII.GetBytes(text2).Length);
					byte[] bytes2 = Encoding.ASCII.GetBytes(text2);
					Array.Reverse(bytes);
					s.Send(Utils.AppendTwoByteArrays(bytes, bytes2));
					s.BeginReceive(new byte[1], 0, 1, SocketFlags.None, GotData, num);
					return 1;
				}
				catch (Exception ex)
				{
					if (s != null)
					{
						s.Close();
					}
					if (HTTPServer != null)
					{
						HTTPServer.Stop();
					}
					NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
					DeletePushFiles(num);
					return -1;
				}
			}
			DeletePushFiles(num);
			return -1;
		}

		public static Bitmap CreateIcon48FromBitmap(Bitmap sourceBitmap, IconFrameStyle frameStyle, bool stretchByHeight, Platform platform)
		{
			Bitmap bitmap;
			switch (frameStyle)
			{
			case IconFrameStyle.FRAME_NINTENDO:
				bitmap = Resources.icon_48_frame_nintendo;
				break;
			case IconFrameStyle.FRAME_SEGA:
				bitmap = Resources.icon_48_frame_sega;
				break;
			default:
				bitmap = Resources.icon_48_frame_nintendo;
				break;
			}
			Bitmap bitmap2 = Utils.FillColor((frameStyle == IconFrameStyle.FRAME_NONE) ? new Bitmap(48, 48) : new Bitmap(40, 40), Color.Black, (frameStyle == IconFrameStyle.FRAME_NONE) ? new Rectangle(0, 0, 48, 48) : new Rectangle(0, 0, 40, 40));
			Graphics graphics = Graphics.FromImage(bitmap2);
			if (sourceBitmap != null)
			{
				int num;
				int num2;
				if (stretchByHeight)
				{
					num = ((frameStyle == IconFrameStyle.FRAME_NONE) ? 48 : 40);
					num2 = sourceBitmap.Width * num / sourceBitmap.Height;
				}
				else
				{
					num2 = ((frameStyle == IconFrameStyle.FRAME_NONE) ? 48 : ((platform == Platform.PLATFORM_GBA) ? 46 : 40));
					num = sourceBitmap.Height * num2 / sourceBitmap.Width;
				}
				Bitmap bitmap3 = Utils.ResizeBitmap(sourceBitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				graphics.DrawImage(bitmap3, new Rectangle(bitmap2.Width / 2 - bitmap3.Width / 2, bitmap2.Height / 2 - bitmap3.Height / 2, bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
			}
			graphics = Graphics.FromImage(bitmap);
			graphics.DrawImage(bitmap2, (frameStyle == IconFrameStyle.FRAME_NONE) ? new Rectangle(0, 0, 48, 48) : new Rectangle(4, 4, 40, 40));
			return bitmap;
		}

		public static Bitmap CreateIcon24FromBitmap(Bitmap sourceBitmap, IconFrameStyle frameStyle, bool stretchByHeight, Platform platform)
		{
			Bitmap bitmap;
			switch (frameStyle)
			{
			case IconFrameStyle.FRAME_NINTENDO:
				bitmap = Resources.icon_24_frame_nintendo;
				break;
			case IconFrameStyle.FRAME_SEGA:
				bitmap = Resources.icon_24_frame_sega;
				break;
			default:
				bitmap = Resources.icon_24_frame_nintendo;
				break;
			}
			Bitmap bitmap2 = Utils.FillColor((frameStyle == IconFrameStyle.FRAME_NONE) ? new Bitmap(24, 24) : new Bitmap(20, 20), Color.Black, (frameStyle == IconFrameStyle.FRAME_NONE) ? new Rectangle(0, 0, 24, 24) : new Rectangle(0, 0, 20, 20));
			Graphics graphics = Graphics.FromImage(bitmap2);
			if (sourceBitmap != null)
			{
				int num;
				int num2;
				if (stretchByHeight)
				{
					num = ((frameStyle == IconFrameStyle.FRAME_NONE) ? 24 : 20);
					num2 = sourceBitmap.Width * num / sourceBitmap.Height;
				}
				else
				{
					num2 = ((frameStyle == IconFrameStyle.FRAME_NONE) ? 24 : ((platform == Platform.PLATFORM_GBA) ? 24 : 20));
					num = sourceBitmap.Height * num2 / sourceBitmap.Width;
				}
				Bitmap bitmap3 = Utils.ResizeBitmap(sourceBitmap, num2 + ((num2 % 2 != 0) ? 1 : 0), num + ((num % 2 != 0) ? 1 : 0), transparency: false);
				graphics.DrawImage(bitmap3, new Rectangle(bitmap2.Width / 2 - bitmap3.Width / 2, bitmap2.Height / 2 - bitmap3.Height / 2, bitmap3.Width, bitmap3.Height), 0, 0, bitmap3.Width, bitmap3.Height, GraphicsUnit.Pixel);
			}
			graphics = Graphics.FromImage(bitmap);
			graphics.DrawImage(bitmap2, (frameStyle == IconFrameStyle.FRAME_NONE) ? new Rectangle(0, 0, 24, 24) : new Rectangle(2, 2, 20, 20));
			return bitmap;
		}

		public static byte[] CreateIconBinary(string longNameString, string shortNameString, string publisherString, Bitmap icon24Bitmap, Bitmap icon48Bitmap, bool autoSaveOnExit, bool showOnActivityLog, bool disableSaveDataBackups, bool new3DSExclusive)
		{
			byte[] array = new byte[Resources.icon_bin_template.Length];
			Resources.icon_bin_template.CopyTo(array, 0);
			for (int i = 0; i < 16; i++)
			{
				byte[] bytes = Encoding.Unicode.GetBytes(shortNameString.Replace("\r\n", "\n").Trim());
				bytes = Utils.FillWithZeroUntil(bytes, 128);
				byte[] bytes2 = Encoding.Unicode.GetBytes(longNameString.Replace("\r\n", "\n").Trim());
				bytes2 = Utils.FillWithZeroUntil(bytes2, 256);
				byte[] bytes3 = Encoding.Unicode.GetBytes(publisherString.Replace("\r\n", "\n").Trim());
				bytes3 = Utils.FillWithZeroUntil(bytes3, 128);
				array = Utils.ReplaceByOffset(array, bytes, 8 + i * 512);
				array = Utils.ReplaceByOffset(array, bytes2, 136 + i * 512);
				array = Utils.ReplaceByOffset(array, bytes3, 392 + i * 512);
			}
			byte[] dataWithReplacer = Textures.FromBitmap(icon24Bitmap, Textures.ImageFormat.RGB565, ExactSize: true);
			array = Utils.ReplaceByOffset(array, dataWithReplacer, 8256);
			byte[] dataWithReplacer2 = Textures.FromBitmap(icon48Bitmap, Textures.ImageFormat.RGB565, ExactSize: true);
			array = Utils.ReplaceByOffset(array, dataWithReplacer2, 9408);
			return ApplyFlags(array, autoSaveOnExit, showOnActivityLog, disableSaveDataBackups, new3DSExclusive);
		}

		public static byte[] ImportIconBinary(string fileName)
		{
			byte[] array = File.ReadAllBytes(fileName);
			if (array[0] == 83 && array[1] == 77 && array[2] == 68 && array[3] == 72)
			{
				array = Utils.ReplaceByOffset(array, Utils.GetSubArray(Resources.icon_bin_template, 4L, 4L), 4);
				return Utils.ReplaceByOffset(array, Utils.GetSubArray(Resources.icon_bin_template, 8200L, 56L), 8200);
			}
			return null;
		}

		public static byte[] ApplyFlags(byte[] iconBinary, bool autoSaveOnExit, bool showOnActivityLog, bool disableSaveDataBackups, bool new3DSExclusive)
		{
			byte[] array = new byte[iconBinary.Length];
			Array.Copy(iconBinary, array, iconBinary.Length);
			for (int i = 8200; i <= 8215; i++)
			{
				array[i] = 32;
			}
			array = Utils.ReplaceByOffset(array, new byte[4] { 127, 255, 255, 255 }, 8216);
			int num = 0;
			array = Utils.ReplaceByOffset(array, Utils.GetByteArrayFromLittleEndianInteger(num), 8232);
			num |= 1;
			num |= 4;
			if (autoSaveOnExit)
			{
				num |= 0x10;
			}
			num |= 0x80;
			if (showOnActivityLog)
			{
				num |= 0x100;
			}
			if (disableSaveDataBackups)
			{
				num |= 0x400;
			}
			if (new3DSExclusive)
			{
				num |= 0x1000;
			}
			return Utils.ReplaceByOffset(array, Utils.GetByteArrayFromLittleEndianInteger(num), 8232);
		}

		public static int LoadIPSPatch(Platform platform, out List<byte[]> ipsPatchesList, out List<string> ipsFilePathsList)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = strings.dialog_filter_ips;
			openFileDialog.Multiselect = true;
			string text = null;
			string text2 = null;
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				text = ApplicationSettings.LastPathLoadIPSPatchNES;
				break;
			case Platform.PLATFORM_SNES:
				text = ApplicationSettings.LastPathLoadIPSPatchSNES;
				break;
			case Platform.PLATFORM_GB:
				text = ApplicationSettings.LastPathLoadIPSPatchGB;
				break;
			case Platform.PLATFORM_GBC:
				text = ApplicationSettings.LastPathLoadIPSPatchGBC;
				break;
			case Platform.PLATFORM_GBA:
				text = ApplicationSettings.LastPathLoadIPSPatchGBA;
				break;
			case Platform.PLATFORM_GEN:
				text = ApplicationSettings.LastPathLoadIPSPatchGEN;
				break;
			default:
				throw new Exception("Not implemented.");
			}
			if (!string.IsNullOrEmpty(text))
			{
				openFileDialog.InitialDirectory = text;
			}
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				List<byte[]> list = new List<byte[]>();
				string[] fileNames = openFileDialog.FileNames;
				for (int i = 0; i < fileNames.Length; i++)
				{
					byte[] item = File.ReadAllBytes(fileNames[i]);
					list.Add(item);
				}
				ipsPatchesList = list;
				ipsFilePathsList = new List<string>(openFileDialog.FileNames);
				text2 = Path.GetDirectoryName(openFileDialog.FileNames[0]);
				switch (platform)
				{
				case Platform.PLATFORM_NES:
					ApplicationSettings.LastPathLoadIPSPatchNES = text2;
					break;
				case Platform.PLATFORM_SNES:
					ApplicationSettings.LastPathLoadIPSPatchSNES = text2;
					break;
				case Platform.PLATFORM_GB:
					ApplicationSettings.LastPathLoadIPSPatchGB = text2;
					break;
				case Platform.PLATFORM_GBC:
					ApplicationSettings.LastPathLoadIPSPatchGBC = text2;
					break;
				case Platform.PLATFORM_GBA:
					ApplicationSettings.LastPathLoadIPSPatchGBA = text2;
					break;
				case Platform.PLATFORM_GEN:
					ApplicationSettings.LastPathLoadIPSPatchGEN = text2;
					break;
				default:
					throw new Exception("Not implemented.");
				}
				ApplicationSettings.Save(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
				return 0;
			}
			ipsPatchesList = null;
			ipsFilePathsList = null;
			return -1;
		}

		public static GameMetadata GetGameMetadata(Platform platform, string keyword, string database, string keywordMatchStringDatabase, string nameMatchStringDatabase, string publisherMatchStringDatabase, string yearMatchStringDatabase)
		{
			GameMetadata gameMetadata = new GameMetadata();
			gameMetadata.platform = platform;
			gameMetadata.description = "";
			gameMetadata.publisher = "";
			gameMetadata.year = "";
			gameMetadata.img_database_entry = "";
			try
			{
				string text = "";
				XElement xElement = XElement.Parse(database);
				bool flag = false;
				string[] array = keywordMatchStringDatabase?.Split(',');
				string[] array2 = nameMatchStringDatabase?.Split(',');
				string[] array3 = publisherMatchStringDatabase?.Split(',');
				string[] array4 = yearMatchStringDatabase?.Split(',');
				for (int i = 0; i < xElement.Elements().Count(); i++)
				{
					if (flag)
					{
						break;
					}
					text = xElement.Elements().ElementAt(i).ToString();
					if (text.Contains(array[0] + keyword + array[1]))
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (array2 != null)
					{
						gameMetadata.description = WebUtility.HtmlDecode(Utils.GetSubstringByString(array2[0], array2[1], text));
						if (gameMetadata.description == "" && array2.Length > 2)
						{
							gameMetadata.description = Utils.GetSubstringByString(array2[0], array2[2], text);
						}
					}
					if (array3 != null)
					{
						gameMetadata.publisher = WebUtility.HtmlDecode(Utils.GetSubstringByString(array3[0], array3[1], text));
						if (gameMetadata.publisher == "" && array3.Length > 2)
						{
							gameMetadata.publisher = Utils.GetSubstringByString(array3[0], array3[2], text);
						}
					}
					if (array4 != null)
					{
						if (array4[1].StartsWith("["))
						{
							int length = int.Parse(Utils.GetSubstringByString("[", "]", array4[1]));
							gameMetadata.year = text.Substring(text.IndexOf(array4[0]) + array4[0].Length, length);
						}
						else
						{
							gameMetadata.year = Utils.GetSubstringByString(array4[0], array4[1], text);
						}
						if ((gameMetadata.year == "" || gameMetadata.year.Length > 4) && array4.Length > 2)
						{
							gameMetadata.year = Utils.GetSubstringByString(array4[0], array4[2], text);
						}
					}
				}
			}
			catch
			{
			}
			return gameMetadata;
		}

		public static string GetImageDatabaseEntry(string keyword, string database, string keywordMatchStringDatabase, string entryMatchStringDatabase)
		{
			try
			{
				string text = "";
				XElement xElement = XElement.Parse(database);
				bool flag = false;
				string[] array = keywordMatchStringDatabase?.Split(',');
				string[] array2 = entryMatchStringDatabase?.Split(',');
				for (int i = 0; i < xElement.Elements().Count(); i++)
				{
					if (flag)
					{
						break;
					}
					text = xElement.Elements().ElementAt(i).ToString();
					if (text.Contains(array[0] + keyword + array[1]))
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (array2 != null)
					{
						string text2 = WebUtility.HtmlDecode(Utils.GetSubstringByString(array2[0], array2[1], text));
						if (text2 == "" && array2.Length > 2)
						{
							text2 = Utils.GetSubstringByString(array2[0], array2[2], text);
						}
						return text2;
					}
					return "";
				}
				return "";
			}
			catch
			{
				return null;
			}
		}

		public static string GetRawMetadata(string keyword, string database, string keywordMatchStringDatabase)
		{
			string text = "";
			try
			{
				string text2 = "";
				XElement xElement = XElement.Parse(database);
				bool flag = false;
				string[] array = keywordMatchStringDatabase?.Split(',');
				for (int i = 0; i < xElement.Elements().Count(); i++)
				{
					if (flag)
					{
						break;
					}
					text2 = xElement.Elements().ElementAt(i).ToString();
					if (text2.Contains(array[0] + keyword + array[1]))
					{
						flag = true;
					}
				}
				if (flag)
				{
					text = text2;
				}
				return Encoding.UTF8.GetString(Encoding.GetEncoding(1252).GetBytes(text));
			}
			catch (Exception)
			{
				return null;
			}
		}

		public static FetchROMMetadataResult ApplyMetadata(ProjectProperties projectProperties, GameMetadata knownInfo, bool applyMetadata, bool applyImages)
		{
			FetchROMMetadataResult result = FetchROMMetadataResult.RESULT_FOUND_NONE;
			string pattern = "(\\[.*\\])|(\".*\")|('.*')|(\\(.*\\))";
			string text = "";
			string text2 = "";
			string text3 = "";
			string titleScreenFullURL = "";
			string boxArtFullURL = "";
			string text4;
			string text5;
			switch (knownInfo.platform)
			{
			case Platform.PLATFORM_GB:
				text4 = constants.url_prefix_titlescreen_gb;
				text5 = constants.url_prefix_boxart_gb;
				break;
			case Platform.PLATFORM_GBC:
				text4 = constants.url_prefix_titlescreen_gbc;
				text5 = constants.url_prefix_boxart_gbc;
				break;
			case Platform.PLATFORM_GBA:
				text4 = constants.url_prefix_titlescreen_gba;
				text5 = constants.url_prefix_boxart_gba;
				break;
			case Platform.PLATFORM_NES:
				text4 = constants.url_prefix_titlescreen_nes;
				text5 = constants.url_prefix_boxart_nes;
				break;
			case Platform.PLATFORM_FDS:
				text4 = constants.url_prefix_titlescreen_fds;
				text5 = constants.url_prefix_boxart_fds;
				break;
			case Platform.PLATFORM_SNES:
				text4 = constants.url_prefix_titlescreen_snes;
				text5 = constants.url_prefix_boxart_snes;
				break;
			case Platform.PLATFORM_GEN:
				text4 = constants.url_prefix_titlescreen_gen;
				text5 = constants.url_prefix_boxart_gen;
				break;
			default:
				throw new Exception("Not implemented.");
			}
			if (knownInfo.img_database_entry != "")
			{
				string text6 = Uri.EscapeUriString(knownInfo.img_database_entry).Replace("&", "_").Replace("*", "_")
					.Replace("/", "_")
					.Replace(":", "_")
					.Replace("`", "_")
					.Replace("<", "_")
					.Replace(">", "_")
					.Replace("?", "_")
					.Replace("\\", "_")
					.Replace("|", "_");
				titleScreenFullURL = text4 + text6 + ".png";
				boxArtFullURL = text5 + text6 + ".png";
			}
			if (knownInfo.description == "")
			{
				knownInfo.description = knownInfo.img_database_entry;
			}
			knownInfo.description = Regex.Replace(knownInfo.description, pattern, "");
			int num = knownInfo.description.IndexOf(", The");
			if (num > -1)
			{
				knownInfo.description = "The " + knownInfo.description.Substring(0, num) + knownInfo.description.Substring(num + 5);
			}
			num = knownInfo.description.IndexOf(", An");
			if (num > -1)
			{
				knownInfo.description = "An " + knownInfo.description.Substring(0, num) + knownInfo.description.Substring(num + 4);
			}
			num = knownInfo.description.IndexOf(", La");
			if (num > -1)
			{
				knownInfo.description = "La " + knownInfo.description.Substring(0, num) + knownInfo.description.Substring(num + 4);
			}
			num = knownInfo.description.IndexOf(", A");
			if (num > -1)
			{
				knownInfo.description = "A " + knownInfo.description.Substring(0, num) + knownInfo.description.Substring(num + 3);
			}
			knownInfo.description = knownInfo.description.Replace(" - ", ": ").Trim();
			text = knownInfo.description;
			text2 = knownInfo.year;
			text3 = knownInfo.publisher;
			if (knownInfo.publisher == "" && knownInfo.img_database_entry == "")
			{
				result = FetchROMMetadataResult.RESULT_FOUND_NONE;
			}
			else if (knownInfo.publisher != "" && knownInfo.img_database_entry != "")
			{
				result = FetchROMMetadataResult.RESULT_FOUND_BOTH;
			}
			else if (knownInfo.publisher != "" && knownInfo.img_database_entry == "")
			{
				result = FetchROMMetadataResult.RESULT_FOUND_ONLY_METADATA;
			}
			else if (knownInfo.publisher == "" && knownInfo.img_database_entry != "")
			{
				result = FetchROMMetadataResult.RESULT_FOUND_ONLY_IMAGES;
			}
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				if (applyMetadata)
				{
					((GBProjectProperties)projectProperties).GameName = text;
					((GBProjectProperties)projectProperties).GameYear = text2;
					((GBProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((GBProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((GBProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_GBC:
				if (applyMetadata)
				{
					((GBCProjectProperties)projectProperties).GameName = text;
					((GBCProjectProperties)projectProperties).GameYear = text2;
					((GBCProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((GBCProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((GBCProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_GBA:
				if (applyMetadata)
				{
					((GBAProjectProperties)projectProperties).GameName = text;
					((GBAProjectProperties)projectProperties).GameYear = text2;
					((GBAProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((GBAProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((GBAProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_NES:
				if (applyMetadata)
				{
					((NESProjectProperties)projectProperties).GameName = text;
					((NESProjectProperties)projectProperties).GameYear = text2;
					((NESProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((NESProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((NESProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_FDS:
				if (applyMetadata)
				{
					((FDSProjectProperties)projectProperties).GameName = text;
					((FDSProjectProperties)projectProperties).GameYear = text2;
					((FDSProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((FDSProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((FDSProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_SNES:
				if (applyMetadata)
				{
					((SNESProjectProperties)projectProperties).GameName = text;
					((SNESProjectProperties)projectProperties).GameYear = text2;
					((SNESProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((SNESProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((SNESProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			case Platform.PLATFORM_GEN:
				if (applyMetadata)
				{
					((GENProjectProperties)projectProperties).GameName = text;
					((GENProjectProperties)projectProperties).GameYear = text2;
					((GENProjectProperties)projectProperties).GamePublisher = text3;
				}
				if (applyImages)
				{
					((GENProjectProperties)projectProperties).TitleScreenFullURL = titleScreenFullURL;
					((GENProjectProperties)projectProperties).BoxArtFullURL = boxArtFullURL;
				}
				break;
			default:
				throw new Exception("Not implemented.");
			}
			return result;
		}

		public static bool HasValidIcon(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				if (!((GBProjectProperties)projectProperties).UsingImportedIconBinary || ((GBProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((GBProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_GBC:
				if (!((GBCProjectProperties)projectProperties).UsingImportedIconBinary || ((GBCProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((GBCProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_GBA:
				if (!((GBAProjectProperties)projectProperties).UsingImportedIconBinary || ((GBAProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((GBAProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_NES:
				if (!((NESProjectProperties)projectProperties).UsingImportedIconBinary || ((NESProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((NESProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_FDS:
				if (!((FDSProjectProperties)projectProperties).UsingImportedIconBinary || ((FDSProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((FDSProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_SNES:
				if (!((SNESProjectProperties)projectProperties).UsingImportedIconBinary || ((SNESProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((SNESProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			case Platform.PLATFORM_GEN:
				if (!((GENProjectProperties)projectProperties).UsingImportedIconBinary || ((GENProjectProperties)projectProperties).ImportedIconBinary == null)
				{
					if (!((GENProjectProperties)projectProperties).UsingImportedIconBinary && !string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIALongName) && !string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIAShortName))
					{
						return !string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIAPublisher);
					}
					return false;
				}
				return true;
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static bool HasValidBanner(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				if (!((GBProjectProperties)projectProperties).UsingImportedBannerBinary || ((GBProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((GBProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_GBC:
				if (!((GBCProjectProperties)projectProperties).UsingImportedBannerBinary || ((GBCProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((GBCProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_GBA:
				if (!((GBAProjectProperties)projectProperties).UsingImportedBannerBinary || ((GBAProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((GBAProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_NES:
				if (!((NESProjectProperties)projectProperties).UsingImportedBannerBinary || ((NESProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((NESProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_FDS:
				if (!((FDSProjectProperties)projectProperties).UsingImportedBannerBinary || ((FDSProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((FDSProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_SNES:
				if (!((SNESProjectProperties)projectProperties).UsingImportedBannerBinary || ((SNESProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((SNESProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			case Platform.PLATFORM_GEN:
				if (!((GENProjectProperties)projectProperties).UsingImportedBannerBinary || ((GENProjectProperties)projectProperties).ImportedBannerBinary == null)
				{
					return !((GENProjectProperties)projectProperties).UsingImportedBannerBinary;
				}
				return true;
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static bool HasValidProductCodeAndTitleID(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				if (!string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((GBProjectProperties)projectProperties).CIATitleID) && ((GBProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((GBProjectProperties)projectProperties).CIAProductCode))
					{
						return ((GBProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_GBC:
				if (!string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((GBCProjectProperties)projectProperties).CIATitleID) && ((GBCProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((GBCProjectProperties)projectProperties).CIAProductCode))
					{
						return ((GBCProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_GBA:
				if (!string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((GBAProjectProperties)projectProperties).CIATitleID) && ((GBAProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((GBAProjectProperties)projectProperties).CIAProductCode))
					{
						return ((GBAProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_NES:
				if (!string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((NESProjectProperties)projectProperties).CIATitleID) && ((NESProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((NESProjectProperties)projectProperties).CIAProductCode))
					{
						return ((NESProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_FDS:
				if (!string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((FDSProjectProperties)projectProperties).CIATitleID) && ((FDSProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((FDSProjectProperties)projectProperties).CIAProductCode))
					{
						return ((FDSProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_SNES:
				if (!string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((SNESProjectProperties)projectProperties).CIATitleID) && ((SNESProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((SNESProjectProperties)projectProperties).CIAProductCode))
					{
						return ((SNESProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			case Platform.PLATFORM_GEN:
				if (!string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIATitleID) && Utils.AreHex(((GENProjectProperties)projectProperties).CIATitleID) && ((GENProjectProperties)projectProperties).CIATitleID.Length == 5 && !string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIAProductCode))
				{
					if (Utils.AreLettersOrNumbers(((GENProjectProperties)projectProperties).CIAProductCode))
					{
						return ((GENProjectProperties)projectProperties).CIAProductCode.Length == 4;
					}
					return false;
				}
				return false;
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static bool CanImportBannerBin(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				return ((GBProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_GBC:
				return ((GBCProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_GBA:
				return ((GBAProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_NES:
				return ((NESProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_FDS:
				return ((FDSProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_SNES:
				return ((SNESProjectProperties)projectProperties).ROMFilePath != "";
			case Platform.PLATFORM_GEN:
				return ((GENProjectProperties)projectProperties).ROMFilePath != "";
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static bool CanImportIconBin(ProjectProperties projectProperties)
		{
			Platform platform = projectProperties.Platform;
			if ((uint)platform <= 8u)
			{
				return CanImportBannerBin(projectProperties);
			}
			throw new Exception("Not implemented.");
		}

		public static bool CanExportBannerBin(ProjectProperties projectProperties)
		{
			Platform platform = projectProperties.Platform;
			if ((uint)platform <= 8u)
			{
				if (CanImportBannerBin(projectProperties))
				{
					return HasValidBanner(projectProperties);
				}
				return false;
			}
			throw new Exception("Not implemented.");
		}

		public static bool CanExportIconBin(ProjectProperties projectProperties)
		{
			Platform platform = projectProperties.Platform;
			if ((uint)platform <= 8u)
			{
				if (CanImportIconBin(projectProperties))
				{
					return HasValidIcon(projectProperties);
				}
				return false;
			}
			throw new Exception("Not implemented.");
		}

		public static bool CanExportCIA(ProjectProperties projectProperties)
		{
			bool result = HasValidIcon(projectProperties) && HasValidBanner(projectProperties) && HasValidProductCodeAndTitleID(projectProperties);
			Platform platform = projectProperties.Platform;
			if ((uint)platform <= 8u)
			{
				return result;
			}
			throw new Exception("Not implemented.");
		}

		public static bool CheckBios(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GBA:
				if (((GBAProjectProperties)projectProperties).InjectionMethod == GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER)
				{
					if (!string.IsNullOrEmpty(ApplicationSettings.GBABios))
					{
						return File.Exists(ApplicationSettings.GBABios);
					}
					return false;
				}
				break;
			case Platform.PLATFORM_FDS:
				if (((FDSProjectProperties)projectProperties).InjectionMethod == FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || ((FDSProjectProperties)projectProperties).InjectionMethod == FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || ((FDSProjectProperties)projectProperties).InjectionMethod == FDSInjectionMethod.METHOD_VIRTUANES_FOR_3DS_FORWARDER)
				{
					if (!string.IsNullOrEmpty(ApplicationSettings.FDSBios))
					{
						return File.Exists(ApplicationSettings.FDSBios);
					}
					return false;
				}
				break;
			default:
				throw new Exception("Not implemented.");
			}
			return true;
		}

		public static ExportCIAResult SaveCIAFromProject(Game game, string pathCIA)
		{
			if (game == null)
			{
				return ExportCIAResult.RESULT_NULL_PROJECT;
			}
			return SaveCIAFromProjectFile(game.UIPFile, pathCIA);
		}

		public static ExportCIAResult SaveCIAFromProjectFile(string projectFile, string pathCIA)
		{
			ResourceReader resourceReader = new ResourceReader(projectFile);
			resourceReader.GetResourceData("Platform", out var resourceType, out var resourceData);
			Platform platform = Utils.FromByteArray<Platform>(resourceData);
			ProjectProperties projectProperties = null;
			switch (platform)
			{
			case Platform.PLATFORM_GB:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<GBProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_GBC:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<GBCProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_GBA:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<GBAProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_NES:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<NESProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_FDS:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<FDSProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_SNES:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<SNESProjectProperties>(resourceData);
				break;
			case Platform.PLATFORM_GEN:
				resourceReader.GetResourceData("ProjectProperties", out resourceType, out resourceData);
				projectProperties = Utils.FromByteArray<GENProjectProperties>(resourceData);
				break;
			default:
				throw new Exception("Not implemented.");
			}
			return SaveCIAFromProjectProperties(projectProperties, pathCIA);
		}

		public static ExportCIAResult SaveCIAFromProjectProperties(ProjectProperties projectProperties, string pathCIA)
		{
			if (!HasValidIcon(projectProperties))
			{
				return ExportCIAResult.RESULT_INVALID_ICON;
			}
			if (!HasValidBanner(projectProperties))
			{
				return ExportCIAResult.RESULT_INVALID_BANNER;
			}
			if (!HasValidProductCodeAndTitleID(projectProperties))
			{
				return ExportCIAResult.RESULT_INVALID_PRODUCT_CODE_OR_TITLEID;
			}
			ToolLog.Begin("Plataforma: " + projectProperties.Platform + Environment.NewLine + "Destino: " + pathCIA);
			ExportCIAResult nsuiResult;
			try
			{
				if (File.Exists(pathCIA))
				{
					File.Delete(pathCIA);
				}
				nsuiResult = ExportCIAByPlatform(projectProperties, pathCIA);
			}
			catch (Exception nsuiEx)
			{
				ToolLog.Exception(nsuiEx);
				nsuiResult = ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
			}
			if (nsuiResult == ExportCIAResult.RESULT_OK && (!File.Exists(pathCIA) || new FileInfo(pathCIA).Length == 0))
			{
				ToolLog.Fail("makerom termino pero no se genero el archivo CIA (revisa si el antivirus bloqueo makerom.exe/ctrtool.exe/3dstool.exe).");
				nsuiResult = ExportCIAResult.RESULT_ERROR_DURING_PROCESS;
			}
			return nsuiResult;
		}

		private static ExportCIAResult ExportCIAByPlatform(ProjectProperties projectProperties, string pathCIA)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				return frmGBInject.ExportCIA((GBProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_GBC:
				return frmGBCInject.ExportCIA((GBCProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_GBA:
				return frmGBAInject.ExportCIA((GBAProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_NES:
				return frmNESInject.ExportCIA((NESProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_FDS:
				return frmFDSInject.ExportCIA((FDSProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_SNES:
				return frmSNESInject.ExportCIA((SNESProjectProperties)projectProperties, pathCIA);
			case Platform.PLATFORM_GEN:
				return frmGENInject.ExportCIA((GENProjectProperties)projectProperties, pathCIA);
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static string GetProjectName(ProjectProperties projectProperties)
		{
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				if (string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((GBProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((GBProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_gb;
						}
						return ((GBProjectProperties)projectProperties).GameName;
					}
					return ((GBProjectProperties)projectProperties).CIAShortName;
				}
				return ((GBProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_GBC:
				if (string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((GBCProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_gbc;
						}
						return ((GBCProjectProperties)projectProperties).GameName;
					}
					return ((GBCProjectProperties)projectProperties).CIAShortName;
				}
				return ((GBCProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_GBA:
				if (string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((GBAProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_gba;
						}
						return ((GBAProjectProperties)projectProperties).GameName;
					}
					return ((GBAProjectProperties)projectProperties).CIAShortName;
				}
				return ((GBAProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_NES:
				if (string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((NESProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((NESProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_nes;
						}
						return ((NESProjectProperties)projectProperties).GameName;
					}
					return ((NESProjectProperties)projectProperties).CIAShortName;
				}
				return ((NESProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_FDS:
				if (string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((FDSProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_fds;
						}
						return ((FDSProjectProperties)projectProperties).GameName;
					}
					return ((FDSProjectProperties)projectProperties).CIAShortName;
				}
				return ((FDSProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_SNES:
				if (string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((SNESProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_snes;
						}
						return ((SNESProjectProperties)projectProperties).GameName;
					}
					return ((SNESProjectProperties)projectProperties).CIAShortName;
				}
				return ((SNESProjectProperties)projectProperties).CIALongName;
			case Platform.PLATFORM_GEN:
				if (string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIALongName))
				{
					if (string.IsNullOrEmpty(((GENProjectProperties)projectProperties).CIAShortName))
					{
						if (string.IsNullOrEmpty(((GENProjectProperties)projectProperties).GameName))
						{
							return strings.default_project_name_gen;
						}
						return ((GENProjectProperties)projectProperties).GameName;
					}
					return ((GENProjectProperties)projectProperties).CIAShortName;
				}
				return ((GENProjectProperties)projectProperties).CIALongName;
			default:
				throw new Exception("Not implemented.");
			}
		}

		public static string BuildGameLibraryPath(Platform platform, string prefix, string safetyName, string suffix)
		{
			return Path.GetDirectoryName(Application.ExecutablePath) + "\\Library\\" + GetConsoleNameFromPlatform(platform) + "\\" + ((!string.IsNullOrEmpty(prefix)) ? (prefix + "_") : "") + safetyName + ((!string.IsNullOrEmpty(suffix)) ? ("_" + suffix) : "");
		}

		public static string GetSafeGameName(string inputText)
		{
			StringBuilder stringBuilder = new StringBuilder();
			inputText = Utils.RemoveDiacritics(inputText).Replace(" ", "_").Replace("\n", "_")
				.ToLower();
			string text = inputText;
			foreach (char c in text)
			{
				if ((c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		public static string GetGamePathInLibrary(ProjectProperties projectProperties)
		{
			string text = "";
			string text2 = "";
			switch (projectProperties.Platform)
			{
			case Platform.PLATFORM_GB:
				text = ((GBProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_GBC:
				text = ((GBCProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_GBA:
				text = ((GBAProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_NES:
				text = ((NESProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_FDS:
				text = ((FDSProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_SNES:
				text = ((SNESProjectProperties)projectProperties).CIATitleID;
				break;
			case Platform.PLATFORM_GEN:
				text = ((GENProjectProperties)projectProperties).CIATitleID;
				break;
			default:
				throw new Exception("Not implemented.");
			}
			return BuildGameLibraryPath(projectProperties.Platform, text.ToLower(), GetSafeGameName(GetProjectName(projectProperties)), text2.ToLower());
		}

		public static bool SaveProjectIntoLibrary(frmBaseProject projectForm)
		{
			string text = Utils.PrepareAndGetTempFolder();
			string text2 = text + "\\project.uip";
			try
			{
				IResourceWriter resourceWriter = new ResourceWriter(text2);
				resourceWriter.AddResource("Platform", projectForm.ProjectProperties.Platform);
				switch (projectForm.ProjectProperties.Platform)
				{
				case Platform.PLATFORM_GB:
					resourceWriter.AddResource("ProjectProperties", ((frmGBInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_GBC:
					resourceWriter.AddResource("ProjectProperties", ((frmGBCInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_GBA:
					resourceWriter.AddResource("ProjectProperties", ((frmGBAInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_NES:
					resourceWriter.AddResource("ProjectProperties", ((frmNESInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_FDS:
					resourceWriter.AddResource("ProjectProperties", ((frmFDSInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_SNES:
					resourceWriter.AddResource("ProjectProperties", ((frmSNESInject)projectForm).ProjectProperties);
					break;
				case Platform.PLATFORM_GEN:
					resourceWriter.AddResource("ProjectProperties", ((frmGENInject)projectForm).ProjectProperties);
					break;
				default:
					throw new Exception("Not implemented.");
				}
				resourceWriter.Generate();
				resourceWriter.Close();
				if (projectForm.GameOnLibrary != null)
				{
					LibraryHelper.removeProject(projectForm.GameOnLibrary);
					File.Delete(projectForm.GameOnLibrary.UIPFile);
					File.Delete(projectForm.GameOnLibrary.IconFile);
				}
				Game game = LibraryHelper.addProject(text2);
				if (game != null)
				{
					projectForm.GameOnLibrary = game;
				}
			}
			catch (Exception ex)
			{
				NsuiMessageBox.Show(ex.Message, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			try
			{
				File.Delete(text + "\\project.uip");
				if (!ToolLog.KeepTemp)
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
			projectForm.MadeChanges = false;
			MainForm.reloadLibrary();
			return true;
		}

		public static bool IsValidTitleID(string tID, Game thisGame)
		{
			if (tID.Length != 5)
			{
				return false;
			}
			string text = "";
			XElement xElement = XElement.Parse(GetDatabase("db_tid_3ds"));
			for (int i = 0; i < xElement.Elements().Count(); i++)
			{
				text = xElement.Elements().ElementAt(i).ToString();
				if (Utils.GetSubstringByString("<titleid>", "</titleid>", text).Length == 16 && Utils.GetSubstringByString("<titleid>", "</titleid>", text).Substring(9, 5) == tID)
				{
					return false;
				}
			}
			if (GetDatabase("db_tid_alt_3ds").Split('\n').SingleOrDefault((string l) => l.StartsWith("000400000" + tID + "00")) != null)
			{
				return false;
			}
			if (GetDatabase("db_homebrew_3ds").Split('\n').SingleOrDefault((string l) => l.StartsWith("  \"titleid\": \"000400000" + tID + "00")) != null)
			{
				return false;
			}
			foreach (New_Super_Ultimate_Injector_for_3DS.Library.Console console in LibraryHelper.datafile.Consoles)
			{
				foreach (Game game in console.Games)
				{
					if ((thisGame == null || thisGame != game) && game.TitleID == tID)
					{
						return false;
					}
				}
			}
			return true;
		}

		public static string GetRandomTitleID(Game thisGame)
		{
			string text = Utils.RandomString(5, "ABCDEF0123456789");
			while (!IsValidTitleID(text, thisGame))
			{
				text = Utils.RandomString(5, "ABCDEF0123456789");
			}
			return text;
		}

		public static string GetDatabase(string name)
		{
			string text = Path.GetDirectoryName(Application.ExecutablePath) + "\\databases";
			string text2;
			if (File.Exists(text + "\\" + name + ".xml"))
			{
				DatabaseFilesSemaphore.WaitOne();
				text2 = File.ReadAllText(text + "\\" + name + ".xml");
				DatabaseFilesSemaphore.Release();
			}
			else
			{
				text2 = Resources.ResourceManager.GetString(name);
			}
			if (text2 == null)
			{
				throw new Exception();
			}
			return text2;
		}
	}
}
