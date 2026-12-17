using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class MTL
	{
		public class MTLMaterial
		{
			public string Name;

			public Color DiffuseColor;

			public Color AmbientColor;

			public Color SpecularColor;

			public float Alpha = 1f;

			public string DiffuseMapPath;

			public MTLMaterial(string Name)
			{
				this.Name = Name;
			}

			public override string ToString()
			{
				return Name;
			}
		}

		public List<MTLMaterial> Materials;

		public MTL()
		{
			Materials = new List<MTLMaterial>();
		}

		public MTL(byte[] Data)
		{
			CultureInfo provider = new CultureInfo("en-US");
			Materials = new List<MTLMaterial>();
			MTLMaterial mTLMaterial = null;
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
				case "newmtl":
					if (array.Length >= 2)
					{
						if (mTLMaterial != null)
						{
							Materials.Add(mTLMaterial);
						}
						mTLMaterial = new MTLMaterial(array[1]);
					}
					break;
				case "Ka":
					if (array.Length >= 4)
					{
						float num4 = float.Parse(array[1], provider);
						float num5 = float.Parse(array[2], provider);
						float num6 = float.Parse(array[3], provider);
						mTLMaterial.AmbientColor = Color.FromArgb((int)(num4 * 255f), (int)(num5 * 255f), (int)(num6 * 255f));
					}
					break;
				case "Kd":
					if (array.Length >= 4)
					{
						float num7 = float.Parse(array[1], provider);
						float num8 = float.Parse(array[2], provider);
						float num9 = float.Parse(array[3], provider);
						mTLMaterial.DiffuseColor = Color.FromArgb((int)(num7 * 255f), (int)(num8 * 255f), (int)(num9 * 255f));
					}
					break;
				case "Ks":
					if (array.Length >= 4)
					{
						float num = float.Parse(array[1], provider);
						float num2 = float.Parse(array[2], provider);
						float num3 = float.Parse(array[3], provider);
						mTLMaterial.SpecularColor = Color.FromArgb((int)(num * 255f), (int)(num2 * 255f), (int)(num3 * 255f));
					}
					break;
				case "d":
					if (array.Length >= 2)
					{
						mTLMaterial.Alpha = float.Parse(array[1], provider);
					}
					break;
				case "map_Kd":
					mTLMaterial.DiffuseMapPath = text.Substring(array[0].Length + 1).Trim();
					break;
				}
			}
			if (mTLMaterial != null && !Materials.Contains(mTLMaterial))
			{
				Materials.Add(mTLMaterial);
			}
			textReader.Close();
		}

		public string GetSaveDefaultFileFilter()
		{
			return "Material Library (*.mtl)|*.mtl";
		}

		public byte[] Write()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("# Created by Every File Explorer");
			stringBuilder.AppendLine();
			foreach (MTLMaterial material in Materials)
			{
				stringBuilder.AppendFormat("newmtl {0}\n", material.Name);
				stringBuilder.AppendFormat("Ka {0} {1} {2}\n", ((float)(int)material.AmbientColor.R / 255f).ToString().Replace(",", "."), ((float)(int)material.AmbientColor.G / 255f).ToString().Replace(",", "."), ((float)(int)material.AmbientColor.B / 255f).ToString().Replace(",", "."));
				stringBuilder.AppendFormat("Kd {0} {1} {2}\n", ((float)(int)material.DiffuseColor.R / 255f).ToString().Replace(",", "."), ((float)(int)material.DiffuseColor.G / 255f).ToString().Replace(",", "."), ((float)(int)material.DiffuseColor.B / 255f).ToString().Replace(",", "."));
				stringBuilder.AppendFormat("Ks {0} {1} {2}\n", ((float)(int)material.SpecularColor.R / 255f).ToString().Replace(",", "."), ((float)(int)material.SpecularColor.G / 255f).ToString().Replace(",", "."), ((float)(int)material.SpecularColor.B / 255f).ToString().Replace(",", "."));
				stringBuilder.AppendFormat("d {0}\n", material.Alpha.ToString().Replace(",", "."));
				if (material.DiffuseMapPath != null)
				{
					stringBuilder.AppendFormat("map_Kd {0}\n", material.DiffuseMapPath);
				}
				stringBuilder.AppendLine();
			}
			string s = stringBuilder.ToString();
			return Encoding.ASCII.GetBytes(s);
		}

		public MTLMaterial GetMaterialByName(string Name)
		{
			foreach (MTLMaterial material in Materials)
			{
				if (material.Name == Name)
				{
					return material;
				}
			}
			return null;
		}
	}
}
