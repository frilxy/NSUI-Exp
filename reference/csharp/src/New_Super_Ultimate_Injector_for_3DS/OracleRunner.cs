using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.GBA;

namespace New_Super_Ultimate_Injector_for_3DS
{
	// NSUI-exp R0: modo oráculo. Uso:
	//   "New Super Ultimate Injector for 3DS.exe" --oracle casos.txt carpeta_salida
	// casos.txt: una línea por caso, campos separados por '|':
	//   nombre|ruta_rom|metodo|titleid(5 hex)|productcode(4)|[icono.png]|[banner.png]
	//   metodo = vc | mgba | gpsp
	internal static class OracleRunner
	{
		private static string casesFile;
		private static string outDir;
		private static readonly StringBuilder Summary = new StringBuilder();

		public static bool TryParse(string[] args)
		{
			if (args.Length >= 3 && args[0] == "--oracle")
			{
				casesFile = Path.GetFullPath(args[1]);
				outDir = Path.GetFullPath(args[2]);
				return true;
			}
			return false;
		}

		public static void Attach(frmMain main)
		{
			NsuiMessageBox.Headless = true;
			ToolLog.KeepTemp = true;
			main.WindowState = FormWindowState.Minimized;
			main.ShowInTaskbar = false;
			main.Opacity = 0;
			main.Shown += (s, e) => main.BeginInvoke((Action)(() => RunAll(main)));
		}

