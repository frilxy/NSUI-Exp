using System;
using System.Collections.Generic;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	internal class PatriciaTreeGenerator
	{
		public class PatTreeNode
		{
			public uint refbit;

			public PatTreeNode left;

			public PatTreeNode right;

			public int idxEntry;

			public string name;

			public override string ToString()
			{
				return name;
			}
		}

		private List<PatTreeNode> Nodes = new List<PatTreeNode>();

		private int StringLength;

		public PatTreeNode[] TreeNodes => Nodes.ToArray();

		public PatriciaTreeGenerator(int StringLength)
		{
			this.StringLength = StringLength;
			AddRootPatTreeNode();
		}

		private PatTreeNode AddRootPatTreeNode()
		{
			PatTreeNode patTreeNode = new PatTreeNode();
			patTreeNode.refbit = (uint)(StringLength * 8 - 1);
			patTreeNode.left = patTreeNode;
			patTreeNode.right = patTreeNode;
			patTreeNode.idxEntry = 0;
			patTreeNode.name = new string('\0', StringLength);
			Nodes.Add(patTreeNode);
			return patTreeNode;
		}

		public PatTreeNode AddPatTreeNode(string Name, int Index)
		{
			Name = Name.PadRight(StringLength, '\0');
			PatTreeNode patTreeNode = new PatTreeNode();
			patTreeNode.name = Name;
			PatTreeNode patTreeNode2 = Nodes[0];
			PatTreeNode patTreeNode3 = patTreeNode2.left;
			uint num = (uint)(StringLength * 8 - 1);
			while (patTreeNode2.refbit > patTreeNode3.refbit)
			{
				patTreeNode2 = patTreeNode3;
				patTreeNode3 = (GetBit(Name, patTreeNode3.refbit) ? patTreeNode3.right : patTreeNode3.left);
			}
			while (GetBit(patTreeNode3.name, num) == GetBit(Name, num))
			{
				num--;
			}
			patTreeNode2 = Nodes[0];
			patTreeNode3 = patTreeNode2.left;
			while (patTreeNode2.refbit > patTreeNode3.refbit && patTreeNode3.refbit > num)
			{
				patTreeNode2 = patTreeNode3;
				patTreeNode3 = (GetBit(Name, patTreeNode3.refbit) ? patTreeNode3.right : patTreeNode3.left);
			}
			patTreeNode.refbit = num;
			patTreeNode.left = (GetBit(Name, patTreeNode.refbit) ? patTreeNode3 : patTreeNode);
			patTreeNode.right = (GetBit(Name, patTreeNode.refbit) ? patTreeNode : patTreeNode3);
			if (GetBit(Name, patTreeNode2.refbit))
			{
				patTreeNode2.right = patTreeNode;
			}
			else
			{
				patTreeNode2.left = patTreeNode;
			}
			patTreeNode.idxEntry = Index;
			Nodes.Add(patTreeNode);
			return patTreeNode;
		}

		private static bool GetBit(string name, uint bit)
		{
			if (name == null || bit / 8 >= name.Length)
			{
				throw new ArgumentException();
			}
			return (((int)name[(int)bit / 8] >> (int)(bit & 7)) & 1) == 1;
		}

		public void Sort()
		{
			SortedDictionary<string, PatTreeNode> sortedDictionary = new SortedDictionary<string, PatTreeNode>();
			foreach (PatTreeNode node in Nodes)
			{
				if (!(node.name.TrimEnd(default(char)) == ""))
				{
					sortedDictionary.Add(node.name.TrimEnd(default(char)), node);
				}
			}
			List<PatTreeNode> list = new List<PatTreeNode>();
			foreach (PatTreeNode value in sortedDictionary.Values)
			{
				list.Add(value);
			}
			List<PatTreeNode> list2 = new List<PatTreeNode>();
			for (int i = 0; i < Nodes.Count - 1; i++)
			{
				int index = -1;
				int num = -1;
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].name.TrimEnd(default(char)).Length > num)
					{
						index = j;
						num = list[j].name.TrimEnd(default(char)).Length;
					}
				}
				list2.Add(list[index]);
				list.RemoveAt(index);
			}
			list2.Insert(0, Nodes[0]);
			Nodes = list2;
		}

		public static PatriciaTreeGenerator Generate(string[] Names)
		{
			int num = 0;
			foreach (string text in Names)
			{
				if (text.Length > num)
				{
					num = text.Length;
				}
			}
			PatriciaTreeGenerator patriciaTreeGenerator = new PatriciaTreeGenerator(num);
			for (int j = 0; j < Names.Length; j++)
			{
				patriciaTreeGenerator.AddPatTreeNode(Names[j], j);
			}
			patriciaTreeGenerator.Sort();
			return patriciaTreeGenerator;
		}
	}
}
