namespace New_Super_Ultimate_Injector_for_3DS.SNES
{
	public class cart_info_snes
	{
		public enum MapType
		{
			LoROM,
			HiROM,
			ExLoROM,
			ExHiROM,
			SuperFXROM,
			SA1ROM,
			SPC7110ROM,
			BSCLoROM,
			BSCHiROM,
			BSXROM,
			STROM
		}

		public enum ROMType
		{
			TypeNormal,
			TypeBsxSlotted,
			TypeBsxBios,
			TypeBsx,
			TypeSufamiTurboBios,
			TypeSufamiTurbo,
			TypeSuperGameBoy1Bios,
			TypeSuperGameBoy2Bios,
			TypeGameBoy,
			TypeUnknown
		}

		public enum RegionType
		{
			NTSC,
			PAL
		}

		public MapType map_type;

		public byte rom_size;

		public bool has_dsp1;

		public bool has_dsp2;

		public bool has_dsp3;

		public bool has_dsp4;

		public bool has_bsx_slot;

		public bool has_superfx;

		public bool has_sa1;

		public bool has_srtc;

		public bool has_sdd1;

		public bool has_spc7110;

		public bool has_spc7110rtc;

		public bool has_cx4;

		public bool has_obc1;

		public bool has_st010;

		public bool has_st011;

		public bool has_st018;

		public RegionType region;

		public ROMType rom_type;
	}
}
