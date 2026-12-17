using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	internal static class Program
	{
		[STAThread]
		private static void Main(string[] args)
		{
			PlatformCommonUtils.InitializeCoreOptionsDictionary();
			ApplicationSettings applicationSettings = new ApplicationSettings(new IniFile(Path.GetDirectoryName(Application.ExecutablePath) + "\\config.ini"));
			Thread.CurrentThread.CurrentCulture = applicationSettings.Language;
			Thread.CurrentThread.CurrentUICulture = applicationSettings.Language;
			Utils.DeleteAllTempFolders();
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			bool oracle = OracleRunner.TryParse(args);
			if (oracle)
			{
				applicationSettings.AutoUpdateDatabases = false;
			}
			frmMain mainForm = new frmMain(applicationSettings);
			if (oracle)
			{
				OracleRunner.Attach(mainForm);
			}
			Application.Run(mainForm);
		}
	}
}
