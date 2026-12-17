using System;
using System.Collections;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web;

namespace rmortega77.CsHTTPServer
{
	public class CsHTTPRequest
	{
		private TcpClient client;

		private RState ParserState;

		private HTTPRequestStruct HTTPRequest;

		private HTTPResponseStruct HTTPResponse;

		private byte[] myReadBuffer;

		private CsHTTPServer Parent;

		public CsHTTPRequest(TcpClient client, CsHTTPServer Parent)
		{
			this.client = client;
			this.Parent = Parent;
			HTTPResponse.BodySize = 0;
		}

		public void Process()
		{
			myReadBuffer = new byte[client.ReceiveBufferSize];
			string text = "";
			int num = 0;
			Parent.WriteLog("Connection accepted. Buffer: " + client.ReceiveBufferSize);
			NetworkStream stream = client.GetStream();
			string text2 = "";
			string text3 = "";
			try
			{
				int num2 = 0;
				do
				{
					num = stream.Read(myReadBuffer, 0, myReadBuffer.Length);
					text += Encoding.ASCII.GetString(myReadBuffer, 0, num);
					int num3 = 0;
					do
					{
						switch (ParserState)
						{
						case RState.METHOD:
							if (myReadBuffer[num3] != 32)
							{
								ref string method = ref HTTPRequest.Method;
								string obj2 = method;
								char c = (char)myReadBuffer[num3++];
								method = obj2 + c;
							}
							else
							{
								num3++;
								ParserState = RState.URL;
							}
							break;
						case RState.URL:
							if (myReadBuffer[num3] == 63)
							{
								num3++;
								text3 = "";
								HTTPRequest.Execute = true;
								HTTPRequest.Args = new Hashtable();
								ParserState = RState.URLPARM;
							}
							else if (myReadBuffer[num3] != 32)
							{
								ref string uRL = ref HTTPRequest.URL;
								string obj = uRL;
								char c = (char)myReadBuffer[num3++];
								uRL = obj + c;
							}
							else
							{
								num3++;
								HTTPRequest.URL = HttpUtility.UrlDecode(HTTPRequest.URL);
								ParserState = RState.VERSION;
							}
							break;
						case RState.URLPARM:
							if (myReadBuffer[num3] == 61)
							{
								num3++;
								text2 = "";
								ParserState = RState.URLVALUE;
							}
							else if (myReadBuffer[num3] == 32)
							{
								num3++;
								HTTPRequest.URL = HttpUtility.UrlDecode(HTTPRequest.URL);
								ParserState = RState.VERSION;
							}
							else
							{
								string text6 = text3;
								char c = (char)myReadBuffer[num3++];
								text3 = text6 + c;
							}
							break;
						case RState.URLVALUE:
							if (myReadBuffer[num3] == 38)
							{
								num3++;
								text3 = HttpUtility.UrlDecode(text3);
								text2 = HttpUtility.UrlDecode(text2);
								HTTPRequest.Args[text3] = ((HTTPRequest.Args[text3] != null) ? string.Concat(HTTPRequest.Args[text3], ", ", text2) : text2);
								text3 = "";
								ParserState = RState.URLPARM;
							}
							else if (myReadBuffer[num3] == 32)
							{
								num3++;
								text3 = HttpUtility.UrlDecode(text3);
								text2 = HttpUtility.UrlDecode(text2);
								HTTPRequest.Args[text3] = ((HTTPRequest.Args[text3] != null) ? string.Concat(HTTPRequest.Args[text3], ", ", text2) : text2);
								HTTPRequest.URL = HttpUtility.UrlDecode(HTTPRequest.URL);
								ParserState = RState.VERSION;
							}
							else
							{
								string text5 = text2;
								char c = (char)myReadBuffer[num3++];
								text2 = text5 + c;
							}
							break;
						case RState.VERSION:
							if (myReadBuffer[num3] == 13)
							{
								num3++;
							}
							else if (myReadBuffer[num3] != 10)
							{
								ref string version = ref HTTPRequest.Version;
								string obj3 = version;
								char c = (char)myReadBuffer[num3++];
								version = obj3 + c;
							}
							else
							{
								num3++;
								text3 = "";
								HTTPRequest.Headers = new Hashtable();
								ParserState = RState.HEADERKEY;
							}
							break;
						case RState.HEADERKEY:
							if (myReadBuffer[num3] == 13)
							{
								num3++;
							}
							else if (myReadBuffer[num3] == 10)
							{
								num3++;
								if (HTTPRequest.Headers["Content-Length"] != null)
								{
									HTTPRequest.BodySize = Convert.ToInt32(HTTPRequest.Headers["Content-Length"]);
									HTTPRequest.BodyData = new byte[HTTPRequest.BodySize];
									ParserState = RState.BODY;
								}
								else
								{
									ParserState = RState.OK;
								}
							}
							else if (myReadBuffer[num3] == 58)
							{
								num3++;
							}
							else if (myReadBuffer[num3] != 32)
							{
								string text7 = text3;
								char c = (char)myReadBuffer[num3++];
								text3 = text7 + c;
							}
							else
							{
								num3++;
								text2 = "";
								ParserState = RState.HEADERVALUE;
							}
							break;
						case RState.HEADERVALUE:
							if (myReadBuffer[num3] == 13)
							{
								num3++;
							}
							else if (myReadBuffer[num3] != 10)
							{
								string text4 = text2;
								char c = (char)myReadBuffer[num3++];
								text2 = text4 + c;
							}
							else
							{
								num3++;
								HTTPRequest.Headers.Add(text3, text2);
								text3 = "";
								ParserState = RState.HEADERKEY;
							}
							break;
						case RState.BODY:
							Array.Copy(myReadBuffer, num3, HTTPRequest.BodyData, num2, num - num3);
							num2 += num - num3;
							num3 = num;
							if (HTTPRequest.BodySize <= num2)
							{
								ParserState = RState.OK;
							}
							break;
						}
					}
					while (num3 < num);
				}
				while (stream.DataAvailable);
				Parent.WriteLog("You received the following message : \n" + text);
				HTTPResponse.version = "HTTP/1.1";
				if (ParserState != RState.OK)
				{
					HTTPResponse.status = 400;
				}
				else
				{
					HTTPResponse.status = 200;
				}
				HTTPResponse.Headers = new Hashtable();
				HTTPResponse.Headers.Add("Server", Parent.Name);
				HTTPResponse.Headers.Add("Date", DateTime.Now.ToString("r"));
				Parent.OnResponse(ref HTTPRequest, ref HTTPResponse);
				string text8 = string.Concat(HTTPResponse.version, " ", Parent.respStatus[HTTPResponse.status], "\n");
				foreach (DictionaryEntry header in HTTPResponse.Headers)
				{
					text8 = string.Concat(text8, header.Key, ": ", header.Value, "\n");
				}
				text8 += "\n";
				byte[] bytes = Encoding.ASCII.GetBytes(text8);
				stream.Write(bytes, 0, bytes.Length);
				if (HTTPResponse.BodyData != null)
				{
					stream.Write(HTTPResponse.BodyData, 0, HTTPResponse.BodyData.Length);
				}
				if (HTTPResponse.fs == null)
				{
					return;
				}
				using (HTTPResponse.fs)
				{
					byte[] array = new byte[client.SendBufferSize];
					int count;
					while ((count = HTTPResponse.fs.Read(array, 0, array.Length)) > 0)
					{
						stream.Write(array, 0, count);
					}
					HTTPResponse.fs.Close();
				}
			}
			catch (Exception ex)
			{
				Parent.WriteLog(ex.ToString());
			}
			finally
			{
				stream.Close();
				client.Close();
				if (HTTPResponse.fs != null)
				{
					HTTPResponse.fs.Close();
				}
				Thread.CurrentThread.Abort();
			}
		}
	}
}
