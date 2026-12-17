namespace rmortega77.CsHTTPServer
{
	internal enum RState
	{
		METHOD,
		URL,
		URLPARM,
		URLVALUE,
		VERSION,
		HEADERKEY,
		HEADERVALUE,
		BODY,
		OK
	}
}
