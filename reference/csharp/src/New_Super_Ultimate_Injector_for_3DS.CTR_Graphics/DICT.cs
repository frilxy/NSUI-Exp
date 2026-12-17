using System.Collections.Generic;
using System.Text;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class DICT
	{
		public class Node
		{
			public uint RefBit;

			public ushort LeftIndex;

			public ushort RightIndex;

			public uint NameOffset;

			public uint DataOffset;

			public string Name;

			public Node()
			{
			}

			public Node(EndianBinaryReader er)
			{
				RefBit = er.ReadUInt32();
				LeftIndex = er.ReadUInt16();
				RightIndex = er.ReadUInt16();
				NameOffset = er.ReadUInt32();
				if (NameOffset != 0)
				{
					NameOffset += (uint)((int)er.BaseStream.Position - 4);
				}
				DataOffset = er.ReadUInt32();
				if (DataOffset != 0)
				{
					DataOffset += (uint)((int)er.BaseStream.Position - 4);
				}
				if (NameOffset != 0)
				{
					long position = er.BaseStream.Position;
					er.BaseStream.Position = NameOffset;
					Name = er.ReadStringNT(Encoding.ASCII);
					er.BaseStream.Position = position;
				}
			}

			public void Write(EndianBinaryWriter er, CGFXWriterContext c)
			{
				er.Write(RefBit);
				er.Write(LeftIndex);
				er.Write(RightIndex);
				if (Name != null)
				{
					c.WriteStringReference(Name, er);
				}
				else
				{
					er.Write(0u);
				}
				er.Write(0u);
			}

			public override string ToString()
			{
				return Name;
			}
		}

		private string Signature;

		private uint SectionSize;

		private uint NrEntries;

		private Node RootNode;

		private List<Node> Entries;

		public int Count => Entries.Count;

		public Node this[int index]
		{
			get
			{
				return Entries[index];
			}
			set
			{
				Entries[index] = value;
				RegenerateTree();
			}
		}

		public Node this[string index]
		{
			get
			{
				return Entries[IndexOf(index)];
			}
			set
			{
				Entries[IndexOf(index)] = value;
				RegenerateTree();
			}
		}

		public DICT()
		{
			Signature = "DICT";
			RootNode = new Node();
			Entries = new List<Node>();
		}

		public DICT(EndianBinaryReader er)
		{
			Signature = er.ReadString(Encoding.ASCII, 4);
			if (Signature != "DICT")
			{
				throw new SignatureNotCorrectException(Signature, "DICT", er.BaseStream.Position);
			}
			SectionSize = er.ReadUInt32();
			NrEntries = er.ReadUInt32();
			RootNode = new Node(er);
			Entries = new List<Node>();
			for (int i = 0; i < NrEntries; i++)
			{
				Entries.Add(new Node(er));
			}
		}

		public void Write(EndianBinaryWriter er, CGFXWriterContext c)
		{
			long position = er.BaseStream.Position;
			er.Write(Signature, Encoding.ASCII, nullTerminated: false);
			er.Write(0u);
			er.Write((uint)Entries.Count);
			RootNode.Write(er, c);
			foreach (Node entry in Entries)
			{
				entry.Write(er, c);
			}
			long position2 = er.BaseStream.Position;
			er.BaseStream.Position = position + 4;
			er.Write((uint)(position2 - position));
			er.BaseStream.Position = position2;
		}

		public int IndexOf(uint Offset)
		{
			for (int i = 0; i < NrEntries; i++)
			{
				if (Entries[i].DataOffset == Offset)
				{
					return i;
				}
			}
			return -1;
		}

		public int IndexOf(string Name)
		{
			for (int i = 0; i < NrEntries; i++)
			{
				if (Entries[i].Name == Name)
				{
					return i;
				}
			}
			return -1;
		}

		public void Add(string Name)
		{
			Entries.Add(new Node
			{
				Name = Name
			});
			NrEntries = (uint)Entries.Count;
			RegenerateTree();
		}

		public void Remove(Node Entry)
		{
			Entries.Remove(Entry);
			NrEntries = (uint)Entries.Count;
			RegenerateTree();
		}

		public void RemoveAt(int Index)
		{
			Entries.RemoveAt(Index);
			RegenerateTree();
		}

		private void RegenerateTree()
		{
			List<string> list = new List<string>();
			foreach (Node entry in Entries)
			{
				list.Add(entry.Name);
			}
			PatriciaTreeGenerator patriciaTreeGenerator = PatriciaTreeGenerator.Generate(list.ToArray());
			bool flag = true;
			PatriciaTreeGenerator.PatTreeNode[] treeNodes = patriciaTreeGenerator.TreeNodes;
			foreach (PatriciaTreeGenerator.PatTreeNode patTreeNode in treeNodes)
			{
				if (flag)
				{
					patTreeNode.idxEntry = -1;
					RootNode.LeftIndex = (ushort)(patTreeNode.left.idxEntry + 1);
					RootNode.RightIndex = (ushort)(patTreeNode.right.idxEntry + 1);
					RootNode.RefBit = uint.MaxValue;
					flag = false;
				}
				else
				{
					Entries[patTreeNode.idxEntry].LeftIndex = (ushort)(patTreeNode.left.idxEntry + 1);
					Entries[patTreeNode.idxEntry].RightIndex = (ushort)(patTreeNode.right.idxEntry + 1);
					Entries[patTreeNode.idxEntry].RefBit = patTreeNode.refbit;
				}
			}
		}
	}
}
