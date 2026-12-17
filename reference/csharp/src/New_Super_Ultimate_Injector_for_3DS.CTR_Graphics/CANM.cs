using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class CANM
	{
		public class MemberAnimationData
		{
			public enum AnimationType
			{
				FloatAnimation,
				IntAnimation,
				BoolAnimation,
				Vector2Animation,
				Vector3Animation,
				TransformAnimation,
				RgbaColorAnimation,
				TextureAnimation,
				BakedTransformAnimation,
				FullBakedAnimation
			}

			public class AnimationCurve
			{
				public float StartFrame;

				public float EndFrame;

				public byte PreRepeatMethod;

				public byte PostRepeatMethod;

				public ushort Padding;

				public uint Flags;

				public AnimationCurve(EndianBinaryReader er)
				{
					StartFrame = er.ReadSingle();
					EndFrame = er.ReadSingle();
					PreRepeatMethod = er.ReadByte();
					PostRepeatMethod = er.ReadByte();
					Padding = er.ReadUInt16();
					Flags = er.ReadUInt32();
				}
			}

			public class FloatAnimationCurve : AnimationCurve
			{
				public class FloatSegment
				{
					public enum QuantizationType : uint
					{
						Hermite128,
						Hermite64,
						Hermite48,
						UnifiedHermite96,
						UnifiedHermite48,
						UnifiedHermite32,
						StepLinear64,
						StepLinear32
					}

					public class Key
					{
						public float Frame;

						public float Value;

						public float InSlope;

						public float OutSlope;
					}

					public float StartFrame;

					public float EndFrame;

					public uint Flags;

					public float SingleKeyValue;

					public uint NrKeys;

					public float Speed;

					public float Scale;

					public float Offset;

					public float FrameScale;

					public Key[] Keys;

					public FloatSegment(EndianBinaryReader er)
					{
						StartFrame = er.ReadSingle();
						EndFrame = er.ReadSingle();
						Flags = er.ReadUInt32();
						if ((Flags & 1) == 1)
						{
							SingleKeyValue = er.ReadSingle();
							return;
						}
						NrKeys = er.ReadUInt32();
						Speed = er.ReadSingle();
						_ = Flags;
						QuantizationType quantizationType = (QuantizationType)((Flags >> 5) & 7u);
						if (quantizationType != 0 && quantizationType != QuantizationType.StepLinear64 && quantizationType != QuantizationType.UnifiedHermite96)
						{
							Scale = er.ReadSingle();
							Offset = er.ReadSingle();
							FrameScale = er.ReadSingle();
						}
						Keys = new Key[NrKeys];
						for (int i = 0; i < NrKeys; i++)
						{
							Key key = new Key();
							switch (quantizationType)
							{
							case QuantizationType.Hermite128:
								key.Frame = er.ReadSingle();
								key.Value = er.ReadSingle();
								key.InSlope = er.ReadSingle();
								key.OutSlope = er.ReadSingle();
								break;
							case QuantizationType.Hermite64:
								er.ReadUInt32();
								key.InSlope = (float)er.ReadInt16() * 0.00390625f;
								key.OutSlope = (float)er.ReadInt16() * 0.00390625f;
								break;
							case QuantizationType.Hermite48:
								er.ReadBytes(3);
								er.ReadBytes(3);
								break;
							case QuantizationType.UnifiedHermite96:
								key.Frame = er.ReadSingle();
								key.Value = er.ReadSingle();
								key.InSlope = (key.OutSlope = er.ReadSingle());
								break;
							case QuantizationType.UnifiedHermite48:
								key.Frame = (float)(int)er.ReadUInt16() * (1f / 32f);
								key.Value = er.ReadInt16();
								key.InSlope = (key.OutSlope = (float)er.ReadInt16() * 0.00390625f);
								break;
							case QuantizationType.UnifiedHermite32:
								key.Frame = (int)er.ReadByte();
								er.ReadBytes(3);
								break;
							case QuantizationType.StepLinear64:
								key.Frame = er.ReadSingle();
								key.Value = er.ReadSingle();
								break;
							case QuantizationType.StepLinear32:
							{
								uint num = er.ReadUInt32();
								key.Frame = num & 0xFFFu;
								key.Value = (int)num >> 12;
								break;
							}
							}
							Keys[i] = key;
						}
					}
				}

				public uint NrSegments;

				public uint[] SegmentOffsets;

				public FloatSegment[] Segments;

				public FloatAnimationCurve(EndianBinaryReader er)
					: base(er)
				{
					NrSegments = er.ReadUInt32();
					SegmentOffsets = new uint[NrSegments];
					for (int i = 0; i < NrSegments; i++)
					{
						SegmentOffsets[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					}
					long position = er.BaseStream.Position;
					Segments = new FloatSegment[NrSegments];
					for (int j = 0; j < NrSegments; j++)
					{
						er.BaseStream.Position = SegmentOffsets[j];
						Segments[j] = new FloatSegment(er);
					}
					er.BaseStream.Position = position;
				}
			}

			public class Vector3Curve : AnimationCurve
			{
				public Vector3 ConstantValue;

				public uint ConstantFlag;

				public Vector3[] Values;

				public uint[] ValueFlags;

				public Vector3Curve(EndianBinaryReader er)
					: base(er)
				{
					if ((Flags & (true ? 1u : 0u)) != 0)
					{
						ConstantValue = er.ReadVector3();
						ConstantFlag = er.ReadUInt32();
						return;
					}
					Values = new Vector3[(int)(EndFrame - StartFrame)];
					ValueFlags = new uint[(int)(EndFrame - StartFrame)];
					for (int i = 0; (float)i < EndFrame - StartFrame; i++)
					{
						Values[i] = er.ReadVector3();
						ValueFlags[i] = er.ReadUInt32();
					}
				}
			}

			public class Matrix33Curve : AnimationCurve
			{
				public Vector4 ConstantValue;

				public uint ConstantFlag;

				public Vector4[] Values;

				public uint[] ValueFlags;

				public Matrix33Curve(EndianBinaryReader er)
					: base(er)
				{
					if ((Flags & (true ? 1u : 0u)) != 0)
					{
						ConstantValue = er.ReadVector4();
						ConstantFlag = er.ReadUInt32();
						return;
					}
					Values = new Vector4[(int)(EndFrame - StartFrame)];
					ValueFlags = new uint[(int)(EndFrame - StartFrame)];
					for (int i = 0; (float)i < EndFrame - StartFrame; i++)
					{
						Values[i] = er.ReadVector4();
						ValueFlags[i] = er.ReadUInt32();
					}
				}
			}

			public uint Flags;

			public uint PathOffset;

			public AnimationType PrimitiveType;

			public object[] ConstValues;

			public AnimationCurve[] Curves;

			public string Path;

			public MemberAnimationData(EndianBinaryReader er)
			{
				Flags = er.ReadUInt32();
				PathOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				PrimitiveType = (AnimationType)er.ReadUInt32();
				switch (PrimitiveType)
				{
				case AnimationType.Vector2Animation:
				{
					ConstValues = new object[2];
					Curves = new AnimationCurve[2];
					if ((Flags & (true ? 1u : 0u)) != 0)
					{
						ConstValues[0] = er.ReadSingle();
					}
					else if ((Flags & 4u) != 0)
					{
						er.ReadUInt32();
					}
					else
					{
						long position7 = er.BaseStream.Position + er.ReadUInt32();
						long position8 = er.BaseStream.Position;
						er.BaseStream.Position = position7;
						Curves[0] = new FloatAnimationCurve(er);
						er.BaseStream.Position = position8;
					}
					if ((Flags & 2u) != 0)
					{
						ConstValues[1] = er.ReadSingle();
						break;
					}
					if ((Flags & 8u) != 0)
					{
						er.ReadUInt32();
						break;
					}
					long position9 = er.BaseStream.Position + er.ReadUInt32();
					long position10 = er.BaseStream.Position;
					er.BaseStream.Position = position9;
					Curves[1] = new FloatAnimationCurve(er);
					er.BaseStream.Position = position10;
					break;
				}
				case AnimationType.BakedTransformAnimation:
				{
					Curves = new AnimationCurve[3];
					if ((Flags & 0x10u) != 0)
					{
						er.ReadUInt32();
					}
					else
					{
						long position = er.BaseStream.Position + er.ReadUInt32();
						long position2 = er.BaseStream.Position;
						er.BaseStream.Position = position;
						Curves[0] = new Matrix33Curve(er);
						er.BaseStream.Position = position2;
					}
					if ((Flags & 8u) != 0)
					{
						er.ReadUInt32();
					}
					else
					{
						long position3 = er.BaseStream.Position + er.ReadUInt32();
						long position4 = er.BaseStream.Position;
						er.BaseStream.Position = position3;
						Curves[1] = new Vector3Curve(er);
						er.BaseStream.Position = position4;
					}
					if ((Flags & 0x20u) != 0)
					{
						er.ReadUInt32();
						break;
					}
					long position5 = er.BaseStream.Position + er.ReadUInt32();
					long position6 = er.BaseStream.Position;
					er.BaseStream.Position = position5;
					Curves[2] = new Vector3Curve(er);
					er.BaseStream.Position = position6;
					break;
				}
				}
				long position11 = er.BaseStream.Position;
				er.BaseStream.Position = PathOffset;
				Path = er.ReadStringNT(Encoding.ASCII);
				er.BaseStream.Position = position11;
			}

			public override string ToString()
			{
				return Path;
			}
		}

		public string Signature;

		public uint Revision;

		public uint NameOffset;

		public uint TargetAnimationGroupNameOffset;

		public uint LoopMode;

		public float FrameSize;

		public uint NrMemberAnimations;

		public uint MemberAnimationDictOffset;

		public uint NrUserDataEntries;

		public uint UserDataOffset;

		public string Name;

		public string TargetAnimationGroupName;

		public DICT MemberAnimationDictionary;

		public MemberAnimationData[] MemberAnimations;

		public CANM(EndianBinaryReader er)
		{
			Signature = er.ReadString(Encoding.ASCII, 4);
			if (Signature != "CANM")
			{
				throw new SignatureNotCorrectException(Signature, "CANM", er.BaseStream.Position);
			}
			Revision = er.ReadUInt32();
			NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			TargetAnimationGroupNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			LoopMode = er.ReadUInt32();
			FrameSize = er.ReadSingle();
			NrMemberAnimations = er.ReadUInt32();
			MemberAnimationDictOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			NrUserDataEntries = er.ReadUInt32();
			UserDataOffset = er.ReadUInt32();
			long position = er.BaseStream.Position;
			er.BaseStream.Position = NameOffset;
			Name = er.ReadStringNT(Encoding.ASCII);
			er.BaseStream.Position = TargetAnimationGroupNameOffset;
			TargetAnimationGroupName = er.ReadStringNT(Encoding.ASCII);
			er.BaseStream.Position = MemberAnimationDictOffset;
			MemberAnimationDictionary = new DICT(er);
			MemberAnimations = new MemberAnimationData[NrMemberAnimations];
			for (int i = 0; i < NrMemberAnimations; i++)
			{
				er.BaseStream.Position = MemberAnimationDictionary[i].DataOffset;
				MemberAnimations[i] = new MemberAnimationData(er);
			}
			er.BaseStream.Position = position;
		}

		public override string ToString()
		{
			return Name;
		}
	}
}
