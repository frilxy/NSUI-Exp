using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmCoreOptionsEditor : Form
	{
		public CoreOptions FinalCoreOptions;

		private IContainer components;

		private ListBox lstCoreOptions;

		private ListBox lstSettings;

		private Label label2;

		private Label label1;

		private Button btnCancel;

		private Button btnOk;

		private Panel panel1;

		public frmCoreOptionsEditor(CoreOptions actualCoreOptions, List<string> theImportantOnes)
		{
			InitializeComponent();
			Text = strings.core_options_editor_title;
			btnOk.Text = strings.dialog_ok;
			btnCancel.Text = strings.dialog_cancel;
			label2.Text = strings.core_options_editor_pick_option;
			label1.Text = strings.core_options_editor_select_setting;
			FinalCoreOptions = new CoreOptions(actualCoreOptions);
			foreach (KeyValuePair<string, string> finalCoreOption in FinalCoreOptions)
			{
				if (theImportantOnes.Contains(finalCoreOption.Key))
				{
					lstCoreOptions.Items.Add(PlatformCommonUtils.GetCoreOptionDescriptionFromKey(finalCoreOption.Key));
				}
			}
			if (lstCoreOptions.Items.Count > 0)
			{
				lstCoreOptions.SelectedIndex = 0;
			}
		}

		private void lstSettings_SelectedIndexChanged(object sender, EventArgs e)
		{
			FinalCoreOptions[PlatformCommonUtils.GetCoreOptionKeyFromDescription(lstCoreOptions.SelectedItem.ToString())] = lstSettings.SelectedItem.ToString();
		}

		private void lstCoreOptions_SelectedIndexChanged(object sender, EventArgs e)
		{
			lstSettings.Items.Clear();
			lstSettings.Items.AddRange(PlatformCommonUtils.GetCoreOptionsListFromDescription(lstCoreOptions.SelectedItem.ToString()).ToArray());
			if (lstSettings.Items.Count > 0)
			{
				lstSettings.SelectedItem = FinalCoreOptions[PlatformCommonUtils.GetCoreOptionKeyFromDescription(lstCoreOptions.SelectedItem.ToString())];
			}
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panel1_SizeChanged(object sender, EventArgs e)
		{
			lstCoreOptions.Width = (panel1.Width - 6) / 2;
			lstSettings.Width = lstCoreOptions.Width;
			label2.Width = lstCoreOptions.Width;
			label1.Width = lstCoreOptions.Width;
			label1.Left = label2.Left + label2.Width + 6;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmCoreOptionsEditor));
			this.lstCoreOptions = new System.Windows.Forms.ListBox();
			this.lstSettings = new System.Windows.Forms.ListBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.lstCoreOptions, "lstCoreOptions");
			this.lstCoreOptions.FormattingEnabled = true;
			this.lstCoreOptions.Name = "lstCoreOptions";
			this.lstCoreOptions.SelectedIndexChanged += new System.EventHandler(lstCoreOptions_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.lstSettings, "lstSettings");
			this.lstSettings.FormattingEnabled = true;
			this.lstSettings.Name = "lstSettings";
			this.lstSettings.SelectedIndexChanged += new System.EventHandler(lstSettings_SelectedIndexChanged);
			this.label2.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			this.label2.UseMnemonic = false;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			this.label1.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			componentResourceManager.ApplyResources(this.panel1, "panel1");
			this.panel1.Controls.Add(this.lstCoreOptions);
			this.panel1.Controls.Add(this.lstSettings);
			this.panel1.Name = "panel1";
			this.panel1.SizeChanged += new System.EventHandler(panel1_SizeChanged);
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmCoreOptionsEditor";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
