using System.IO;
using System.Text;

namespace rmortega77.CsHTTPServer
{
	public class MyServer : CsHTTPServer
	{
		public string Folder;

		public MyServer()
		{
			Folder = "c:\\www";
		}

		public MyServer(int thePort, string theFolder)
			: base(thePort)
		{
			Folder = theFolder;
		}

		public override void OnResponse(ref HTTPRequestStruct rq, ref HTTPResponseStruct rp)
		{
			// NSUI-exp: solo se sirven /pushN.cia de la carpeta de envío; nada de listados ni rutas con "..".
			if (!System.Text.RegularExpressions.Regex.IsMatch(rq.URL ?? "", "^/push[0-9]{1,3}\\.cia$"))
			{
				rp.status = 404;
				rp.BodyData = Encoding.ASCII.GetBytes("Not found");
				return;
			}
			string text = Folder + rq.URL.Replace("/", "\\");
			if (Directory.Exists(text))
			{
				if (!File.Exists(text + "default.htm"))
				{
					string[] directories = Directory.GetDirectories(text);
					string[] files = Directory.GetFiles(text);
					string text2 = "<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">\n";
					text2 += "<HTML><HEAD>\n";
					text2 += "<META http-equiv=Content-Type content=\"text/html; charset=windows-1252\">\n";
					text2 += "</HEAD>\n";
					text2 += "<BODY><p>Folder listing, to do not see this add a 'default.htm' document\n<p>\n";
					for (int i = 0; i < directories.Length; i++)
					{
						text2 = text2 + "<br><a href = \"" + rq.URL + Path.GetFileName(directories[i]) + "/\">[" + Path.GetFileName(directories[i]) + "]</a>\n";
					}
					for (int j = 0; j < files.Length; j++)
					{
						text2 = text2 + "<br><a href = \"" + rq.URL + Path.GetFileName(files[j]) + "\">" + Path.GetFileName(files[j]) + "</a>\n";
					}
					text2 += "</BODY></HTML>\n";
					rp.BodyData = Encoding.ASCII.GetBytes(text2);
					return;
				}
				text += "\\default.htm";
			}
			if (File.Exists(text))
			{
				FileStream fileStream = new FileStream(text, FileMode.Open);
				rp.Headers["Content-type"] = "application / octet - stream";
				rp.Headers["Content-Length"] = fileStream.Length.ToString();
				rp.fs = fileStream;
			}
			else
			{
				rp.status = 404;
				string text3 = "<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">\n";
				text3 += "<HTML><HEAD>\n";
				text3 += "<META http-equiv=Content-Type content=\"text/html; charset=windows-1252\">\n";
				text3 += "</HEAD>\n";
				text3 += "<BODY>File not found!!</BODY></HTML>\n";
				rp.BodyData = Encoding.ASCII.GetBytes(text3);
			}
		}
	}
}
