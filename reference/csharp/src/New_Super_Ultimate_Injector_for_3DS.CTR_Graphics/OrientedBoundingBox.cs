namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class OrientedBoundingBox : BoundingVolume
	{
		public Vector3 CenterPosition;

		public float[] OrientationMatrix;

		public Vector3 Size;

		public OrientedBoundingBox()
		{
			Type = 2147483648u;
			CenterPosition = new Vector3(0f, 0f, 0f);
			OrientationMatrix = new float[9] { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f };
			Size = new Vector3(1f, 1f, 1f);
		}

		public OrientedBoundingBox(EndianBinaryReader er)
			: base(er)
		{
			CenterPosition = er.ReadVector3();
			OrientationMatrix = er.ReadSingles(9);
			Size = er.ReadVector3();
		}

		public override void Write(EndianBinaryWriter er)
		{
			base.Write(er);
			er.WriteVector3(CenterPosition);
			er.Write(OrientationMatrix, 0, 9);
			er.WriteVector3(Size);
		}
	}
}
