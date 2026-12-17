using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.CTR_Graphics;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmEditCIA : Form
	{
		private enum CIAState
		{
			NONE,
			EXTRACTED
		}

		private bool MadeChanges;

		private IContainer components;

		private Label lblDragAndDrop;

		private Panel panelCIAList;

		private ListBox lstCIAs;

		private Panel panel1;

		private Button btnOpenExtractFolder;

		private Button btnExtract;

		private ProgressBar progressBar1;

		private Label lblSelectedCIAs;

		private Button btnInstall;

		private Button btnRecompile;

		public frmEditCIA()
		{
			InitializeComponent();
			Text = strings.main_menu_cia_extractor;
			lblDragAndDrop.Text = strings.edit_form_drag_drop_cia_label;
			lblSelectedCIAs.Text = strings.edit_cia_form_no_files_selected_label;
			btnExtract.Text = string.Format(strings.edit_cia_form_extract_button, 0);
			btnOpenExtractFolder.Text = string.Format(strings.edit_cia_form_open_extract_folder_button, 0);
			btnRecompile.Text = string.Format(strings.edit_cia_form_rebuild_button, 0);
			btnInstall.Text = string.Format(strings.edit_cia_form_install_edited_cias_on_3ds_button, 0);
			lstCIAs.DisplayMember = "Item1";
		}

		private void frmEditCIA_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (MadeChanges)
			{
				DialogResult dialogResult = NsuiMessageBox.Show(string.Format(strings.edit_cia_form_close_prompt, Text), constants.app_name, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
				if (dialogResult != DialogResult.Yes && dialogResult == DialogResult.No)
				{
					e.Cancel = true;
				}
			}
		}

		private void frmEditCIA_FormClosed(object sender, FormClosedEventArgs e)
		{
			PlatformCommonUtils.MainForm.EditCIAForm = null;
			foreach (Tuple<string, string, string, CIAState> item in lstCIAs.Items)
			{
				if (Directory.Exists(item.Item3))
				{
					try
					{
						Directory.Delete(item.Item3, recursive: true);
					}
					catch
					{
					}
				}
			}
		}

		private void frmEditCIA_DragDrop(object sender, DragEventArgs e)
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
			foreach (string text in array)
			{
				if (Path.GetExtension(text).ToLower() == ".cia")
				{
					lstCIAs.Items.Add(new Tuple<string, string, string, CIAState>(Path.GetFileName(text), text, Utils.PrepareAndGetTempFolder(), CIAState.NONE));
				}
			}
			if (lstCIAs.Items.Count > 0)
			{
				lblDragAndDrop.Visible = false;
				panelCIAList.Visible = true;
			}
		}

		private void frmEditCIA_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.All;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}

		private void panelCIAList_SizeChanged(object sender, EventArgs e)
		{
			lstCIAs.Width = (int)((double)panelCIAList.Width / 2.8);
			panel1.Width = panelCIAList.Width - lstCIAs.Width - 6;
		}

		private void lstCIAs_SelectedValueChanged(object sender, EventArgs e)
		{
			RefreshButtonsCount();
		}

		private void RefreshButtonsCount()
		{
			int num = 0;
			int num2 = 0;
			foreach (int selectedIndex in lstCIAs.SelectedIndices)
			{
				Tuple<string, string, string, CIAState> tuple = (Tuple<string, string, string, CIAState>)lstCIAs.Items[selectedIndex];
				if (tuple.Item4 == CIAState.EXTRACTED)
				{
					if (File.Exists(tuple.Item3 + "\\" + Path.GetFileNameWithoutExtension(tuple.Item2) + "_Edited" + Path.GetExtension(tuple.Item2)))
					{
						num2++;
					}
					num++;
				}
			}
			lblSelectedCIAs.Text = ((lstCIAs.SelectedItems.Count > 0) ? string.Format(strings.edit_cia_form_selected_files_count_label, lstCIAs.SelectedItems.Count) : strings.edit_cia_form_no_files_selected_label);
			btnExtract.Text = string.Format(strings.edit_cia_form_extract_button, lstCIAs.SelectedItems.Count - num);
			btnOpenExtractFolder.Text = string.Format(strings.edit_cia_form_open_extract_folder_button, num);
			btnRecompile.Text = string.Format(strings.edit_cia_form_rebuild_button, num);
			btnInstall.Text = string.Format(strings.edit_cia_form_install_edited_cias_on_3ds_button, num2);
			btnExtract.Visible = lstCIAs.SelectedItems.Count - num > 0;
			btnOpenExtractFolder.Visible = num > 0;
			btnRecompile.Visible = num > 0;
			btnInstall.Visible = num2 > 0;
			if (!btnExtract.Visible)
			{
				btnOpenExtractFolder.Top = 21;
				btnRecompile.Top = 53;
				btnInstall.Top = 85;
			}
			else
			{
				btnOpenExtractFolder.Top = 53;
				btnRecompile.Top = 85;
				btnInstall.Top = 117;
			}
		}

		private void btnExtract_Click(object sender, EventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			progressBar1.Value = 0;
			progressBar1.Maximum = lstCIAs.SelectedIndices.Count;
			foreach (int selectedIndex in lstCIAs.SelectedIndices)
			{
				Tuple<string, string, string, CIAState> tuple = (Tuple<string, string, string, CIAState>)lstCIAs.Items[selectedIndex];
				if (tuple.Item4 != CIAState.EXTRACTED)
				{
					Utils.ExtractCIA(tuple.Item2, tuple.Item3);
					if (Directory.Exists(tuple.Item3 + "\\extracted") && Directory.GetFiles(tuple.Item3 + "\\extracted").Length != 0)
					{
						lstCIAs.Items[selectedIndex] = new Tuple<string, string, string, CIAState>("(Extracted) " + tuple.Item1, tuple.Item2, tuple.Item3, CIAState.EXTRACTED);
					}
					lstCIAs.SetSelected(selectedIndex, value: true);
					MadeChanges = true;
				}
				progressBar1.Value++;
				progressBar1.Refresh();
				progressBar1.CreateGraphics().DrawString(progressBar1.Value + "/" + progressBar1.Maximum, new Font("Arial", 8.25f, FontStyle.Regular), Brushes.Black, new Rectangle(0, 0, progressBar1.Width, progressBar1.Height), stringFormat);
			}
			RefreshButtonsCount();
		}

		private void btnOpenExtractFolder_Click(object sender, EventArgs e)
		{
			foreach (int selectedIndex in lstCIAs.SelectedIndices)
			{
				Tuple<string, string, string, CIAState> tuple = (Tuple<string, string, string, CIAState>)lstCIAs.Items[selectedIndex];
				if (tuple.Item4 == CIAState.EXTRACTED)
				{
					NativeMethods.OpenFolder(tuple.Item3);
				}
			}
		}

		private void btnRecompile_Click(object sender, EventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			progressBar1.Value = 0;
			progressBar1.Maximum = lstCIAs.SelectedIndices.Count;
			foreach (int selectedIndex in lstCIAs.SelectedIndices)
			{
				Tuple<string, string, string, CIAState> tuple = (Tuple<string, string, string, CIAState>)lstCIAs.Items[selectedIndex];
				if (tuple.Item4 == CIAState.EXTRACTED)
				{
					Utils.RecompileCIA(tuple.Item3, tuple.Item3 + "\\" + Path.GetFileNameWithoutExtension(tuple.Item2) + "_Edited" + Path.GetExtension(tuple.Item2));
				}
				progressBar1.Value++;
				progressBar1.Refresh();
				progressBar1.CreateGraphics().DrawString(progressBar1.Value + "/" + progressBar1.Maximum, new Font("Arial", 8.25f, FontStyle.Regular), Brushes.Black, new Rectangle(0, 0, progressBar1.Width, progressBar1.Height), stringFormat);
			}
			RefreshButtonsCount();
		}

		private void btnInstall_Click(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			foreach (int selectedIndex in lstCIAs.SelectedIndices)
			{
				Tuple<string, string, string, CIAState> tuple = (Tuple<string, string, string, CIAState>)lstCIAs.Items[selectedIndex];
				if (tuple.Item4 == CIAState.EXTRACTED && File.Exists(tuple.Item3 + "\\" + Path.GetFileNameWithoutExtension(tuple.Item2) + "_Edited" + Path.GetExtension(tuple.Item2)))
				{
					list.Add(tuple.Item3 + "\\" + Path.GetFileNameWithoutExtension(tuple.Item2) + "_Edited" + Path.GetExtension(tuple.Item2));
				}
			}
			if (list.Count > 0)
			{
				PlatformCommonUtils.TryToPushCIAToConsole(list.ToArray(), PlatformCommonUtils.ApplicationSettings.IP3DS, checkFiles: true);
			}
			RefreshButtonsCount();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmEditCIA));
			this.lblDragAndDrop = new System.Windows.Forms.Label();
			this.panelCIAList = new System.Windows.Forms.Panel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblSelectedCIAs = new System.Windows.Forms.Label();
			this.btnInstall = new System.Windows.Forms.Button();
			this.btnRecompile = new System.Windows.Forms.Button();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.btnOpenExtractFolder = new System.Windows.Forms.Button();
			this.btnExtract = new System.Windows.Forms.Button();
			this.lstCIAs = new System.Windows.Forms.ListBox();
			this.panelCIAList.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.lblDragAndDrop, "lblDragAndDrop");
			this.lblDragAndDrop.BackColor = System.Drawing.Color.Transparent;
			this.lblDragAndDrop.Name = "lblDragAndDrop";
			componentResourceManager.ApplyResources(this.panelCIAList, "panelCIAList");
			this.panelCIAList.BackColor = System.Drawing.Color.Transparent;
			this.panelCIAList.Controls.Add(this.panel1);
			this.panelCIAList.Controls.Add(this.lstCIAs);
			this.panelCIAList.Name = "panelCIAList";
			this.panelCIAList.SizeChanged += new System.EventHandler(panelCIAList_SizeChanged);
			this.panel1.BackColor = System.Drawing.Color.Transparent;
			this.panel1.Controls.Add(this.lblSelectedCIAs);
			this.panel1.Controls.Add(this.btnInstall);
			this.panel1.Controls.Add(this.btnRecompile);
			this.panel1.Controls.Add(this.progressBar1);
			this.panel1.Controls.Add(this.btnOpenExtractFolder);
			this.panel1.Controls.Add(this.btnExtract);
			componentResourceManager.ApplyResources(this.panel1, "panel1");
			this.panel1.Name = "panel1";
			this.lblSelectedCIAs.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.lblSelectedCIAs, "lblSelectedCIAs");
			this.lblSelectedCIAs.Name = "lblSelectedCIAs";
			componentResourceManager.ApplyResources(this.btnInstall, "btnInstall");
			this.btnInstall.Name = "btnInstall";
			this.btnInstall.UseVisualStyleBackColor = true;
			this.btnInstall.Click += new System.EventHandler(btnInstall_Click);
			componentResourceManager.ApplyResources(this.btnRecompile, "btnRecompile");
			this.btnRecompile.Name = "btnRecompile";
			this.btnRecompile.UseVisualStyleBackColor = true;
			this.btnRecompile.Click += new System.EventHandler(btnRecompile_Click);
			componentResourceManager.ApplyResources(this.progressBar1, "progressBar1");
			this.progressBar1.Name = "progressBar1";
			componentResourceManager.ApplyResources(this.btnOpenExtractFolder, "btnOpenExtractFolder");
			this.btnOpenExtractFolder.Name = "btnOpenExtractFolder";
			this.btnOpenExtractFolder.UseVisualStyleBackColor = true;
			this.btnOpenExtractFolder.Click += new System.EventHandler(btnOpenExtractFolder_Click);
			componentResourceManager.ApplyResources(this.btnExtract, "btnExtract");
			this.btnExtract.Name = "btnExtract";
			this.btnExtract.UseVisualStyleBackColor = true;
			this.btnExtract.Click += new System.EventHandler(btnExtract_Click);
			componentResourceManager.ApplyResources(this.lstCIAs, "lstCIAs");
			this.lstCIAs.FormattingEnabled = true;
			this.lstCIAs.Name = "lstCIAs";
			this.lstCIAs.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			this.lstCIAs.SelectedValueChanged += new System.EventHandler(lstCIAs_SelectedValueChanged);
			this.AllowDrop = true;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.panelCIAList);
			base.Controls.Add(this.lblDragAndDrop);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmEditCIA";
			base.ShowIcon = false;
			base.TopMost = true;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(frmEditCIA_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(frmEditCIA_FormClosed);
			base.DragDrop += new System.Windows.Forms.DragEventHandler(frmEditCIA_DragDrop);
			base.DragEnter += new System.Windows.Forms.DragEventHandler(frmEditCIA_DragEnter);
			this.panelCIAList.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
