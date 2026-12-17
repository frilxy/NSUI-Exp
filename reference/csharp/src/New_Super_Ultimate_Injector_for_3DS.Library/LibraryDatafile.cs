using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	[Serializable]
	[XmlRoot("NSUILibrary")]
	public class LibraryDatafile
	{
		[XmlArray("Consoles")]
		[XmlArrayItem("Console", typeof(Console))]
		public List<Console> Consoles { get; set; }

		public LibraryDatafile()
		{
		}

		public LibraryDatafile(bool initialize)
		{
			if (!initialize)
			{
				return;
			}
			Consoles = new List<Console>();
			foreach (Platform value in Enum.GetValues(typeof(Platform)))
			{
				Consoles.Add(new Console(PlatformCommonUtils.GetConsoleNameFromPlatform(value), value, new List<Game>()));
			}
		}

		public void CompleteStructure()
		{
			foreach (Platform value in Enum.GetValues(typeof(Platform)))
			{
				if (!IsPlatformPresent(value))
				{
					Consoles.Add(new Console(PlatformCommonUtils.GetConsoleNameFromPlatform(value), value, new List<Game>()));
				}
			}
		}

		private bool IsPlatformPresent(Platform platform)
		{
			foreach (Console console in Consoles)
			{
				if (console.Platform == platform)
				{
					return true;
				}
			}
			return false;
		}

		public void FixConsolesPlatform()
		{
			foreach (Console console in Consoles)
			{
				console.Platform = PlatformCommonUtils.GetConsolePlatformFromName(console.Name);
			}
		}
	}
}
