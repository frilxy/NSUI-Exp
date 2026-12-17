using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	// NSUI-exp: registro de las herramientas externas usadas al exportar un CIA,
	// para mostrar el error real en vez de "RESULT_ERROR_DURING_PROCESS".
	internal static class ToolLog
	{
		private static readonly object Sync = new object();
		private static StringBuilder log = new StringBuilder();
		private static string lastFailure = null;

		public static bool KeepTemp;

		public static string LastTempFolder;

		public static readonly System.Collections.Generic.List<string> TempFolders = new System.Collections.Generic.List<string>();

		public static void Note(string message)
		{
			lock (Sync)
			{
				log.AppendLine(message);
			}
		}

		public static string LogFilePath => Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "nsui-export-log.txt");

		public static void Begin(string what)
		{
			lock (Sync)
			{
				log = new StringBuilder();
				lastFailure = null;
				log.AppendLine("NSUI-exp export log - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				log.AppendLine(what);
				log.AppendLine();
			}
		}

		public static void Record(Process p, string stderr)
		{
			int code;
			string file, args;
			try { code = p.ExitCode; } catch { code = int.MinValue; }
			try { file = Path.GetFileName(p.StartInfo.FileName); args = p.StartInfo.Arguments; } catch { file = "?"; args = ""; }
			lock (Sync)
			{
				log.AppendLine("> " + file + " " + args);
				log.AppendLine("  exit code: " + code);
				if (!string.IsNullOrWhiteSpace(stderr))
				{
					log.AppendLine("  stderr: " + stderr.Trim().Replace("\n", "\n          "));
				}
				if (code != 0 && lastFailure == null)
				{
					lastFailure = file + " " + args + Environment.NewLine + "Codigo de salida: " + code + (string.IsNullOrWhiteSpace(stderr) ? "" : Environment.NewLine + Tail(stderr.Trim(), 800));
				}
			}
		}

		public static void Exception(Exception ex)
		{
			lock (Sync)
			{
				log.AppendLine();
				log.AppendLine("EXCEPTION: " + ex);
				if (lastFailure == null)
				{
					lastFailure = ex.GetType().Name + ": " + ex.Message;
				}
			}
		}

		public static void Fail(string message)
		{
			lock (Sync)
			{
				log.AppendLine();
				log.AppendLine("ERROR: " + message);
				if (lastFailure == null)
				{
					lastFailure = message;
				}
			}
		}

		public static string Flush()
		{
			try
			{
				lock (Sync)
				{
					File.WriteAllText(LogFilePath, log.ToString(), Encoding.UTF8);
				}
				return LogFilePath;
			}
			catch
			{
				return null;
			}
		}

		public static void ShowExportError(PlatformCommonUtils.ExportCIAResult result)
		{
			string path = Flush();
			string msg = "No se pudo exportar el CIA (" + result + ")." + Environment.NewLine + Environment.NewLine;
			msg += (lastFailure ?? "Sin detalles adicionales.");
			if (path != null)
			{
				msg += Environment.NewLine + Environment.NewLine + "Registro completo: " + path;
			}
			NsuiMessageBox.Show(msg, constants.app_name, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private static string Tail(string s, int max)
		{
			return s.Length <= max ? s : "..." + s.Substring(s.Length - max);
		}
	}
}
