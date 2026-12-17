namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class AxisAlignedBoundingBox : BoundingVolume
	{
		public Vector3 CenterPosition;

		public Vector3 Size;

		public AxisAlignedBoundingBox(EndianBinaryReader er)
			: base(er)
		{
			CenterPosition = er.ReadVector3();
			Size = er.ReadVector3();
		}

		public override void Write(EndianBinaryWriter er)
		{
			base.Write(er);
			er.WriteVector3(CenterPosition);
			er.WriteVector3(Size);
		}
	}
}
