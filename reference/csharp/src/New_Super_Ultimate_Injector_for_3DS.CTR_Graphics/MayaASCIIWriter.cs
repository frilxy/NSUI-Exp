using System.IO;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class MayaASCIIWriter
	{
		private StringWriter mWriter;

		public MayaASCIIWriter()
		{
			mWriter = new StringWriter();
			WriteComment("Maya ASCII 3.0 scene");
			WriteComment("Created by Every File Explorer");
			mWriter.WriteLine();
			BeginStatement("requires");
			WriteArgument("maya", "\"3.0\"");
			EndStatement();
			BeginStatement("currentUnit");
			WriteArgument("-l", "centimeter");
			WriteArgument("-a", "degree");
			WriteArgument("-t", "film");
			EndStatement();
		}

		public void WriteComment(string comment)
		{
			mWriter.WriteLine("//" + comment);
		}

		public void BeginStatement(string keyword)
		{
			mWriter.Write(keyword);
		}

		public void WriteArgument(int val)
		{
			WriteArgument(val.ToString());
		}

		public void WriteArgument(float val)
		{
			WriteArgument(val.ToString().Replace(",", "."));
		}

		public void WriteArgument(string arg)
		{
			mWriter.Write(" " + arg);
		}

		public void WriteArgument(string arg, int val)
		{
			WriteArgument(arg, val.ToString());
		}

		public void WriteArgument(string arg, float val)
		{
			WriteArgument(arg, val.ToString().Replace(",", "."));
		}

		public void WriteArgument(string arg, string val)
		{
			mWriter.Write(" " + arg + " " + val);
		}

		public void EndStatement()
		{
			mWriter.WriteLine(";");
		}

		public void CreateNode(string Type, string Name)
		{
			CreateNode(Type, Name, null, Shared: false, SkipSelect: false);
		}

		public void CreateNode(string Type, string Name, bool Shared)
		{
			CreateNode(Type, Name, null, Shared, SkipSelect: false);
		}

		public void CreateNode(string Type, string Name, string Parent)
		{
			CreateNode(Type, Name, Parent, Shared: false, SkipSelect: false);
		}

		public void CreateNode(string Type, string Name, string Parent, bool Shared)
		{
			CreateNode(Type, Name, Parent, Shared, SkipSelect: false);
		}

		public void CreateNode(string Type, string Name, string Parent, bool Shared, bool SkipSelect)
		{
			BeginStatement("createNode");
			WriteArgument(Type);
			WriteArgument("-n", "\"" + Name + "\"");
			if (Parent != null)
			{
				WriteArgument("-p", "\"" + Parent + "\"");
			}
			if (Shared)
			{
				WriteArgument("-s");
			}
			if (SkipSelect)
			{
				WriteArgument("-ss");
			}
			EndStatement();
		}

		public void ConnectAttribute(string FirstNode, string SecondNode)
		{
			ConnectAttribute(FirstNode, SecondNode, NextAvailable: false);
		}

		public void ConnectAttribute(string FirstNode, string SecondNode, bool NextAvailable)
		{
			BeginStatement("connectAttr");
			WriteArgument("\"" + FirstNode + "\"");
			WriteArgument("\"" + SecondNode + "\"");
			if (NextAvailable)
			{
				WriteArgument("-na");
			}
			EndStatement();
		}

		public string Close()
		{
			mWriter.Flush();
			string result = mWriter.ToString();
			mWriter.Close();
			return result;
		}
	}
}
