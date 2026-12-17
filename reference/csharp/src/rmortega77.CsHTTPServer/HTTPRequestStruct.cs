using System.Collections;

namespace rmortega77.CsHTTPServer
{
	public struct HTTPRequestStruct
	{
		public string Method;

		public string URL;

		public string Version;

		public Hashtable Args;

		public bool Execute;

		public Hashtable Headers;

		public int BodySize;

		public byte[] BodyData;
	}
}
