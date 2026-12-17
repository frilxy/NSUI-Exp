using System.Xml.Serialization;

public enum Platform
{
	[XmlEnum(Name = "PLATFORM_NES")]
	PLATFORM_NES,
	[XmlEnum(Name = "PLATFORM_FDS")]
	PLATFORM_FDS,
	[XmlEnum(Name = "PLATFORM_SNES")]
	PLATFORM_SNES,
	[XmlEnum(Name = "PLATFORM_GB")]
	PLATFORM_GB,
	[XmlEnum(Name = "PLATFORM_GBC")]
	PLATFORM_GBC,
	[XmlEnum(Name = "PLATFORM_GBA")]
	PLATFORM_GBA,
	[XmlEnum(Name = "PLATFORM_GEN")]
	PLATFORM_GEN,
	[XmlEnum(Name = "PLATFORM_GG")]
	PLATFORM_GG,
	[XmlEnum(Name = "PLATFORM_PCE")]
	PLATFORM_PCE,
	[XmlEnum(Name = "PLATFORM_WEB")]
	PLATFORM_WEB,
	[XmlEnum(Name = "PLATFORM_VIDEO")]
	PLATFORM_VIDEO
}
