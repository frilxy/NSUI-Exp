using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	// NSUI-exp: en modo oráculo (sin interfaz) los diálogos no se muestran; se registran y
	// devuelven una respuesta conservadora (No / Cancelar / Aceptar).
	internal static class NsuiMessageBox
	{
		public static bool Headless;

		private static DialogResult Auto(string text, MessageBoxButtons buttons)
		{
			ToolLog.Note("[dialogo] " + (text ?? "").Replace("\r", " ").Replace("\n", " "));
			switch (buttons)
			{
			case MessageBoxButtons.YesNo:
			case MessageBoxButtons.YesNoCancel:
				return DialogResult.No;
			case MessageBoxButtons.RetryCancel:
			case MessageBoxButtons.AbortRetryIgnore:
				return DialogResult.Cancel;
			default:
				return DialogResult.OK;
			}
		}

		public static DialogResult Show(string text)
		{
			return Headless ? Auto(text, MessageBoxButtons.OK) : MessageBox.Show(text);
		}

		public static DialogResult Show(string text, string caption)
		{
			return Headless ? Auto(text, MessageBoxButtons.OK) : MessageBox.Show(text, caption);
		}

		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
		{
			return Headless ? Auto(text, buttons) : MessageBox.Show(text, caption, buttons);
		}

		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			return Headless ? Auto(text, buttons) : MessageBox.Show(text, caption, buttons, icon);
		}

		public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
		{
			return Headless ? Auto(text, buttons) : MessageBox.Show(text, caption, buttons, icon, defaultButton);
		}

		public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			return Headless ? Auto(text, buttons) : MessageBox.Show(owner, text, caption, buttons, icon);
		}
	}
}
