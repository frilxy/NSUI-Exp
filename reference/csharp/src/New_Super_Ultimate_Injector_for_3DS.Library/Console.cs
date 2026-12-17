using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	[Serializable]
	public class Console
	{
		[XmlIgnore]
		public Platform Platform;

		[XmlElement("Name")]
		public string Name { get; set; }

		[XmlArray("Games")]
		[XmlArrayItem("Game", typeof(Game))]
		public List<Game> Games { get; set; }

		public Console()
		{
		}

		public Console(string name, Platform platform, List<Game> games)
		{
			Name = name;
			Platform = platform;
			Games = games;
		}
	}
}
