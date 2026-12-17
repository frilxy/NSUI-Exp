namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class BoundingVolume
	{
		public uint Type;

		public BoundingVolume()
		{
		}

		public BoundingVolume(EndianBinaryReader er)
		{
			Type = er.ReadUInt32();
		}

		public virtual void Write(EndianBinaryWriter er)
		{
			er.Write(Type);
		}

		public static BoundingVolume FromStream(EndianBinaryReader er)
		{
			uint num = er.ReadUInt32();
			er.BaseStream.Position -= 4L;
			if (num == 2147483648u)
			{
				return new OrientedBoundingBox(er);
			}
			return new BoundingVolume(er);
		}
	}
}
