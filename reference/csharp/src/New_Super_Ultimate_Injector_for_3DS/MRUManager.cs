using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class MRUManager
	{
		private string NameOfProgram;

		private string SubKeyName;

		private ToolStripMenuItem ParentMenuItem;

		private Action<object, EventArgs> OnRecentFileClick;

		private Action<object, EventArgs> OnClearRecentFilesClick;

		private void _onClearRecentFiles_Click(object obj, EventArgs evt)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(SubKeyName, writable: true);
				if (registryKey == null)
				{
					return;
				}
				string[] valueNames = registryKey.GetValueNames();
				foreach (string name in valueNames)
				{
					registryKey.DeleteValue(name, throwOnMissingValue: true);
				}
				registryKey.Close();
				ParentMenuItem.DropDownItems.Clear();
				ParentMenuItem.Enabled = false;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			if (OnClearRecentFilesClick != null)
			{
				OnClearRecentFilesClick(obj, evt);
			}
		}

		private void _refreshRecentFilesMenu()
		{
			RegistryKey registryKey;
			try
			{
				registryKey = Registry.CurrentUser.OpenSubKey(SubKeyName, writable: false);
				if (registryKey == null)
				{
					ParentMenuItem.Enabled = false;
					return;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("Cannot open recent files registry key:\n" + ex.ToString());
				return;
			}
			ParentMenuItem.DropDownItems.Clear();
			string[] valueNames = registryKey.GetValueNames();
			foreach (string name in valueNames)
			{
				if (registryKey.GetValue(name, null) is string text)
				{
					ParentMenuItem.DropDownItems.Add(text).Click += OnRecentFileClick.Invoke;
				}
			}
			if (ParentMenuItem.DropDownItems.Count == 0)
			{
				ParentMenuItem.Enabled = false;
			}
			else
			{
				ParentMenuItem.Enabled = true;
			}
		}

		public void AddRecentFile(string fileNameWithFullPath)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(SubKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
				int num = 0;
				while (true)
				{
					if (!(registryKey.GetValue(num.ToString(), null) is string text))
					{
						registryKey.SetValue(num.ToString(), fileNameWithFullPath);
						registryKey.Close();
						break;
					}
					if (text == fileNameWithFullPath)
					{
						registryKey.Close();
						break;
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			_refreshRecentFilesMenu();
		}

		public void RemoveRecentFile(string fileNameWithFullPath)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(SubKeyName, writable: true);
				string[] valueNames = registryKey.GetValueNames();
				foreach (string name in valueNames)
				{
					if (registryKey.GetValue(name, null) as string == fileNameWithFullPath)
					{
						registryKey.DeleteValue(name, throwOnMissingValue: true);
						_refreshRecentFilesMenu();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			_refreshRecentFilesMenu();
		}

		public MRUManager(ToolStripMenuItem parentMenuItem, string nameOfProgram, Action<object, EventArgs> onRecentFileClick, Action<object, EventArgs> onClearRecentFilesClick = null)
		{
			if (parentMenuItem == null || onRecentFileClick == null || nameOfProgram == null || nameOfProgram.Length == 0 || nameOfProgram.Contains("\\"))
			{
				throw new ArgumentException("Bad argument.");
			}
			ParentMenuItem = parentMenuItem;
			NameOfProgram = nameOfProgram;
			OnRecentFileClick = onRecentFileClick;
			OnClearRecentFilesClick = onClearRecentFilesClick;
			SubKeyName = $"Software\\{NameOfProgram}\\MRU";
			_refreshRecentFilesMenu();
		}
	}
}
