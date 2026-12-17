using System;
using System.Linq;
using System.Reflection;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class Mapping3DS
	{
		public const string BUTTON_NES_UP = "input_player1_up_";

		public const string BUTTON_NES_DOWN = "input_player1_down_";

		public const string BUTTON_NES_LEFT = "input_player1_left_";

		public const string BUTTON_NES_RIGHT = "input_player1_right_";

		public const string BUTTON_NES_A = "input_player1_a_";

		public const string BUTTON_NES_B = "input_player1_b_";

		public const string BUTTON_NES_START = "input_player1_start_";

		public const string BUTTON_NES_SELECT = "input_player1_select_";

		public const string BUTTON_FDS_UP = "input_player1_up_";

		public const string BUTTON_FDS_DOWN = "input_player1_down_";

		public const string BUTTON_FDS_LEFT = "input_player1_left_";

		public const string BUTTON_FDS_RIGHT = "input_player1_right_";

		public const string BUTTON_FDS_A = "input_player1_a_";

		public const string BUTTON_FDS_B = "input_player1_b_";

		public const string BUTTON_FDS_START = "input_player1_start_";

		public const string BUTTON_FDS_SELECT = "input_player1_select_";

		public const string BUTTON_FDS_DISK_SIDE_CHANGE = "input_player1_l_";

		public const string BUTTON_FDS_INSERT_EJECT_DISK = "input_player1_r_";

		public const string BUTTON_SNES_UP = "input_player1_up_";

		public const string BUTTON_SNES_DOWN = "input_player1_down_";

		public const string BUTTON_SNES_LEFT = "input_player1_left_";

		public const string BUTTON_SNES_RIGHT = "input_player1_right_";

		public const string BUTTON_SNES_A = "input_player1_a_";

		public const string BUTTON_SNES_B = "input_player1_b_";

		public const string BUTTON_SNES_X = "input_player1_x_";

		public const string BUTTON_SNES_Y = "input_player1_y_";

		public const string BUTTON_SNES_L = "input_player1_l_";

		public const string BUTTON_SNES_R = "input_player1_r_";

		public const string BUTTON_SNES_START = "input_player1_start_";

		public const string BUTTON_SNES_SELECT = "input_player1_select_";

		public const string BUTTON_GB_UP = "input_player1_up_";

		public const string BUTTON_GB_DOWN = "input_player1_down_";

		public const string BUTTON_GB_LEFT = "input_player1_left_";

		public const string BUTTON_GB_RIGHT = "input_player1_right_";

		public const string BUTTON_GB_A = "input_player1_a_";

		public const string BUTTON_GB_B = "input_player1_b_";

		public const string BUTTON_GB_START = "input_player1_start_";

		public const string BUTTON_GB_SELECT = "input_player1_select_";

		public const string BUTTON_GBC_UP = "input_player1_up_";

		public const string BUTTON_GBC_DOWN = "input_player1_down_";

		public const string BUTTON_GBC_LEFT = "input_player1_left_";

		public const string BUTTON_GBC_RIGHT = "input_player1_right_";

		public const string BUTTON_GBC_A = "input_player1_a_";

		public const string BUTTON_GBC_B = "input_player1_b_";

		public const string BUTTON_GBC_START = "input_player1_start_";

		public const string BUTTON_GBC_SELECT = "input_player1_select_";

		public const string BUTTON_GBA_UP = "input_player1_up_";

		public const string BUTTON_GBA_DOWN = "input_player1_down_";

		public const string BUTTON_GBA_LEFT = "input_player1_left_";

		public const string BUTTON_GBA_RIGHT = "input_player1_right_";

		public const string BUTTON_GBA_A = "input_player1_a_";

		public const string BUTTON_GBA_B = "input_player1_b_";

		public const string BUTTON_GBA_L = "input_player1_l_";

		public const string BUTTON_GBA_R = "input_player1_r_";

		public const string BUTTON_GBA_START = "input_player1_start_";

		public const string BUTTON_GBA_SELECT = "input_player1_select_";

		public const string BUTTON_GENESIS_UP = "input_player1_up_";

		public const string BUTTON_GENESIS_DOWN = "input_player1_down_";

		public const string BUTTON_GENESIS_LEFT = "input_player1_left_";

		public const string BUTTON_GENESIS_RIGHT = "input_player1_right_";

		public const string BUTTON_GENESIS_A = "input_player1_y_";

		public const string BUTTON_GENESIS_B = "input_player1_b_";

		public const string BUTTON_GENESIS_C = "input_player1_a_";

		public const string BUTTON_GENESIS_START = "input_player1_start_";

		public const string BUTTON_GENESIS_X = "input_player1_l_";

		public const string BUTTON_GENESIS_Y = "input_player1_x_";

		public const string BUTTON_GENESIS_Z = "input_player1_r_";

		public const string BUTTON_GENESIS_MODE = "input_player1_select_";

		public const string BUTTON_3DS_B = "0";

		public const string BUTTON_3DS_Y = "1";

		public const string BUTTON_3DS_SELECT = "2";

		public const string BUTTON_3DS_START = "3";

		public const string BUTTON_3DS_DPAD_UP = "4";

		public const string BUTTON_3DS_DPAD_DOWN = "5";

		public const string BUTTON_3DS_DPAD_LEFT = "6";

		public const string BUTTON_3DS_DPAD_RIGHT = "7";

		public const string BUTTON_3DS_A = "8";

		public const string BUTTON_3DS_X = "9";

		public const string BUTTON_3DS_L = "10";

		public const string BUTTON_3DS_R = "11";

		public const string BUTTON_3DS_ZL = "12";

		public const string BUTTON_3DS_ZR = "13";

		public const string BUTTON_3DS_CIRCLEPAD_UP = "-1";

		public const string BUTTON_3DS_CIRCLEPAD_DOWN = "+1";

		public const string BUTTON_3DS_CIRCLEPAD_LEFT = "-0";

		public const string BUTTON_3DS_CIRCLEPAD_RIGHT = "+0";

		public const string BUTTON_3DS_C_STICK_UP = "-3";

		public const string BUTTON_3DS_C_STICK_DOWN = "+3";

		public const string BUTTON_3DS_C_STICK_LEFT = "-2";

		public const string BUTTON_3DS_C_STICK_RIGHT = "+2";

		public const int BITMASK_3DS_KEY_A = 1;

		public const int BITMASK_3DS_KEY_B = 2;

		public const int BITMASK_3DS_KEY_SELECT = 4;

		public const int BITMASK_3DS_KEY_START = 8;

		public const int BITMASK_3DS_KEY_DRIGHT = 16;

		public const int BITMASK_3DS_KEY_DLEFT = 32;

		public const int BITMASK_3DS_KEY_DUP = 64;

		public const int BITMASK_3DS_KEY_DDOWN = 128;

		public const int BITMASK_3DS_KEY_R = 256;

		public const int BITMASK_3DS_KEY_L = 512;

		public const int BITMASK_3DS_KEY_X = 1024;

		public const int BITMASK_3DS_KEY_Y = 2048;

		public const int BITMASK_3DS_KEY_ZL = 16384;

		public const int BITMASK_3DS_KEY_ZR = 32768;

		public static int VIRTUANES_NES_A_MASK = 1;

		public static int VIRTUANES_NES_B_MASK = 2;

		public static int VIRTUANES_NES_SELECT_MASK = 4;

		public static int VIRTUANES_NES_START_MASK = 8;

		public static int SNES9X_SNES_TR_MASK = 16;

		public static int SNES9X_SNES_TL_MASK = 32;

		public static int SNES9X_SNES_X_MASK = 64;

		public static int SNES9X_SNES_A_MASK = 128;

		public static int SNES9X_SNES_RIGHT_MASK = 256;

		public static int SNES9X_SNES_LEFT_MASK = 512;

		public static int SNES9X_SNES_DOWN_MASK = 1024;

		public static int SNES9X_SNES_UP_MASK = 2048;

		public static int SNES9X_SNES_START_MASK = 4096;

		public static int SNES9X_SNES_SELECT_MASK = 8192;

		public static int SNES9X_SNES_Y_MASK = 16384;

		public static int SNES9X_SNES_B_MASK = 32768;

		public static string[] RETROARCH_FUNCTIONS = new string[13]
		{
			"input_toggle_fast_forward_", "input_hold_fast_forward_", "input_load_state_", "input_save_state_", "input_exit_emulator_", "input_rewind_", "input_pause_toggle_", "input_reset_", "input_audio_mute_", "input_slowmotion_",
			"input_menu_toggle_", "input_player1_turbo_", "input_screenshot_"
		};

		public const string RETROARCH_FAST_FORWARD_TOGGLE = "input_toggle_fast_forward_";

		public const string RETROARCH_FAST_FORWARD_HOLD = "input_hold_fast_forward_";

		public const string RETROARCH_LOAD_STATE = "input_load_state_";

		public const string RETROARCH_SAVE_STATE = "input_save_state_";

		public const string RETROARCH_QUIT_GAME = "input_exit_emulator_";

		public const string RETROARCH_REWIND = "input_rewind_";

		public const string RETROARCH_PAUSE_TOGGLE = "input_pause_toggle_";

		public const string RETROARCH_RESET_GAME = "input_reset_";

		public const string RETROARCH_AUDIO_MUTE_TOGGLE = "input_audio_mute_";

		public const string RETROARCH_SLOW_MOTION = "input_slowmotion_";

		public const string RETROARCH_MENU_TOGGLE = "input_menu_toggle_";

		public const string RETROARCH_TURBO_HOLD = "input_player1_turbo_";

		public const string RETROARCH_TAKE_SCREENSHOT = "input_screenshot_";

		public static string[] SNES9X_FUNCTIONS = new string[2] { "ButtonMappingOpenEmulatorMenu_0", "ButtonMappingDisableFramelimitHold_0" };

		public const string SNES9X_OPEN_MENU = "ButtonMappingOpenEmulatorMenu_0";

		public const string SNES9X_DISABLE_FRAME_LIMIT = "ButtonMappingDisableFramelimitHold_0";

		public static string[] VIRTUANES_FUNCTIONS = new string[4] { "ButtonMappingOpenEmulatorMenu", "ButtonMappingDisableFramelimitHold", "ButtonMappingInsertCoin1", "ButtonMappingInsertCoin2" };

		public const string VIRTUANES_OPEN_MENU = "ButtonMappingOpenEmulatorMenu";

		public const string VIRTUANES_DISABLE_FRAME_LIMIT = "ButtonMappingDisableFramelimitHold";

		public const string VIRTUANES_INSERT_COIN_1 = "ButtonMappingInsertCoin1";

		public const string VIRTUANES_INSERT_COIN_2 = "ButtonMappingInsertCoin2";

		private string _button_3ds_b;

		private string _button_3ds_y;

		private string _button_3ds_select;

		private string _button_3ds_start;

		private string _button_3ds_dpad_up;

		private string _button_3ds_dpad_down;

		private string _button_3ds_dpad_left;

		private string _button_3ds_dpad_right;

		private string _button_3ds_a;

		private string _button_3ds_x;

		private string _button_3ds_l;

		private string _button_3ds_r;

		private string _button_3ds_zl;

		private string _button_3ds_zr;

		private string _button_3ds_circlepad_up;

		private string _button_3ds_circlepad_down;

		private string _button_3ds_circlepad_left;

		private string _button_3ds_circlepad_right;

		private string _button_3ds_c_stick_up;

		private string _button_3ds_c_stick_down;

		private string _button_3ds_c_stick_left;

		private string _button_3ds_c_stick_right;

		public string ButtonB
		{
			get
			{
				return _button_3ds_b;
			}
			set
			{
				_button_3ds_b = value;
			}
		}

		public string ButtonY
		{
			get
			{
				return _button_3ds_y;
			}
			set
			{
				_button_3ds_y = value;
			}
		}

		public string ButtonSelect
		{
			get
			{
				return _button_3ds_select;
			}
			set
			{
				_button_3ds_select = value;
			}
		}

		public string ButtonStart
		{
			get
			{
				return _button_3ds_start;
			}
			set
			{
				_button_3ds_start = value;
			}
		}

		public string DPadUp
		{
			get
			{
				return _button_3ds_dpad_up;
			}
			set
			{
				_button_3ds_dpad_up = value;
			}
		}

		public string DPadDown
		{
			get
			{
				return _button_3ds_dpad_down;
			}
			set
			{
				_button_3ds_dpad_down = value;
			}
		}

		public string DPadLeft
		{
			get
			{
				return _button_3ds_dpad_left;
			}
			set
			{
				_button_3ds_dpad_left = value;
			}
		}

		public string DPadRight
		{
			get
			{
				return _button_3ds_dpad_right;
			}
			set
			{
				_button_3ds_dpad_right = value;
			}
		}

		public string ButtonA
		{
			get
			{
				return _button_3ds_a;
			}
			set
			{
				_button_3ds_a = value;
			}
		}

		public string ButtonX
		{
			get
			{
				return _button_3ds_x;
			}
			set
			{
				_button_3ds_x = value;
			}
		}

		public string ButtonL
		{
			get
			{
				return _button_3ds_l;
			}
			set
			{
				_button_3ds_l = value;
			}
		}

		public string ButtonR
		{
			get
			{
				return _button_3ds_r;
			}
			set
			{
				_button_3ds_r = value;
			}
		}

		public string ButtonZL
		{
			get
			{
				return _button_3ds_zl;
			}
			set
			{
				_button_3ds_zl = value;
			}
		}

		public string ButtonZR
		{
			get
			{
				return _button_3ds_zr;
			}
			set
			{
				_button_3ds_zr = value;
			}
		}

		public string CirclePadUp
		{
			get
			{
				return _button_3ds_circlepad_up;
			}
			set
			{
				_button_3ds_circlepad_up = value;
			}
		}

		public string CirclePadDown
		{
			get
			{
				return _button_3ds_circlepad_down;
			}
			set
			{
				_button_3ds_circlepad_down = value;
			}
		}

		public string CirclePadLeft
		{
			get
			{
				return _button_3ds_circlepad_left;
			}
			set
			{
				_button_3ds_circlepad_left = value;
			}
		}

		public string CirclePadRight
		{
			get
			{
				return _button_3ds_circlepad_right;
			}
			set
			{
				_button_3ds_circlepad_right = value;
			}
		}

		public string CStickUp
		{
			get
			{
				return _button_3ds_c_stick_up;
			}
			set
			{
				_button_3ds_c_stick_up = value;
			}
		}

		public string CStickDown
		{
			get
			{
				return _button_3ds_c_stick_down;
			}
			set
			{
				_button_3ds_c_stick_down = value;
			}
		}

		public string CStickLeft
		{
			get
			{
				return _button_3ds_c_stick_left;
			}
			set
			{
				_button_3ds_c_stick_left = value;
			}
		}

		public string CStickRight
		{
			get
			{
				return _button_3ds_c_stick_right;
			}
			set
			{
				_button_3ds_c_stick_right = value;
			}
		}

		public static int RetroArchMappingToVirtuaNES(string retroArchButton)
		{
			switch (retroArchButton)
			{
			case "input_player1_a_":
				return VIRTUANES_NES_A_MASK;
			case "input_player1_b_":
				return VIRTUANES_NES_B_MASK;
			case "input_player1_select_":
				return VIRTUANES_NES_SELECT_MASK;
			case "input_player1_start_":
				return VIRTUANES_NES_START_MASK;
			default:
				return 0;
			}
		}

		public static int RetroArchMappingToSnes9x(string retroArchButton)
		{
			switch (retroArchButton)
			{
			case "input_player1_a_":
				return SNES9X_SNES_A_MASK;
			case "input_player1_b_":
				return SNES9X_SNES_B_MASK;
			case "input_player1_x_":
				return SNES9X_SNES_X_MASK;
			case "input_player1_y_":
				return SNES9X_SNES_Y_MASK;
			case "input_player1_l_":
				return SNES9X_SNES_TL_MASK;
			case "input_player1_r_":
				return SNES9X_SNES_TR_MASK;
			case "input_player1_select_":
				return SNES9X_SNES_SELECT_MASK;
			case "input_player1_start_":
				return SNES9X_SNES_START_MASK;
			default:
				return 0;
			}
		}

		public static int ButtonTo3DSBitmask(string button)
		{
			switch (button)
			{
			case "ButtonA":
				return 1;
			case "ButtonB":
				return 2;
			case "ButtonX":
				return 1024;
			case "ButtonY":
				return 2048;
			case "ButtonL":
				return 512;
			case "ButtonR":
				return 256;
			case "ButtonZL":
				return 16384;
			case "ButtonZR":
				return 32768;
			default:
				return 0;
			}
		}

		public static string GetInternalName(string name)
		{
			switch (name)
			{
			case "ButtonB":
				return "_button_3ds_b";
			case "ButtonY":
				return "_button_3ds_y";
			case "ButtonSelect":
				return "_button_3ds_select";
			case "ButtonStart":
				return "_button_3ds_start";
			case "DPadUp":
				return "_button_3ds_dpad_up";
			case "DPadDown":
				return "_button_3ds_dpad_down";
			case "DPadLeft":
				return "_button_3ds_dpad_left";
			case "DPadRight":
				return "_button_3ds_dpad_right";
			case "ButtonA":
				return "_button_3ds_a";
			case "ButtonX":
				return "_button_3ds_x";
			case "ButtonL":
				return "_button_3ds_l";
			case "ButtonR":
				return "_button_3ds_r";
			case "ButtonZL":
				return "_button_3ds_zl";
			case "ButtonZR":
				return "_button_3ds_zr";
			case "CirclePadUp":
				return "_button_3ds_circlepad_up";
			case "CirclePadDown":
				return "_button_3ds_circlepad_down";
			case "CirclePadLeft":
				return "_button_3ds_circlepad_left";
			case "CirclePadRight":
				return "_button_3ds_circlepad_right";
			case "CStickUp":
				return "_button_3ds_c_stick_up";
			case "CStickDown":
				return "_button_3ds_c_stick_down";
			case "CStickLeft":
				return "_button_3ds_c_stick_left";
			case "CStickRight":
				return "_button_3ds_c_stick_right";
			default:
				return null;
			}
		}

		public static bool IsValid(string value, Platform platform)
		{
			return TranslateFunctionToHumanReadable(value, platform) != strings.none;
		}

		public Mapping3DS(Mapping3DS original)
		{
			_button_3ds_a = original.ButtonA;
			_button_3ds_b = original.ButtonB;
			_button_3ds_x = original.ButtonX;
			_button_3ds_y = original.ButtonY;
			_button_3ds_select = original.ButtonSelect;
			_button_3ds_start = original.ButtonStart;
			_button_3ds_dpad_up = original.DPadUp;
			_button_3ds_dpad_down = original.DPadDown;
			_button_3ds_dpad_left = original.DPadLeft;
			_button_3ds_dpad_right = original.DPadRight;
			_button_3ds_circlepad_up = original.CirclePadUp;
			_button_3ds_circlepad_down = original.CirclePadDown;
			_button_3ds_circlepad_left = original.CirclePadLeft;
			_button_3ds_circlepad_right = original.CirclePadRight;
			_button_3ds_l = original.ButtonL;
			_button_3ds_zl = original.ButtonZL;
			_button_3ds_r = original.ButtonR;
			_button_3ds_zr = original.ButtonZR;
			_button_3ds_c_stick_up = original.CStickUp;
			_button_3ds_c_stick_down = original.CStickDown;
			_button_3ds_c_stick_left = original.CStickLeft;
			_button_3ds_c_stick_right = original.CStickRight;
		}

		public Mapping3DS(Platform platform)
		{
			_button_3ds_a = "nul";
			_button_3ds_b = "nul";
			_button_3ds_x = "nul";
			_button_3ds_y = "nul";
			_button_3ds_select = "nul";
			_button_3ds_start = "nul";
			_button_3ds_dpad_up = "nul";
			_button_3ds_dpad_down = "nul";
			_button_3ds_dpad_left = "nul";
			_button_3ds_dpad_right = "nul";
			_button_3ds_circlepad_up = "nul";
			_button_3ds_circlepad_down = "nul";
			_button_3ds_circlepad_left = "nul";
			_button_3ds_circlepad_right = "nul";
			_button_3ds_l = "nul";
			_button_3ds_zl = "nul";
			_button_3ds_r = "nul";
			_button_3ds_zr = "nul";
			_button_3ds_c_stick_up = "nul";
			_button_3ds_c_stick_down = "nul";
			_button_3ds_c_stick_left = "nul";
			_button_3ds_c_stick_right = "nul";
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				break;
			case Platform.PLATFORM_FDS:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				_button_3ds_l = "input_player1_l_";
				_button_3ds_r = "input_player1_r_";
				break;
			case Platform.PLATFORM_SNES:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_x = "input_player1_x_";
				_button_3ds_y = "input_player1_y_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				_button_3ds_l = "input_player1_l_";
				_button_3ds_r = "input_player1_r_";
				break;
			case Platform.PLATFORM_GB:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				break;
			case Platform.PLATFORM_GBC:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				break;
			case Platform.PLATFORM_GBA:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_l = "input_player1_l_";
				_button_3ds_r = "input_player1_r_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				break;
			case Platform.PLATFORM_GEN:
				_button_3ds_a = "input_player1_a_";
				_button_3ds_b = "input_player1_b_";
				_button_3ds_x = "input_player1_x_";
				_button_3ds_y = "input_player1_y_";
				_button_3ds_l = "input_player1_l_";
				_button_3ds_r = "input_player1_r_";
				_button_3ds_select = "input_player1_select_";
				_button_3ds_start = "input_player1_start_";
				_button_3ds_dpad_up = "input_player1_up_";
				_button_3ds_dpad_down = "input_player1_down_";
				_button_3ds_dpad_left = "input_player1_left_";
				_button_3ds_dpad_right = "input_player1_right_";
				_button_3ds_circlepad_up = "input_player1_up_";
				_button_3ds_circlepad_down = "input_player1_down_";
				_button_3ds_circlepad_left = "input_player1_left_";
				_button_3ds_circlepad_right = "input_player1_right_";
				break;
			default:
				throw new Exception("Default buttons mapping not specified for this platform.");
			}
		}

		public static Mapping3DS RemoveInvalidMappingsForVirtuaNES(Mapping3DS actual)
		{
			Mapping3DS mapping3DS = new Mapping3DS(actual);
			foreach (PropertyInfo item in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				string text = (string)item.GetValue(mapping3DS, null);
				if (text != "input_player1_a_" && text != "input_player1_b_" && text != "input_player1_select_" && text != "input_player1_start_" && text != "nul" && !VIRTUANES_FUNCTIONS.Contains(text))
				{
					item.SetValue(mapping3DS, "nul", null);
				}
			}
			return mapping3DS;
		}

		public static Mapping3DS RemoveInvalidMappingsForSnes9x(Mapping3DS actual)
		{
			Mapping3DS mapping3DS = new Mapping3DS(actual);
			foreach (PropertyInfo item in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				string text = (string)item.GetValue(mapping3DS, null);
				if (text != "input_player1_a_" && text != "input_player1_b_" && text != "input_player1_x_" && text != "input_player1_y_" && text != "input_player1_l_" && text != "input_player1_r_" && text != "input_player1_select_" && text != "input_player1_start_" && text != "nul" && !SNES9X_FUNCTIONS.Contains(text))
				{
					item.SetValue(mapping3DS, "nul", null);
				}
			}
			return mapping3DS;
		}

		public static Mapping3DS RemoveInvalidMappingsForRetroArch(Mapping3DS actual)
		{
			Mapping3DS mapping3DS = new Mapping3DS(actual);
			foreach (PropertyInfo item in from p in mapping3DS.GetType().GetProperties()
				where !p.GetGetMethod().GetParameters().Any()
				select p)
			{
				string value = (string)item.GetValue(mapping3DS, null);
				if (SNES9X_FUNCTIONS.Contains(value) || VIRTUANES_FUNCTIONS.Contains(value))
				{
					item.SetValue(mapping3DS, "nul", null);
				}
			}
			return mapping3DS;
		}

		public static string TranslateFunctionToHumanReadable(string retroarch_function, Platform platform)
		{
			string text = "";
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_nes + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_nes + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_nes + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_nes + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_nes + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_nes + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_start_":
					text = strings.controller_nes + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_nes + " - " + strings.generic_controller_select_button;
					break;
				}
				break;
			case Platform.PLATFORM_FDS:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_fds + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_fds + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_fds + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_fds + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_fds + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_fds + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_start_":
					text = strings.controller_fds + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_fds + " - " + strings.generic_controller_select_button;
					break;
				case "input_player1_l_":
					text = strings.generic_controller_disk_side_change;
					break;
				case "input_player1_r_":
					text = strings.generic_controller_insert_eject_disk;
					break;
				}
				break;
			case Platform.PLATFORM_SNES:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_snes + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_snes + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_snes + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_snes + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_snes + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_snes + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_x_":
					text = strings.controller_snes + " - " + strings.generic_controller_x_button;
					break;
				case "input_player1_y_":
					text = strings.controller_snes + " - " + strings.generic_controller_y_button;
					break;
				case "input_player1_l_":
					text = strings.controller_snes + " - " + strings.generic_controller_l_button;
					break;
				case "input_player1_r_":
					text = strings.controller_snes + " - " + strings.generic_controller_r_button;
					break;
				case "input_player1_start_":
					text = strings.controller_snes + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_snes + " - " + strings.generic_controller_select_button;
					break;
				}
				break;
			case Platform.PLATFORM_GB:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_gb + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_gb + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_gb + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_gb + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_gb + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_gb + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_start_":
					text = strings.controller_gb + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_gb + " - " + strings.generic_controller_select_button;
					break;
				}
				break;
			case Platform.PLATFORM_GBC:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_gbc + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_gbc + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_gbc + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_gbc + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_gbc + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_gbc + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_start_":
					text = strings.controller_gbc + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_gbc + " - " + strings.generic_controller_select_button;
					break;
				}
				break;
			case Platform.PLATFORM_GBA:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_gba + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_gba + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_gba + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_gba + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_a_":
					text = strings.controller_gba + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_gba + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_l_":
					text = strings.controller_gba + " - " + strings.generic_controller_l_button;
					break;
				case "input_player1_r_":
					text = strings.controller_gba + " - " + strings.generic_controller_r_button;
					break;
				case "input_player1_start_":
					text = strings.controller_gba + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_select_":
					text = strings.controller_gba + " - " + strings.generic_controller_select_button;
					break;
				}
				break;
			case Platform.PLATFORM_GEN:
				switch (retroarch_function)
				{
				case "input_player1_up_":
					text = strings.controller_gen + " - " + strings.generic_controller_d_pad_up;
					break;
				case "input_player1_down_":
					text = strings.controller_gen + " - " + strings.generic_controller_d_pad_down;
					break;
				case "input_player1_left_":
					text = strings.controller_gen + " - " + strings.generic_controller_d_pad_left;
					break;
				case "input_player1_right_":
					text = strings.controller_gen + " - " + strings.generic_controller_d_pad_right;
					break;
				case "input_player1_y_":
					text = strings.controller_gen + " - " + strings.generic_controller_a_button;
					break;
				case "input_player1_b_":
					text = strings.controller_gen + " - " + strings.generic_controller_b_button;
					break;
				case "input_player1_a_":
					text = strings.controller_gen + " - " + strings.generic_controller_c_button;
					break;
				case "input_player1_start_":
					text = strings.controller_gen + " - " + strings.generic_controller_start_button;
					break;
				case "input_player1_l_":
					text = strings.controller_gen + " - " + strings.generic_controller_x_button;
					break;
				case "input_player1_x_":
					text = strings.controller_gen + " - " + strings.generic_controller_y_button;
					break;
				case "input_player1_r_":
					text = strings.controller_gen + " - " + strings.generic_controller_z_button;
					break;
				case "input_player1_select_":
					text = strings.controller_gen + " - " + strings.generic_controller_mode_button;
					break;
				}
				break;
			default:
				throw new Exception("No translate for this platform.");
			}
			if (text != "")
			{
				return text;
			}
			switch (retroarch_function)
			{
			case "input_toggle_fast_forward_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_fast_forward_toggle;
				break;
			case "input_hold_fast_forward_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_fast_forward_hold;
				break;
			case "input_load_state_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_load_state;
				break;
			case "input_save_state_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_save_state;
				break;
			case "input_exit_emulator_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_quit_retroarch;
				break;
			case "input_rewind_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_rewind_hold;
				break;
			case "input_pause_toggle_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_pause_toggle;
				break;
			case "input_reset_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_reset_game;
				break;
			case "input_audio_mute_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_audio_mute_toggle;
				break;
			case "input_slowmotion_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_slow_motion_hold;
				break;
			case "input_menu_toggle_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_menu_toggle;
				break;
			case "input_player1_turbo_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_turbo_hold;
				break;
			case "input_screenshot_":
				text = strings.retroarch_function + " - " + strings.retroarch_function_take_screenshot;
				break;
			default:
				text = "";
				break;
			}
			if (text != "")
			{
				return text;
			}
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				switch (retroarch_function)
				{
				case "ButtonMappingOpenEmulatorMenu":
					text = strings.virtuanes_function + " - " + strings.snes9x_function_open_menu;
					break;
				case "ButtonMappingDisableFramelimitHold":
					text = strings.virtuanes_function + " - " + strings.snes9x_function_disable_frame_limit;
					break;
				case "ButtonMappingInsertCoin1":
					text = strings.virtuanes_function + " - " + strings.virtuanes_function_insert_coin_1;
					break;
				case "ButtonMappingInsertCoin2":
					text = strings.virtuanes_function + " - " + strings.virtuanes_function_insert_coin_2;
					break;
				}
				break;
			case Platform.PLATFORM_FDS:
				switch (retroarch_function)
				{
				case "ButtonMappingOpenEmulatorMenu":
					text = strings.virtuanes_function + " - " + strings.snes9x_function_open_menu;
					break;
				case "ButtonMappingDisableFramelimitHold":
					text = strings.virtuanes_function + " - " + strings.snes9x_function_disable_frame_limit;
					break;
				case "ButtonMappingInsertCoin1":
					text = strings.virtuanes_function + " - " + strings.virtuanes_function_insert_coin_1;
					break;
				case "ButtonMappingInsertCoin2":
					text = strings.virtuanes_function + " - " + strings.virtuanes_function_insert_coin_2;
					break;
				}
				break;
			case Platform.PLATFORM_SNES:
				if (!(retroarch_function == "ButtonMappingOpenEmulatorMenu_0"))
				{
					if (retroarch_function == "ButtonMappingDisableFramelimitHold_0")
					{
						text = strings.snes9x_function + " - " + strings.snes9x_function_disable_frame_limit;
					}
				}
				else
				{
					text = strings.snes9x_function + " - " + strings.snes9x_function_open_menu;
				}
				break;
			}
			if (text == "")
			{
				return strings.none;
			}
			return text;
		}
	}
}