		private static void RunAll(frmMain main)
		{
			Directory.CreateDirectory(outDir);
			Summary.AppendLine("NSUI-exp oracle - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			foreach (string raw in File.ReadAllLines(casesFile))
			{
				string line = raw.Trim();
				if (line.Length == 0 || line.StartsWith("#"))
				{
					continue;
				}
				string[] f = line.Split('|');
				string name = f[0].Trim();
				try
				{
					RunCase(main, f);
				}
				catch (Exception ex)
				{
					Summary.AppendLine(name + " | EXCEPCION | " + ex.GetType().Name + ": " + ex.Message);
					File.WriteAllText(Path.Combine(outDir, name + ".error.txt"), ex.ToString(), Encoding.UTF8);
				}
			}
			File.WriteAllText(Path.Combine(outDir, "summary.txt"), Summary.ToString(), Encoding.UTF8);
			main.Close();
		}

		private static void RunCase(frmMain main, string[] f)
		{
			string name = f[0].Trim();
			string rom = f[1].Trim();
			string method = f[2].Trim().ToLowerInvariant();
			string titleId = f[3].Trim().ToUpperInvariant();
			string productCode = f[4].Trim().ToUpperInvariant();
			string icon = f.Length > 5 ? f[5].Trim() : "";
			string banner = f.Length > 6 ? f[6].Trim() : "";
			string caseDir = Path.Combine(outDir, name);
			Directory.CreateDirectory(caseDir);

			frmGBAInject form = new frmGBAInject();
			main.PrepareNewProject(form, Platform.PLATFORM_GBA);
			ToolLog.Begin("oracle case " + name);
			ToolLog.TempFolders.Clear();
			int loaded = form.LoadROM(rom);
			if (loaded != 1)
			{
				throw new Exception("LoadROM devolvio " + loaded);
			}
			GBAProjectProperties p = form.ProjectProperties;
			switch (method)
			{
			case "vc": p.InjectionMethod = GBAInjectionMethod.METHOD_VIRTUAL_CONSOLE; break;
			case "mgba": p.InjectionMethod = GBAInjectionMethod.METHOD_RETROARCH_MGBA_FORWARDER; break;
			case "gpsp": p.InjectionMethod = GBAInjectionMethod.METHOD_RETROARCH_GPSP_FORWARDER; break;
			default: throw new Exception("metodo desconocido: " + method);
			}
			p.CIATitleID = titleId;
			p.CIAProductCode = productCode;
			if (icon.Length > 0)
			{
				using (Bitmap b = new Bitmap(icon)) { p.IconInnerBitmap = b; }
				File.Copy(icon, Path.Combine(caseDir, "input-icon" + Path.GetExtension(icon)), true);
			}
			if (banner.Length > 0)
			{
				using (Bitmap b = new Bitmap(banner)) { p.BannerInnerBitmap = b; }
				File.Copy(banner, Path.Combine(caseDir, "input-banner" + Path.GetExtension(banner)), true);
			}
			File.WriteAllText(Path.Combine(caseDir, "properties.txt"), DumpProperties(p), Encoding.UTF8);

			string cia = Path.Combine(caseDir, name + ".cia");
			PlatformCommonUtils.ExportCIAResult r = PlatformCommonUtils.SaveCIAFromProjectProperties(p, cia);
			string log = ToolLog.Flush();
			if (log != null)
			{
				File.Copy(log, Path.Combine(caseDir, "export-log.txt"), true);
			}
			int n = 0;
			foreach (string tf in ToolLog.TempFolders)
			{
				if (Directory.Exists(tf))
				{
					CopyWork(tf, Path.Combine(caseDir, "work", n + "-" + Path.GetFileName(tf)));
				}
				n++;
			}
			string hash = File.Exists(cia) ? Sha256(cia) : "-";
			string norm = File.Exists(cia) ? Sha256Bytes(NormalizeCia(File.ReadAllBytes(cia))) : "-";
			string bannerHash = "-";
			foreach (string bcmdl in Directory.GetFiles(Path.Combine(caseDir, "work"), "banner0.bcmdl", SearchOption.AllDirectories))
			{
				byte[] b = File.ReadAllBytes(bcmdl);
				// Textura LA8 del pie (texto dibujado con fuentes de Windows): 109952..142720 en el banner 3D de GBA.
				if (p.BannerFrameStyle == GBABannerFrameStyle.BANNER_3D_GBA && b.Length >= 142720)
				{
					Array.Clear(b, 109952, 142720 - 109952);
				}
				bannerHash = Sha256Bytes(b);
			}
			Summary.AppendLine(name + " | " + r + " | cia=" + hash + " | cia_normalizado=" + norm + " | banner_sin_pie=" + bannerHash);
			WriteHashes(caseDir);
			form.MadeChanges = false;
		}

		private static void CopyWork(string src, string dst)
		{
			foreach (string dir in Directory.GetDirectories(src, "*", SearchOption.AllDirectories))
			{
				Directory.CreateDirectory(dir.Replace(src, dst));
			}
			Directory.CreateDirectory(dst);
			foreach (string file in Directory.GetFiles(src, "*", SearchOption.AllDirectories))
			{
				string fn = Path.GetFileName(file).ToLowerInvariant();
				// No copiar ejecutables ni la base de Nintendo completa (se regenera desde el .exe beta 27).
				if (fn.EndsWith(".exe") || fn.EndsWith(".dll") || fn == "base.cia" || fn.StartsWith("decrypted"))
				{
					continue;
				}
				File.Copy(file, file.Replace(src, dst), true);
			}
		}

		private static void WriteHashes(string caseDir)
		{
			StringBuilder sb = new StringBuilder();
			List<string> files = new List<string>(Directory.GetFiles(caseDir, "*", SearchOption.AllDirectories));
			files.Sort(StringComparer.Ordinal);
			foreach (string file in files)
			{
				if (file.EndsWith("hashes.txt"))
				{
					continue;
				}
				sb.AppendLine(Sha256(file) + "  " + file.Substring(caseDir.Length + 1).Replace('\\', '/'));
			}
			File.WriteAllText(Path.Combine(caseDir, "hashes.txt"), sb.ToString(), Encoding.UTF8);
		}

		private static int Align64(long x)
		{
			return (int)((x + 63) & ~63L);
		}

		// Pone en cero el ticket del CIA (makerom lo llena con firma, title key y ticket ID aleatorios),
		// conservando solo el Title ID. El resto del CIA queda igual.
		internal static byte[] NormalizeCia(byte[] cia)
		{
			byte[] c = (byte[])cia.Clone();
			int hdr = BitConverter.ToInt32(c, 0);
			int cert = BitConverter.ToInt32(c, 8);
			int tik = BitConverter.ToInt32(c, 12);
			int tikOff = Align64(hdr) + Align64(cert);
			if (tik <= 0 || tikOff + tik > c.Length)
			{
				return c;
			}
			byte[] titleId = new byte[8];
			int bodyOff = tikOff + 0x140;
			Array.Copy(c, bodyOff + 0x9C, titleId, 0, 8);
			Array.Clear(c, tikOff, tik);
			Array.Copy(titleId, 0, c, bodyOff + 0x9C, 8);
			return c;
		}

		private static string Sha256Bytes(byte[] data)
		{
			using (SHA256 sha = SHA256.Create())
			{
				return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
			}
		}

		private static string Sha256(string path)
		{
			using (SHA256 sha = SHA256.Create())
			using (FileStream fs = File.OpenRead(path))
			{
				return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
			}
		}

		private static string DumpProperties(object o)
		{
			StringBuilder sb = new StringBuilder();
			foreach (PropertyInfo pi in o.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
			{
				if (!pi.CanRead || pi.GetIndexParameters().Length > 0)
				{
					continue;
				}
				object v;
				try { v = pi.GetValue(o, null); } catch (Exception ex) { v = "<" + ex.GetType().Name + ">"; }
				string s;
				if (v == null) s = "null";
				else if (v is byte[] bytes) s = "byte[" + bytes.Length + "]";
				else if (v is Bitmap bmp) s = "Bitmap " + bmp.Width + "x" + bmp.Height;
				else if (v is Font font) s = "Font " + font.Name + " " + font.Size + " " + font.Style;
				else if (v.GetType().IsPrimitive || v is string || v is Enum || v is Color || v is decimal) s = v.ToString();
				else s = v.GetType().Name;
				sb.AppendLine(pi.Name + " = " + s);
			}
			return sb.ToString();
		}
	}
}
