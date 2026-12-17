using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class OBJ
	{
		public class OBJFace
		{
			public List<int> VertexIndieces;

			public List<int> NormalIndieces;

			public List<int> TexCoordIndieces;

			public string Material;

			public OBJFace()
			{
				VertexIndieces = new List<int>();
				NormalIndieces = new List<int>();
				TexCoordIndieces = new List<int>();
			}
		}

		public string MTLPath;

		public List<Vector3> Vertices;

		public List<Vector3> Normals;

		public List<Vector2> TexCoords;

		public List<OBJFace> Faces;

		public OBJ()
		{
			Vertices = new List<Vector3>();
			Normals = new List<Vector3>();
			TexCoords = new List<Vector2>();
			Faces = new List<OBJFace>();
		}

		public OBJ(byte[] Data)
		{
			CultureInfo provider = new CultureInfo("en-US");
			string material = null;
			Vertices = new List<Vector3>();
			Normals = new List<Vector3>();
			TexCoords = new List<Vector2>();
			Faces = new List<OBJFace>();
			TextReader textReader = new StreamReader(new MemoryStream(Data));
			string text;
			while ((text = textReader.ReadLine()) != null)
			{
				text = text.Trim();
				if (text.Length < 1 || text.StartsWith("#"))
				{
					continue;
				}
				string[] array = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length < 1)
				{
					continue;
				}
				switch (array[0])
				{
				case "mtllib":
					if (array.Length >= 2)
					{
						MTLPath = text.Substring(array[0].Length + 1).Trim();
					}
					break;
				case "usemtl":
					if (array.Length >= 2)
					{
						material = array[1];
					}
					break;
				case "v":
					if (array.Length >= 4)
					{
						float x2 = float.Parse(array[1], provider);
						float y2 = float.Parse(array[2], provider);
						float z2 = float.Parse(array[3], provider);
						Vertices.Add(new Vector3(x2, y2, z2));
					}
					break;
				case "vn":
					if (array.Length >= 4)
					{
						float x = float.Parse(array[1], provider);
						float y = float.Parse(array[2], provider);
						float z = float.Parse(array[3], provider);
						Normals.Add(new Vector3(x, y, z));
					}
					break;
				case "vt":
					if (array.Length >= 3)
					{
						float x3 = float.Parse(array[1], provider);
						float y3 = float.Parse(array[2], provider);
						TexCoords.Add(new Vector2(x3, y3));
					}
					break;
				case "f":
				{
					if (array.Length < 4)
					{
						break;
					}
					OBJFace oBJFace = new OBJFace
					{
						Material = material
					};
					for (int i = 0; i < array.Length - 1; i++)
					{
						string[] array2 = array[i + 1].Split('/');
						oBJFace.VertexIndieces.Add(int.Parse(array2[0]) - 1);
						if (array2.Length > 1)
						{
							if (array2[1] != "")
							{
								oBJFace.TexCoordIndieces.Add(int.Parse(array2[1]) - 1);
							}
							if (array2.Length > 2 && array2[2] != "")
							{
								oBJFace.NormalIndieces.Add(int.Parse(array2[2]) - 1);
							}
						}
					}
					Faces.Add(oBJFace);
					break;
				}
				}
			}
			textReader.Close();
		}

		public string GetSaveDefaultFileFilter()
		{
			return "Wavefront OBJ File (*.obj)|*.obj";
		}

		public byte[] Write()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("# Created by Every File Explorer");
			stringBuilder.AppendLine();
			if (MTLPath != null)
			{
				stringBuilder.AppendFormat("mtllib {0}\n", MTLPath);
			}
			stringBuilder.AppendLine();
			foreach (Vector3 vertex in Vertices)
			{
				stringBuilder.AppendFormat("v {0} {1} {2}\n", vertex.X.ToString().Replace(",", "."), vertex.Y.ToString().Replace(",", "."), vertex.Z.ToString().Replace(",", "."));
			}
			stringBuilder.AppendLine();
			foreach (Vector3 normal in Normals)
			{
				stringBuilder.AppendFormat("vn {0} {1} {2}\n", normal.X.ToString().Replace(",", "."), normal.Y.ToString().Replace(",", "."), normal.Z.ToString().Replace(",", "."));
			}
			stringBuilder.AppendLine();
			foreach (Vector2 texCoord in TexCoords)
			{
				stringBuilder.AppendFormat("vt {0} {1}\n", texCoord.X.ToString().Replace(",", "."), texCoord.Y.ToString().Replace(",", "."));
			}
			stringBuilder.AppendLine();
			string text = null;
			foreach (OBJFace face in Faces)
			{
				bool flag = face.VertexIndieces.Count != 0;
				bool flag2 = face.NormalIndieces.Count != 0 && face.NormalIndieces.Count == face.VertexIndieces.Count;
				bool flag3 = face.TexCoordIndieces.Count != 0 && face.TexCoordIndieces.Count == face.VertexIndieces.Count;
				if (!flag)
				{
					throw new Exception("Face has no vertex entries!");
				}
				if (text != face.Material)
				{
					stringBuilder.AppendFormat("usemtl {0}\n", face.Material);
					stringBuilder.AppendLine();
					text = face.Material;
				}
				stringBuilder.Append("f");
				int count = face.VertexIndieces.Count;
				for (int i = 0; i < count; i++)
				{
					if (flag && flag2 && flag3)
					{
						stringBuilder.AppendFormat(" {0}/{1}/{2}", face.VertexIndieces[i] + 1, face.TexCoordIndieces[i] + 1, face.NormalIndieces[i] + 1);
					}
					else if (flag && flag3)
					{
						stringBuilder.AppendFormat(" {0}/{1}", face.VertexIndieces[i] + 1, face.TexCoordIndieces[i] + 1);
					}
					else if (flag && flag2)
					{
						stringBuilder.AppendFormat(" {0}//{1}", face.VertexIndieces[i] + 1, face.NormalIndieces[i] + 1);
					}
					else
					{
						stringBuilder.AppendFormat(" {0}", face.VertexIndieces[i] + 1);
					}
				}
				stringBuilder.AppendLine();
			}
			string s = stringBuilder.ToString();
			return Encoding.ASCII.GetBytes(s);
		}
	}
}
