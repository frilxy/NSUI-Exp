using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS.Library
{
	public class ConsolePanel : UserControl
	{
		public int rownumber;

		public TableLayoutPanel parentPanel;

		public List<Game> projects;

		private bool _expanded;

		private bool resizing;

		private Point initialPos;

		private Point finalPos;

		private float initialHeight;

		private float finalHeight = 350f;

		private IContainer components;

		public PictureBoxWithInterpolationMode picIcon;

		private Label lblConsoleName;

		private PictureBox picUpDown;

		public TableLayoutPanel GamesTableLayout;

		private LinkLabel lblSelectAll;

		private PictureBox picResize;

		private Timer timerDrag;

		public bool expanded
		{
			get
			{
				return _expanded;
			}
			set
			{
				_expanded = value;
				picResize.Visible = _expanded;
			}
		}

		public ConsolePanel()
		{
			InitializeComponent();
			expanded = false;
			SetStyle(ControlStyles.ResizeRedraw, value: true);
			base.Click += ConsolePanel_Click;
			picUpDown.Click += ConsolePanel_Click;
			picUpDown.Cursor = Cursors.Hand;
			lblConsoleName.Click += ConsolePanel_Click;
			int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
			GamesTableLayout.Padding = new Padding(3, 3, 3 + verticalScrollBarWidth, 3);
			Point location = picUpDown.Location;
			location.X -= verticalScrollBarWidth;
			picUpDown.Location = location;
			GamesTableLayout.BorderStyle = BorderStyle.FixedSingle;
			lblSelectAll.Text = strings.library_lbl_select_all;
		}

		public void loadGames()
		{
			GamesTableLayout.RowStyles[0].Height = 60f;
			int column = 0;
			foreach (Game project in projects)
			{
				AddGameToTable(project, column);
			}
		}

		private void AddGameToTable(Game project, int column)
		{
			GamePanel gamePanel = new GamePanel(this);
			gamePanel.parentPanel = GamesTableLayout;
			gamePanel.lblName.Text = project.Name;
			gamePanel.lblPublisher.Text = project.Publisher;
			gamePanel.lblProductCodeTitleID.Text = project.ProductCode + " - " + project.TitleID + " - " + project.Size;
			gamePanel.picGameIcon.InterpolationMode = InterpolationMode.NearestNeighbor;
			if (string.IsNullOrEmpty(project.IconFile) || !File.Exists(project.IconFile))
			{
				gamePanel.picGameIcon.Image = Resources.icon_missing_image;
			}
			else
			{
				using (Bitmap original = new Bitmap(project.IconFile))
				{
					gamePanel.picGameIcon.Image = new Bitmap(original);
				}
			}
			gamePanel.theGame = project;
			GamesTableLayout.Controls.Add(gamePanel, column, 0);
		}

		private void ConsolePanel_Click(object sender, EventArgs e)
		{
			expanded = !expanded;
			parentPanel.RowStyles[rownumber].Height = (expanded ? finalHeight : 70f);
			GamesTableLayout.Visible = (expanded ? true : false);
			picUpDown.Image = (expanded ? Resources.Library_up : Resources.Library_down);
		}

		public void setName(string name)
		{
			lblConsoleName.Text = name;
		}

		public void setIcon(Image icon)
		{
			picIcon.InterpolationMode = InterpolationMode.NearestNeighbor;
			picIcon.Image = icon;
		}

		private void GamesTableLayout_Resize(object sender, EventArgs e)
		{
			GamesTableLayout.ColumnStyles.Clear();
			GamesTableLayout.ColumnCount = GamesTableLayout.Width / 308;
			for (int i = 0; i < GamesTableLayout.ColumnCount; i++)
			{
				GamesTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
			}
		}

		private void lblSelectAll_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			if (Control.ModifierKeys != Keys.Control)
			{
				foreach (Control control4 in PlatformCommonUtils.MainForm.LibraryTableLayout.Controls)
				{
					if (!(control4 is ConsolePanel))
					{
						continue;
					}
					foreach (Control control5 in ((ConsolePanel)control4).GamesTableLayout.Controls)
					{
						if (control5 is GamePanel)
						{
							((GamePanel)control5).selected = false;
						}
					}
				}
			}
			foreach (Control control6 in GamesTableLayout.Controls)
			{
				if (control6 is GamePanel)
				{
					((GamePanel)control6).selected = true;
				}
			}
		}

		private void picResize_MouseDown(object sender, MouseEventArgs e)
		{
			resizing = true;
			initialPos = PointToClient(Cursor.Position);
			initialHeight = parentPanel.RowStyles[rownumber].Height;
			timerDrag.Enabled = true;
		}

		private void picResize_MouseUp(object sender, MouseEventArgs e)
		{
			resizing = false;
			timerDrag.Enabled = false;
		}

		private void timerDrag_Tick(object sender, EventArgs e)
		{
			finalPos = PointToClient(Cursor.Position);
			finalHeight = initialHeight + (float)(finalPos.Y - initialPos.Y);
			if (finalHeight < 350f)
			{
				finalHeight = 350f;
			}
			parentPanel.RowStyles[rownumber].Height = finalHeight;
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
			this.components = new System.ComponentModel.Container();
			this.picIcon = new PictureBoxWithInterpolationMode();
			this.lblConsoleName = new System.Windows.Forms.Label();
			this.picUpDown = new System.Windows.Forms.PictureBox();
			this.GamesTableLayout = new System.Windows.Forms.TableLayoutPanel();
			this.lblSelectAll = new System.Windows.Forms.LinkLabel();
			this.picResize = new System.Windows.Forms.PictureBox();
			this.timerDrag = new System.Windows.Forms.Timer(this.components);
			((System.ComponentModel.ISupportInitialize)this.picIcon).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picUpDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picResize).BeginInit();
			base.SuspendLayout();
			this.picIcon.Cursor = System.Windows.Forms.Cursors.Hand;
			this.picIcon.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Default;
			this.picIcon.Location = new System.Drawing.Point(20, 19);
			this.picIcon.Name = "picIcon";
			this.picIcon.Size = new System.Drawing.Size(32, 32);
			this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picIcon.TabIndex = 0;
			this.picIcon.TabStop = false;
			this.lblConsoleName.AutoSize = true;
			this.lblConsoleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.lblConsoleName.Location = new System.Drawing.Point(67, 23);
			this.lblConsoleName.Name = "lblConsoleName";
			this.lblConsoleName.Size = new System.Drawing.Size(0, 25);
			this.lblConsoleName.TabIndex = 1;
			this.picUpDown.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
			this.picUpDown.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.Library_down;
			this.picUpDown.Location = new System.Drawing.Point(938, 19);
			this.picUpDown.Name = "picUpDown";
			this.picUpDown.Size = new System.Drawing.Size(32, 32);
			this.picUpDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.picUpDown.TabIndex = 3;
			this.picUpDown.TabStop = false;
			this.GamesTableLayout.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
			this.GamesTableLayout.AutoScroll = true;
			this.GamesTableLayout.BackColor = System.Drawing.Color.White;
			this.GamesTableLayout.ColumnCount = 3;
			this.GamesTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34f));
			this.GamesTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33f));
			this.GamesTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33f));
			this.GamesTableLayout.Location = new System.Drawing.Point(20, 70);
			this.GamesTableLayout.Name = "GamesTableLayout";
			this.GamesTableLayout.Padding = new System.Windows.Forms.Padding(3);
			this.GamesTableLayout.RowCount = 1;
			this.GamesTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 347f));
			this.GamesTableLayout.Size = new System.Drawing.Size(950, 251);
			this.GamesTableLayout.TabIndex = 4;
			this.GamesTableLayout.Visible = false;
			this.GamesTableLayout.Resize += new System.EventHandler(GamesTableLayout_Resize);
			this.lblSelectAll.AutoSize = true;
			this.lblSelectAll.Cursor = System.Windows.Forms.Cursors.Hand;
			this.lblSelectAll.Location = new System.Drawing.Point(17, 54);
			this.lblSelectAll.Name = "lblSelectAll";
			this.lblSelectAll.Size = new System.Drawing.Size(0, 13);
			this.lblSelectAll.TabIndex = 5;
			this.lblSelectAll.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblSelectAll_LinkClicked);
			this.picResize.BackColor = System.Drawing.Color.Transparent;
			this.picResize.Cursor = System.Windows.Forms.Cursors.SizeNS;
			this.picResize.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.picResize.Location = new System.Drawing.Point(0, 346);
			this.picResize.Name = "picResize";
			this.picResize.Size = new System.Drawing.Size(990, 4);
			this.picResize.TabIndex = 6;
			this.picResize.TabStop = false;
			this.picResize.MouseDown += new System.Windows.Forms.MouseEventHandler(picResize_MouseDown);
			this.picResize.MouseUp += new System.Windows.Forms.MouseEventHandler(picResize_MouseUp);
			this.timerDrag.Interval = 10;
			this.timerDrag.Tick += new System.EventHandler(timerDrag_Tick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.picResize);
			base.Controls.Add(this.lblSelectAll);
			base.Controls.Add(this.GamesTableLayout);
			base.Controls.Add(this.picUpDown);
			base.Controls.Add(this.lblConsoleName);
			base.Controls.Add(this.picIcon);
			this.DoubleBuffered = true;
			base.Margin = new System.Windows.Forms.Padding(0);
			base.Name = "ConsolePanel";
			base.Size = new System.Drawing.Size(990, 350);
			((System.ComponentModel.ISupportInitialize)this.picIcon).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picUpDown).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picResize).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
