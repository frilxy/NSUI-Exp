namespace New_Super_Ultimate_Injector_for_3DS.NES
{
	public class cart_info_nes
	{
		public byte[] ident = new byte[4] { 84, 78, 69, 83 };

		public int mapper;

		public byte prg;

		public byte chr;

		public byte mirror;

		public byte vram;

		public byte wram;

		public byte[] unused = new byte[6];
	}
}
