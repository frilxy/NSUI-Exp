using System.Collections;
using System.IO;

namespace rmortega77.CsHTTPServer
{
	public struct HTTPResponseStruct
	{
		public int status;

		public string version;

		public Hashtable Headers;

		public int BodySize;

		public byte[] BodyData;

		public FileStream fs;
	}
}
