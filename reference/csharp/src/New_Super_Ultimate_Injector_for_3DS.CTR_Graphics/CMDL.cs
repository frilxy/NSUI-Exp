using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Tao.OpenGl;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class CMDL
	{
		public class GraphicsAnimationGroup
		{
			[Flags]
			public enum GraphicsAnimGroupFlags : uint
			{
				IsTransform = 1u
			}

			public enum GraphicsMemberType : uint
			{
				None,
				Bone,
				Material,
				Model,
				Light,
				Camera,
				Fog
			}

			public enum AnimGroupEvaluationTiming : uint
			{
				BeforeWorldUpdate,
				AfterSceneCulling
			}

			public class AnimationGroupMember
			{
				public enum AnimationGroupMemberType : uint
				{
					MeshNodeVisibilityMember = 0x80000u,
					MeshMember = 0x1000000u,
					TextureSamplerMember = 0x2000000u,
					BlendOperationMember = 0x4000000u,
					MaterialColorMember = 0x8000000u,
					ModelMember = 0x10000000u,
					TextureMapperMember = 0x20000000u,
					BoneMember = 0x40000000u,
					TextureCoordinatorMember = 0x80000000u
				}

				public AnimationGroupMemberType Type;

				public uint PathOffset;

				public uint MemberOffset;

				public uint BlendOperationIndex;

				public uint ObjectType;

				public uint MemberType;

				public uint ResMaterialPtr;

				public string Path;

				public AnimationGroupMember(EndianBinaryReader er)
				{
					Type = (AnimationGroupMemberType)er.ReadUInt32();
					PathOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					MemberOffset = er.ReadUInt32();
					BlendOperationIndex = er.ReadUInt32();
					ObjectType = er.ReadUInt32();
					MemberType = er.ReadUInt32();
					ResMaterialPtr = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = PathOffset;
					Path = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public virtual void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					er.Write((uint)Type);
					c.WriteStringReference(Path, er);
					er.Write(MemberOffset);
					er.Write(BlendOperationIndex);
					er.Write(ObjectType);
					er.Write(MemberType);
					er.Write(ResMaterialPtr);
				}

				public static AnimationGroupMember FromStream(EndianBinaryReader er)
				{
					AnimationGroupMemberType animationGroupMemberType = (AnimationGroupMemberType)er.ReadUInt32();
					er.BaseStream.Position -= 4L;
					switch (animationGroupMemberType)
					{
					case AnimationGroupMemberType.MeshNodeVisibilityMember:
						return new MeshNodeVisibilityMember(er);
					case AnimationGroupMemberType.MeshMember:
						return new MeshMember(er);
					case AnimationGroupMemberType.TextureSamplerMember:
						return new TextureSamplerMember(er);
					case AnimationGroupMemberType.BlendOperationMember:
						return new BlendOperationMember(er);
					case AnimationGroupMemberType.MaterialColorMember:
						return new MaterialColorMember(er);
					case AnimationGroupMemberType.ModelMember:
						return new ModelMember(er);
					case AnimationGroupMemberType.TextureMapperMember:
						return new TextureMapperMember(er);
					case AnimationGroupMemberType.BoneMember:
						return new BoneMember(er);
					case AnimationGroupMemberType.TextureCoordinatorMember:
						return new TextureCoordinatorMember(er);
					default:
						return new AnimationGroupMember(er);
					}
				}

				public override string ToString()
				{
					return Path;
				}
			}

			public class MeshNodeVisibilityMember : AnimationGroupMember
			{
				public uint NodeNameOffset;

				public string NodeName;

				public MeshNodeVisibilityMember(EndianBinaryReader er)
					: base(er)
				{
					NodeNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = NodeNameOffset;
					NodeName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(NodeName, er);
					er.Write(ObjectType);
				}
			}

			public class MeshMember : AnimationGroupMember
			{
				public uint MeshIndex;

				public MeshMember(EndianBinaryReader er)
					: base(er)
				{
					MeshIndex = er.ReadUInt32();
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					er.Write(MeshIndex);
					er.Write(ObjectType);
				}
			}

			public class TextureSamplerMember : AnimationGroupMember
			{
				public uint MaterialNameOffset;

				public uint TextureMapperIndex;

				public string MaterialName;

				public TextureSamplerMember(EndianBinaryReader er)
					: base(er)
				{
					MaterialNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					TextureMapperIndex = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = MaterialNameOffset;
					MaterialName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(MaterialName, er);
					er.Write(TextureMapperIndex);
				}
			}

			public class BlendOperationMember : AnimationGroupMember
			{
				public uint MaterialNameOffset;

				public string MaterialName;

				public BlendOperationMember(EndianBinaryReader er)
					: base(er)
				{
					MaterialNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = MaterialNameOffset;
					MaterialName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(MaterialName, er);
					er.Write(ObjectType);
				}
			}

			public class MaterialColorMember : AnimationGroupMember
			{
				public uint MaterialNameOffset;

				public string MaterialName;

				public MaterialColorMember(EndianBinaryReader er)
					: base(er)
				{
					MaterialNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = MaterialNameOffset;
					MaterialName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(MaterialName, er);
					er.Write(ObjectType);
				}
			}

			public class ModelMember : AnimationGroupMember
			{
				public ModelMember(EndianBinaryReader er)
					: base(er)
				{
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					er.Write(ObjectType);
				}
			}

			public class TextureMapperMember : AnimationGroupMember
			{
				public uint MaterialNameOffset;

				public uint TextureMapperIndex;

				public string MaterialName;

				public TextureMapperMember(EndianBinaryReader er)
					: base(er)
				{
					MaterialNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					TextureMapperIndex = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = MaterialNameOffset;
					MaterialName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(MaterialName, er);
					er.Write(TextureMapperIndex);
				}
			}

			public class BoneMember : AnimationGroupMember
			{
				public uint BoneNameOffset;

				public string BoneName;

				public BoneMember(EndianBinaryReader er)
					: base(er)
				{
					BoneNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = BoneNameOffset;
					BoneName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(BoneName, er);
					er.Write(ObjectType);
				}
			}

			public class TextureCoordinatorMember : AnimationGroupMember
			{
				public uint MaterialNameOffset;

				public uint TextureCoordinatorIndex;

				public string MaterialName;

				public TextureCoordinatorMember(EndianBinaryReader er)
					: base(er)
				{
					MaterialNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					TextureCoordinatorIndex = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = MaterialNameOffset;
					MaterialName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					c.WriteStringReference(MaterialName, er);
					er.Write(TextureCoordinatorIndex);
				}
			}

			public uint Type;

			public GraphicsAnimGroupFlags Flags;

			public uint NameOffset;

			public GraphicsMemberType MemberType;

			public uint NrMembers;

			public uint MemberInfoDICTOffset;

			public uint NrBlendOperations;

			public uint BlendOperationArrayOffset;

			public AnimGroupEvaluationTiming EvaluationTiming;

			public uint[] BlendOperations;

			public string Name;

			public DICT MemberInfoDICT;

			public AnimationGroupMember[] AnimationGroupMembers;

			public GraphicsAnimationGroup(EndianBinaryReader er)
			{
				Type = er.ReadUInt32();
				Flags = (GraphicsAnimGroupFlags)er.ReadUInt32();
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				MemberType = (GraphicsMemberType)er.ReadUInt32();
				NrMembers = er.ReadUInt32();
				MemberInfoDICTOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				NrBlendOperations = er.ReadUInt32();
				BlendOperationArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				EvaluationTiming = (AnimGroupEvaluationTiming)er.ReadUInt32();
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				er.BaseStream.Position = MemberInfoDICTOffset;
				MemberInfoDICT = new DICT(er);
				er.BaseStream.Position = BlendOperationArrayOffset;
				BlendOperations = er.ReadUInt32s((int)NrBlendOperations);
				AnimationGroupMembers = new AnimationGroupMember[NrMembers];
				for (int i = 0; i < NrMembers; i++)
				{
					er.BaseStream.Position = MemberInfoDICT[i].DataOffset;
					AnimationGroupMembers[i] = AnimationGroupMember.FromStream(er);
				}
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				er.Write(Type);
				er.Write((uint)Flags);
				c.WriteStringReference(Name, er);
				er.Write((uint)MemberType);
				er.Write(NrMembers);
				long position = er.BaseStream.Position;
				er.Write(0u);
				er.Write(NrBlendOperations);
				long position2 = er.BaseStream.Position;
				er.Write(0u);
				er.Write((uint)EvaluationTiming);
				long position3 = er.BaseStream.Position;
				er.BaseStream.Position = position2;
				er.Write((uint)(position3 - position2));
				er.BaseStream.Position = position3;
				er.Write(BlendOperations, 0, BlendOperations.Length);
				long num = (position3 = er.BaseStream.Position);
				er.BaseStream.Position = position;
				er.Write((uint)(position3 - position));
				er.BaseStream.Position = position3;
				MemberInfoDICT.Write(er, c);
				for (int i = 0; i < AnimationGroupMembers.Length; i++)
				{
					position3 = er.BaseStream.Position;
					long num3 = (er.BaseStream.Position = num + 28 + i * 16 + 12);
					long num4 = num3;
					er.Write((uint)(position3 - num4));
					er.BaseStream.Position = position3;
					AnimationGroupMembers[i].Write(er, c);
				}
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public class MeshNodeVisibilityCtr
		{
			public uint NameOffset;

			public bool Visible;

			public string Name;

			public MeshNodeVisibilityCtr(string Name)
			{
				this.Name = Name;
				Visible = true;
			}

			public MeshNodeVisibilityCtr(EndianBinaryReader er)
			{
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				Visible = er.ReadUInt32() == 1;
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				c.WriteStringReference(Name, er);
				er.Write(Visible ? 1u : 0u);
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public class MTOB
		{
			[Flags]
			public enum MaterialFlags : uint
			{
				FragmentLightEnabled = 1u,
				VertexLightEnabled = 2u,
				HemiSphereLightEnabled = 4u,
				HemiSphereOcclusionEnabled = 8u,
				FogEnabled = 0x10u,
				ParticleMaterialEnabled = 0x20u
			}

			public class MaterialColorCtr
			{
				public Vector4 Emission;

				public Vector4 Ambient;

				public Vector4 Diffuse;

				public Vector4 Specular0;

				public Vector4 Specular1;

				public Vector4 Constant0;

				public Vector4 Constant1;

				public Vector4 Constant2;

				public Vector4 Constant3;

				public Vector4 Constant4;

				public Vector4 Constant5;

				public Color EmissionU32;

				public Color AmbientU32;

				public Color DiffuseU32;

				public Color Specular0U32;

				public Color Specular1U32;

				public Color Constant0U32;

				public Color Constant1U32;

				public Color Constant2U32;

				public Color Constant3U32;

				public Color Constant4U32;

				public Color Constant5U32;

				public uint CommandCache;

				public MaterialColorCtr()
				{
					Emission = new Vector4(0f, 0f, 0f, 0f);
					EmissionU32 = Color.FromArgb(0);
					Ambient = new Vector4(1f, 1f, 1f, 1f);
					AmbientU32 = Color.White;
					Diffuse = new Vector4(1f, 1f, 1f, 1f);
					DiffuseU32 = Color.White;
					Specular0 = new Vector4(0.33f, 0.33f, 0.33f, 0f);
					Specular0U32 = Color.FromArgb(0, 84, 84, 84);
					Specular1 = new Vector4(0f, 0f, 0f, 0f);
					Specular1U32 = Color.FromArgb(0);
					Constant0 = new Vector4(0f, 0f, 0f, 0f);
					Constant0U32 = Color.FromArgb(0);
					Constant1 = new Vector4(0f, 0f, 0f, 0f);
					Constant1U32 = Color.FromArgb(0);
					Constant2 = new Vector4(0f, 0f, 0f, 0f);
					Constant2U32 = Color.FromArgb(0);
					Constant3 = new Vector4(0f, 0f, 0f, 0f);
					Constant3U32 = Color.FromArgb(0);
					Constant4 = new Vector4(0f, 0f, 0f, 0f);
					Constant4U32 = Color.FromArgb(0);
					Constant5 = new Vector4(0f, 0f, 0f, 0f);
					Constant5U32 = Color.FromArgb(0);
					CommandCache = 0u;
				}

				public MaterialColorCtr(EndianBinaryReader er)
				{
					Emission = er.ReadVector4();
					Ambient = er.ReadVector4();
					Diffuse = er.ReadVector4();
					Specular0 = er.ReadVector4();
					Specular1 = er.ReadVector4();
					Constant0 = er.ReadVector4();
					Constant1 = er.ReadVector4();
					Constant2 = er.ReadVector4();
					Constant3 = er.ReadVector4();
					Constant4 = er.ReadVector4();
					Constant5 = er.ReadVector4();
					EmissionU32 = er.ReadColor8();
					AmbientU32 = er.ReadColor8();
					DiffuseU32 = er.ReadColor8();
					Specular0U32 = er.ReadColor8();
					Specular1U32 = er.ReadColor8();
					Constant0U32 = er.ReadColor8();
					Constant1U32 = er.ReadColor8();
					Constant2U32 = er.ReadColor8();
					Constant3U32 = er.ReadColor8();
					Constant4U32 = er.ReadColor8();
					Constant5U32 = er.ReadColor8();
					CommandCache = er.ReadUInt32();
				}

				public void Write(EndianBinaryWriter er)
				{
					er.WriteVector4(Emission);
					er.WriteVector4(Ambient);
					er.WriteVector4(Diffuse);
					er.WriteVector4(Specular0);
					er.WriteVector4(Specular1);
					er.WriteVector4(Constant0);
					er.WriteVector4(Constant1);
					er.WriteVector4(Constant2);
					er.WriteVector4(Constant3);
					er.WriteVector4(Constant4);
					er.WriteVector4(Constant5);
					er.WriteColor8(EmissionU32);
					er.WriteColor8(AmbientU32);
					er.WriteColor8(DiffuseU32);
					er.WriteColor8(Specular0U32);
					er.WriteColor8(Specular1U32);
					er.WriteColor8(Constant0U32);
					er.WriteColor8(Constant1U32);
					er.WriteColor8(Constant2U32);
					er.WriteColor8(Constant3U32);
					er.WriteColor8(Constant4U32);
					er.WriteColor8(Constant5U32);
					er.Write(CommandCache);
				}

				public uint GetHash()
				{
					byte[] data = new byte[164];
					int num = 0;
					CGFXWriterContext.WriteFloatColorRGB(data, num, Emission);
					num += 12;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Ambient);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Diffuse);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGB(data, num, Specular0);
					num += 12;
					CGFXWriterContext.WriteFloatColorRGB(data, num, Specular1);
					num += 12;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant0);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant1);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant2);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant3);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant4);
					num += 16;
					CGFXWriterContext.WriteFloatColorRGBA(data, num, Constant5);
					num += 16;
					return CGFXWriterContext.CalcHash(data);
				}
			}

			public class RasterizationCtr
			{
				[Flags]
				public enum RasterizationFlags : uint
				{
					PolygonOffsetEnabled = 1u
				}

				public RasterizationFlags Flags;

				public uint CullingMode;

				public float PolygonOffsetUnit;

				public uint Command1;

				public uint Command2;

				public RasterizationCtr()
				{
					Flags = (RasterizationFlags)0u;
					CullingMode = 3u;
					PolygonOffsetUnit = 0f;
					Command1 = 0u;
					Command2 = 65600u;
				}

				public RasterizationCtr(EndianBinaryReader er)
				{
					Flags = (RasterizationFlags)er.ReadUInt32();
					CullingMode = er.ReadUInt32();
					PolygonOffsetUnit = er.ReadSingle();
					Command1 = er.ReadUInt32();
					Command2 = er.ReadUInt32();
				}

				public void Write(EndianBinaryWriter er)
				{
					er.Write((uint)Flags);
					er.Write(CullingMode);
					er.Write(PolygonOffsetUnit);
					er.Write(Command1);
					er.Write(Command2);
				}

				public uint GetHash()
				{
					byte[] data = new byte[16];
					IOUtil.WriteU32LE(data, 0, (uint)Flags);
					IOUtil.WriteU32LE(data, 4, Command1);
					IOUtil.WriteU32LE(data, 8, Command2);
					IOUtil.WriteSingleLE(data, 12, PolygonOffsetUnit);
					return CGFXWriterContext.CalcHash(data);
				}
			}

			public class FragmentOperationCtr
			{
				public class DepthOperationCtr
				{
					[Flags]
					public enum DepthFlags : uint
					{
						TestEnabled = 1u,
						MaskEnabled = 2u
					}

					public DepthFlags Flags;

					public uint Command1;

					public uint Command2;

					public uint Command3;

					public uint Command4;

					public DepthOperationCtr()
					{
						Flags = DepthFlags.TestEnabled | DepthFlags.MaskEnabled;
						Command1 = 65u;
						Command2 = 65799u;
						Command3 = 50331648u;
						Command4 = 524582u;
					}

					public DepthOperationCtr(EndianBinaryReader er)
					{
						Flags = (DepthFlags)er.ReadUInt32();
						Command1 = er.ReadUInt32();
						Command2 = er.ReadUInt32();
						Command3 = er.ReadUInt32();
						Command4 = er.ReadUInt32();
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write((uint)Flags);
						er.Write(Command1);
						er.Write(Command2);
						er.Write(Command3);
						er.Write(Command4);
					}
				}

				public class BlendOperationCtr
				{
					public uint Mode;

					public Vector4 BlendColor;

					public uint Command1;

					public uint Command2;

					public uint Command3;

					public uint Command4;

					public uint Command5;

					public uint Command6;

					public static readonly int[] GlFactor = new int[15]
					{
						0, 1, 768, 769, 774, 775, 770, 771, 772, 773,
						32769, 32770, 32771, 32772, 776
					};

					public static readonly int[] GlEquation = new int[5] { 32774, 32778, 32779, 32775, 32776 };

					public BlendOperationCtr()
					{
						Mode = 0u;
						BlendColor = new Vector4(0f, 0f, 0f, 1f);
						Command1 = 14942464u;
						Command2 = 2151612672u;
						Command3 = 1987444736u;
						Command4 = 0u;
						Command5 = 4278190080u;
						Command6 = 0u;
					}

					public BlendOperationCtr(EndianBinaryReader er)
					{
						Mode = er.ReadUInt32();
						BlendColor = er.ReadVector4();
						Command1 = er.ReadUInt32();
						Command2 = er.ReadUInt32();
						Command3 = er.ReadUInt32();
						Command4 = er.ReadUInt32();
						Command5 = er.ReadUInt32();
						Command6 = er.ReadUInt32();
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write(Mode);
						er.WriteVector4(BlendColor);
						er.Write(Command1);
						er.Write(Command2);
						er.Write(Command3);
						er.Write(Command4);
						er.Write(Command5);
						er.Write(Command6);
					}

					public void GlApply()
					{
						uint num = (Command3 >> 28) & 0xFu;
						uint num2 = (Command3 >> 24) & 0xFu;
						uint num3 = (Command3 >> 20) & 0xFu;
						uint num4 = (Command3 >> 16) & 0xFu;
						uint num5 = (Command3 >> 8) & 0xFFu;
						uint num6 = Command3 & 0xFFu;
						if (((Command1 >> 8) & 0xFF) == 1)
						{
							Gl.glEnable(3042);
							Gl.glBlendColor(BlendColor.X, BlendColor.Y, BlendColor.Z, BlendColor.W);
							Gl.glBlendFuncSeparate(GlFactor[num4], GlFactor[num3], GlFactor[num2], GlFactor[num]);
							Gl.glBlendEquationSeparate(GlEquation[num6], GlEquation[num5]);
							Gl.glEnable(3042);
						}
						else
						{
							Gl.glDisable(3042);
						}
					}
				}

				public class StencilOperationCtr
				{
					public uint Command1;

					public uint Command2;

					public uint Command3;

					public uint Command4;

					public StencilOperationCtr()
					{
						Command1 = 4278190080u;
						Command2 = 852229u;
						Command3 = 0u;
						Command4 = 983302u;
					}

					public StencilOperationCtr(EndianBinaryReader er)
					{
						Command1 = er.ReadUInt32();
						Command2 = er.ReadUInt32();
						Command3 = er.ReadUInt32();
						Command4 = er.ReadUInt32();
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write(Command1);
						er.Write(Command2);
						er.Write(Command3);
						er.Write(Command4);
					}
				}

				private readonly uint[] DepthOpTransform = new uint[8] { 0u, 1u, 4u, 7u, 2u, 3u, 6u, 5u };

				private readonly uint[] BlendLogicOpTransform = new uint[16]
				{
					0u, 8u, 6u, 1u, 3u, 4u, 2u, 5u, 10u, 9u,
					11u, 12u, 13u, 14u, 7u, 15u
				};

				public DepthOperationCtr DepthOperation;

				public BlendOperationCtr BlendOperation;

				public StencilOperationCtr StencilOperation;

				public FragmentOperationCtr()
				{
					DepthOperation = new DepthOperationCtr();
					BlendOperation = new BlendOperationCtr();
					StencilOperation = new StencilOperationCtr();
				}

				public FragmentOperationCtr(EndianBinaryReader er)
				{
					DepthOperation = new DepthOperationCtr(er);
					BlendOperation = new BlendOperationCtr(er);
					StencilOperation = new StencilOperationCtr(er);
				}

				public void Write(EndianBinaryWriter er)
				{
					DepthOperation.Write(er);
					BlendOperation.Write(er);
					StencilOperation.Write(er);
				}

				public uint GetHash()
				{
					int num = ((BlendOperation.Command4 != 0) ? 3 : ((((BlendOperation.Command3 >> 16) & 0xF) != 1 || ((BlendOperation.Command3 >> 20) & 0xFu) != 0 || ((BlendOperation.Command3 >> 24) & 0xF) != 1 || ((BlendOperation.Command3 >> 8) & 0xFFu) != 0) ? (((((BlendOperation.Command3 >> 16) & 0xF) == 1 && ((BlendOperation.Command3 >> 20) & 0xF) == 0) || ((BlendOperation.Command3 >> 24) & 0xF) != 1 || ((BlendOperation.Command3 >> 8) & 0xFFu) != 0) ? 1 : 2) : 0));
					byte[] data = new byte[76];
					IOUtil.WriteU32LE(data, 0, (uint)DepthOperation.Flags);
					IOUtil.WriteU32LE(data, 4, DepthOpTransform[(DepthOperation.Command1 >> 4) & 0xF]);
					IOUtil.WriteU32LE(data, 8, 0u);
					IOUtil.WriteU32LE(data, 12, (uint)num);
					CGFXWriterContext.WriteFloatColorRGBA(data, 16, BlendOperation.BlendColor);
					if (num != 3)
					{
						IOUtil.WriteU32LE(data, 32, 1u);
					}
					else
					{
						IOUtil.WriteU32LE(data, 32, BlendLogicOpTransform[BlendOperation.Command4]);
					}
					switch (num)
					{
					case 0:
						IOUtil.WriteU32LE(data, 36, (uint)BlendOperationCtr.GlFactor[6]);
						IOUtil.WriteU32LE(data, 40, (uint)BlendOperationCtr.GlFactor[7]);
						IOUtil.WriteU32LE(data, 44, (uint)BlendOperationCtr.GlEquation[0]);
						IOUtil.WriteU32LE(data, 48, (uint)BlendOperationCtr.GlFactor[1]);
						IOUtil.WriteU32LE(data, 52, (uint)BlendOperationCtr.GlFactor[0]);
						IOUtil.WriteU32LE(data, 56, (uint)BlendOperationCtr.GlEquation[0]);
						break;
					case 1:
						IOUtil.WriteU32LE(data, 36, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 16) & 0xF]);
						IOUtil.WriteU32LE(data, 40, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 20) & 0xF]);
						IOUtil.WriteU32LE(data, 44, (uint)BlendOperationCtr.GlEquation[BlendOperation.Command3 & 0xFF]);
						IOUtil.WriteU32LE(data, 48, (uint)BlendOperationCtr.GlFactor[1]);
						IOUtil.WriteU32LE(data, 52, (uint)BlendOperationCtr.GlFactor[0]);
						IOUtil.WriteU32LE(data, 56, (uint)BlendOperationCtr.GlEquation[0]);
						break;
					case 2:
						IOUtil.WriteU32LE(data, 36, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 16) & 0xF]);
						IOUtil.WriteU32LE(data, 40, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 20) & 0xF]);
						IOUtil.WriteU32LE(data, 44, (uint)BlendOperationCtr.GlEquation[BlendOperation.Command3 & 0xFF]);
						IOUtil.WriteU32LE(data, 48, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 24) & 0xF]);
						IOUtil.WriteU32LE(data, 52, (uint)BlendOperationCtr.GlFactor[(BlendOperation.Command3 >> 28) & 0xF]);
						IOUtil.WriteU32LE(data, 56, (uint)BlendOperationCtr.GlEquation[(BlendOperation.Command3 >> 8) & 0xFF]);
						break;
					default:
						IOUtil.WriteU32LE(data, 36, (uint)BlendOperationCtr.GlFactor[6]);
						IOUtil.WriteU32LE(data, 40, (uint)BlendOperationCtr.GlFactor[7]);
						IOUtil.WriteU32LE(data, 44, (uint)BlendOperationCtr.GlEquation[0]);
						IOUtil.WriteU32LE(data, 48, (uint)BlendOperationCtr.GlFactor[1]);
						IOUtil.WriteU32LE(data, 52, (uint)BlendOperationCtr.GlFactor[0]);
						IOUtil.WriteU32LE(data, 56, (uint)BlendOperationCtr.GlEquation[0]);
						break;
					}
					IOUtil.WriteU32LE(data, 60, StencilOperation.Command1);
					IOUtil.WriteU32LE(data, 64, StencilOperation.Command2);
					IOUtil.WriteU32LE(data, 68, StencilOperation.Command3);
					IOUtil.WriteU32LE(data, 72, StencilOperation.Command4);
					return CGFXWriterContext.CalcHash(data);
				}
			}

			public class TextureCoordinatorCtr
			{
				public uint SourceCoordinate;

				public uint MappingMethod;

				public int ReferenceCamera;

				public uint MatrixMode;

				public Vector2 Scale;

				public float Rotate;

				public Vector2 Translate;

				public uint Unknown3;

				public float[] Matrix;

				public TextureCoordinatorCtr()
				{
					SourceCoordinate = 0u;
					MappingMethod = 0u;
					ReferenceCamera = 0;
					MatrixMode = 0u;
					Scale = new Vector2(0f, 0f);
					Rotate = 0f;
					Translate = new Vector2(0f, 0f);
					Unknown3 = 0u;
					Matrix = new float[12]
					{
						1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f,
						1f, 0f
					};
				}

				public TextureCoordinatorCtr(EndianBinaryReader er)
				{
					SourceCoordinate = er.ReadUInt32();
					MappingMethod = er.ReadUInt32();
					ReferenceCamera = er.ReadInt32();
					MatrixMode = er.ReadUInt32();
					Scale = new Vector2(er.ReadSingle(), er.ReadSingle());
					Rotate = er.ReadSingle();
					Translate = new Vector2(er.ReadSingle(), er.ReadSingle());
					Unknown3 = er.ReadUInt32();
					Matrix = er.ReadSingles(12);
				}

				public void Write(EndianBinaryWriter er)
				{
					er.Write(SourceCoordinate);
					er.Write(MappingMethod);
					er.Write(ReferenceCamera);
					er.Write(MatrixMode);
					er.WriteVector2(Scale);
					er.Write(Rotate);
					er.WriteVector2(Translate);
					er.Write(Unknown3);
					er.Write(Matrix, 0, 12);
				}
			}

			public class TexInfo
			{
				public class TextureSamplerCtr
				{
					public uint Type;

					public uint OwnerOffset;

					public uint MinFilter;

					public TextureSamplerCtr()
					{
						MinFilter = 5u;
					}

					public TextureSamplerCtr(EndianBinaryReader er)
					{
						Type = er.ReadUInt32();
						OwnerOffset = (uint)(er.BaseStream.Position + er.ReadInt32());
						MinFilter = er.ReadUInt32();
					}

					public static TextureSamplerCtr FromStream(EndianBinaryReader er)
					{
						uint num = er.ReadUInt32();
						er.BaseStream.Position -= 4L;
						if (num == 2147483648u)
						{
							return new StandardTextureSamplerCtr(er);
						}
						return new TextureSamplerCtr(er);
					}

					public virtual void Write(EndianBinaryWriter er, long OwnerOffset)
					{
						er.Write(Type);
						er.Write((int)(OwnerOffset - er.BaseStream.Position));
						er.Write(MinFilter);
					}
				}

				public class StandardTextureSamplerCtr : TextureSamplerCtr
				{
					public Vector4 BorderColor;

					public float LodBias;

					public StandardTextureSamplerCtr()
					{
						Type = 2147483648u;
						BorderColor = new Vector4(0f, 0f, 0f, 1f);
						LodBias = 0f;
					}

					public StandardTextureSamplerCtr(EndianBinaryReader er)
						: base(er)
					{
						BorderColor = er.ReadVector4();
						LodBias = er.ReadSingle();
					}

					public override void Write(EndianBinaryWriter er, long OwnerOffset)
					{
						base.Write(er, OwnerOffset);
						er.WriteVector4(BorderColor);
						er.Write(LodBias);
					}
				}

				public uint Type;

				public uint DynamicAllocator;

				public uint TXOBOffset;

				public uint SamplerOffset;

				public uint Unknown4;

				public ushort Unknown5;

				public ushort Unknown6;

				public uint Unknown7;

				public ushort Unknown8;

				public ushort Unknown9;

				public ushort Height;

				public ushort Width;

				public uint Unknown12;

				public uint Unknown13;

				public uint Unknown14;

				public uint Unknown15;

				public uint Unknown16;

				public uint Unknown17;

				public uint Unknown18;

				public uint Unknown19;

				public uint Unknown20;

				public uint CommandSizeToSend;

				public TXOB TextureObject;

				public TextureSamplerCtr Sampler;

				public TexInfo(string RefTex)
				{
					Type = 2147483648u;
					DynamicAllocator = 0u;
					Unknown4 = 0u;
					Unknown5 = 142;
					Unknown6 = 1;
					Unknown7 = 4278190080u;
					Unknown8 = 129;
					Unknown9 = 32927;
					Unknown12 = 16785926u;
					CommandSizeToSend = 56u;
					TextureObject = new ReferenceTexture(RefTex);
					Sampler = new StandardTextureSamplerCtr();
				}

				public TexInfo(EndianBinaryReader er)
				{
					Type = er.ReadUInt32();
					DynamicAllocator = er.ReadUInt32();
					TXOBOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					SamplerOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					Unknown4 = er.ReadUInt32();
					Unknown5 = er.ReadUInt16();
					Unknown6 = er.ReadUInt16();
					Unknown7 = er.ReadUInt32();
					Unknown8 = er.ReadUInt16();
					Unknown9 = er.ReadUInt16();
					Height = er.ReadUInt16();
					Width = er.ReadUInt16();
					Unknown12 = er.ReadUInt32();
					Unknown13 = er.ReadUInt32();
					Unknown14 = er.ReadUInt32();
					Unknown15 = er.ReadUInt32();
					Unknown16 = er.ReadUInt32();
					Unknown17 = er.ReadUInt32();
					Unknown18 = er.ReadUInt32();
					Unknown19 = er.ReadUInt32();
					Unknown20 = er.ReadUInt32();
					CommandSizeToSend = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = TXOBOffset;
					TextureObject = TXOB.FromStream(er);
					er.BaseStream.Position = SamplerOffset;
					Sampler = TextureSamplerCtr.FromStream(er);
					er.BaseStream.Position = position;
				}

				public void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					long position = er.BaseStream.Position;
					er.Write(Type);
					er.Write(DynamicAllocator);
					long position2 = er.BaseStream.Position;
					er.Write(0u);
					er.Write(0u);
					er.Write(Unknown4);
					er.Write(Unknown5);
					er.Write(Unknown6);
					er.Write(Unknown7);
					er.Write(Unknown8);
					er.Write(Unknown9);
					er.Write(Height);
					er.Write(Width);
					er.Write(Unknown12);
					er.Write(Unknown13);
					er.Write(Unknown14);
					er.Write(Unknown15);
					er.Write(Unknown16);
					er.Write(Unknown17);
					er.Write(Unknown18);
					er.Write(Unknown19);
					er.Write(Unknown20);
					er.Write(CommandSizeToSend);
					long position3 = er.BaseStream.Position;
					er.BaseStream.Position = position2;
					er.Write((uint)(position3 - position2));
					er.BaseStream.Position = position3;
					TextureObject.Write(er, c);
					position3 = er.BaseStream.Position;
					er.BaseStream.Position = position2 + 4;
					er.Write((uint)(position3 - (position2 + 4)));
					er.BaseStream.Position = position3;
					Sampler.Write(er, position);
				}
			}

			public class SHDR
			{
				public uint Type;

				public string Signature;

				public uint Revision;

				public uint NameOffset;

				public uint Unknown2;

				public uint Unknown3;

				public uint LinkedShaderNameOffset;

				public uint Unknown4;

				public string Name;

				public string LinkedShaderName;

				public SHDR()
				{
					Type = 2147483649u;
					Signature = "SHDR";
					Revision = 100663296u;
					Name = "";
					LinkedShaderName = "DefaultShader";
				}

				public SHDR(EndianBinaryReader er)
				{
					Type = er.ReadUInt32();
					Signature = er.ReadString(Encoding.ASCII, 4);
					if (Signature != "SHDR")
					{
						throw new SignatureNotCorrectException(Signature, "SHDR", er.BaseStream.Position);
					}
					Revision = er.ReadUInt32();
					NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					Unknown2 = er.ReadUInt32();
					Unknown3 = er.ReadUInt32();
					LinkedShaderNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					Unknown4 = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = NameOffset;
					Name = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = LinkedShaderNameOffset;
					LinkedShaderName = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					er.Write(Type);
					er.Write(Signature, Encoding.ASCII, nullTerminated: false);
					er.Write(Revision);
					c.WriteStringReference(Name, er);
					er.Write(Unknown2);
					er.Write(Unknown3);
					c.WriteStringReference(LinkedShaderName, er);
					er.Write(Unknown4);
				}

				public override string ToString()
				{
					return Name;
				}
			}

			public class FragmentShader
			{
				public class FragmentLightingCtr
				{
					[Flags]
					public enum FragmentLightingFlags : uint
					{
						ClampHighLight = 1u,
						UseDistribution0 = 2u,
						UseDistribution1 = 4u,
						UseGeometricFactor0 = 8u,
						UseGeometricFactor1 = 0x10u,
						UseReflection = 0x20u
					}

					public FragmentLightingFlags Flags;

					public uint LayerConfig;

					public uint FresnelConfig;

					public uint BumpTextureIndex;

					public uint BumpMode;

					public bool IsBumpRenormalize;

					public FragmentLightingCtr()
					{
						IsBumpRenormalize = false;
					}

					public FragmentLightingCtr(EndianBinaryReader er)
					{
						Flags = (FragmentLightingFlags)er.ReadUInt32();
						LayerConfig = er.ReadUInt32();
						FresnelConfig = er.ReadUInt32();
						BumpTextureIndex = er.ReadUInt32();
						BumpMode = er.ReadUInt32();
						IsBumpRenormalize = er.ReadUInt32() == 1;
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write((uint)Flags);
						er.Write(LayerConfig);
						er.Write(FresnelConfig);
						er.Write(BumpTextureIndex);
						er.Write(BumpMode);
						er.Write(IsBumpRenormalize ? 1u : 0u);
					}
				}

				public class FragmentLightingTableCtr
				{
					public class LightingLookupTableCtr
					{
						public class ReferenceLookupTableCtr
						{
							public uint Type;

							public uint BinaryPathOffset;

							public uint TableNameOffset;

							public uint TargetLUTOffset;

							public string BinaryPath;

							public string TableName;

							public ReferenceLookupTableCtr(EndianBinaryReader er)
							{
								Type = er.ReadUInt32();
								BinaryPathOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
								TableNameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
								TargetLUTOffset = er.ReadUInt32();
								if (TargetLUTOffset != 0)
								{
									TargetLUTOffset += (uint)((int)er.BaseStream.Position - 4);
								}
								long position = er.BaseStream.Position;
								er.BaseStream.Position = BinaryPathOffset;
								BinaryPath = er.ReadStringNT(Encoding.ASCII);
								er.BaseStream.Position = TableNameOffset;
								TableName = er.ReadStringNT(Encoding.ASCII);
								er.BaseStream.Position = position;
							}

							public void Write(EndianBinaryWriter er, CGFXWriterContext c)
							{
								er.Write(Type);
								c.WriteStringReference(BinaryPath, er);
								c.WriteStringReference(TableName, er);
								er.Write(0u);
							}
						}

						public uint InputCommand;

						public uint ScaleCommand;

						public uint SamplerOffset;

						public ReferenceLookupTableCtr Sampler;

						public LightingLookupTableCtr(EndianBinaryReader er)
						{
							InputCommand = er.ReadUInt32();
							ScaleCommand = er.ReadUInt32();
							SamplerOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
							long position = er.BaseStream.Position;
							er.BaseStream.Position = SamplerOffset;
							Sampler = new ReferenceLookupTableCtr(er);
							er.BaseStream.Position = position;
						}

						public void Write(EndianBinaryWriter er, CGFXWriterContext c)
						{
							er.Write(InputCommand);
							er.Write(ScaleCommand);
							er.Write(4u);
							Sampler.Write(er, c);
						}
					}

					public uint ReflectanceRSamplerOffset;

					public uint ReflectanceGSamplerOffset;

					public uint ReflectanceBSamplerOffset;

					public uint Distribution0SamplerOffset;

					public uint Distribution1SamplerOffset;

					public uint FresnelSamplerOffset;

					public LightingLookupTableCtr ReflectanceRSampler;

					public LightingLookupTableCtr ReflectanceGSampler;

					public LightingLookupTableCtr ReflectanceBSampler;

					public LightingLookupTableCtr Distribution0Sampler;

					public LightingLookupTableCtr Distribution1Sampler;

					public LightingLookupTableCtr FresnelSampler;

					public FragmentLightingTableCtr()
					{
					}

					public FragmentLightingTableCtr(EndianBinaryReader er)
					{
						ReflectanceRSamplerOffset = er.ReadUInt32();
						if (ReflectanceRSamplerOffset != 0)
						{
							ReflectanceRSamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						ReflectanceGSamplerOffset = er.ReadUInt32();
						if (ReflectanceGSamplerOffset != 0)
						{
							ReflectanceGSamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						ReflectanceBSamplerOffset = er.ReadUInt32();
						if (ReflectanceBSamplerOffset != 0)
						{
							ReflectanceBSamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						Distribution0SamplerOffset = er.ReadUInt32();
						if (Distribution0SamplerOffset != 0)
						{
							Distribution0SamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						Distribution1SamplerOffset = er.ReadUInt32();
						if (Distribution1SamplerOffset != 0)
						{
							Distribution1SamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						FresnelSamplerOffset = er.ReadUInt32();
						if (FresnelSamplerOffset != 0)
						{
							FresnelSamplerOffset += (uint)((int)er.BaseStream.Position - 4);
						}
						if (ReflectanceRSamplerOffset != 0)
						{
							er.BaseStream.Position = ReflectanceRSamplerOffset;
							ReflectanceRSampler = new LightingLookupTableCtr(er);
						}
						if (ReflectanceGSamplerOffset != 0)
						{
							er.BaseStream.Position = ReflectanceGSamplerOffset;
							ReflectanceGSampler = new LightingLookupTableCtr(er);
						}
						if (ReflectanceBSamplerOffset != 0)
						{
							er.BaseStream.Position = ReflectanceBSamplerOffset;
							ReflectanceBSampler = new LightingLookupTableCtr(er);
						}
						if (Distribution0SamplerOffset != 0)
						{
							er.BaseStream.Position = Distribution0SamplerOffset;
							Distribution0Sampler = new LightingLookupTableCtr(er);
						}
						if (Distribution1SamplerOffset != 0)
						{
							er.BaseStream.Position = Distribution1SamplerOffset;
							Distribution1Sampler = new LightingLookupTableCtr(er);
						}
						if (FresnelSamplerOffset != 0)
						{
							er.BaseStream.Position = FresnelSamplerOffset;
							FresnelSampler = new LightingLookupTableCtr(er);
						}
					}

					public void Write(EndianBinaryWriter er, CGFXWriterContext c)
					{
						long position = er.BaseStream.Position;
						er.Write(0u);
						er.Write(0u);
						er.Write(0u);
						er.Write(0u);
						er.Write(0u);
						er.Write(0u);
						if (ReflectanceRSampler != null)
						{
							long position2 = er.BaseStream.Position;
							er.BaseStream.Position = position;
							er.Write((uint)(position2 - position));
							er.BaseStream.Position = position2;
							ReflectanceRSampler.Write(er, c);
						}
						if (ReflectanceGSampler != null)
						{
							long position3 = er.BaseStream.Position;
							er.BaseStream.Position = position + 4;
							er.Write((uint)(position3 - (position + 4)));
							er.BaseStream.Position = position3;
							ReflectanceGSampler.Write(er, c);
						}
						if (ReflectanceBSampler != null)
						{
							long position4 = er.BaseStream.Position;
							er.BaseStream.Position = position + 8;
							er.Write((uint)(position4 - (position + 8)));
							er.BaseStream.Position = position4;
							ReflectanceBSampler.Write(er, c);
						}
						if (Distribution0Sampler != null)
						{
							long position5 = er.BaseStream.Position;
							er.BaseStream.Position = position + 12;
							er.Write((uint)(position5 - (position + 12)));
							er.BaseStream.Position = position5;
							Distribution0Sampler.Write(er, c);
						}
						if (Distribution1Sampler != null)
						{
							long position6 = er.BaseStream.Position;
							er.BaseStream.Position = position + 16;
							er.Write((uint)(position6 - (position + 16)));
							er.BaseStream.Position = position6;
							Distribution1Sampler.Write(er, c);
						}
						if (FresnelSampler != null)
						{
							long position7 = er.BaseStream.Position;
							er.BaseStream.Position = position + 20;
							er.Write((uint)(position7 - (position + 20)));
							er.BaseStream.Position = position7;
							FresnelSampler.Write(er, c);
						}
					}

					public uint GetHash()
					{
						List<byte> list = new List<byte>();
						if (ReflectanceRSampler != null)
						{
							list.AddRange(BitConverter.GetBytes(ReflectanceRSampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(ReflectanceRSampler.ScaleCommand));
						}
						if (ReflectanceGSampler != null)
						{
							list.AddRange(BitConverter.GetBytes(ReflectanceGSampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(ReflectanceGSampler.ScaleCommand));
						}
						if (ReflectanceBSampler != null)
						{
							list.AddRange(BitConverter.GetBytes(ReflectanceBSampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(ReflectanceBSampler.ScaleCommand));
						}
						if (Distribution0Sampler != null)
						{
							list.AddRange(BitConverter.GetBytes(Distribution0Sampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(Distribution0Sampler.ScaleCommand));
						}
						if (Distribution1Sampler != null)
						{
							list.AddRange(BitConverter.GetBytes(Distribution1Sampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(Distribution1Sampler.ScaleCommand));
						}
						if (FresnelSampler != null)
						{
							list.AddRange(BitConverter.GetBytes(FresnelSampler.InputCommand));
							list.AddRange(BitConverter.GetBytes(FresnelSampler.ScaleCommand));
						}
						return CGFXWriterContext.CalcHash(list.ToArray());
					}
				}

				public class TextureCombinerCtr
				{
					private static readonly uint[] Addresses = new uint[6] { 192u, 200u, 208u, 216u, 240u, 248u };

					public uint Constant;

					public ushort SrcRgb;

					public ushort SrcAlpha;

					public uint Address;

					public uint Operands;

					public ushort CombineRgb;

					public ushort CombineAlpha;

					public Color ConstRgba;

					public ushort ScaleRgb;

					public ushort ScaleAlpha;

					public TextureCombinerCtr(int Index)
					{
						SrcRgb = 3808;
						SrcAlpha = 3808;
						Address = 0x804F0000u | Addresses[Index];
						ConstRgba = Color.Black;
					}

					public TextureCombinerCtr(EndianBinaryReader er)
					{
						Constant = er.ReadUInt32();
						SrcRgb = er.ReadUInt16();
						SrcAlpha = er.ReadUInt16();
						Address = er.ReadUInt32();
						Operands = er.ReadUInt32();
						CombineRgb = er.ReadUInt16();
						CombineAlpha = er.ReadUInt16();
						ConstRgba = er.ReadColor8();
						ScaleRgb = er.ReadUInt16();
						ScaleAlpha = er.ReadUInt16();
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write(Constant);
						er.Write(SrcRgb);
						er.Write(SrcAlpha);
						er.Write(Address);
						er.Write(Operands);
						er.Write(CombineRgb);
						er.Write(CombineAlpha);
						er.WriteColor8(ConstRgba);
						er.Write(ScaleRgb);
						er.Write(ScaleAlpha);
					}
				}

				public class AlphaTestCtr
				{
					public uint Command1;

					public uint Command2;

					private readonly int[] GlAlphaFunc = new int[8] { 512, 519, 514, 517, 513, 515, 516, 518 };

					private readonly uint[] ReverseFunc = new uint[8] { 0u, 1u, 4u, 7u, 2u, 3u, 6u, 5u };

					public AlphaTestCtr()
					{
						Command1 = 17u;
						Command2 = 983300u;
					}

					public AlphaTestCtr(EndianBinaryReader er)
					{
						Command1 = er.ReadUInt32();
						Command2 = er.ReadUInt32();
					}

					public void Write(EndianBinaryWriter er)
					{
						er.Write(Command1);
						er.Write(Command2);
					}

					public void GlApply()
					{
						if ((Command1 & 1) == 1)
						{
							Gl.glEnable(3008);
							uint num = (Command1 >> 4) & 0xFu;
							uint num2 = Command1 >> 8;
							Gl.glAlphaFunc(GlAlphaFunc[num], ((float)num2 - 0.5f) / 255f);
							Gl.glEnable(3008);
						}
						else
						{
							Gl.glDisable(3008);
						}
					}

					public uint GetHash()
					{
						byte[] data = new byte[9]
						{
							(byte)(Command1 & 1u),
							0,
							0,
							0,
							0,
							0,
							0,
							0,
							0
						};
						IOUtil.WriteU32LE(data, 1, ReverseFunc[(Command1 >> 4) & 0xF]);
						IOUtil.WriteSingleLE(data, 5, (float)(uint)((float)(Command1 >> 8) - 0.5f) / 255f);
						return CGFXWriterContext.CalcHash(data);
					}
				}

				public Vector4 BufferColor;

				public FragmentLightingCtr FragmentLighting;

				public uint FragmentLightingTableOffset;

				public TextureCombinerCtr[] TextureCombiners;

				public AlphaTestCtr AlphaTest;

				public uint BufferCommand1;

				public uint BufferCommand2;

				public uint BufferCommand3;

				public uint BufferCommand4;

				public uint BufferCommand5;

				public uint BufferCommand6;

				public FragmentLightingTableCtr FragmentLightingTable;

				public FragmentShader()
				{
					BufferColor = new Vector4(0f, 0f, 0f, 1f);
					FragmentLighting = new FragmentLightingCtr();
					TextureCombiners = new TextureCombinerCtr[6];
					TextureCombiners[0] = new TextureCombinerCtr(0);
					TextureCombiners[1] = new TextureCombinerCtr(1);
					TextureCombiners[2] = new TextureCombinerCtr(2);
					TextureCombiners[3] = new TextureCombinerCtr(3);
					TextureCombiners[4] = new TextureCombinerCtr(4);
					TextureCombiners[5] = new TextureCombinerCtr(5);
					AlphaTest = new AlphaTestCtr();
					BufferCommand1 = 4278190080u;
					BufferCommand2 = 983293u;
					BufferCommand3 = 0u;
					BufferCommand4 = 131296u;
					BufferCommand5 = 1024u;
					BufferCommand6 = 131523u;
					FragmentLightingTable = new FragmentLightingTableCtr();
				}

				public FragmentShader(EndianBinaryReader er)
				{
					BufferColor = er.ReadVector4();
					FragmentLighting = new FragmentLightingCtr(er);
					FragmentLightingTableOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					TextureCombiners = new TextureCombinerCtr[6];
					for (int i = 0; i < 6; i++)
					{
						TextureCombiners[i] = new TextureCombinerCtr(er);
					}
					AlphaTest = new AlphaTestCtr(er);
					BufferCommand1 = er.ReadUInt32();
					BufferCommand2 = er.ReadUInt32();
					BufferCommand3 = er.ReadUInt32();
					BufferCommand4 = er.ReadUInt32();
					BufferCommand5 = er.ReadUInt32();
					BufferCommand6 = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = FragmentLightingTableOffset;
					FragmentLightingTable = new FragmentLightingTableCtr(er);
					er.BaseStream.Position = position;
				}

				public void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					er.WriteVector4(BufferColor);
					FragmentLighting.Write(er);
					long position = er.BaseStream.Position;
					er.Write(0u);
					for (int i = 0; i < 6; i++)
					{
						TextureCombiners[i].Write(er);
					}
					AlphaTest.Write(er);
					er.Write(BufferCommand1);
					er.Write(BufferCommand2);
					er.Write(BufferCommand3);
					er.Write(BufferCommand4);
					er.Write(BufferCommand5);
					er.Write(BufferCommand6);
					if (FragmentLightingTable != null)
					{
						long position2 = er.BaseStream.Position;
						er.BaseStream.Position = position;
						er.Write((uint)(position2 - position));
						er.BaseStream.Position = position2;
						FragmentLightingTable.Write(er, c);
					}
				}
			}

			private readonly int[] WrapMapper = new int[4] { 2, 3, 0, 1 };

			private readonly int[] TexCombSrcMapper = new int[10] { 33984, 33985, 33986, 33987, 34166, 34167, 34168, 34169, 25104, 25105 };

			public uint Type;

			public string Signature;

			public uint Revision;

			public uint NameOffset;

			public uint Unknown2;

			public uint Unknown3;

			public MaterialFlags Flags;

			public uint TexCoordConfig;

			public uint TranslucencyKind;

			public MaterialColorCtr MaterialColor;

			public RasterizationCtr Rasterization;

			public FragmentOperationCtr FragmentOperation;

			public uint NrActiveTextureCoordiators;

			public TextureCoordinatorCtr[] TextureCoordiators;

			public uint TexMapper0Offset;

			public uint TexMapper1Offset;

			public uint TexMapper2Offset;

			public uint ProcTexMapperOffset;

			public uint ShaderOffset;

			public uint FragmentShaderOffset;

			public uint ShaderProgramDescriptionIndex;

			public uint NrShaderParameters;

			public uint ShaderParametersOffsetArrayOffset;

			public uint LightSetIndex;

			public uint FogIndex;

			public uint ShadingParameterHash;

			public uint ShaderParametersHash;

			public uint TextureCoordinatorsHash;

			public uint TextureSamplersHash;

			public uint TextureMappersHash;

			public uint MaterialColorHash;

			public uint RasterizationHash;

			public uint FragmentLightingHash;

			public uint FragmentLightingTableHash;

			public uint FragmentLightingTableParametersHash;

			public uint TextureCombinersHash;

			public uint AlphaTestHash;

			public uint FragmentOperationHash;

			public uint MaterialId;

			public string Name;

			public TexInfo Tex0;

			public TexInfo Tex1;

			public TexInfo Tex2;

			public TexInfo ProcTex;

			public SHDR Shader;

			public FragmentShader FragShader;

			public MTOB(string Name)
			{
				Type = 134217728u;
				Signature = "MTOB";
				Revision = 100663299u;
				this.Name = Name;
				MaterialColor = new MaterialColorCtr();
				Rasterization = new RasterizationCtr();
				FragmentOperation = new FragmentOperationCtr();
				NrActiveTextureCoordiators = 0u;
				TextureCoordiators = new TextureCoordinatorCtr[3];
				TextureCoordiators[0] = new TextureCoordinatorCtr();
				TextureCoordiators[1] = new TextureCoordinatorCtr();
				TextureCoordiators[2] = new TextureCoordinatorCtr();
				Shader = new SHDR();
				FragShader = new FragmentShader();
			}

			public MTOB(EndianBinaryReader er)
			{
				Type = er.ReadUInt32();
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "MTOB")
				{
					throw new SignatureNotCorrectException(Signature, "MTOB", er.BaseStream.Position);
				}
				Revision = er.ReadUInt32();
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				Unknown2 = er.ReadUInt32();
				Unknown3 = er.ReadUInt32();
				Flags = (MaterialFlags)er.ReadUInt32();
				TexCoordConfig = er.ReadUInt32();
				TranslucencyKind = er.ReadUInt32();
				MaterialColor = new MaterialColorCtr(er);
				Rasterization = new RasterizationCtr(er);
				FragmentOperation = new FragmentOperationCtr(er);
				NrActiveTextureCoordiators = er.ReadUInt32();
				TextureCoordiators = new TextureCoordinatorCtr[3];
				TextureCoordiators[0] = new TextureCoordinatorCtr(er);
				TextureCoordiators[1] = new TextureCoordinatorCtr(er);
				TextureCoordiators[2] = new TextureCoordinatorCtr(er);
				TexMapper0Offset = er.ReadUInt32();
				if (TexMapper0Offset != 0)
				{
					TexMapper0Offset += (uint)((int)er.BaseStream.Position - 4);
				}
				TexMapper1Offset = er.ReadUInt32();
				if (TexMapper1Offset != 0)
				{
					TexMapper1Offset += (uint)((int)er.BaseStream.Position - 4);
				}
				TexMapper2Offset = er.ReadUInt32();
				if (TexMapper2Offset != 0)
				{
					TexMapper2Offset += (uint)((int)er.BaseStream.Position - 4);
				}
				ProcTexMapperOffset = er.ReadUInt32();
				if (ProcTexMapperOffset != 0)
				{
					ProcTexMapperOffset += (uint)((int)er.BaseStream.Position - 4);
				}
				ShaderOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				FragmentShaderOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				ShaderProgramDescriptionIndex = er.ReadUInt32();
				NrShaderParameters = er.ReadUInt32();
				ShaderParametersOffsetArrayOffset = er.ReadUInt32();
				LightSetIndex = er.ReadUInt32();
				FogIndex = er.ReadUInt32();
				ShadingParameterHash = er.ReadUInt32();
				ShaderParametersHash = er.ReadUInt32();
				TextureCoordinatorsHash = er.ReadUInt32();
				TextureSamplersHash = er.ReadUInt32();
				TextureMappersHash = er.ReadUInt32();
				MaterialColorHash = er.ReadUInt32();
				RasterizationHash = er.ReadUInt32();
				FragmentLightingHash = er.ReadUInt32();
				FragmentLightingTableHash = er.ReadUInt32();
				FragmentLightingTableParametersHash = er.ReadUInt32();
				TextureCombinersHash = er.ReadUInt32();
				AlphaTestHash = er.ReadUInt32();
				FragmentOperationHash = er.ReadUInt32();
				MaterialId = er.ReadUInt32();
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				if (TexMapper0Offset != 0)
				{
					er.BaseStream.Position = TexMapper0Offset;
					Tex0 = new TexInfo(er);
				}
				if (TexMapper1Offset != 0)
				{
					er.BaseStream.Position = TexMapper1Offset;
					Tex1 = new TexInfo(er);
				}
				if (TexMapper2Offset != 0)
				{
					er.BaseStream.Position = TexMapper2Offset;
					Tex2 = new TexInfo(er);
				}
				er.BaseStream.Position = ShaderOffset;
				Shader = new SHDR(er);
				er.BaseStream.Position = FragmentShaderOffset;
				FragShader = new FragmentShader(er);
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				er.Write(Type);
				er.Write(Signature, Encoding.ASCII, nullTerminated: false);
				er.Write(Revision);
				c.WriteStringReference(Name, er);
				er.Write(Unknown2);
				er.Write(Unknown3);
				er.Write((uint)Flags);
				er.Write(TexCoordConfig);
				er.Write(TranslucencyKind);
				MaterialColor.Write(er);
				Rasterization.Write(er);
				FragmentOperation.Write(er);
				er.Write(NrActiveTextureCoordiators);
				for (int i = 0; i < 3; i++)
				{
					TextureCoordiators[i].Write(er);
				}
				long position = er.BaseStream.Position;
				er.Write(0u);
				er.Write(0u);
				er.Write(0u);
				er.Write(0u);
				er.Write(0u);
				er.Write(0u);
				er.Write(ShaderProgramDescriptionIndex);
				er.Write(NrShaderParameters);
				er.Write(0u);
				er.Write(LightSetIndex);
				er.Write(FogIndex);
				er.Write(CGFXWriterContext.CalcHash(BitConverter.GetBytes((uint)(Flags | MaterialFlags.ParticleMaterialEnabled))));
				byte[] data = new byte[NrShaderParameters * 4];
				er.Write(CGFXWriterContext.CalcHash(data));
				er.Write(0u);
				List<byte> list = new List<byte>();
				list.AddRange(BitConverter.GetBytes(TexCoordConfig));
				if (Tex0 != null && Tex0.Sampler is TexInfo.StandardTextureSamplerCtr)
				{
					TexInfo.StandardTextureSamplerCtr standardTextureSamplerCtr = Tex0.Sampler as TexInfo.StandardTextureSamplerCtr;
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.BorderColor.X));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.BorderColor.Y));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.BorderColor.Z));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.BorderColor.W));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex0.Unknown12 >> 12) & 0xF]));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex0.Unknown12 >> 8) & 0xF]));
					list.AddRange(BitConverter.GetBytes(0f));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.LodBias));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr.MinFilter));
					list.AddRange(BitConverter.GetBytes(1u));
				}
				if (Tex1 != null && Tex1.Sampler is TexInfo.StandardTextureSamplerCtr)
				{
					TexInfo.StandardTextureSamplerCtr standardTextureSamplerCtr2 = Tex1.Sampler as TexInfo.StandardTextureSamplerCtr;
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.BorderColor.X));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.BorderColor.Y));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.BorderColor.Z));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.BorderColor.W));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex1.Unknown12 >> 12) & 0xF]));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex1.Unknown12 >> 8) & 0xF]));
					list.AddRange(BitConverter.GetBytes(0f));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.LodBias));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr2.MinFilter));
					list.AddRange(BitConverter.GetBytes(1u));
				}
				if (Tex2 != null && Tex2.Sampler is TexInfo.StandardTextureSamplerCtr)
				{
					TexInfo.StandardTextureSamplerCtr standardTextureSamplerCtr3 = Tex2.Sampler as TexInfo.StandardTextureSamplerCtr;
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.BorderColor.X));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.BorderColor.Y));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.BorderColor.Z));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.BorderColor.W));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex2.Unknown12 >> 12) & 0xF]));
					list.AddRange(BitConverter.GetBytes(WrapMapper[(Tex2.Unknown12 >> 8) & 0xF]));
					list.AddRange(BitConverter.GetBytes(0f));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.LodBias));
					list.AddRange(BitConverter.GetBytes(standardTextureSamplerCtr3.MinFilter));
					list.AddRange(BitConverter.GetBytes(1u));
				}
				er.Write(CGFXWriterContext.CalcHash(list.ToArray()));
				er.Write(0u);
				er.Write(MaterialColor.GetHash());
				er.Write(Rasterization.GetHash());
				list = new List<byte>();
				list.AddRange(BitConverter.GetBytes((uint)FragShader.FragmentLighting.Flags));
				list.AddRange(BitConverter.GetBytes(FragShader.FragmentLighting.LayerConfig));
				list.AddRange(BitConverter.GetBytes(FragShader.FragmentLighting.FresnelConfig));
				list.AddRange(BitConverter.GetBytes(FragShader.FragmentLighting.BumpTextureIndex));
				list.AddRange(BitConverter.GetBytes(FragShader.FragmentLighting.BumpMode));
				list.AddRange(BitConverter.GetBytes(FragShader.FragmentLighting.IsBumpRenormalize));
				er.Write(CGFXWriterContext.CalcHash(list.ToArray()));
				er.Write(0u);
				er.Write(FragShader.FragmentLightingTable.GetHash());
				er.Write(0u);
				er.Write(FragShader.AlphaTest.GetHash());
				er.Write(FragmentOperation.GetHash());
				er.Write(MaterialId);
				if (Tex0 != null)
				{
					long position2 = er.BaseStream.Position;
					er.BaseStream.Position = position;
					er.Write((uint)(position2 - position));
					er.BaseStream.Position = position2;
					Tex0.Write(er, c);
				}
				if (Tex1 != null)
				{
					long position3 = er.BaseStream.Position;
					er.BaseStream.Position = position + 4;
					er.Write((uint)(position3 - (position + 4)));
					er.BaseStream.Position = position3;
					Tex1.Write(er, c);
				}
				if (Tex2 != null)
				{
					long position4 = er.BaseStream.Position;
					er.BaseStream.Position = position + 8;
					er.Write((uint)(position4 - (position + 8)));
					er.BaseStream.Position = position4;
					Tex2.Write(er, c);
				}
				if (ProcTex != null)
				{
					long position5 = er.BaseStream.Position;
					er.BaseStream.Position = position + 12;
					er.Write((uint)(position5 - (position + 12)));
					er.BaseStream.Position = position5;
				}
				if (Shader != null)
				{
					long position6 = er.BaseStream.Position;
					er.BaseStream.Position = position + 16;
					er.Write((uint)(position6 - (position + 16)));
					er.BaseStream.Position = position6;
					Shader.Write(er, c);
				}
				if (FragShader != null)
				{
					long position7 = er.BaseStream.Position;
					er.BaseStream.Position = position + 20;
					er.Write((uint)(position7 - (position + 20)));
					er.BaseStream.Position = position7;
					FragShader.Write(er, c);
				}
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public class Mesh
		{
			public uint Type;

			public string Signature;

			public uint Revision;

			public uint NameOffset;

			public uint Unknown2;

			public uint Unknown3;

			public uint ShapeIndex;

			public uint MaterialIndex;

			public uint OwnerModelOffset;

			public bool IsVisible;

			public byte RenderPriority;

			public short MeshNodeVisibilityIndex;

			public uint Unknown8;

			public uint Unknown9;

			public uint Unknown10;

			public uint Unknown11;

			public uint Unknown12;

			public uint Unknown13;

			public uint Unknown14;

			public uint Unknown15;

			public uint Unknown16;

			public uint Unknown17;

			public uint Unknown18;

			public uint Unknown19;

			public uint Unknown20;

			public uint Unknown21;

			public uint Unknown22;

			public uint Unknown23;

			public uint Unknown24;

			public uint Unknown25;

			public uint MeshNodeNameOffset;

			public uint Unknown27;

			public uint Unknown28;

			public uint Unknown29;

			public uint Unknown30;

			public string Name;

			public string MeshNodeName;

			public Mesh()
			{
				Type = 16777216u;
				Signature = "SOBJ";
				Revision = 0u;
				Name = "";
				IsVisible = true;
			}

			public Mesh(EndianBinaryReader er)
			{
				Type = er.ReadUInt32();
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "SOBJ")
				{
					throw new SignatureNotCorrectException(Signature, "SOBJ", er.BaseStream.Position);
				}
				Revision = er.ReadUInt32();
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				Unknown2 = er.ReadUInt32();
				Unknown3 = er.ReadUInt32();
				ShapeIndex = er.ReadUInt32();
				MaterialIndex = er.ReadUInt32();
				OwnerModelOffset = (uint)(er.ReadInt32() + (uint)er.BaseStream.Position);
				IsVisible = er.ReadByte() == 1;
				RenderPriority = er.ReadByte();
				MeshNodeVisibilityIndex = er.ReadInt16();
				Unknown8 = er.ReadUInt32();
				Unknown9 = er.ReadUInt32();
				Unknown10 = er.ReadUInt32();
				Unknown11 = er.ReadUInt32();
				Unknown12 = er.ReadUInt32();
				Unknown13 = er.ReadUInt32();
				Unknown14 = er.ReadUInt32();
				Unknown15 = er.ReadUInt32();
				Unknown16 = er.ReadUInt32();
				Unknown17 = er.ReadUInt32();
				Unknown18 = er.ReadUInt32();
				Unknown19 = er.ReadUInt32();
				Unknown20 = er.ReadUInt32();
				Unknown21 = er.ReadUInt32();
				Unknown22 = er.ReadUInt32();
				Unknown23 = er.ReadUInt32();
				Unknown24 = er.ReadUInt32();
				Unknown25 = er.ReadUInt32();
				MeshNodeNameOffset = er.ReadUInt32();
				if (MeshNodeNameOffset != 0)
				{
					MeshNodeNameOffset += (uint)((int)er.BaseStream.Position - 4);
				}
				Unknown27 = er.ReadUInt32();
				Unknown28 = er.ReadUInt32();
				Unknown29 = er.ReadUInt32();
				Unknown30 = er.ReadUInt32();
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				if (MeshNodeNameOffset != 0)
				{
					er.BaseStream.Position = MeshNodeNameOffset;
					MeshNodeName = er.ReadStringNT(Encoding.ASCII);
				}
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c, long OwnerOffset)
			{
				er.Write(Type);
				er.Write(Signature, Encoding.ASCII, nullTerminated: false);
				er.Write(Revision);
				c.WriteStringReference(Name, er);
				er.Write(Unknown2);
				er.Write(Unknown3);
				er.Write(ShapeIndex);
				er.Write(MaterialIndex);
				er.Write((int)(OwnerOffset - er.BaseStream.Position));
				er.Write((byte)(IsVisible ? 1u : 0u));
				er.Write(RenderPriority);
				er.Write(MeshNodeVisibilityIndex);
				er.Write(Unknown8);
				er.Write(Unknown9);
				er.Write(Unknown10);
				er.Write(Unknown11);
				er.Write(Unknown12);
				er.Write(Unknown13);
				er.Write(Unknown14);
				er.Write(Unknown15);
				er.Write(Unknown16);
				er.Write(Unknown17);
				er.Write(Unknown18);
				er.Write(Unknown19);
				er.Write(Unknown20);
				er.Write(Unknown21);
				er.Write(Unknown22);
				er.Write(Unknown23);
				er.Write(Unknown24);
				er.Write(Unknown25);
				if (MeshNodeName != null)
				{
					c.WriteStringReference(MeshNodeName, er);
				}
				else
				{
					er.Write(0u);
				}
				er.Write(Unknown27);
				er.Write(Unknown28);
				er.Write(Unknown29);
				er.Write(Unknown30);
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public class SeparateDataShape
		{
			[Flags]
			public enum ShapeFlags : uint
			{
				HasBeenSetup = 1u
			}

			public enum DataType : uint
			{
				GL_BYTE = 5120u,
				GL_UNSIGNED_BYTE = 5121u,
				GL_SHORT = 5122u,
				GL_FLOAT = 5126u
			}

			public class PrimitiveSet
			{
				public class Primitive
				{
					public class IndexStreamCtr
					{
						public uint FormatType;

						public byte PrimitiveMode;

						public bool IsVisible;

						public uint FaceDataLength;

						public uint FaceDataOffset;

						public uint BufferObject;

						public uint LocationFlag;

						public uint CommandCache;

						public uint CommandCacheSize;

						public uint LocationAddress;

						public uint MemoryArea;

						public uint BoundingBoxOffset;

						public BoundingVolume BoundingBox;

						public byte[] FaceData;

						public IndexStreamCtr()
						{
							FormatType = 5121u;
							PrimitiveMode = 0;
							IsVisible = true;
						}

						public IndexStreamCtr(EndianBinaryReader er)
						{
							FormatType = er.ReadUInt32();
							PrimitiveMode = er.ReadByte();
							IsVisible = er.ReadByte() == 1;
							er.ReadUInt16();
							FaceDataLength = er.ReadUInt32();
							FaceDataOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
							BufferObject = er.ReadUInt32();
							LocationFlag = er.ReadUInt32();
							CommandCache = er.ReadUInt32();
							CommandCacheSize = er.ReadUInt32();
							LocationAddress = er.ReadUInt32();
							MemoryArea = er.ReadUInt32();
							BoundingBoxOffset = er.ReadUInt32();
							if (BoundingBoxOffset != 0)
							{
								BoundingBoxOffset += (uint)((int)er.BaseStream.Position - 4);
							}
							long position = er.BaseStream.Position;
							er.BaseStream.Position = FaceDataOffset;
							FaceData = er.ReadBytes((int)FaceDataLength);
							if (BoundingBoxOffset != 0)
							{
								er.BaseStream.Position = BoundingBoxOffset;
								BoundingBox = BoundingVolume.FromStream(er);
							}
							er.BaseStream.Position = position;
						}

						public void Write(EndianBinaryWriter er, CGFXWriterContext c)
						{
							er.Write(FormatType);
							er.Write(PrimitiveMode);
							er.Write((byte)(IsVisible ? 1u : 0u));
							er.Write((ushort)0);
							er.Write(FaceDataLength);
							c.WriteDataReference(FaceData, er);
							er.Write(BufferObject);
							er.Write(LocationFlag);
							er.Write(CommandCache);
							er.Write(CommandCacheSize);
							er.Write(LocationAddress);
							er.Write(MemoryArea);
							if (BoundingBox != null)
							{
								er.Write(4u);
								BoundingBox.Write(er);
							}
							else
							{
								er.Write(0u);
							}
						}

						public Vector3[] GetFaceData()
						{
							int num = 0;
							Vector3[] array;
							if (FormatType == 5123)
							{
								int num2 = (int)(FaceDataLength / 2 / 3);
								array = new Vector3[num2];
								for (int i = 0; i < num2; i++)
								{
									array[i] = new Vector3((int)IOUtil.ReadU16LE(FaceData, num), (int)IOUtil.ReadU16LE(FaceData, num + 2), (int)IOUtil.ReadU16LE(FaceData, num + 4));
									num += 6;
								}
							}
							else if (FormatType == 5121)
							{
								int num3 = (int)(FaceDataLength / 3);
								array = new Vector3[num3];
								for (int j = 0; j < num3; j++)
								{
									array[j] = new Vector3((int)FaceData[num], (int)FaceData[num + 1], (int)FaceData[num + 2]);
									num += 3;
								}
							}
							else
							{
								array = new Vector3[0];
							}
							return array;
						}
					}

					public uint NrIndexStreams;

					public uint IndexStreamOffsetsArrayOffset;

					public uint NrBufferObjects;

					public uint BufferObjectArrayOffset;

					public uint Flags;

					public uint CommandAllocator;

					public uint[] IndexStreamOffsets;

					public uint[] BufferObjects;

					public IndexStreamCtr[] IndexStreams;

					public Primitive()
					{
					}

					public Primitive(EndianBinaryReader er)
					{
						NrIndexStreams = er.ReadUInt32();
						IndexStreamOffsetsArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
						NrBufferObjects = er.ReadUInt32();
						BufferObjectArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
						Flags = er.ReadUInt32();
						CommandAllocator = er.ReadUInt32();
						_ = er.BaseStream.Position;
						er.BaseStream.Position = IndexStreamOffsetsArrayOffset;
						IndexStreamOffsets = new uint[NrIndexStreams];
						for (int i = 0; i < NrIndexStreams; i++)
						{
							IndexStreamOffsets[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
						}
						er.BaseStream.Position = BufferObjectArrayOffset;
						BufferObjects = er.ReadUInt32s((int)NrBufferObjects);
						IndexStreams = new IndexStreamCtr[NrIndexStreams];
						for (int j = 0; j < NrIndexStreams; j++)
						{
							er.BaseStream.Position = IndexStreamOffsets[j];
							IndexStreams[j] = new IndexStreamCtr(er);
						}
					}

					public void Write(EndianBinaryWriter er, CGFXWriterContext c)
					{
						er.Write(NrIndexStreams);
						if (NrIndexStreams != 0)
						{
							er.Write(20u);
						}
						else
						{
							er.Write(0u);
						}
						er.Write(NrBufferObjects);
						if (NrIndexStreams != 0 && NrBufferObjects != 0)
						{
							er.Write(12 + NrIndexStreams * 4);
						}
						else if (NrIndexStreams == 0 && NrBufferObjects != 0)
						{
							er.Write(12u);
						}
						else
						{
							er.Write(0u);
						}
						er.Write(Flags);
						er.Write(CommandAllocator);
						long position = er.BaseStream.Position;
						er.Write(new uint[NrIndexStreams], 0, (int)NrIndexStreams);
						er.Write(BufferObjects, 0, (int)NrBufferObjects);
						for (int i = 0; i < NrIndexStreams; i++)
						{
							long position2 = er.BaseStream.Position;
							er.BaseStream.Position = position + 4 * i;
							er.Write((uint)(position2 - (position + 4 * i)));
							er.BaseStream.Position = position2;
							IndexStreams[i].Write(er, c);
						}
					}
				}

				public uint NrRelatedBones;

				public uint RelatedBonesArrayOffset;

				public uint SkinningMode;

				public uint NrPrimitives;

				public uint PrimitiveOffsetsArrayOffset;

				public uint[] RelatedBones;

				public uint[] PrimitiveOffsets;

				public Primitive[] Primitives;

				public PrimitiveSet()
				{
					NrRelatedBones = 0u;
					SkinningMode = 0u;
				}

				public PrimitiveSet(EndianBinaryReader er)
				{
					NrRelatedBones = er.ReadUInt32();
					RelatedBonesArrayOffset = er.ReadUInt32();
					if (RelatedBonesArrayOffset != 0)
					{
						RelatedBonesArrayOffset += (uint)((int)er.BaseStream.Position - 4);
					}
					SkinningMode = er.ReadUInt32();
					NrPrimitives = er.ReadUInt32();
					PrimitiveOffsetsArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					_ = er.BaseStream.Position;
					if (RelatedBonesArrayOffset != 0)
					{
						er.BaseStream.Position = RelatedBonesArrayOffset;
						RelatedBones = er.ReadUInt32s((int)NrRelatedBones);
					}
					er.BaseStream.Position = PrimitiveOffsetsArrayOffset;
					PrimitiveOffsets = new uint[NrPrimitives];
					for (int i = 0; i < NrPrimitives; i++)
					{
						PrimitiveOffsets[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					}
					Primitives = new Primitive[NrPrimitives];
					for (int j = 0; j < NrPrimitives; j++)
					{
						er.BaseStream.Position = PrimitiveOffsets[j];
						Primitives[j] = new Primitive(er);
					}
				}

				public void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					er.Write(NrRelatedBones);
					if (NrRelatedBones != 0)
					{
						er.Write(16u);
					}
					else
					{
						er.Write(0u);
					}
					er.Write(SkinningMode);
					er.Write(NrPrimitives);
					if (NrRelatedBones != 0 && NrPrimitives != 0)
					{
						er.Write(4 + NrRelatedBones * 4);
					}
					else if (NrRelatedBones == 0 && NrPrimitives != 0)
					{
						er.Write(4u);
					}
					else
					{
						er.Write(0u);
					}
					er.Write(RelatedBones, 0, (int)NrRelatedBones);
					long position = er.BaseStream.Position;
					er.Write(new uint[NrPrimitives], 0, (int)NrPrimitives);
					for (int i = 0; i < NrPrimitives; i++)
					{
						long position2 = er.BaseStream.Position;
						er.BaseStream.Position = position + 4 * i;
						er.Write((uint)(position2 - (position + 4 * i)));
						er.BaseStream.Position = position2;
						Primitives[i].Write(er, c);
					}
				}
			}

			public class VertexAttributeCtr
			{
				public enum VertexAttributeUsage : uint
				{
					Position,
					Normal,
					Tangent,
					Color,
					TextureCoordinate0,
					TextureCoordinate1,
					TextureCoordinate2,
					BoneIndex,
					BoneWeight,
					UserAttribute0,
					UserAttribute1,
					UserAttribute2,
					UserAttribute3,
					UserAttribute4,
					UserAttribute5,
					UserAttribute6,
					UserAttribute7,
					UserAttribute8,
					UserAttribute9,
					UserAttribute10,
					UserAttribute11,
					Interleave,
					Quantity
				}

				[Flags]
				public enum VertexAttributeFlags : uint
				{
					VertexParam = 1u,
					Interleave = 2u
				}

				public uint Type;

				public VertexAttributeUsage Usage;

				public VertexAttributeFlags Flags;

				public VertexAttributeCtr()
				{
				}

				public VertexAttributeCtr(EndianBinaryReader er)
				{
					Type = er.ReadUInt32();
					Usage = (VertexAttributeUsage)er.ReadUInt32();
					Flags = (VertexAttributeFlags)er.ReadUInt32();
				}

				public virtual void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					er.Write(Type);
					er.Write((uint)Usage);
					er.Write((uint)Flags);
				}

				public static VertexAttributeCtr FromStream(EndianBinaryReader er)
				{
					uint num = er.ReadUInt32();
					er.BaseStream.Position -= 4L;
					switch (num)
					{
					case 1073741826u:
						return new InterleavedVertexStreamCtr(er);
					case 2147483648u:
						return new VertexParamAttributeCtr(er);
					default:
						return new VertexAttributeCtr(er);
					}
				}

				public virtual void GetVertexData(Polygon Destination, PrimitiveSet PrimitiveSet, CMDL Model)
				{
				}
			}

			public class InterleavedVertexStreamCtr : VertexAttributeCtr
			{
				public class VertexStreamCtr : VertexAttributeCtr
				{
					public uint BufferObject;

					public uint LocationFlag;

					public uint VertexStreamLength;

					public uint VertexStreamOffset;

					public uint LocationAddress;

					public uint MemoryArea;

					public DataType FormatType;

					public uint NrComponents;

					public float Scale;

					public uint Offset;

					public VertexStreamCtr(VertexAttributeUsage Usage, DataType FormatType, int NrComponents, int Offset, float Scale = 1f)
					{
						Type = 1073741825u;
						Flags = (VertexAttributeFlags)0u;
						base.Usage = Usage;
						this.FormatType = FormatType;
						this.NrComponents = (uint)NrComponents;
						this.Scale = Scale;
						this.Offset = (uint)Offset;
					}

					public VertexStreamCtr(EndianBinaryReader er)
						: base(er)
					{
						BufferObject = er.ReadUInt32();
						LocationFlag = er.ReadUInt32();
						VertexStreamLength = er.ReadUInt32();
						VertexStreamOffset = er.ReadUInt32();
						LocationAddress = er.ReadUInt32();
						MemoryArea = er.ReadUInt32();
						FormatType = (DataType)er.ReadUInt32();
						NrComponents = er.ReadUInt32();
						Scale = er.ReadSingle();
						Offset = er.ReadUInt32();
					}

					public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
					{
						base.Write(er, c);
						er.Write(BufferObject);
						er.Write(LocationFlag);
						er.Write(VertexStreamLength);
						er.Write(0u);
						er.Write(LocationAddress);
						er.Write(MemoryArea);
						er.Write((uint)FormatType);
						er.Write(NrComponents);
						er.Write(Scale);
						er.Write(Offset);
					}
				}

				public uint BufferObject;

				public uint LocationFlag;

				public uint VertexStreamLength;

				public uint VertexStreamOffset;

				public uint LocationAddress;

				public uint MemoryArea;

				public uint VertexDataEntrySize;

				public uint NrVertexStreams;

				public uint VertexStreamsOffsetArrayOffset;

				public uint[] VertexStreamsOffsetArray;

				public byte[] VertexStream;

				public VertexStreamCtr[] VertexStreams;

				public InterleavedVertexStreamCtr()
				{
					Type = 1073741826u;
					Usage = VertexAttributeUsage.Interleave;
					Flags = VertexAttributeFlags.Interleave;
				}

				public InterleavedVertexStreamCtr(EndianBinaryReader er)
					: base(er)
				{
					BufferObject = er.ReadUInt32();
					LocationFlag = er.ReadUInt32();
					VertexStreamLength = er.ReadUInt32();
					VertexStreamOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					LocationAddress = er.ReadUInt32();
					MemoryArea = er.ReadUInt32();
					VertexDataEntrySize = er.ReadUInt32();
					NrVertexStreams = er.ReadUInt32();
					VertexStreamsOffsetArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					_ = er.BaseStream.Position;
					er.BaseStream.Position = VertexStreamsOffsetArrayOffset;
					VertexStreamsOffsetArray = new uint[NrVertexStreams];
					for (int i = 0; i < NrVertexStreams; i++)
					{
						VertexStreamsOffsetArray[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					}
					er.BaseStream.Position = VertexStreamOffset;
					VertexStream = er.ReadBytes((int)VertexStreamLength);
					VertexStreams = new VertexStreamCtr[NrVertexStreams];
					for (int j = 0; j < NrVertexStreams; j++)
					{
						er.BaseStream.Position = VertexStreamsOffsetArray[j];
						VertexStreams[j] = new VertexStreamCtr(er);
					}
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					er.Write(BufferObject);
					er.Write(LocationFlag);
					er.Write(VertexStreamLength);
					c.WriteDataReference(VertexStream, er);
					er.Write(LocationAddress);
					er.Write(MemoryArea);
					er.Write(VertexDataEntrySize);
					er.Write(NrVertexStreams);
					if (NrVertexStreams != 0)
					{
						er.Write(4u);
					}
					else
					{
						er.Write(0u);
					}
					long position = er.BaseStream.Position;
					er.Write(new uint[NrVertexStreams], 0, (int)NrVertexStreams);
					for (int i = 0; i < NrVertexStreams; i++)
					{
						long position2 = er.BaseStream.Position;
						er.BaseStream.Position = position + 4 * i;
						er.Write((uint)(position2 - (position + 4 * i)));
						er.BaseStream.Position = position2;
						VertexStreams[i].Write(er, c);
					}
				}

				public override void GetVertexData(Polygon Destination, PrimitiveSet PrimitiveSet, CMDL Model)
				{
					int num = (int)(VertexStreamLength / VertexDataEntrySize);
					int num2 = 0;
					byte[] vertexStream = VertexStream;
					VertexStreamCtr[] vertexStreams = VertexStreams;
					for (int i = 0; i < vertexStreams.Length; i++)
					{
						switch (vertexStreams[i].Usage)
						{
						case VertexAttributeUsage.Position:
							Destination.Vertex = new Vector3[num];
							break;
						case VertexAttributeUsage.Normal:
							Destination.Normals = new Vector3[num];
							break;
						case VertexAttributeUsage.Color:
							Destination.Colors = new Color[num];
							break;
						case VertexAttributeUsage.TextureCoordinate0:
							Destination.TexCoords = new Vector2[num];
							break;
						case VertexAttributeUsage.TextureCoordinate1:
							Destination.TexCoords2 = new Vector2[num];
							break;
						case VertexAttributeUsage.TextureCoordinate2:
							Destination.TexCoords3 = new Vector2[num];
							break;
						}
					}
					for (int j = 0; j < num; j++)
					{
						byte[] array = new byte[0];
						vertexStreams = VertexStreams;
						foreach (VertexStreamCtr vertexStreamCtr in vertexStreams)
						{
							float[] array2 = new float[vertexStreamCtr.NrComponents];
							int num3 = 0;
							for (int k = 0; k < vertexStreamCtr.NrComponents; k++)
							{
								switch (vertexStreamCtr.FormatType)
								{
								case DataType.GL_BYTE:
									array2[k] = (float)(sbyte)vertexStream[num2 + (int)vertexStreamCtr.Offset + num3] * vertexStreamCtr.Scale;
									num3++;
									break;
								case DataType.GL_UNSIGNED_BYTE:
									array2[k] = (float)(int)vertexStream[num2 + (int)vertexStreamCtr.Offset + num3] * vertexStreamCtr.Scale;
									num3++;
									break;
								case DataType.GL_SHORT:
									array2[k] = (float)IOUtil.ReadS16LE(vertexStream, num2 + (int)vertexStreamCtr.Offset + num3) * vertexStreamCtr.Scale;
									num3 += 2;
									break;
								case DataType.GL_FLOAT:
									array2[k] = BitConverter.ToSingle(vertexStream, num2 + (int)vertexStreamCtr.Offset + num3);
									num3 += 4;
									break;
								}
							}
							switch (vertexStreamCtr.Usage)
							{
							case VertexAttributeUsage.Position:
								Destination.Vertex[j] = new Vector3(array2[0], array2[1], array2[2]);
								if (PrimitiveSet.RelatedBones != null && PrimitiveSet.RelatedBones.Length == 1)
								{
									Destination.Vertex[j] = Destination.Vertex[j] * Model.Skeleton.GetMatrix((int)PrimitiveSet.RelatedBones[0]);
								}
								break;
							case VertexAttributeUsage.Normal:
								Destination.Normals[j] = new Vector3(array2[0], array2[1], array2[2]);
								break;
							case VertexAttributeUsage.Tangent:
								new Vector3(array2[0], array2[1], array2[2]);
								break;
							case VertexAttributeUsage.Color:
								if (array2[0] < 0f)
								{
									array2[0] = 0f;
								}
								if (array2[0] > 1f)
								{
									array2[0] = 1f;
								}
								if (array2[1] < 0f)
								{
									array2[1] = 0f;
								}
								if (array2[1] > 1f)
								{
									array2[1] = 1f;
								}
								if (array2[2] < 0f)
								{
									array2[2] = 0f;
								}
								if (array2[2] > 1f)
								{
									array2[2] = 1f;
								}
								if (array2.Length > 3 && array2[3] < 0f)
								{
									array2[3] = 0f;
								}
								if (array2.Length > 3 && array2[3] > 1f)
								{
									array2[3] = 1f;
								}
								if (vertexStreamCtr.FormatType == DataType.GL_BYTE || vertexStreamCtr.FormatType == DataType.GL_UNSIGNED_BYTE)
								{
									if (array2.Length > 3)
									{
										Destination.Colors[j] = Color.FromArgb((int)(array2[3] * 255f), (int)(array2[0] * 255f), (int)(array2[1] * 255f), (int)(array2[2] * 255f));
									}
									else
									{
										Destination.Colors[j] = Color.FromArgb(255, (int)(array2[0] * 255f), (int)(array2[1] * 255f), (int)(array2[2] * 255f));
									}
								}
								else
								{
									Destination.Colors[j] = Color.White;
								}
								break;
							case VertexAttributeUsage.TextureCoordinate0:
								Destination.TexCoords[j] = new Vector2(array2[0], array2[1]);
								break;
							case VertexAttributeUsage.TextureCoordinate1:
								Destination.TexCoords2[j] = new Vector2(array2[0], array2[1]);
								break;
							case VertexAttributeUsage.TextureCoordinate2:
								Destination.TexCoords3[j] = new Vector2(array2[0], array2[1]);
								break;
							case VertexAttributeUsage.BoneIndex:
							{
								if (vertexStreamCtr.NrComponents == 1)
								{
									byte b = vertexStream[num2 + vertexStreamCtr.Offset];
									Destination.Vertex[j] = Destination.Vertex[j] * Model.Skeleton.GetMatrix((int)PrimitiveSet.RelatedBones[b]);
									break;
								}
								array = new byte[vertexStreamCtr.NrComponents];
								for (int l = 0; l < vertexStreamCtr.NrComponents; l++)
								{
									array[l] = vertexStream[num2 + vertexStreamCtr.Offset + l];
								}
								break;
							}
							case VertexAttributeUsage.BoneWeight:
								_ = array.LongLength;
								break;
							}
						}
						num2 += (int)VertexDataEntrySize;
					}
				}
			}

			public class VertexParamAttributeCtr : VertexAttributeCtr
			{
				public DataType FormatType;

				public uint NrComponents;

				public float Scale;

				public uint NrAttributes;

				public uint AttributeArrayOffset;

				public float[] Attributes;

				public VertexParamAttributeCtr(VertexAttributeUsage Usage, params float[] Attributes)
				{
					Type = 2147483648u;
					Flags = VertexAttributeFlags.VertexParam;
					base.Usage = Usage;
					FormatType = DataType.GL_FLOAT;
					Scale = 1f;
					NrAttributes = (uint)Attributes.Length;
					this.Attributes = Attributes;
				}

				public VertexParamAttributeCtr(EndianBinaryReader er)
					: base(er)
				{
					FormatType = (DataType)er.ReadUInt32();
					NrComponents = er.ReadUInt32();
					Scale = er.ReadSingle();
					NrAttributes = er.ReadUInt32();
					AttributeArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = AttributeArrayOffset;
					Attributes = er.ReadSingles((int)NrAttributes);
					er.BaseStream.Position = position;
				}

				public override void Write(EndianBinaryWriter er, CGFXWriterContext c)
				{
					base.Write(er, c);
					er.Write((uint)FormatType);
					er.Write(NrComponents);
					er.Write(Scale);
					er.Write(NrAttributes);
					if (NrAttributes != 0)
					{
						er.Write(4u);
					}
					else
					{
						er.Write(0u);
					}
					er.Write(Attributes, 0, (int)NrAttributes);
				}

				public override void GetVertexData(Polygon Destination, PrimitiveSet PrimitiveSet, CMDL Model)
				{
					int num = Destination.Vertex.Length;
					switch (Usage)
					{
					case VertexAttributeUsage.Normal:
					{
						Destination.Normals = new Vector3[num];
						for (int l = 0; l < num; l++)
						{
							Destination.Normals[l] = new Vector3(Attributes[0], Attributes[1], Attributes[2]);
						}
						break;
					}
					case VertexAttributeUsage.Color:
					{
						Destination.Colors = new Color[num];
						for (int n = 0; n < num; n++)
						{
							if (NrAttributes > 3)
							{
								Destination.Colors[n] = Color.FromArgb((int)(Attributes[3] * 255f), (int)(Attributes[0] * 255f), (int)(Attributes[1] * 255f), (int)(Attributes[2] * 255f));
							}
							else
							{
								Destination.Colors[n] = Color.FromArgb(255, (int)(Attributes[0] * 255f), (int)(Attributes[1] * 255f), (int)(Attributes[2] * 255f));
							}
						}
						break;
					}
					case VertexAttributeUsage.TextureCoordinate0:
					{
						Destination.TexCoords = new Vector2[num];
						for (int j = 0; j < num; j++)
						{
							Destination.TexCoords[j] = new Vector2(Attributes[0], Attributes[1]);
						}
						break;
					}
					case VertexAttributeUsage.TextureCoordinate1:
					{
						Destination.TexCoords2 = new Vector2[num];
						for (int m = 0; m < num; m++)
						{
							Destination.TexCoords2[m] = new Vector2(Attributes[0], Attributes[1]);
						}
						break;
					}
					case VertexAttributeUsage.TextureCoordinate2:
					{
						Destination.TexCoords3 = new Vector2[num];
						for (int k = 0; k < num; k++)
						{
							Destination.TexCoords3[k] = new Vector2(Attributes[0], Attributes[1]);
						}
						break;
					}
					case VertexAttributeUsage.BoneIndex:
					{
						Matrix34 matrix = Model.Skeleton.GetMatrix((int)Attributes[0]);
						for (int i = 0; i < num; i++)
						{
							Destination.Vertex[i] *= matrix;
						}
						break;
					}
					case VertexAttributeUsage.Tangent:
					case VertexAttributeUsage.BoneWeight:
						break;
					}
				}
			}

			public class BlendShapeCtr
			{
				public uint Unknown1;

				public uint Unknown2;

				public uint Unknown3;

				public uint Unknown4;

				public uint Unknown5;

				public BlendShapeCtr(EndianBinaryReader er)
				{
					Unknown1 = er.ReadUInt32();
					Unknown2 = er.ReadUInt32();
					Unknown3 = er.ReadUInt32();
					Unknown4 = er.ReadUInt32();
					Unknown5 = er.ReadUInt32();
				}

				public void Write(EndianBinaryWriter er)
				{
					er.Write(Unknown1);
					er.Write(Unknown2);
					er.Write(Unknown3);
					er.Write(Unknown4);
					er.Write(Unknown5);
				}
			}

			public uint Type;

			public string Signature;

			public uint Revision;

			public uint NameOffset;

			public uint Unknown2;

			public uint Unknown3;

			public ShapeFlags Flags;

			public uint OrientedBoundingBoxOffset;

			public Vector3 PositionOffset;

			public uint NrPrimitiveSets;

			public uint PrimitiveSetOffsetsArrayOffset;

			public uint BaseAddress;

			public uint NrVertexAttributes;

			public uint VertexAttributeOffsetsArrayOffset;

			public uint BlendShapeOffset;

			public uint[] PrimitiveSetOffsets;

			public uint[] VertexAttributeOffsets;

			public string Name;

			public BoundingVolume BoundingBox;

			public PrimitiveSet[] PrimitiveSets;

			public VertexAttributeCtr[] VertexAttributes;

			public BlendShapeCtr BlendShape;

			public SeparateDataShape()
			{
				Type = 268435457u;
				Signature = "SOBJ";
				Revision = 0u;
				Name = "";
				BoundingBox = new OrientedBoundingBox();
				PositionOffset = new Vector3(0f, 0f, 0f);
			}

			public SeparateDataShape(EndianBinaryReader er)
			{
				Type = er.ReadUInt32();
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "SOBJ")
				{
					throw new SignatureNotCorrectException(Signature, "SOBJ", er.BaseStream.Position);
				}
				Revision = er.ReadUInt32();
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				Unknown2 = er.ReadUInt32();
				Unknown3 = er.ReadUInt32();
				Flags = (ShapeFlags)er.ReadUInt32();
				OrientedBoundingBoxOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				PositionOffset = er.ReadVector3();
				NrPrimitiveSets = er.ReadUInt32();
				PrimitiveSetOffsetsArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				BaseAddress = er.ReadUInt32();
				NrVertexAttributes = er.ReadUInt32();
				VertexAttributeOffsetsArrayOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				BlendShapeOffset = er.ReadUInt32();
				if (BlendShapeOffset != 0)
				{
					BlendShapeOffset += (uint)((int)er.BaseStream.Position - 4);
				}
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				er.BaseStream.Position = OrientedBoundingBoxOffset;
				BoundingBox = BoundingVolume.FromStream(er);
				er.BaseStream.Position = PrimitiveSetOffsetsArrayOffset;
				PrimitiveSetOffsets = new uint[NrPrimitiveSets];
				for (int i = 0; i < NrPrimitiveSets; i++)
				{
					PrimitiveSetOffsets[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				}
				er.BaseStream.Position = VertexAttributeOffsetsArrayOffset;
				VertexAttributeOffsets = new uint[NrVertexAttributes];
				for (int j = 0; j < NrVertexAttributes; j++)
				{
					VertexAttributeOffsets[j] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				}
				PrimitiveSets = new PrimitiveSet[NrPrimitiveSets];
				for (int k = 0; k < NrPrimitiveSets; k++)
				{
					er.BaseStream.Position = PrimitiveSetOffsets[k];
					PrimitiveSets[k] = new PrimitiveSet(er);
				}
				VertexAttributes = new VertexAttributeCtr[NrVertexAttributes];
				if (NrVertexAttributes != 0)
				{
					for (int l = 0; l < NrVertexAttributes; l++)
					{
						er.BaseStream.Position = VertexAttributeOffsets[l];
						VertexAttributes[l] = VertexAttributeCtr.FromStream(er);
					}
				}
				if (BlendShapeOffset != 0)
				{
					er.BaseStream.Position = BlendShapeOffset;
					BlendShape = new BlendShapeCtr(er);
				}
				er.BaseStream.Position = position;
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				er.Write(Type);
				er.Write(Signature, Encoding.ASCII, nullTerminated: false);
				er.Write(Revision);
				c.WriteStringReference(Name, er);
				er.Write(Unknown2);
				er.Write(Unknown3);
				er.Write((uint)Flags);
				long position = er.BaseStream.Position;
				er.Write(0u);
				er.WriteVector3(PositionOffset);
				er.Write(NrPrimitiveSets);
				long position2 = er.BaseStream.Position;
				er.Write(0u);
				er.Write(BaseAddress);
				er.Write(NrVertexAttributes);
				long position3 = er.BaseStream.Position;
				er.Write(0u);
				long position4 = er.BaseStream.Position;
				er.Write(0u);
				long position5 = er.BaseStream.Position;
				er.BaseStream.Position = position2;
				er.Write((uint)(position5 - position2));
				er.BaseStream.Position = position5;
				er.Write(new uint[NrPrimitiveSets], 0, (int)NrPrimitiveSets);
				long position6 = er.BaseStream.Position;
				er.BaseStream.Position = position3;
				er.Write((uint)(position6 - position3));
				er.BaseStream.Position = position6;
				er.Write(new uint[NrVertexAttributes], 0, (int)NrVertexAttributes);
				long position7 = er.BaseStream.Position;
				er.BaseStream.Position = position;
				er.Write((uint)(position7 - position));
				er.BaseStream.Position = position7;
				BoundingBox.Write(er);
				for (int i = 0; i < NrPrimitiveSets; i++)
				{
					position7 = er.BaseStream.Position;
					er.BaseStream.Position = position5 + 4 * i;
					er.Write((uint)(position7 - (position5 + 4 * i)));
					er.BaseStream.Position = position7;
					PrimitiveSets[i].Write(er, c);
				}
				for (int j = 0; j < NrVertexAttributes; j++)
				{
					position7 = er.BaseStream.Position;
					er.BaseStream.Position = position6 + 4 * j;
					er.Write((uint)(position7 - (position6 + 4 * j)));
					er.BaseStream.Position = position7;
					VertexAttributes[j].Write(er, c);
				}
				if (BlendShape != null)
				{
					position7 = er.BaseStream.Position;
					er.BaseStream.Position = position4;
					er.Write((uint)(position7 - position4));
					er.BaseStream.Position = position7;
					BlendShape.Write(er);
				}
			}

			public Polygon GetVertexData(CMDL Model)
			{
				Polygon polygon = new Polygon();
				VertexAttributeCtr[] vertexAttributes = VertexAttributes;
				for (int i = 0; i < vertexAttributes.Length; i++)
				{
					vertexAttributes[i].GetVertexData(polygon, PrimitiveSets[0], Model);
				}
				return polygon;
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public class SkeletonCtr
		{
			public enum SkeletonScalingRule : uint
			{
				Standard,
				Maya,
				Softimage
			}

			[Flags]
			public enum SkeletonFlags : uint
			{
				IsModelCoordinate = 1u,
				IsTranslateAnimationEnabled = 2u
			}

			public class Bone
			{
				[Flags]
				public enum BoneFlags : uint
				{
					IsIdentity = 1u,
					IsTranslateZero = 2u,
					IsRotateZero = 4u,
					IsScaleOne = 8u,
					IsUniformScale = 0x10u,
					IsSegmentScaleCompensate = 0x20u,
					IsNeedRendering = 0x40u,
					IsLocalMatrixCalculate = 0x80u,
					IsWorldMatrixCalculate = 0x100u,
					HasSkinningMatrix = 0x200u
				}

				public enum BBMode : uint
				{
					Off,
					World,
					WorldViewpoint,
					Screen,
					ScreenViewpoint,
					YAxial,
					YAxialViewpoint
				}

				public uint NameOffset;

				public BoneFlags Flags;

				public uint JointID;

				public int ParentID;

				public uint ParentOffset;

				public uint ChildOffset;

				public uint PreviousSiblingOffset;

				public uint NextSiblingOffset;

				public Vector3 Scale;

				public Vector3 Rotation;

				public Vector3 Translation;

				public float[] LocalMatrix;

				public float[] WorldMatrix;

				public float[] InverseBaseMatrix;

				public BBMode BillboardMode;

				public uint Unknown6;

				public uint Unknown7;

				public string Name;

				public Bone(EndianBinaryReader er)
				{
					NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
					Flags = (BoneFlags)er.ReadUInt32();
					JointID = er.ReadUInt32();
					ParentID = er.ReadInt32();
					if (ParentID == -1)
					{
						ParentOffset = er.ReadUInt32();
					}
					else
					{
						ParentOffset = (uint)(er.BaseStream.Position + er.ReadInt32());
					}
					ChildOffset = er.ReadUInt32();
					if (ChildOffset != 0)
					{
						ChildOffset += (uint)(int)(er.BaseStream.Position - 4);
					}
					PreviousSiblingOffset = er.ReadUInt32();
					if (PreviousSiblingOffset != 0)
					{
						PreviousSiblingOffset += (uint)(int)(er.BaseStream.Position - 4);
					}
					NextSiblingOffset = er.ReadUInt32();
					if (NextSiblingOffset != 0)
					{
						NextSiblingOffset += (uint)(int)(er.BaseStream.Position - 4);
					}
					Scale = new Vector3(er.ReadSingle(), er.ReadSingle(), er.ReadSingle());
					Rotation = new Vector3(er.ReadSingle(), er.ReadSingle(), er.ReadSingle());
					Translation = new Vector3(er.ReadSingle(), er.ReadSingle(), er.ReadSingle());
					LocalMatrix = er.ReadSingles(12);
					WorldMatrix = er.ReadSingles(12);
					InverseBaseMatrix = er.ReadSingles(12);
					BillboardMode = (BBMode)er.ReadUInt32();
					Unknown6 = er.ReadUInt32();
					Unknown7 = er.ReadUInt32();
					long position = er.BaseStream.Position;
					er.BaseStream.Position = NameOffset;
					Name = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}

				public Matrix34 GetMatrix()
				{
					Matrix34 identity = Matrix34.Identity;
					float num = (float)Math.Sin(Rotation.X);
					float num2 = (float)Math.Cos(Rotation.X);
					float num3 = (float)Math.Sin(Rotation.Y);
					float num4 = (float)Math.Cos(Rotation.Y);
					float num5 = (float)Math.Sin(Rotation.Z);
					float num6 = (float)Math.Cos(Rotation.Z);
					identity[2, 0] = 0f - num3;
					identity[0, 0] = num6 * num4;
					identity[1, 0] = num5 * num4;
					identity[2, 1] = num4 * num;
					identity[2, 2] = num4 * num2;
					identity[0, 1] = num * num6 * num3 - num2 * num5;
					identity[1, 2] = num2 * num5 * num3 - num * num6;
					identity[0, 2] = num2 * num6 * num3 + num * num5;
					identity[1, 1] = num * num5 * num3 + num2 * num6;
					identity.Row0 *= new Vector4(Scale, 1f);
					identity.Row1 *= new Vector4(Scale, 1f);
					identity.Row2 *= new Vector4(Scale, 1f);
					identity[0, 3] = Translation.X;
					identity[1, 3] = Translation.Y;
					identity[2, 3] = Translation.Z;
					return identity;
				}

				public override string ToString()
				{
					return Name;
				}
			}

			public uint Type;

			public string Signature;

			public uint Revision;

			public uint NameOffset;

			public uint Unknown2;

			public uint Unknown3;

			public uint NrBones;

			public uint BoneDictionaryOffset;

			public uint RootBoneOffset;

			public SkeletonScalingRule ScalingRule;

			public SkeletonFlags Flags;

			public string Name;

			public DICT BoneDictionary;

			public Bone[] Bones;

			public SkeletonCtr(EndianBinaryReader er)
			{
				Type = er.ReadUInt32();
				Signature = er.ReadString(Encoding.ASCII, 4);
				if (Signature != "SOBJ")
				{
					throw new SignatureNotCorrectException(Signature, "SOBJ", er.BaseStream.Position);
				}
				Revision = er.ReadUInt32();
				NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				Unknown2 = er.ReadUInt32();
				Unknown3 = er.ReadUInt32();
				NrBones = er.ReadUInt32();
				BoneDictionaryOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				RootBoneOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
				ScalingRule = (SkeletonScalingRule)er.ReadUInt32();
				Flags = (SkeletonFlags)er.ReadUInt32();
				long position = er.BaseStream.Position;
				er.BaseStream.Position = NameOffset;
				Name = er.ReadStringNT(Encoding.ASCII);
				er.BaseStream.Position = BoneDictionaryOffset;
				BoneDictionary = new DICT(er);
				Bones = new Bone[NrBones];
				for (int i = 0; i < NrBones; i++)
				{
					er.BaseStream.Position = BoneDictionary[i].DataOffset;
					Bones[i] = new Bone(er);
				}
				er.BaseStream.Position = position;
			}

			public Matrix34 GetMatrix(int JointID)
			{
				int num = -1;
				for (int i = 0; i < NrBones; i++)
				{
					if (Bones[i].JointID == JointID)
					{
						num = i;
						break;
					}
				}
				if (num == -1)
				{
					return Matrix34.Identity;
				}
				Matrix34 matrix = Bones[num].GetMatrix();
				Matrix34 matrix2 = GetMatrix(Bones[num].ParentID);
				_ = Bones[num].Flags & Bone.BoneFlags.HasSkinningMatrix;
				return matrix * matrix2;
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public uint Type;

		public string Signature;

		public uint Revision;

		public uint NameOffset;

		public uint Unknown2;

		public uint Unknown3;

		public uint Flags;

		public bool IsBranchVisible;

		public uint NrChildren;

		public uint Unknown7;

		public uint NrAnimationGroupDescriptions;

		public uint AnimationGroupDescriptionsDictOffset;

		public Vector3 Scale;

		public Vector3 Rotation;

		public Vector3 Translation;

		public float[] LocalMatrix;

		public float[] WorldMatrix;

		public uint NrMeshes;

		public uint MeshOffsetsOffset;

		public uint NrMaterials;

		public uint MaterialsDictOffset;

		public uint NrShapes;

		public uint ShapeOffsetsOffset;

		public uint NrMeshNodes;

		public uint MeshNodeVisibilitiesDictOffset;

		public uint Unknown23;

		public uint Unknown24;

		public uint Unknown25;

		public uint SkeletonInfoSOBJOffset;

		public uint[] MeshOffsets;

		public uint[] ShapeOffsets;

		public string Name;

		public DICT AnimationInfoDict;

		public DICT MaterialsDict;

		public DICT MeshNodeVisibilitiesDict;

		public GraphicsAnimationGroup[] AnimationGroupDescriptions;

		public Mesh[] Meshes;

		public SeparateDataShape[] Shapes;

		public SkeletonCtr Skeleton;

		public MeshNodeVisibilityCtr[] MeshNodeVisibilities;

		public MTOB[] Materials;

		public CMDL(string Name)
		{
			Type = 1073741842u;
			Signature = "CMDL";
			Revision = 150994944u;
			this.Name = Name;
			Flags = 1u;
			IsBranchVisible = true;
			Scale = new Vector3(1f, 1f, 1f);
			Rotation = new Vector3(0f, 0f, 0f);
			Translation = new Vector3(0f, 0f, 0f);
			LocalMatrix = new float[12]
			{
				1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f,
				1f, 0f
			};
			WorldMatrix = new float[12]
			{
				1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f,
				1f, 0f
			};
			Unknown23 = 1u;
		}

		public CMDL(EndianBinaryReader er)
		{
			Type = er.ReadUInt32();
			Signature = er.ReadString(Encoding.ASCII, 4);
			if (Signature != "CMDL")
			{
				throw new SignatureNotCorrectException(Signature, "CMDL", er.BaseStream.Position);
			}
			Revision = er.ReadUInt32();
			NameOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			Unknown2 = er.ReadUInt32();
			Unknown3 = er.ReadUInt32();
			Flags = er.ReadUInt32();
			IsBranchVisible = er.ReadUInt32() == 1;
			NrChildren = er.ReadUInt32();
			Unknown7 = er.ReadUInt32();
			NrAnimationGroupDescriptions = er.ReadUInt32();
			AnimationGroupDescriptionsDictOffset = er.ReadUInt32();
			if (AnimationGroupDescriptionsDictOffset != 0)
			{
				AnimationGroupDescriptionsDictOffset += (uint)((int)er.BaseStream.Position - 4);
			}
			Scale = er.ReadVector3();
			Rotation = er.ReadVector3();
			Translation = er.ReadVector3();
			LocalMatrix = er.ReadSingles(12);
			WorldMatrix = er.ReadSingles(12);
			NrMeshes = er.ReadUInt32();
			MeshOffsetsOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			NrMaterials = er.ReadUInt32();
			MaterialsDictOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			NrShapes = er.ReadUInt32();
			ShapeOffsetsOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			NrMeshNodes = er.ReadUInt32();
			MeshNodeVisibilitiesDictOffset = er.ReadUInt32();
			if (MeshNodeVisibilitiesDictOffset != 0)
			{
				MeshNodeVisibilitiesDictOffset += (uint)((int)er.BaseStream.Position - 4);
			}
			Unknown23 = er.ReadUInt32();
			Unknown24 = er.ReadUInt32();
			Unknown25 = er.ReadUInt32();
			if ((Type & 0x80u) != 0)
			{
				SkeletonInfoSOBJOffset = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			}
			long position = er.BaseStream.Position;
			er.BaseStream.Position = NameOffset;
			Name = er.ReadStringNT(Encoding.ASCII);
			if (AnimationGroupDescriptionsDictOffset != 0)
			{
				er.BaseStream.Position = AnimationGroupDescriptionsDictOffset;
				AnimationInfoDict = new DICT(er);
			}
			er.BaseStream.Position = MeshOffsetsOffset;
			MeshOffsets = new uint[NrMeshes];
			for (int i = 0; i < NrMeshes; i++)
			{
				MeshOffsets[i] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			}
			er.BaseStream.Position = MaterialsDictOffset;
			MaterialsDict = new DICT(er);
			Materials = new MTOB[NrMaterials];
			for (int j = 0; j < NrMaterials; j++)
			{
				er.BaseStream.Position = MaterialsDict[j].DataOffset;
				Materials[j] = new MTOB(er);
			}
			er.BaseStream.Position = ShapeOffsetsOffset;
			ShapeOffsets = new uint[NrShapes];
			for (int k = 0; k < NrShapes; k++)
			{
				ShapeOffsets[k] = (uint)(int)er.BaseStream.Position + er.ReadUInt32();
			}
			if (MeshNodeVisibilitiesDictOffset != 0)
			{
				er.BaseStream.Position = MeshNodeVisibilitiesDictOffset;
				MeshNodeVisibilitiesDict = new DICT(er);
			}
			AnimationGroupDescriptions = new GraphicsAnimationGroup[NrAnimationGroupDescriptions];
			for (int l = 0; l < NrAnimationGroupDescriptions; l++)
			{
				er.BaseStream.Position = AnimationInfoDict[l].DataOffset;
				AnimationGroupDescriptions[l] = new GraphicsAnimationGroup(er);
			}
			Meshes = new Mesh[NrMeshes];
			for (int m = 0; m < NrMeshes; m++)
			{
				er.BaseStream.Position = MeshOffsets[m];
				Meshes[m] = new Mesh(er);
			}
			Shapes = new SeparateDataShape[NrShapes];
			for (int n = 0; n < NrShapes; n++)
			{
				er.BaseStream.Position = ShapeOffsets[n];
				Shapes[n] = new SeparateDataShape(er);
			}
			MeshNodeVisibilities = new MeshNodeVisibilityCtr[NrMeshNodes];
			for (int num = 0; num < NrMeshNodes; num++)
			{
				er.BaseStream.Position = MeshNodeVisibilitiesDict[num].DataOffset;
				MeshNodeVisibilities[num] = new MeshNodeVisibilityCtr(er);
			}
			if ((Type & 0x80u) != 0)
			{
				er.BaseStream.Position = SkeletonInfoSOBJOffset;
				Skeleton = new SkeletonCtr(er);
			}
			er.BaseStream.Position = position;
		}

		public void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			long position = er.BaseStream.Position;
			er.Write(Type);
			er.Write(Signature, Encoding.ASCII, nullTerminated: false);
			er.Write(Revision);
			c.WriteStringReference(Name, er);
			er.Write(Unknown2);
			er.Write(Unknown3);
			er.Write(Flags);
			er.Write(IsBranchVisible ? 1u : 0u);
			er.Write(NrChildren);
			er.Write(Unknown7);
			er.Write(NrAnimationGroupDescriptions);
			long position2 = er.BaseStream.Position;
			er.Write(0u);
			er.WriteVector3(Scale);
			er.WriteVector3(Rotation);
			er.WriteVector3(Translation);
			er.Write(LocalMatrix, 0, 12);
			er.Write(WorldMatrix, 0, 12);
			er.Write(NrMeshes);
			long position3 = er.BaseStream.Position;
			er.Write(0u);
			er.Write(NrMaterials);
			long position4 = er.BaseStream.Position;
			er.Write(0u);
			er.Write(NrShapes);
			long position5 = er.BaseStream.Position;
			er.Write(0u);
			er.Write(NrMeshNodes);
			long position6 = er.BaseStream.Position;
			er.Write(0u);
			er.Write(Unknown23);
			er.Write(Unknown24);
			er.Write(Unknown25);
			_ = er.BaseStream.Position;
			if (Skeleton != null)
			{
				er.Write(0u);
			}
			while (er.BaseStream.Position % 8 != 0L)
			{
				er.Write((byte)0);
			}
			long position7 = er.BaseStream.Position;
			er.BaseStream.Position = position3;
			er.Write((uint)(position7 - position3));
			er.BaseStream.Position = position7;
			er.Write(new uint[NrMeshes], 0, (int)NrMeshes);
			long position8 = er.BaseStream.Position;
			er.BaseStream.Position = position5;
			er.Write((uint)(position8 - position5));
			er.BaseStream.Position = position8;
			er.Write(new uint[NrShapes], 0, (int)NrShapes);
			long position9 = er.BaseStream.Position;
			if (NrAnimationGroupDescriptions != 0 && AnimationInfoDict != null)
			{
				er.BaseStream.Position = position2;
				er.Write((uint)(position9 - position2));
				er.BaseStream.Position = position9;
				AnimationInfoDict.Write(er, c);
			}
			long position10 = er.BaseStream.Position;
			if (NrMaterials != 0 && MaterialsDict != null)
			{
				er.BaseStream.Position = position4;
				er.Write((uint)(position10 - position4));
				er.BaseStream.Position = position10;
				MaterialsDict.Write(er, c);
			}
			long position11 = er.BaseStream.Position;
			if (NrMeshNodes != 0 && MeshNodeVisibilitiesDict != null)
			{
				er.BaseStream.Position = position6;
				er.Write((uint)(position11 - position6));
				er.BaseStream.Position = position11;
				MeshNodeVisibilitiesDict.Write(er, c);
			}
			for (int i = 0; i < NrAnimationGroupDescriptions; i++)
			{
				long position12 = er.BaseStream.Position;
				long num2 = (er.BaseStream.Position = position9 + 28 + i * 16 + 12);
				long num3 = num2;
				er.Write((uint)(position12 - num3));
				er.BaseStream.Position = position12;
				AnimationGroupDescriptions[i].Write(er, c);
			}
			for (int j = 0; j < NrMeshes; j++)
			{
				while (er.BaseStream.Position % 8 != 0L)
				{
					er.Write((byte)0);
				}
				long position13 = er.BaseStream.Position;
				long num2 = (er.BaseStream.Position = position7 + j * 4);
				long num5 = num2;
				er.Write((uint)(position13 - num5));
				er.BaseStream.Position = position13;
				Meshes[j].Write(er, c, position);
			}
			for (int k = 0; k < NrMaterials; k++)
			{
				long position14 = er.BaseStream.Position;
				long num2 = (er.BaseStream.Position = position10 + 28 + k * 16 + 12);
				long num7 = num2;
				er.Write((uint)(position14 - num7));
				er.BaseStream.Position = position14;
				Materials[k].Write(er, c);
			}
			for (int l = 0; l < NrShapes; l++)
			{
				long position15 = er.BaseStream.Position;
				long num2 = (er.BaseStream.Position = position8 + l * 4);
				long num9 = num2;
				er.Write((uint)(position15 - num9));
				er.BaseStream.Position = position15;
				Shapes[l].Write(er, c);
			}
			for (int m = 0; m < NrMeshNodes; m++)
			{
				long position16 = er.BaseStream.Position;
				long num2 = (er.BaseStream.Position = position11 + 28 + m * 16 + 12);
				long num11 = num2;
				er.Write((uint)(position16 - num11));
				er.BaseStream.Position = position16;
				MeshNodeVisibilities[m].Write(er, c);
			}
		}

		public OBJ ToOBJ()
		{
			OBJ oBJ = new OBJ();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			SeparateDataShape[] shapes = Shapes;
			foreach (SeparateDataShape obj in shapes)
			{
				Polygon vertexData = obj.GetVertexData(this);
				MTOB mTOB = Materials[Meshes[num4].MaterialIndex];
				int num5 = -1;
				if (mTOB.NrActiveTextureCoordiators != 0 && mTOB.TextureCoordiators[0].MappingMethod == 0)
				{
					num5 = ((mTOB.TextureCoordiators[0].SourceCoordinate != 0) ? ((mTOB.TextureCoordiators[0].SourceCoordinate == 1) ? 1 : 2) : 0);
				}
				SeparateDataShape.PrimitiveSet.Primitive.IndexStreamCtr[] indexStreams = obj.PrimitiveSets[0].Primitives[0].IndexStreams;
				for (int j = 0; j < indexStreams.Length; j++)
				{
					Vector3[] faceData = indexStreams[j].GetFaceData();
					OBJ.OBJFace oBJFace;
					for (int k = 0; k < faceData.Length; oBJ.Faces.Add(oBJFace), k++)
					{
						Vector3 vector = faceData[k];
						oBJFace = new OBJ.OBJFace();
						oBJFace.Material = mTOB.Name;
						oBJ.Vertices.Add(vertexData.Vertex[(int)vector.X]);
						oBJ.Vertices.Add(vertexData.Vertex[(int)vector.Y]);
						oBJ.Vertices.Add(vertexData.Vertex[(int)vector.Z]);
						oBJFace.VertexIndieces.Add(num);
						oBJFace.VertexIndieces.Add(num + 1);
						oBJFace.VertexIndieces.Add(num + 2);
						num += 3;
						if (vertexData.Normals != null)
						{
							oBJ.Normals.Add(vertexData.Normals[(int)vector.X]);
							oBJ.Normals.Add(vertexData.Normals[(int)vector.Y]);
							oBJ.Normals.Add(vertexData.Normals[(int)vector.Z]);
							oBJFace.NormalIndieces.Add(num2);
							oBJFace.NormalIndieces.Add(num2 + 1);
							oBJFace.NormalIndieces.Add(num2 + 2);
							num2 += 3;
						}
						if (num5 == 0)
						{
							oBJ.TexCoords.Add(vertexData.TexCoords[(int)vector.X] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords[(int)vector.Y] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords[(int)vector.Z] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
						}
						else if (num5 == 1)
						{
							oBJ.TexCoords.Add(vertexData.TexCoords2[(int)vector.X] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords2[(int)vector.Y] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords2[(int)vector.Z] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
						}
						else
						{
							if (num5 != 2)
							{
								continue;
							}
							oBJ.TexCoords.Add(vertexData.TexCoords3[(int)vector.X] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords3[(int)vector.Y] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
							oBJ.TexCoords.Add(vertexData.TexCoords3[(int)vector.Z] * new Matrix34(mTOB.TextureCoordiators[0].Matrix));
						}
						oBJFace.TexCoordIndieces.Add(num3);
						oBJFace.TexCoordIndieces.Add(num3 + 1);
						oBJFace.TexCoordIndieces.Add(num3 + 2);
						num3 += 3;
					}
				}
				num4++;
			}
			return oBJ;
		}

		public DAE ToDAE(CGFX Resource)
		{
			DAE dAE = new DAE();
			dAE.Content.scene = new DAE.COLLADA._scene();
			dAE.Content.scene.instance_visual_scene = new DAE.InstanceWithExtra();
			dAE.Content.scene.instance_visual_scene.url = "#ID1";
			dAE.Content.library_visual_scenes = new DAE.library_visual_scenes();
			DAE.visual_scene visual_scene = new DAE.visual_scene("ID1");
			DAE.node node = new DAE.node(Name);
			visual_scene.node.Add(node);
			dAE.Content.library_visual_scenes.visual_scene.Add(visual_scene);
			dAE.Content.library_geometries = new DAE.library_geometries();
			dAE.Content.library_materials = new DAE.library_materials();
			dAE.Content.library_effects = new DAE.library_effects();
			if (Resource.Data.Textures != null && Resource.Data.Textures.Length != 0)
			{
				dAE.Content.library_images = new DAE.library_images();
			}
			int num = 2;
			MTOB[] materials = Materials;
			foreach (MTOB mTOB in materials)
			{
				DAE.material material = new DAE.material();
				material.id = "ID" + num++;
				material.name = mTOB.Name;
				DAE.effect effect = new DAE.effect();
				effect.id = "ID" + num++;
				material.instance_effect = new DAE.instance_effect();
				material.instance_effect.url = "#" + effect.id;
				effect.profile_COMMON = new DAE.profile_COMMON();
				effect.profile_COMMON.technique = new DAE.profile_COMMON._technique();
				effect.profile_COMMON.technique.sid = "COMMON";
				effect.profile_COMMON.technique.lambert = new DAE.profile_COMMON._technique._lambert();
				effect.profile_COMMON.technique.lambert.diffuse = new DAE.common_color_or_texture_type();
				if (mTOB.Tex0 != null && mTOB.Tex0.TextureObject is ReferenceTexture)
				{
					string text = "ID" + num++;
					dAE.Content.library_images.image.Add(new DAE.image
					{
						id = text,
						init_from = "Tex/" + ((ReferenceTexture)mTOB.Tex0.TextureObject).LinkedTextureName + ".png"
					});
					DAE.common_newparam_type common_newparam_type = new DAE.common_newparam_type
					{
						sid = "ID" + num++,
						choice = new DAE.fx_surface_common
						{
							type = DAE.fx_surface_type_enum._2D
						}
					};
					((DAE.fx_surface_common)common_newparam_type.choice).init_from.Add(new DAE.fx_surface_init_from_common
					{
						content = text
					});
					effect.profile_COMMON.newparam = new List<DAE.common_newparam_type>();
					effect.profile_COMMON.newparam.Add(common_newparam_type);
					effect.profile_COMMON.newparam.Add(new DAE.common_newparam_type
					{
						sid = "ID" + num++,
						choice = new DAE.fx_sampler2D_common
						{
							source = common_newparam_type.sid
						}
					});
					effect.profile_COMMON.technique.lambert.diffuse.texture = new DAE.common_color_or_texture_type._texture
					{
						texture = effect.profile_COMMON.newparam[1].sid,
						texcoord = "UVSET0"
					};
				}
				else
				{
					effect.profile_COMMON.technique.lambert.diffuse.color = new DAE.common_color_or_texture_type._color();
					effect.profile_COMMON.technique.lambert.diffuse.color.content = Color.White;
				}
				dAE.Content.library_materials.material.Add(material);
				dAE.Content.library_effects.effect.Add(effect);
			}
			int num2 = 0;
			SeparateDataShape[] shapes = Shapes;
			foreach (SeparateDataShape separateDataShape in shapes)
			{
				DAE.geometry geometry = new DAE.geometry();
				geometry.id = "ID" + num++;
				Polygon vertexData = separateDataShape.GetVertexData(this);
				MTOB mTOB2 = Materials[Meshes[num2].MaterialIndex];
				geometry.mesh = new DAE.mesh();
				geometry.mesh.vertices = new DAE.vertices
				{
					id = "ID" + num++
				};
				if (vertexData.Vertex != null)
				{
					DAE.source source = new DAE.source
					{
						id = "ID" + num++
					};
					source.float_array = new DAE.source._float_array
					{
						id = "ID" + num++,
						count = (uint)(vertexData.Vertex.Length * 3)
					};
					Vector3[] vertex = vertexData.Vertex;
					for (int j = 0; j < vertex.Length; j++)
					{
						Vector3 vector = vertex[j];
						source.float_array.content.Add(vector.X);
						source.float_array.content.Add(vector.Y);
						source.float_array.content.Add(vector.Z);
					}
					source.technique_common = new DAE.source._technique_common();
					source.technique_common.accessor = new DAE.accessor();
					source.technique_common.accessor.count = (uint)vertexData.Vertex.Length;
					source.technique_common.accessor.source = "#" + source.float_array.id;
					source.technique_common.accessor.stride = 3uL;
					source.technique_common.accessor.param.Add(new DAE.param
					{
						name = "X",
						type = "float"
					});
					source.technique_common.accessor.param.Add(new DAE.param
					{
						name = "Y",
						type = "float"
					});
					source.technique_common.accessor.param.Add(new DAE.param
					{
						name = "Z",
						type = "float"
					});
					geometry.mesh.source.Add(source);
					geometry.mesh.vertices.input.Add(new DAE.InputLocal
					{
						semantic = "POSITION",
						source = "#" + source.id
					});
				}
				if (vertexData.Normals != null)
				{
					DAE.source source2 = new DAE.source
					{
						id = "ID" + num++
					};
					source2.float_array = new DAE.source._float_array
					{
						id = "ID" + num++,
						count = (uint)(vertexData.Normals.Length * 3)
					};
					Vector3[] vertex = vertexData.Normals;
					for (int j = 0; j < vertex.Length; j++)
					{
						Vector3 vector2 = vertex[j];
						source2.float_array.content.Add(vector2.X);
						source2.float_array.content.Add(vector2.Y);
						source2.float_array.content.Add(vector2.Z);
					}
					source2.technique_common = new DAE.source._technique_common();
					source2.technique_common.accessor = new DAE.accessor();
					source2.technique_common.accessor.count = (uint)vertexData.Normals.Length;
					source2.technique_common.accessor.source = "#" + source2.float_array.id;
					source2.technique_common.accessor.stride = 3uL;
					source2.technique_common.accessor.param.Add(new DAE.param
					{
						name = "X",
						type = "float"
					});
					source2.technique_common.accessor.param.Add(new DAE.param
					{
						name = "Y",
						type = "float"
					});
					source2.technique_common.accessor.param.Add(new DAE.param
					{
						name = "Z",
						type = "float"
					});
					geometry.mesh.source.Add(source2);
					geometry.mesh.vertices.input.Add(new DAE.InputLocal
					{
						semantic = "NORMAL",
						source = "#" + source2.id
					});
				}
				DAE.source source3 = null;
				if (vertexData.TexCoords != null && mTOB2.NrActiveTextureCoordiators != 0 && mTOB2.TextureCoordiators[0].MappingMethod == 0)
				{
					Vector2[] array = ((mTOB2.TextureCoordiators[0].SourceCoordinate == 0) ? vertexData.TexCoords.ToArray() : ((mTOB2.TextureCoordiators[0].SourceCoordinate != 1) ? vertexData.TexCoords3.ToArray() : vertexData.TexCoords2.ToArray()));
					DAE.source source4 = (source3 = new DAE.source
					{
						id = "ID" + num++
					});
					source4.float_array = new DAE.source._float_array
					{
						id = "ID" + num++,
						count = (uint)(array.Length * 2)
					};
					Vector2[] array2 = array;
					for (int j = 0; j < array2.Length; j++)
					{
						Vector2 vector3 = array2[j] * new Matrix34(mTOB2.TextureCoordiators[0].Matrix);
						source4.float_array.content.Add(vector3.X);
						source4.float_array.content.Add(vector3.Y);
					}
					source4.technique_common = new DAE.source._technique_common();
					source4.technique_common.accessor = new DAE.accessor();
					source4.technique_common.accessor.count = (uint)vertexData.TexCoords.Length;
					source4.technique_common.accessor.source = "#" + source4.float_array.id;
					source4.technique_common.accessor.stride = 2uL;
					source4.technique_common.accessor.param.Add(new DAE.param
					{
						name = "S",
						type = "float"
					});
					source4.technique_common.accessor.param.Add(new DAE.param
					{
						name = "T",
						type = "float"
					});
					geometry.mesh.source.Add(source4);
				}
				DAE.source source5 = null;
				if (vertexData.Colors != null)
				{
					DAE.source obj = new DAE.source
					{
						id = "ID" + num++
					};
					source5 = obj;
					DAE.source source6 = obj;
					source6.float_array = new DAE.source._float_array
					{
						id = "ID" + num++,
						count = (uint)(vertexData.Colors.Length * 4)
					};
					Color[] colors = vertexData.Colors;
					for (int j = 0; j < colors.Length; j++)
					{
						Color color = colors[j];
						source6.float_array.content.Add((float)(int)color.R / 255f);
						source6.float_array.content.Add((float)(int)color.G / 255f);
						source6.float_array.content.Add((float)(int)color.B / 255f);
						source6.float_array.content.Add((float)(int)color.A / 255f);
					}
					source6.technique_common = new DAE.source._technique_common();
					source6.technique_common.accessor = new DAE.accessor();
					source6.technique_common.accessor.count = (uint)vertexData.Colors.Length;
					source6.technique_common.accessor.source = "#" + source6.float_array.id;
					source6.technique_common.accessor.stride = 4uL;
					source6.technique_common.accessor.param.Add(new DAE.param
					{
						name = "R",
						type = "float"
					});
					source6.technique_common.accessor.param.Add(new DAE.param
					{
						name = "G",
						type = "float"
					});
					source6.technique_common.accessor.param.Add(new DAE.param
					{
						name = "B",
						type = "float"
					});
					source6.technique_common.accessor.param.Add(new DAE.param
					{
						name = "A",
						type = "float"
					});
					geometry.mesh.source.Add(source6);
				}
				SeparateDataShape.PrimitiveSet.Primitive.IndexStreamCtr[] indexStreams = separateDataShape.PrimitiveSets[0].Primitives[0].IndexStreams;
				for (int j = 0; j < indexStreams.Length; j++)
				{
					Vector3[] faceData = indexStreams[j].GetFaceData();
					DAE.triangles triangles = new DAE.triangles
					{
						count = (uint)faceData.Length,
						material = mTOB2.Name
					};
					uint num3 = 0u;
					triangles.input.Add(new DAE.InputLocalOffset
					{
						offset = num3++,
						semantic = "VERTEX",
						source = "#" + geometry.mesh.vertices.id
					});
					if (source3 != null)
					{
						triangles.input.Add(new DAE.InputLocalOffset
						{
							offset = num3++,
							semantic = "TEXCOORD",
							source = "#" + source3.id
						});
					}
					if (source5 != null)
					{
						triangles.input.Add(new DAE.InputLocalOffset
						{
							offset = num3++,
							semantic = "COLOR",
							source = "#" + source5.id,
							set = 0uL
						});
					}
					triangles.p.Add(new DAE.p());
					Vector3[] vertex = faceData;
					for (int k = 0; k < vertex.Length; k++)
					{
						Vector3 vector4 = vertex[k];
						triangles.p[0].content.Add((ulong)vector4.X);
						if (source3 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.X);
						}
						if (source5 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.X);
						}
						triangles.p[0].content.Add((ulong)vector4.Y);
						if (source3 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.Y);
						}
						if (source5 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.Y);
						}
						triangles.p[0].content.Add((ulong)vector4.Z);
						if (source3 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.Z);
						}
						if (source5 != null)
						{
							triangles.p[0].content.Add((ulong)vector4.Z);
						}
					}
					geometry.mesh.triangles.Add(triangles);
				}
				dAE.Content.library_geometries.geometry.Add(geometry);
				DAE.instance_geometry instance_geometry = new DAE.instance_geometry
				{
					url = "#" + geometry.id
				};
				instance_geometry.bind_material = new DAE.bind_material();
				instance_geometry.bind_material.technique_common = new DAE.bind_material._technique_common();
				DAE.instance_material instance_material = new DAE.instance_material();
				instance_material.symbol = mTOB2.Name;
				instance_material.target = "#" + dAE.Content.library_materials.material[(int)Meshes[num2].MaterialIndex].id;
				instance_material.bind_vertex_input.Add(new DAE.instance_material._bind_vertex_input
				{
					semantic = "UVSET0",
					input_semantic = "TEXCOORD",
					input_set = 0uL
				});
				instance_geometry.bind_material.technique_common.instance_material.Add(instance_material);
				node.instance_geometry.Add(instance_geometry);
				num2++;
			}
			return dAE;
		}

		public MTL ToMTL(string TexDir)
		{
			MTL mTL = new MTL();
			MTOB[] materials = Materials;
			foreach (MTOB mTOB in materials)
			{
				MTL.MTLMaterial mTLMaterial = new MTL.MTLMaterial(mTOB.Name);
				mTLMaterial.DiffuseColor = mTOB.MaterialColor.DiffuseU32;
				mTLMaterial.AmbientColor = mTOB.MaterialColor.AmbientU32;
				mTLMaterial.Alpha = mTOB.MaterialColor.Diffuse.W;
				mTLMaterial.SpecularColor = mTOB.MaterialColor.Specular0U32;
				if (mTOB.Tex0 != null && mTOB.Tex0.TextureObject is ReferenceTexture)
				{
					mTLMaterial.DiffuseMapPath = TexDir.Replace('\\', '/').TrimEnd('/') + "/" + ((ReferenceTexture)mTOB.Tex0.TextureObject).LinkedTextureName + ".png";
				}
				mTL.Materials.Add(mTLMaterial);
			}
			return mTL;
		}

		public string ToMayaASCII(CGFX Resource)
		{
			MayaASCIIWriter mayaASCIIWriter = new MayaASCIIWriter();
			if (Resource.Data.Textures != null)
			{
				ImageTextureCtr[] textures = Resource.Data.Textures;
				foreach (ImageTextureCtr imageTextureCtr in textures)
				{
					mayaASCIIWriter.CreateNode("file", imageTextureCtr.Name.Replace('.', '_') + "_tex");
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("\".ftn\"");
					mayaASCIIWriter.WriteArgument("-type", "\"string\"");
					mayaASCIIWriter.WriteArgument("\"Tex/" + imageTextureCtr.Name + ".png\"");
					mayaASCIIWriter.EndStatement();
					mayaASCIIWriter.CreateNode("place2dTexture", imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.c", imageTextureCtr.Name.Replace('.', '_') + "_tex.c");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.tf", imageTextureCtr.Name.Replace('.', '_') + "_tex.tf");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.rf", imageTextureCtr.Name.Replace('.', '_') + "_tex.rf");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.mu", imageTextureCtr.Name.Replace('.', '_') + "_tex.mu");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.mv", imageTextureCtr.Name.Replace('.', '_') + "_tex.mv");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.s", imageTextureCtr.Name.Replace('.', '_') + "_tex.s");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.wu", imageTextureCtr.Name.Replace('.', '_') + "_tex.wu");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.wv", imageTextureCtr.Name.Replace('.', '_') + "_tex.wv");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.re", imageTextureCtr.Name.Replace('.', '_') + "_tex.re");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.of", imageTextureCtr.Name.Replace('.', '_') + "_tex.of");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.r", imageTextureCtr.Name.Replace('.', '_') + "_tex.ro");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.n", imageTextureCtr.Name.Replace('.', '_') + "_tex.n");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.vt1", imageTextureCtr.Name.Replace('.', '_') + "_tex.vt1");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.vt2", imageTextureCtr.Name.Replace('.', '_') + "_tex.vt2");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.vt3", imageTextureCtr.Name.Replace('.', '_') + "_tex.vt3");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.vc1", imageTextureCtr.Name.Replace('.', '_') + "_tex.vc1");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.o", imageTextureCtr.Name.Replace('.', '_') + "_tex.uv");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex_p2d.ofs", imageTextureCtr.Name.Replace('.', '_') + "_tex.fs");
					mayaASCIIWriter.ConnectAttribute(imageTextureCtr.Name.Replace('.', '_') + "_tex.msg", ":defaultTextureList1.tx", NextAvailable: true);
				}
			}
			MTOB[] materials = Materials;
			foreach (MTOB mTOB in materials)
			{
				mayaASCIIWriter.CreateNode("phong", mTOB.Name.Replace('.', '_'));
				mayaASCIIWriter.BeginStatement("setAttr");
				mayaASCIIWriter.WriteArgument("\".dc\"", 1);
				mayaASCIIWriter.EndStatement();
				mayaASCIIWriter.CreateNode("shadingEngine", mTOB.Name.Replace('.', '_') + "_Sg");
				mayaASCIIWriter.BeginStatement("setAttr");
				mayaASCIIWriter.WriteArgument("\".ihi\"", 0);
				mayaASCIIWriter.EndStatement();
				mayaASCIIWriter.BeginStatement("setAttr");
				mayaASCIIWriter.WriteArgument("\".ro\"", "yes");
				mayaASCIIWriter.EndStatement();
				mayaASCIIWriter.CreateNode("materialInfo", mTOB.Name.Replace('.', '_') + "_In");
				mayaASCIIWriter.ConnectAttribute(mTOB.Name.Replace('.', '_') + ".oc", mTOB.Name.Replace('.', '_') + "_Sg.ss");
				mayaASCIIWriter.ConnectAttribute(mTOB.Name.Replace('.', '_') + "_Sg.msg", mTOB.Name.Replace('.', '_') + "_In.sg");
				mayaASCIIWriter.ConnectAttribute(mTOB.Name.Replace('.', '_') + ".msg", mTOB.Name.Replace('.', '_') + "_In.m");
				mayaASCIIWriter.ConnectAttribute(mTOB.Name.Replace('.', '_') + "_Sg.pa", ":renderPartition.st", NextAvailable: true);
				mayaASCIIWriter.ConnectAttribute(mTOB.Name.Replace('.', '_') + ".msg", ":defaultShaderList1.s", NextAvailable: true);
				if (mTOB.Tex0 != null && mTOB.Tex0.TextureObject is ReferenceTexture)
				{
					mayaASCIIWriter.ConnectAttribute(((ReferenceTexture)mTOB.Tex0.TextureObject).LinkedTextureName.Replace('.', '_') + "_tex.oc", mTOB.Name.Replace('.', '_') + ".c");
					mayaASCIIWriter.ConnectAttribute(((ReferenceTexture)mTOB.Tex0.TextureObject).LinkedTextureName.Replace('.', '_') + "_tex.msg", mTOB.Name.Replace('.', '_') + "_In.t", NextAvailable: true);
				}
			}
			int num = 0;
			SeparateDataShape[] shapes = Shapes;
			foreach (SeparateDataShape separateDataShape in shapes)
			{
				MTOB mTOB2 = Materials[Meshes[num].MaterialIndex];
				mayaASCIIWriter.CreateNode("transform", "S" + num + "_trans");
				mayaASCIIWriter.CreateNode("mesh", "S" + num + "_mesh", "S" + num + "_trans");
				Polygon vertexData = separateDataShape.GetVertexData(this);
				int num2 = 0;
				SeparateDataShape.PrimitiveSet.Primitive.IndexStreamCtr[] indexStreams = separateDataShape.PrimitiveSets[0].Primitives[0].IndexStreams;
				for (int j = 0; j < indexStreams.Length; j++)
				{
					Vector3[] faceData = indexStreams[j].GetFaceData();
					num2 += faceData.Length;
				}
				if (vertexData.TexCoords != null && mTOB2.NrActiveTextureCoordiators != 0 && mTOB2.TextureCoordiators[0].MappingMethod == 0)
				{
					Vector2[] array = ((mTOB2.TextureCoordiators[0].SourceCoordinate == 0) ? vertexData.TexCoords : ((mTOB2.TextureCoordiators[0].SourceCoordinate != 1) ? vertexData.TexCoords3 : vertexData.TexCoords2));
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("\".uvst[0].uvsn\"");
					mayaASCIIWriter.WriteArgument("-type", "\"string\"");
					mayaASCIIWriter.WriteArgument("\"map1\"");
					mayaASCIIWriter.EndStatement();
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("-s", array.Length);
					mayaASCIIWriter.WriteArgument("\".uvst[0].uvsp[0:" + (array.Length - 1) + "]\"");
					mayaASCIIWriter.WriteArgument("-type", "\"float2\"");
					Vector2[] array2 = array;
					for (int j = 0; j < array2.Length; j++)
					{
						Vector2 vector = array2[j];
						mayaASCIIWriter.WriteArgument(vector.X);
						mayaASCIIWriter.WriteArgument(vector.Y);
					}
					mayaASCIIWriter.EndStatement();
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("\".cuvs\"");
					mayaASCIIWriter.WriteArgument("-type", "\"string\"");
					mayaASCIIWriter.WriteArgument("\"map1\"");
					mayaASCIIWriter.EndStatement();
				}
				if (vertexData.Vertex != null)
				{
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("-s", vertexData.Vertex.Length);
					mayaASCIIWriter.WriteArgument("\".vt[0:" + (vertexData.Vertex.Length - 1) + "]\"");
					Vector3[] vertex = vertexData.Vertex;
					for (int j = 0; j < vertex.Length; j++)
					{
						Vector3 vector2 = vertex[j];
						mayaASCIIWriter.WriteArgument(vector2.X);
						mayaASCIIWriter.WriteArgument(vector2.Y);
						mayaASCIIWriter.WriteArgument(vector2.Z);
					}
					mayaASCIIWriter.EndStatement();
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("-s", num2 * 3);
					mayaASCIIWriter.WriteArgument("\".ed[0:" + (num2 * 3 - 1) + "]\"");
					indexStreams = separateDataShape.PrimitiveSets[0].Primitives[0].IndexStreams;
					for (int j = 0; j < indexStreams.Length; j++)
					{
						vertex = indexStreams[j].GetFaceData();
						for (int k = 0; k < vertex.Length; k++)
						{
							Vector3 vector3 = vertex[k];
							mayaASCIIWriter.WriteArgument(vector3.X);
							mayaASCIIWriter.WriteArgument(vector3.Y);
							mayaASCIIWriter.WriteArgument(0);
							mayaASCIIWriter.WriteArgument(vector3.Y);
							mayaASCIIWriter.WriteArgument(vector3.Z);
							mayaASCIIWriter.WriteArgument(0);
							mayaASCIIWriter.WriteArgument(vector3.X);
							mayaASCIIWriter.WriteArgument(vector3.Z);
							mayaASCIIWriter.WriteArgument(0);
						}
					}
					mayaASCIIWriter.EndStatement();
				}
				if (vertexData.Colors != null)
				{
					mayaASCIIWriter.BeginStatement("setAttr");
					mayaASCIIWriter.WriteArgument("-s", vertexData.Colors.Length);
					mayaASCIIWriter.WriteArgument("\".clr[0:" + (vertexData.Colors.Length - 1) + "]\"");
					Color[] colors = vertexData.Colors;
					for (int j = 0; j < colors.Length; j++)
					{
						Color color = colors[j];
						mayaASCIIWriter.WriteArgument((float)(int)color.R / 255f);
						mayaASCIIWriter.WriteArgument((float)(int)color.G / 255f);
						mayaASCIIWriter.WriteArgument((float)(int)color.B / 255f);
						mayaASCIIWriter.WriteArgument(1);
					}
					mayaASCIIWriter.EndStatement();
				}
				mayaASCIIWriter.BeginStatement("setAttr");
				mayaASCIIWriter.WriteArgument("-s", num2);
				mayaASCIIWriter.WriteArgument("\".fc[0:" + (num2 - 1) + "]\"");
				mayaASCIIWriter.WriteArgument("-type", "\"polyFaces\"");
				int num3 = 0;
				indexStreams = separateDataShape.PrimitiveSets[0].Primitives[0].IndexStreams;
				for (int j = 0; j < indexStreams.Length; j++)
				{
					Vector3[] vertex = indexStreams[j].GetFaceData();
					for (int k = 0; k < vertex.Length; k++)
					{
						Vector3 vector4 = vertex[k];
						mayaASCIIWriter.WriteArgument("\nf", 3);
						mayaASCIIWriter.WriteArgument(num3++);
						mayaASCIIWriter.WriteArgument(num3++);
						mayaASCIIWriter.WriteArgument(num3++);
						mayaASCIIWriter.WriteArgument("\nmu", 0);
						mayaASCIIWriter.WriteArgument(3);
						mayaASCIIWriter.WriteArgument(vector4.X);
						mayaASCIIWriter.WriteArgument(vector4.Y);
						mayaASCIIWriter.WriteArgument(vector4.Z);
						if (vertexData.Colors != null)
						{
							mayaASCIIWriter.WriteArgument("\nfc");
							mayaASCIIWriter.WriteArgument(3);
							mayaASCIIWriter.WriteArgument(vector4.X);
							mayaASCIIWriter.WriteArgument(vector4.Y);
							mayaASCIIWriter.WriteArgument(vector4.Z);
						}
					}
				}
				mayaASCIIWriter.EndStatement();
				mayaASCIIWriter.ConnectAttribute("S" + num + "_mesh.iog", Materials[Meshes[num].MaterialIndex].Name.Replace('.', '_') + "_Sg.dsm", NextAvailable: true);
				num++;
			}
			return mayaASCIIWriter.Close();
		}

		public override string ToString()
		{
			return Name;
		}
	}
}
