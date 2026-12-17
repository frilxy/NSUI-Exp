using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	public class GamePanel : UserControl
	{
		private bool _selected;

		public TableLayoutPanel parentPanel;

		public Game theGame;

		private IContainer components;

		public Label lblName;

		public PictureBoxWithInterpolationMode picGameIcon;

		public Label lblPublisher;

		public Label lblProductCodeTitleID;

		public bool selected
		{
			get
			{
				return _selected;
			}
			set
			{
				if (value)
				{
					PlatformCommonUtils.MainForm.SelectedGames.Add(theGame);
					BackColor = Color.FromArgb(204, 232, 255);
				}
				else
				{
					BackColor = Color.Transparent;
					PlatformCommonUtils.MainForm.SelectedGames.Remove(theGame);
				}
				bool enabled = PlatformCommonUtils.MainForm.SelectedGames.Count > 0;
				PlatformCommonUtils.MainForm.btnDeleteProjects.Enabled = enabled;
				PlatformCommonUtils.MainForm.btnGenerateCia.Enabled = enabled;
				PlatformCommonUtils.MainForm.btnInstallOn3DS.Enabled = enabled;
				PlatformCommonUtils.MainForm.btnOpenProjects.Enabled = enabled;
				PlatformCommonUtils.MainForm.btnExportProjects.Enabled = enabled;
				_selected = value;
			}
		}

		public GamePanel(ConsolePanel console)
		{
			InitializeComponent();
			base.Click += GamePanel_Click;
			picGameIcon.Click += GamePanel_Click;
			lblName.Click += GamePanel_Click;
			lblPublisher.Click += GamePanel_Click;
			lblProductCodeTitleID.Click += GamePanel_Click;
		}

		private void GamePanel_Click(object sender, EventArgs e)
		{
			if (((MouseEventArgs)e).Button != MouseButtons.Left)
			{
				return;
			}
			_ = (ConsolePanel)parentPanel.Parent;
			if (Control.ModifierKeys == Keys.Control)
			{
				selected = !selected;
			}
			else
			{
				if (Control.ModifierKeys != 0)
				{
					return;
				}
				foreach (Control control3 in PlatformCommonUtils.MainForm.LibraryTableLayout.Controls)
				{
					if (!(control3 is ConsolePanel))
					{
						continue;
					}
					foreach (Control control4 in ((ConsolePanel)control3).GamesTableLayout.Controls)
					{
						if (control4 is GamePanel)
						{
							((GamePanel)control4).selected = false;
						}
					}
				}
				selected = true;
			}
		}

		private void GamePanel_DoubleClick(object sender, EventArgs e)
		{
			PlatformCommonUtils.MainForm.TryOpenProject(theGame);
		}

		private void GamePanel_Paint(object sender, PaintEventArgs e)
		{
			if (selected)
			{
				ControlPaint.DrawBorder(e.Graphics, base.ClientRectangle, Color.FromArgb(153, 209, 255), ButtonBorderStyle.Solid);
			}
			else
			{
				ControlPaint.DrawBorder(e.Graphics, base.ClientRectangle, Color.Transparent, ButtonBorderStyle.Solid);
			}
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
			this.lblName = new System.Windows.Forms.Label();
			this.picGameIcon = new PictureBoxWithInterpolationMode();
			this.lblPublisher = new System.Windows.Forms.Label();
			this.lblProductCodeTitleID = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.picGameIcon).BeginInit();
			base.SuspendLayout();
			this.lblName.BackColor = System.Drawing.Color.Transparent;
			this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblName.Location = new System.Drawing.Point(60, 6);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(233, 16);
			this.lblName.TabIndex = 1;
			this.lblName.UseMnemonic = false;
			this.picGameIcon.BackColor = System.Drawing.Color.Transparent;
			this.picGameIcon.Cursor = System.Windows.Forms.Cursors.Default;
			this.picGameIcon.ImeMode = System.Windows.Forms.ImeMode.NoControl;
			this.picGameIcon.InitialImage = null;
			this.picGameIcon.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picGameIcon.Location = new System.Drawing.Point(6, 6);
			this.picGameIcon.Name = "picGameIcon";
			this.picGameIcon.Size = new System.Drawing.Size(48, 48);
			this.picGameIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.picGameIcon.TabIndex = 31;
			this.picGameIcon.TabStop = false;
			this.lblPublisher.BackColor = System.Drawing.Color.Transparent;
			this.lblPublisher.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblPublisher.Location = new System.Drawing.Point(60, 22);
			this.lblPublisher.Name = "lblPublisher";
			this.lblPublisher.Size = new System.Drawing.Size(233, 16);
			this.lblPublisher.TabIndex = 32;
			this.lblPublisher.UseMnemonic = false;
			this.lblProductCodeTitleID.BackColor = System.Drawing.Color.Transparent;
			this.lblProductCodeTitleID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblProductCodeTitleID.Location = new System.Drawing.Point(60, 38);
			this.lblProductCodeTitleID.Name = "lblProductCodeTitleID";
			this.lblProductCodeTitleID.Size = new System.Drawing.Size(233, 16);
			this.lblProductCodeTitleID.TabIndex = 33;
			this.lblProductCodeTitleID.UseMnemonic = false;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			base.Controls.Add(this.lblProductCodeTitleID);
			base.Controls.Add(this.lblPublisher);
			base.Controls.Add(this.picGameIcon);
			base.Controls.Add(this.lblName);
			base.Margin = new System.Windows.Forms.Padding(0);
			base.Name = "GamePanel";
			base.Size = new System.Drawing.Size(308, 60);
			base.Paint += new System.Windows.Forms.PaintEventHandler(GamePanel_Paint);
			((System.ComponentModel.ISupportInitialize)this.picGameIcon).EndInit();
			base.ResumeLayout(false);
		}
	}
}
