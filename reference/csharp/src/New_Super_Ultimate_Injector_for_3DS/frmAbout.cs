using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS
{
	internal class frmAbout : Form
	{
		private IContainer components;

		private Button btnOk;

		private Label lblDescription;

		private LinkLabel linkAsdolo;

		private PictureBox picApplicationIcon;

		private Button btnCredits;

		private Label lblProductName;

		public string AssemblyDescription
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyDescriptionAttribute)customAttributes[0]).Description;
			}
		}

		public string AssemblyCompany
		{
			get
			{
				object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), inherit: false);
				if (customAttributes.Length == 0)
				{
					return "";
				}
				return ((AssemblyCompanyAttribute)customAttributes[0]).Company;
			}
		}

		public frmAbout()
		{
			InitializeComponent();
			Text = strings.about_form_title;
			lblProductName.Text = constants.app_name + " v" + Assembly.GetExecutingAssembly().GetName().Version.Major + "." + Assembly.GetExecutingAssembly().GetName().Version.Minor + ((Assembly.GetExecutingAssembly().GetName().Version.Major < 1) ? (" (Beta " + Assembly.GetExecutingAssembly().GetName().Version.Minor + ")") : "") + " by " + AssemblyCompany;
			lblDescription.Text = AssemblyDescription;
			linkAsdolo.Text = "By " + AssemblyCompany;
			btnCredits.Text = strings.credits_form_title;
			btnOk.Text = strings.dialog_ok;
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("https://gbatemp.net/members/asdolo.389539/");
		}

		private void btnCredits_Click(object sender, EventArgs e)
		{
			new frmCredits().ShowDialog();
			base.DialogResult = DialogResult.None;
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmAbout));
			this.btnOk = new System.Windows.Forms.Button();
			this.lblDescription = new System.Windows.Forms.Label();
			this.linkAsdolo = new System.Windows.Forms.LinkLabel();
			this.picApplicationIcon = new System.Windows.Forms.PictureBox();
			this.btnCredits = new System.Windows.Forms.Button();
			this.lblProductName = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.picApplicationIcon).BeginInit();
			base.SuspendLayout();
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.lblDescription.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			componentResourceManager.ApplyResources(this.lblDescription, "lblDescription");
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.UseMnemonic = false;
			componentResourceManager.ApplyResources(this.linkAsdolo, "linkAsdolo");
			this.linkAsdolo.Name = "linkAsdolo";
			this.linkAsdolo.UseMnemonic = false;
			this.linkAsdolo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
			componentResourceManager.ApplyResources(this.picApplicationIcon, "picApplicationIcon");
			this.picApplicationIcon.Name = "picApplicationIcon";
			this.picApplicationIcon.TabStop = false;
			this.btnCredits.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			componentResourceManager.ApplyResources(this.btnCredits, "btnCredits");
			this.btnCredits.Name = "btnCredits";
			this.btnCredits.UseMnemonic = false;
			this.btnCredits.Click += new System.EventHandler(btnCredits_Click);
			componentResourceManager.ApplyResources(this.lblProductName, "lblProductName");
			this.lblProductName.Name = "lblProductName";
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnOk;
			base.Controls.Add(this.lblProductName);
			base.Controls.Add(this.btnCredits);
			base.Controls.Add(this.picApplicationIcon);
			base.Controls.Add(this.linkAsdolo);
			base.Controls.Add(this.lblDescription);
			base.Controls.Add(this.btnOk);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmAbout";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			((System.ComponentModel.ISupportInitialize)this.picApplicationIcon).EndInit();
			base.ResumeLayout(false);
		}
	}
}
