using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Boop.NetUtil
{
	internal class IPv4
	{
		public struct MacIpPair
		{
			public string MacAddress;

			public string IpAddress;
		}

		public static int iIPIndex = -1;

		public static readonly List<string> Nontendo = new List<string>
		{
			"E84ECE", "E0E751", "E00C7F", "D86BF7", "CCFB65", "CC9E00", "B8AE6E", "A4C0E1", "A45C27", "9CE635",
			"98B6E9", "8CCDE8", "8C56C5", "7CBB8A", "78A2A0", "58BDA3", "40F407", "40D28A", "34AF2C", "2C10C1",
			"182A7B", "002709", "002659", "0025A0", "0024F3", "002444", "00241E", "0023CC", "002331", "0022D7",
			"0022AA", "00224C", "0021BD", "002147", "001FC5", "001F32", "001EA9", "001E35", "001DBC", "001CBE",
			"001BEA", "001B7A", "001AE9", "0019FD", "00191D", "0017AB", "001656", "0009BF"
		};

		public static string Local => (from ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList.DefaultIfEmpty(IPAddress.Loopback)
			where ip.AddressFamily == AddressFamily.InterNetwork
			select ip).ElementAt(iIPIndex).ToString();

		private static List<MacIpPair> GetAllMacAddressesAndIppairs()
		{
			List<MacIpPair> list = new List<MacIpPair>();
			Process process = new Process();
			process.StartInfo.FileName = "arp";
			process.StartInfo.Arguments = "-a ";
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.CreateNoWindow = true;
			process.Start();
			string input = process.StandardOutput.ReadToEnd();
			string pattern = "(?<ip>([0-9]{1,3}\\.?){4})\\s*(?<mac>([a-f0-9]{2}-?){6})";
			foreach (Match item in Regex.Matches(input, pattern, RegexOptions.IgnoreCase))
			{
				list.Add(new MacIpPair
				{
					MacAddress = item.Groups["mac"].Value,
					IpAddress = item.Groups["ip"].Value
				});
			}
			return list;
		}

		public static string GetFirst3DS()
		{
			foreach (MacIpPair allMacAddressesAndIppair in GetAllMacAddressesAndIppairs())
			{
				string text = "";
				text = allMacAddressesAndIppair.MacAddress.Replace("-", "");
				text = text.Substring(0, 6);
				text = text.ToUpper();
				if (Nontendo.Contains(text))
				{
					return allMacAddressesAndIppair.IpAddress;
				}
			}
			return "";
		}

		public static bool Validate(string ipString)
		{
			if (ipString == "0.0.0.0" || ipString == "127.0.0.1")
			{
				return false;
			}
			return new Regex("^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$").IsMatch(ipString);
		}
	}
}
