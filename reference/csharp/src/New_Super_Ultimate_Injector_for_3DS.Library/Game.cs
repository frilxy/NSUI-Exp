using System;
using System.Xml.Serialization;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	[Serializable]
	public class Game
	{
		[XmlElement("Name")]
		public string Name { get; set; }

		[XmlElement("Publisher")]
		public string Publisher { get; set; }

		[XmlElement("Year")]
		public string Year { get; set; }

		[XmlElement("ProductCode")]
		public string ProductCode { get; set; }

		[XmlElement("TitleID")]
		public string TitleID { get; set; }

		[XmlIgnore]
		public string Size { get; set; }

		[XmlIgnore]
		public string UIPFile { get; set; }

		[XmlIgnore]
		public string IconFile { get; set; }

		[XmlIgnore]
		public Platform Platform { get; set; }
	}
}
