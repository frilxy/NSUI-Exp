using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace rmortega77.CsHTTPServer
{
	public abstract class CsHTTPServer
	{
		private int portNum = 8080;

		private TcpListener listener;

		private Thread Thread;

		public Hashtable respStatus;

		public string Name = "CsHTTPServer/1.0.*";

		public bool IsAlive => Thread.IsAlive;

		public CsHTTPServer()
		{
			respStatusInit();
		}

		public CsHTTPServer(int thePort)
		{
			portNum = thePort;
			respStatusInit();
		}

		private void respStatusInit()
		{
			respStatus = new Hashtable();
			respStatus.Add(200, "200 Ok");
			respStatus.Add(201, "201 Created");
			respStatus.Add(202, "202 Accepted");
			respStatus.Add(204, "204 No Content");
			respStatus.Add(301, "301 Moved Permanently");
			respStatus.Add(302, "302 Redirection");
			respStatus.Add(304, "304 Not Modified");
			respStatus.Add(400, "400 Bad Request");
			respStatus.Add(401, "401 Unauthorized");
			respStatus.Add(403, "403 Forbidden");
			respStatus.Add(404, "404 Not Found");
			respStatus.Add(500, "500 Internal Server Error");
			respStatus.Add(501, "501 Not Implemented");
			respStatus.Add(502, "502 Bad Gateway");
			respStatus.Add(503, "503 Service Unavailable");
		}

		public void Listen()
		{
			bool flag = false;
			_ = Dns.GetHostEntry(Dns.GetHostName()).AddressList[0];
			listener = new TcpListener(IPAddress.Any, portNum);
			try
			{
				listener.Start();
			}
			catch
			{
			}
			WriteLog("Listening On: " + portNum);
			while (!flag)
			{
				try
				{
					WriteLog("Waiting for connection...");
					Thread thread = new Thread(new CsHTTPRequest(listener.AcceptTcpClient(), this).Process);
					thread.Name = "HTTP Request";
					thread.IsBackground = true;
					thread.Start();
				}
				catch (Exception)
				{
				}
			}
		}

		public void WriteLog(string EventMessage)
		{
			Console.WriteLine(EventMessage);
		}

		public void Start()
		{
			Thread = new Thread(Listen);
			Thread.Start();
		}

		public void Stop()
		{
			listener.Stop();
			Thread.Abort();
		}

		public abstract void OnResponse(ref HTTPRequestStruct rq, ref HTTPResponseStruct rp);
	}
}
