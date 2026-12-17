using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class DAE
	{
		public class accessor
		{
			[XmlAttribute]
			public ulong count;

			[XmlAttribute]
			[DefaultValue(0)]
			public ulong offset;

			[XmlAttribute]
			public string source;

			[XmlAttribute]
			public ulong stride;

			[XmlElement("param")]
			public List<param> param;

			public accessor()
			{
				param = new List<param>();
			}
		}

		public class asset
		{
			public class _contributor
			{
				public string author;

				public string authoring_tool;

				public string comments;

				public string copyright;

				public string source_data;
			}

			public class _unit
			{
				[XmlAttribute]
				public double meter;

				[XmlAttribute]
				public string name;

				public _unit()
				{
				}

				public _unit(string name, float meter)
				{
					this.name = name;
					this.meter = meter;
				}
			}

			[XmlElement("contributor")]
			public List<_contributor> contributor;

			[XmlElement(IsNullable = false)]
			public DateTime created;

			public string keywords;

			[XmlElement(IsNullable = false)]
			public DateTime modified;

			public string revision;

			public string subject;

			public string title;

			public _unit unit;

			[DefaultValue(UpAxisType.Y_UP)]
			public UpAxisType up_axis = UpAxisType.Y_UP;

			public asset()
			{
				contributor = new List<_contributor>();
				unit = new _unit("meter", 1f);
			}
		}

		public class bind_material
		{
			[XmlType("technique_commonA")]
			public class _technique_common
			{
				[XmlElement("instance_material")]
				public List<instance_material> instance_material;

				public _technique_common()
				{
					instance_material = new List<instance_material>();
				}
			}

			[XmlElement("param")]
			public List<param> param;

			[XmlElement("technique_common")]
			public _technique_common technique_common;

			[XmlElement("technique")]
			public List<technique> technique;

			[XmlElement("extra")]
			public List<extra> extra;

			public bind_material()
			{
				param = new List<param>();
				technique = new List<technique>();
				extra = new List<extra>();
			}
		}

		[Serializable]
		public class COLLADA
		{
			public class _scene
			{
				[XmlElement("instance_physics_scene")]
				public List<InstanceWithExtra> instance_physics_scene;

				public InstanceWithExtra instance_visual_scene;

				[XmlElement("extra")]
				public List<extra> extra;

				public _scene()
				{
					instance_physics_scene = new List<InstanceWithExtra>();
					extra = new List<extra>();
				}
			}

			[XmlElement(IsNullable = false)]
			public asset asset;

			public library_controllers library_controllers;

			public library_geometries library_geometries;

			public library_effects library_effects;

			public library_images library_images;

			public library_materials library_materials;

			public library_visual_scenes library_visual_scenes;

			public _scene scene;

			[XmlElement("extra")]
			public List<extra> extra;

			public COLLADA()
			{
				asset = new asset();
				asset.created = DateTime.Now;
				extra = new List<extra>();
			}

			public byte[] Write()
			{
				asset.modified = DateTime.Now;
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("", "");
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(COLLADA));
				MemoryStream memoryStream = new MemoryStream();
				TextWriter textWriter = new StreamWriter(memoryStream);
				xmlSerializer.Serialize(textWriter, this, xmlSerializerNamespaces);
				byte[] buffer = memoryStream.ToArray();
				textWriter.Close();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(new MemoryStream(buffer));
				xmlDocument.DocumentElement.SetAttribute("xmlns", "http://www.collada.org/2005/11/COLLADASchema");
				xmlDocument.DocumentElement.SetAttribute("version", "1.4.1");
				MemoryStream memoryStream2 = new MemoryStream();
				xmlDocument.Save(memoryStream2);
				buffer = memoryStream2.ToArray();
				memoryStream2.Close();
				return buffer;
			}

			public static COLLADA FromByteArray(byte[] Data)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(COLLADA));
				TextReader textReader = new StringReader(Encoding.ASCII.GetString(Data).Replace("<COLLADA xmlns=\"http://www.collada.org/2005/11/COLLADASchema\" version=\"1.4.1\">", "<COLLADA>").Replace("<COLLADA version=\"1.4.1\" xmlns=\"http://www.collada.org/2008/03/COLLADASchema\">", "<COLLADA>"));
				textReader.ReadLine();
				object obj = xmlSerializer.Deserialize(textReader);
				textReader.Close();
				return (COLLADA)obj;
			}
		}

		public class common_color_or_texture_type
		{
			public class _color : IXmlSerializable
			{
				[XmlAttribute]
				public string sid;

				public Color content;

				public XmlSchema GetSchema()
				{
					throw new NotImplementedException();
				}

				public void ReadXml(XmlReader reader)
				{
					sid = reader.GetAttribute("sid");
					string[] array = reader.ReadInnerXml().Replace(".", CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					content = Color.FromArgb((int)(double.Parse(array[3]) * 255.0), (int)(double.Parse(array[0]) * 255.0), (int)(double.Parse(array[1]) * 255.0), (int)(double.Parse(array[2]) * 255.0));
				}

				public void WriteXml(XmlWriter writer)
				{
					if (sid != null && sid != "")
					{
						writer.WriteAttributeString("sid", sid);
					}
					string text = (float)(int)content.R / 255f + " " + (float)(int)content.G / 255f + " " + (float)(int)content.B / 255f + " " + (float)(int)content.A / 255f;
					text = text.Replace(",", ".");
					writer.WriteRaw(text);
				}
			}

			[XmlType("paramA")]
			public class _param
			{
				[XmlAttribute]
				public string @ref;
			}

			public class _texture
			{
				[XmlAttribute]
				public string texture;

				[XmlAttribute]
				public string texcoord;

				public extra extra;
			}

			public _color color;

			public _param param;

			public _texture texture;
		}

		public class common_float_or_param_type
		{
			public class _float : IXmlSerializable
			{
				[XmlAttribute]
				public string sid;

				public float content;

				public XmlSchema GetSchema()
				{
					throw new NotImplementedException();
				}

				public void ReadXml(XmlReader reader)
				{
					sid = reader.GetAttribute("sid");
					string s = reader.ReadInnerXml();
					content = float.Parse(s);
				}

				public void WriteXml(XmlWriter writer)
				{
					if (sid != null && sid != "")
					{
						writer.WriteAttributeString("sid", sid);
					}
					writer.WriteRaw(content.ToString());
				}
			}

			[XmlType("paramB")]
			public class _param
			{
				[XmlAttribute]
				public string @ref;
			}

			public _float @float;

			public _param param;
		}

		public class common_newparam_type
		{
			[XmlAttribute]
			public string sid;

			public string semantic;

			[XmlElement("float", typeof(double))]
			[XmlElement("surface", typeof(fx_surface_common))]
			[XmlElement("sampler2D", typeof(fx_sampler2D_common))]
			public object choice;
		}

		public class common_transparent_type : common_color_or_texture_type
		{
			[XmlAttribute]
			[DefaultValue(fx_opaque_enum.A_ONE)]
			public fx_opaque_enum opaque;
		}

		public class controller
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			public skin skin;

			[XmlElement("extra")]
			public List<extra> extra;
		}

		public class effect
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("annotate")]
			public List<fx_annotate_common> annotate;

			[XmlElement("image")]
			public List<image> image;

			[XmlElement("newparam")]
			public List<fx_newparam_common> newparam;

			public profile_COMMON profile_COMMON;

			[XmlElement("extra")]
			public List<extra> extra;

			public effect()
			{
				annotate = new List<fx_annotate_common>();
				image = new List<image>();
				newparam = new List<fx_newparam_common>();
				extra = new List<extra>();
			}
		}

		public class extra
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			[XmlAttribute]
			public string type;

			public asset asset;
		}

		public class float4x4 : IXmlSerializable
		{
			public double[][] content;

			public float4x4()
			{
				content = new double[4][];
				content[0] = new double[4];
				content[1] = new double[4];
				content[2] = new double[4];
				content[3] = new double[4];
				content[0][0] = 1.0;
				content[1][1] = 1.0;
				content[2][2] = 1.0;
				content[3][3] = 1.0;
			}

			public XmlSchema GetSchema()
			{
				throw new NotImplementedException();
			}

			public void ReadXml(XmlReader reader)
			{
				string[] array = reader.ReadInnerXml().Replace(".", CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				int num = 0;
				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < 4; j++)
					{
						content[j][i] = double.Parse(array[num++]);
					}
				}
			}

			public void WriteXml(XmlWriter writer)
			{
				string text = "";
				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < 4; j++)
					{
						text = text + content[j][i] + " ";
					}
				}
				text.Trim();
				text = text.Replace(",", ".");
				writer.WriteRaw(text);
			}
		}

		public class fx_annotate_common
		{
			[XmlAttribute]
			public string name;

			[XmlElement("float", typeof(double))]
			[XmlElement("string", typeof(string))]
			public object choice;
		}

		public class fx_newparam_common
		{
			[XmlAttribute]
			public string sid;

			[XmlElement("annotate")]
			public List<fx_annotate_common> annotate;

			public string semantic;

			public fx_modifier_enum_common modifier;

			[XmlElement("float", typeof(double))]
			[XmlElement("surface", typeof(fx_surface_common))]
			[XmlElement("sampler2D", typeof(fx_sampler2D_common))]
			public object choice;

			public fx_newparam_common()
			{
				annotate = new List<fx_annotate_common>();
			}
		}

		public class fx_sampler2D_common
		{
			public string source;

			[DefaultValue(fx_sampler_wrap_common.WRAP)]
			public fx_sampler_wrap_common wrap_s = fx_sampler_wrap_common.WRAP;

			[DefaultValue(fx_sampler_wrap_common.WRAP)]
			public fx_sampler_wrap_common wrap_t = fx_sampler_wrap_common.WRAP;

			[DefaultValue(fx_sampler_filter_common.NONE)]
			public fx_sampler_filter_common minfilter;

			[DefaultValue(fx_sampler_filter_common.NONE)]
			public fx_sampler_filter_common magfilter;

			[DefaultValue(fx_sampler_filter_common.NONE)]
			public fx_sampler_filter_common mipfilter;

			[DefaultValue(255)]
			public byte mipmap_maxlevel = byte.MaxValue;

			[DefaultValue(0)]
			public float mipmap_bias;

			[XmlElement("extra")]
			public List<extra> extra;

			public fx_sampler2D_common()
			{
				extra = new List<extra>();
			}
		}

		public class fx_surface_common
		{
			[XmlAttribute]
			public fx_surface_type_enum type;

			[XmlElement("init_from")]
			public List<fx_surface_init_from_common> init_from;

			public string format;

			public fx_surface_common format_hint;

			[DefaultValue(0)]
			public uint mip_levels;

			[DefaultValue(false)]
			public bool mipmap_generate;

			[XmlElement("extra")]
			public List<extra> extra;

			public fx_surface_common()
			{
				init_from = new List<fx_surface_init_from_common>();
				extra = new List<extra>();
			}
		}

		public class fx_surface_format_hint_common
		{
			public fx_surface_format_hint_channels_enum channels;

			public fx_surface_format_hint_range_enum range;

			public fx_surface_format_hint_precision_enum precision;

			public fx_surface_format_hint_option_enum option;

			[XmlElement("extra")]
			public List<extra> extra;

			public fx_surface_format_hint_common()
			{
				extra = new List<extra>();
			}
		}

		public class fx_surface_init_from_common
		{
			[XmlAttribute]
			[DefaultValue(0)]
			public uint mip;

			[XmlAttribute]
			[DefaultValue(0)]
			public uint slice;

			[XmlAttribute]
			[DefaultValue(fx_surface_face_enum.POSITIVE_X)]
			public fx_surface_face_enum face;

			[XmlText]
			public string content;
		}

		public class geometry
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			public mesh mesh;

			[XmlElement("extra")]
			public List<extra> extra;

			public geometry()
			{
				extra = new List<extra>();
			}
		}

		public class image
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			[XmlAttribute]
			public string format;

			[XmlAttribute]
			[DefaultValue(0)]
			public ulong height;

			[XmlAttribute]
			[DefaultValue(0)]
			public ulong width;

			[XmlAttribute]
			[DefaultValue(0)]
			public ulong depth;

			public asset asset;

			public string init_from;

			[XmlElement("extra")]
			public List<extra> extra;

			public image()
			{
				extra = new List<extra>();
			}
		}

		public class InputLocal
		{
			[XmlAttribute]
			public string semantic;

			[XmlAttribute]
			public string source;
		}

		public class InputLocalOffset
		{
			[XmlAttribute]
			public ulong offset;

			[XmlAttribute]
			public string semantic;

			[XmlAttribute]
			public string source;

			[XmlAttribute]
			[DefaultValue(0)]
			public ulong set;
		}

		public class instance_controller
		{
			[XmlAttribute]
			public string url;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string name;

			[XmlElement("skeleton")]
			public List<string> skeleton;

			public bind_material bind_material;

			[XmlElement("extra")]
			public List<extra> extra;

			public instance_controller()
			{
				skeleton = new List<string>();
				extra = new List<extra>();
			}
		}

		public class instance_effect
		{
			public class _technique_hint
			{
				[XmlAttribute]
				public string platform;

				[XmlAttribute]
				public string profile;

				[XmlAttribute]
				public string @ref;
			}

			public class _setparam
			{
				public string @ref;
			}

			[XmlAttribute]
			public string url;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string name;

			[XmlElement("technique_hint")]
			public List<_technique_hint> technique_hint;

			[XmlElement("setparam")]
			public List<_setparam> setparam;

			[XmlElement("extra")]
			public List<extra> extra;
		}

		public class instance_geometry
		{
			[XmlAttribute]
			public string url;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string name;

			public bind_material bind_material;

			[XmlElement("extra")]
			public List<extra> extra;

			public instance_geometry()
			{
				extra = new List<extra>();
			}
		}

		public class instance_material
		{
			public class _bind
			{
				[XmlAttribute]
				public string semantic;

				[XmlAttribute]
				public string target;
			}

			public class _bind_vertex_input
			{
				[XmlAttribute]
				public string semantic;

				[XmlAttribute]
				public string input_semantic;

				[XmlAttribute]
				public ulong input_set;
			}

			[XmlAttribute]
			public string symbol;

			[XmlAttribute]
			public string target;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string name;

			[XmlElement("bind")]
			public List<_bind> bind;

			[XmlElement("bind_vertex_input")]
			public List<_bind_vertex_input> bind_vertex_input;

			[XmlElement("extra")]
			public List<extra> extra;

			public instance_material()
			{
				bind = new List<_bind>();
				bind_vertex_input = new List<_bind_vertex_input>();
				extra = new List<extra>();
			}
		}

		public class InstanceWithExtra
		{
			[XmlAttribute]
			public string url;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string name;

			[XmlElement("extra")]
			public List<extra> extra;

			public InstanceWithExtra()
			{
				extra = new List<extra>();
			}
		}

		public class library_controllers
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("controller")]
			public List<controller> controller;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_controllers()
			{
				controller = new List<controller>();
				extra = new List<extra>();
			}
		}

		public class library_effects
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("effect")]
			public List<effect> effect;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_effects()
			{
				effect = new List<effect>();
				extra = new List<extra>();
			}
		}

		public class library_geometries
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("geometry")]
			public List<geometry> geometry;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_geometries()
			{
				geometry = new List<geometry>();
				extra = new List<extra>();
			}
		}

		public class library_images
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("image")]
			public List<image> image;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_images()
			{
				image = new List<image>();
				extra = new List<extra>();
			}
		}

		public class library_materials
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("material")]
			public List<material> material;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_materials()
			{
				material = new List<material>();
				extra = new List<extra>();
			}
		}

		public class library_visual_scenes
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("visual_scene")]
			public List<visual_scene> visual_scene;

			[XmlElement("extra")]
			public List<extra> extra;

			public library_visual_scenes()
			{
				visual_scene = new List<visual_scene>();
				extra = new List<extra>();
			}
		}

		public class material
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			public instance_effect instance_effect;

			[XmlElement("extra")]
			public List<extra> extra;

			public material()
			{
				extra = new List<extra>();
			}
		}

		public class matrix : IXmlSerializable
		{
			[XmlAttribute]
			public string sid;

			public double[][] content;

			public matrix()
			{
				content = new double[4][];
				content[0] = new double[4];
				content[1] = new double[4];
				content[2] = new double[4];
				content[3] = new double[4];
				content[0][0] = 1.0;
				content[1][1] = 1.0;
				content[2][2] = 1.0;
				content[3][3] = 1.0;
			}

			public XmlSchema GetSchema()
			{
				throw new NotImplementedException();
			}

			public void ReadXml(XmlReader reader)
			{
				sid = reader.GetAttribute("sid");
				string[] array = reader.ReadInnerXml().Replace(".", CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				int num = 0;
				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < 4; j++)
					{
						content[j][i] = double.Parse(array[num++]);
					}
				}
			}

			public void WriteXml(XmlWriter writer)
			{
				if (sid != null && sid != "")
				{
					writer.WriteAttributeString("sid", sid);
				}
				string text = "";
				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < 4; j++)
					{
						text = text + content[j][i] + " ";
					}
				}
				text.Trim();
				text = text.Replace(",", ".");
				writer.WriteRaw(text);
			}
		}

		public class mesh
		{
			[XmlElement("source")]
			public List<source> source;

			public vertices vertices;

			[XmlElement("triangles")]
			public List<triangles> triangles;

			[XmlElement("extra")]
			public List<extra> extra;

			public mesh()
			{
				source = new List<source>();
				triangles = new List<triangles>();
				extra = new List<extra>();
			}
		}

		public class node
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			[DefaultValue(NodeType.NODE)]
			public NodeType type = NodeType.NODE;

			[XmlAttribute]
			[DefaultValue(null)]
			public List<string> layer;

			public asset asset;

			public matrix matrix;

			[XmlElement("instance_controller")]
			public List<instance_controller> instance_controller;

			[XmlElement("instance_geometry")]
			public List<instance_geometry> instance_geometry;

			[XmlElement("node")]
			public List<node> _node;

			[XmlElement("extra")]
			public List<extra> extra;

			public node()
			{
				instance_geometry = new List<instance_geometry>();
				_node = new List<node>();
				extra = new List<extra>();
			}

			public node(string name)
				: this()
			{
				this.name = name;
			}
		}

		public class p : IXmlSerializable
		{
			public List<ulong> content;

			public p()
			{
				content = new List<ulong>();
			}

			public XmlSchema GetSchema()
			{
				throw new NotImplementedException();
			}

			public void ReadXml(XmlReader reader)
			{
				string[] array = reader.ReadInnerXml().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string s in array)
				{
					content.Add(ulong.Parse(s));
				}
			}

			public void WriteXml(XmlWriter writer)
			{
				string text = "";
				foreach (ulong item in content)
				{
					text = text + item + " ";
				}
				text.Trim();
				writer.WriteRaw(text);
			}
		}

		public class param
		{
			[XmlAttribute]
			public string name;

			[XmlAttribute]
			public string sid;

			[XmlAttribute]
			public string semantic;

			[XmlAttribute]
			public string type;

			[XmlText]
			public string content;
		}

		public class profile_COMMON
		{
			public class _technique
			{
				public class _lambert
				{
					public common_color_or_texture_type emission;

					public common_color_or_texture_type ambient;

					public common_color_or_texture_type diffuse;

					public common_color_or_texture_type reflective;

					public common_float_or_param_type reflectivity;

					public common_transparent_type transparent;

					public common_float_or_param_type transparency;

					public common_float_or_param_type index_of_refraction;
				}

				public class _phong
				{
					public common_color_or_texture_type emission;

					public common_color_or_texture_type ambient;

					public common_color_or_texture_type diffuse;

					public common_color_or_texture_type specular;

					public common_float_or_param_type shininess;

					public common_color_or_texture_type reflective;

					public common_float_or_param_type reflectivity;

					public common_transparent_type transparent;

					public common_float_or_param_type transparency;

					public common_float_or_param_type index_of_refraction;
				}

				[XmlAttribute]
				public string id;

				[XmlAttribute]
				public string sid;

				public asset asset;

				public image image;

				public common_newparam_type newparam;

				public _lambert lambert;

				public _phong phong;

				[XmlElement("extra")]
				public List<extra> extra;

				public _technique()
				{
					extra = new List<extra>();
				}
			}

			[XmlAttribute]
			public string id;

			public asset asset;

			[XmlElement("image")]
			public List<image> image;

			[XmlElement("newparam")]
			public List<common_newparam_type> newparam;

			public _technique technique;

			[XmlElement("extra")]
			public List<extra> extra;

			public profile_COMMON()
			{
				extra = new List<extra>();
			}
		}

		public class skin
		{
			public class _joints
			{
				[XmlElement("input")]
				public List<InputLocal> input;

				[XmlElement("extra")]
				public List<extra> extra;

				public _joints()
				{
					input = new List<InputLocal>();
					extra = new List<extra>();
				}
			}

			public class _vertex_weights
			{
				public class _vcount
				{
					public List<ulong> content;

					public _vcount()
					{
						content = new List<ulong>();
					}

					public XmlSchema GetSchema()
					{
						throw new NotImplementedException();
					}

					public void ReadXml(XmlReader reader)
					{
						string[] array = reader.ReadInnerXml().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string s in array)
						{
							content.Add(ulong.Parse(s));
						}
					}

					public void WriteXml(XmlWriter writer)
					{
						string text = "";
						foreach (ulong item in content)
						{
							text = text + item + " ";
						}
						text.Trim();
						writer.WriteRaw(text);
					}
				}

				public class _v
				{
					public List<ulong> content;

					public _v()
					{
						content = new List<ulong>();
					}

					public XmlSchema GetSchema()
					{
						throw new NotImplementedException();
					}

					public void ReadXml(XmlReader reader)
					{
						string[] array = reader.ReadInnerXml().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string s in array)
						{
							content.Add(ulong.Parse(s));
						}
					}

					public void WriteXml(XmlWriter writer)
					{
						string text = "";
						foreach (ulong item in content)
						{
							text = text + item + " ";
						}
						text.Trim();
						writer.WriteRaw(text);
					}
				}

				[XmlAttribute]
				public ulong count;

				[XmlElement("input")]
				public List<InputLocalOffset> input;

				public _vcount vount;

				public _v v;

				[XmlElement("extra")]
				public List<extra> extra;

				public _vertex_weights()
				{
					input = new List<InputLocalOffset>();
					extra = new List<extra>();
				}
			}

			[XmlAttribute]
			public string source;

			public float4x4 bind_shape_matrix;

			[XmlElement("source")]
			public List<source> _source;

			public _joints joints;

			public _vertex_weights vertex_weights;

			[XmlElement("extra")]
			public List<extra> extra;

			public skin()
			{
				_source = new List<source>();
				extra = new List<extra>();
			}
		}

		public class source
		{
			public class _Name_array : IXmlSerializable
			{
				[XmlAttribute]
				public string id;

				[XmlAttribute]
				public string name;

				[XmlAttribute]
				public ulong count;

				public List<string> content;

				public _Name_array()
				{
					content = new List<string>();
				}

				public XmlSchema GetSchema()
				{
					throw new NotImplementedException();
				}

				public void ReadXml(XmlReader reader)
				{
					id = reader.GetAttribute("id");
					name = reader.GetAttribute("name");
					string attribute = reader.GetAttribute("count");
					if (attribute != null)
					{
						count = ulong.Parse(attribute);
					}
					string[] collection = reader.ReadInnerXml().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					content.AddRange(collection);
				}

				public void WriteXml(XmlWriter writer)
				{
					if (id != null && id != "")
					{
						writer.WriteAttributeString("id", id);
					}
					if (name != null && name != "")
					{
						writer.WriteAttributeString("name", name);
					}
					writer.WriteAttributeString("count", count.ToString());
					if (content.Count == 0)
					{
						return;
					}
					string text = "";
					foreach (string item in content)
					{
						text = text + item + " ";
					}
					text.Trim();
					writer.WriteRaw(text);
				}
			}

			public class _float_array : IXmlSerializable
			{
				[XmlAttribute]
				public string id;

				[XmlAttribute]
				public string name;

				[XmlAttribute]
				public ulong count;

				[XmlAttribute]
				public short digits;

				[XmlAttribute]
				public short magnitude;

				public List<double> content;

				public _float_array()
				{
					content = new List<double>();
				}

				public XmlSchema GetSchema()
				{
					throw new NotImplementedException();
				}

				public void ReadXml(XmlReader reader)
				{
					id = reader.GetAttribute("id");
					name = reader.GetAttribute("name");
					string attribute = reader.GetAttribute("count");
					if (attribute != null)
					{
						count = ulong.Parse(attribute);
					}
					attribute = reader.GetAttribute("digits");
					if (attribute != null)
					{
						digits = short.Parse(attribute);
					}
					attribute = reader.GetAttribute("magnitude");
					if (attribute != null)
					{
						magnitude = short.Parse(attribute);
					}
					string[] array = reader.ReadInnerXml().Replace(".", CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator).Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string s in array)
					{
						content.Add(double.Parse(s));
					}
				}

				public void WriteXml(XmlWriter writer)
				{
					count = (ulong)content.Count;
					if (id != null && id != "")
					{
						writer.WriteAttributeString("id", id);
					}
					if (name != null && name != "")
					{
						writer.WriteAttributeString("name", name);
					}
					writer.WriteAttributeString("count", count.ToString());
					if (digits != 0)
					{
						writer.WriteAttributeString("digits", digits.ToString());
					}
					if (magnitude != 0)
					{
						writer.WriteAttributeString("magnitude", magnitude.ToString());
					}
					if (content.Count == 0)
					{
						return;
					}
					string text = "";
					foreach (double item in content)
					{
						text = text + item + " ";
					}
					text.Trim();
					text = text.Replace(",", ".");
					writer.WriteRaw(text);
				}
			}

			[XmlType("technique_commonB")]
			public class _technique_common
			{
				public accessor accessor;
			}

			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			public _Name_array Name_array;

			public _float_array float_array;

			[XmlElement("technique_common")]
			public _technique_common technique_common;

			[XmlElement("technique")]
			public List<technique> technique;

			public source()
			{
				technique = new List<technique>();
			}
		}

		public class technique
		{
			[XmlAttribute]
			public string profile;
		}

		public class triangles
		{
			[XmlAttribute]
			public string name;

			[XmlAttribute]
			public ulong count;

			[XmlAttribute]
			public string material;

			[XmlElement("input")]
			public List<InputLocalOffset> input;

			[XmlElement("p")]
			public List<p> p;

			[XmlElement("extra")]
			public List<extra> extra;

			public triangles()
			{
				input = new List<InputLocalOffset>();
				p = new List<p>();
				extra = new List<extra>();
			}
		}

		public class vertices
		{
			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			[XmlElement("input")]
			public List<InputLocal> input;

			[XmlElement("extra")]
			public List<extra> extra;

			public vertices()
			{
				input = new List<InputLocal>();
				extra = new List<extra>();
			}
		}

		public class visual_scene
		{
			public class _evaluate_scene
			{
				public class _render
				{
					[XmlAttribute]
					public string camera_node;

					[XmlElement("layer")]
					public List<string> layer;

					public instance_effect instance_effect;

					public _render()
					{
						layer = new List<string>();
					}
				}

				[XmlAttribute]
				public string name;

				public List<_render> render;

				public _evaluate_scene()
				{
					render = new List<_render>();
				}
			}

			[XmlAttribute]
			public string id;

			[XmlAttribute]
			public string name;

			public asset asset;

			[XmlElement("node")]
			public List<node> node;

			[XmlElement("evaluate_scene")]
			public List<_evaluate_scene> evaluate_scene;

			[XmlElement("extra")]
			public List<extra> extra;

			public visual_scene()
			{
				node = new List<node>();
				evaluate_scene = new List<_evaluate_scene>();
				extra = new List<extra>();
			}

			public visual_scene(string id)
				: this()
			{
				this.id = id;
			}
		}

		public enum fx_modifier_enum_common
		{
			CONST,
			UNIFORM,
			VARYING,
			STATIC,
			VOLATILE,
			EXTERN,
			SHARED
		}

		public enum fx_opaque_enum
		{
			A_ONE,
			RGB_ZERO
		}

		public enum fx_sampler_filter_common
		{
			NONE,
			NEAREST,
			LINEAR,
			NEAREST_MIPMAP_NEAREST,
			LINEAR_MIPMAP_NEAREST,
			NEAREST_MIPMAP_LINEAR,
			LINEAR_MIPMAP_LINEAR
		}

		public enum fx_sampler_wrap_common
		{
			NONE,
			WRAP,
			MIRROR,
			CLAMP,
			BORDER
		}

		public enum fx_surface_face_enum
		{
			POSITIVE_X,
			NEGATIVE_X,
			POSITIVE_Y,
			NEGATIVE_Y,
			POSITIVE_Z,
			NEGATIVE_Z
		}

		public enum fx_surface_format_hint_channels_enum
		{
			RGB,
			RGBA,
			L,
			LA,
			D,
			XYZ,
			XYZW
		}

		public enum fx_surface_format_hint_precision_enum
		{
			LOW,
			MID,
			HIGH
		}

		public enum fx_surface_format_hint_range_enum
		{
			SNORM,
			UNORM,
			SINT,
			UINT,
			FLOAT
		}

		public enum fx_surface_format_hint_option_enum
		{
			SRGB_GAMMA,
			NORMALIZED3,
			NORMALIZED4,
			COMPRESSABLE
		}

		public enum fx_surface_type_enum
		{
			UNTYPED,
			[XmlEnum("1D")]
			_1D,
			[XmlEnum("2D")]
			_2D,
			[XmlEnum("3D")]
			_3D,
			RECT,
			CUBE,
			DEPTH
		}

		public enum NodeType
		{
			JOINT,
			NODE
		}

		public enum UpAxisType
		{
			X_UP,
			Y_UP,
			Z_UP
		}

		public COLLADA Content;

		public DAE()
		{
			Content = new COLLADA();
			Content.asset.contributor.Add(new asset._contributor
			{
				authoring_tool = "Every File Explorer"
			});
		}

		public DAE(byte[] Data)
		{
			Content = COLLADA.FromByteArray(Data);
		}

		public string GetSaveDefaultFileFilter()
		{
			return "COLLADA DAE File (*.dae)|*.dae";
		}

		public byte[] Write()
		{
			return Content.Write();
		}
	}
}
