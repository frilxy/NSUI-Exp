namespace New_Super_Ultimate_Injector_for_3DS.GBA
{
	public class cart_info_gba
	{
		public enum SaveType
		{
			EEPROM_8K_NO_ALT,
			EEPROM_8K_ALT,
			EEPROM_64K_NO_ALT,
			EEPROM_64K_ALT,
			SOME_EEPROM_NO_ALT,
			SOME_EEPROM_ALT,
			SOME_EEPROM_64K,
			SOME_EEPROM_8K,
			SRAM_FRAM,
			SOME_FLASH_512,
			SOME_FLASH_512_NO_ATMEL,
			SOME_FLASH_1M,
			NONE,
			UNKNOWN
		}

		public uint rom_size;

		public SaveType saveType;

		public bool has_rtc;
	}
}
