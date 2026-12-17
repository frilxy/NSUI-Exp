using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class CoreOptions : Dictionary<string, string>
	{
		public CoreOptions(IDictionary<string, string> dictionary)
			: base(dictionary)
		{
		}

		protected CoreOptions(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		public CoreOptions(Platform platform)
		{
			switch (platform)
			{
			case Platform.PLATFORM_NES:
				Add("fceumm_region", "Auto");
				Add("fceumm_aspect", "8:7 PAR");
				Add("fceumm_palette", "default");
				Add("fceumm_use_ntsc", "disabled");
				Add("fceumm_nospritelimit", "disabled");
				Add("fceumm_sndvolume", "150");
				Add("fceumm_sndquality", "Low");
				Add("fceumm_swapduty", "disabled");
				Add("fceumm_turbo_enable", "None");
				Add("fceumm_turbo_delay", "3");
				Add("fceumm_zapper_mode", "pointer");
				Add("fceumm_show_crosshair", "enabled");
				Add("fceumm_overclocking", "disabled");
				Add("nestopia_blargg_ntsc_filter", "disabled");
				Add("nestopia_palette", "cxa2025as");
				Add("nestopia_nospritelimit", "disabled");
				Add("nestopia_overclock", "1x");
				Add("nestopia_fds_auto_insert", "enabled");
				Add("nestopia_aspect", "auto");
				Add("nestopia_genie_distortion", "disabled");
				Add("nestopia_favored_system", "auto");
				Add("nestopia_ram_power_state", "0x00");
				Add("nestopia_turbo_pulse", "2");
				Add("virtuanes_font", "Tempesta");
				Add("virtuanes_vol", "200%");
				Add("virtuanes_frameskips", "max 1 consecutive skipped frame");
				Add("virtuanes_framerate", "Default based on ROM");
				Add("virtuanes_allSprites", "Hardware Accurate");
				break;
			case Platform.PLATFORM_FDS:
				Add("fceumm_region", "Auto");
				Add("fceumm_aspect", "8:7 PAR");
				Add("fceumm_palette", "default");
				Add("fceumm_use_ntsc", "disabled");
				Add("fceumm_nospritelimit", "disabled");
				Add("fceumm_sndvolume", "150");
				Add("fceumm_sndquality", "Low");
				Add("fceumm_swapduty", "disabled");
				Add("fceumm_turbo_enable", "None");
				Add("fceumm_turbo_delay", "3");
				Add("fceumm_zapper_mode", "pointer");
				Add("fceumm_show_crosshair", "enabled");
				Add("fceumm_overclocking", "disabled");
				Add("nestopia_blargg_ntsc_filter", "disabled");
				Add("nestopia_palette", "cxa2025as");
				Add("nestopia_nospritelimit", "disabled");
				Add("nestopia_overclock", "1x");
				Add("nestopia_fds_auto_insert", "enabled");
				Add("nestopia_aspect", "auto");
				Add("nestopia_genie_distortion", "disabled");
				Add("nestopia_favored_system", "auto");
				Add("nestopia_ram_power_state", "0x00");
				Add("nestopia_turbo_pulse", "2");
				Add("virtuanes_font", "Tempesta");
				Add("virtuanes_vol", "200%");
				Add("virtuanes_frameskips", "max 1 consecutive skipped frame");
				Add("virtuanes_framerate", "Default based on ROM");
				Add("virtuanes_allSprites", "Hardware Accurate");
				break;
			case Platform.PLATFORM_SNES:
				Add("catsfc_VideoMode", "auto");
				Add("snes9x_font", "Tempesta");
				Add("snes9x_frameskips", "max 1 consecutive skipped frame");
				Add("snes9x_framerate", "Default based on ROM region");
				Add("snes9x_vol", "200%");
				Add("snes9x_palFix", "Disabled Style 2 - Faster than \"Enabled\"");
				Add("snes9x_sram_interval", "60 seconds");
				Add("snes9x_force_sram_write", "Enabled");
				break;
			case Platform.PLATFORM_GB:
			case Platform.PLATFORM_GBC:
				Add("gambatte_gb_colorization", "disabled");
				Add("gambatte_gb_internal_palette", "GBC - Blue");
				Add("gambatte_gbc_color_correction", "enabled");
				Add("gambatte_gb_hwmode", "Auto");
				Add("gambatte_gb_link_mode", "Not Connected");
				Add("gambatte_gb_link_network_port", "56400");
				Add("gambatte_gb_link_network_server_ip_octet1", "0");
				Add("gambatte_gb_link_network_server_ip_octet2", "0");
				Add("gambatte_gb_link_network_server_ip_octet3", "0");
				Add("gambatte_gb_link_network_server_ip_octet4", "0");
				Add("tgbdual_gblink_enable", "disabled");
				Add("tgbdual_screen_placement", "horizontal");
				Add("tgbdual_switch_screens", "normal");
				Add("tgbdual_single_screen_mp", "both players");
				break;
			case Platform.PLATFORM_GBA:
				Add("mgba_solar_sensor_level", "0");
				Add("mgba_allow_opposing_directions", "OFF");
				Add("mgba_use_bios", "ON");
				Add("mgba_skip_bios", "OFF");
				Add("mgba_idle_optimization", "Remove Known");
				Add("mgba_frameskip", "0");
				Add("gpsp_drc", "enabled");
				break;
			case Platform.PLATFORM_GEN:
				Add("picodrive_input1", "6 button pad");
				Add("picodrive_input2", "6 button pad");
				Add("picodrive_sprlim", "disabled");
				Add("picodrive_ramcart", "disabled");
				Add("picodrive_region", "Auto");
				Add("picodrive_region_fps", "Auto");
				Add("picodrive_aspect", "PAR");
				Add("picodrive_drc", "enabled");
				Add("genesis_plus_gx_system_hw", "auto");
				Add("genesis_plus_gx_region_detect", "auto");
				Add("genesis_plus_gx_force_dtack", "enabled");
				Add("genesis_plus_gx_bios", "disabled");
				Add("genesis_plus_gx_bram", "per bios");
				Add("genesis_plus_gx_addr_error", "enabled");
				Add("genesis_plus_gx_lock_on", "disabled");
				Add("genesis_plus_gx_ym2413", "auto");
				Add("genesis_plus_gx_dac_bits", "disabled");
				Add("genesis_plus_gx_blargg_ntsc_filter", "disabled");
				Add("genesis_plus_gx_lcd_filter", "disabled");
				Add("genesis_plus_gx_overscan", "disabled");
				Add("genesis_plus_gx_gg_extra", "disabled");
				Add("genesis_plus_gx_aspect_ratio", "auto");
				Add("genesis_plus_gx_render", "single field");
				Add("genesis_plus_gx_gun_cursor", "no");
				Add("genesis_plus_gx_invert_mouse", "no");
				break;
			default:
				throw new Exception("Not implemented.");
			}
		}
	}
}
