using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.Properties;

namespace New_Super_Ultimate_Injector_for_3DS.SNES
{
	public class frmSNESButtonPicker : frmBaseButtonPicker
	{
		private bool IsRetroArchForwarder;

		private IContainer components;

		private PictureBox picJoystick;

		private PictureBox picUp;

		private Label label1;

		private Label label2;

		private ListBox lstRetroArchFunctions;

		private PictureBox picDown;

		private PictureBox picLeft;

		private PictureBox picRight;

		private Label lblShowCurrentFunction;

		private PictureBox picA;

		private PictureBox picB;

		private PictureBox picStart;

		private Label lblShowPickedFunction;

		private Label label3;

		private Button btnUnmap;

		private PictureBox picSelect;

		private Panel panel1;

		private PictureBox picY;

		private PictureBox picX;

		private PictureBox picL;

		private PictureBox picR;

		public frmSNESButtonPicker(string currentFunction, SNESInjectionMethod injectionMethod)
		{
			InitializeComponent();
			Text = strings.button_picker_title;
			btnUnmap.Text = strings.button_picker_unmap_current_function_button;
			label1.Text = strings.button_picker_pick_joystick_button_label;
			label2.Text = strings.button_picker_pick_retroarch_function_label;
			label3.Text = strings.disjunction_or;
			if (IsRetroArchForwarder = injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_CATSFC_FORWARDER || injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_CATSFC_PLUS_FORWARDER || injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_POCKETSNES_FORWARDER)
			{
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_fast_forward_toggle);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_fast_forward_hold);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_load_state);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_save_state);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_quit_retroarch);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_rewind_hold);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_pause_toggle);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_reset_game);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_audio_mute_toggle);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_slow_motion_hold);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_menu_toggle);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_turbo_hold);
				lstRetroArchFunctions.Items.Add(strings.retroarch_function_take_screenshot);
			}
			else
			{
				lstRetroArchFunctions.Items.Add(strings.snes9x_function_open_menu);
				lstRetroArchFunctions.Items.Add(strings.snes9x_function_disable_frame_limit);
				picUp.Visible = false;
				picDown.Visible = false;
				picLeft.Visible = false;
				picRight.Visible = false;
			}
			base.PickedFunction = currentFunction;
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(currentFunction, Platform.PLATFORM_SNES));
			Point location = picUp.Location;
			picJoystick.Controls.Add(picUp);
			picUp.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picDown.Location;
			picJoystick.Controls.Add(picDown);
			picDown.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picLeft.Location;
			picJoystick.Controls.Add(picLeft);
			picLeft.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picRight.Location;
			picJoystick.Controls.Add(picRight);
			picRight.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picA.Location;
			picJoystick.Controls.Add(picA);
			picA.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picB.Location;
			picJoystick.Controls.Add(picB);
			picB.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picX.Location;
			picJoystick.Controls.Add(picX);
			picX.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picY.Location;
			picJoystick.Controls.Add(picY);
			picY.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picL.Location;
			picJoystick.Controls.Add(picL);
			picL.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picR.Location;
			picJoystick.Controls.Add(picR);
			picR.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picSelect.Location;
			picJoystick.Controls.Add(picSelect);
			picSelect.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
			location = picStart.Location;
			picJoystick.Controls.Add(picStart);
			picStart.Location = new Point(location.X - picJoystick.Location.X, location.Y - picJoystick.Location.Y);
		}

		private void picUp_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_up_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picUp_MouseEnter(object sender, EventArgs e)
		{
			picUp.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_up_", Platform.PLATFORM_SNES));
		}

		private void picDown_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_down_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picDown_MouseEnter(object sender, EventArgs e)
		{
			picDown.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_down_", Platform.PLATFORM_SNES));
		}

		private void picLeft_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_left_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picLeft_MouseEnter(object sender, EventArgs e)
		{
			picLeft.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_left_", Platform.PLATFORM_SNES));
		}

		private void picRight_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_right_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picRight_MouseEnter(object sender, EventArgs e)
		{
			picRight.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_right_", Platform.PLATFORM_SNES));
		}

		private void picA_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_a_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picA_MouseEnter(object sender, EventArgs e)
		{
			picA.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_a_", Platform.PLATFORM_SNES));
		}

		private void picB_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_b_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picB_MouseEnter(object sender, EventArgs e)
		{
			picB.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_b_", Platform.PLATFORM_SNES));
		}

		private void picX_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_x_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picX_MouseEnter(object sender, EventArgs e)
		{
			picX.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_x_", Platform.PLATFORM_SNES));
		}

		private void picY_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_y_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picY_MouseEnter(object sender, EventArgs e)
		{
			picY.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_y_", Platform.PLATFORM_SNES));
		}

		private void picL_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_l_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picL_MouseEnter(object sender, EventArgs e)
		{
			picL.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_l_", Platform.PLATFORM_SNES));
		}

		private void picR_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_r_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picR_MouseEnter(object sender, EventArgs e)
		{
			picR.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_r_", Platform.PLATFORM_SNES));
		}

		private void picSelect_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_select_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picSelect_MouseEnter(object sender, EventArgs e)
		{
			picSelect.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_select_", Platform.PLATFORM_SNES));
		}

		private void picStart_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "input_player1_start_";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void picStart_MouseEnter(object sender, EventArgs e)
		{
			picStart.BorderStyle = BorderStyle.FixedSingle;
			lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable("input_player1_start_", Platform.PLATFORM_SNES));
		}

		private void lstRetroArchFunctions_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (IsRetroArchForwarder)
			{
				base.PickedFunction = Mapping3DS.RETROARCH_FUNCTIONS[lstRetroArchFunctions.SelectedIndex];
			}
			else
			{
				base.PickedFunction = Mapping3DS.SNES9X_FUNCTIONS[lstRetroArchFunctions.SelectedIndex];
			}
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void lstRetroArchFunctions_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (IsRetroArchForwarder)
			{
				lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable(Mapping3DS.RETROARCH_FUNCTIONS[lstRetroArchFunctions.SelectedIndex], Platform.PLATFORM_SNES));
			}
			else
			{
				lblShowPickedFunction.Text = string.Format(strings.controller_picking, Mapping3DS.TranslateFunctionToHumanReadable(Mapping3DS.SNES9X_FUNCTIONS[lstRetroArchFunctions.SelectedIndex], Platform.PLATFORM_SNES));
			}
		}

		private void btnUnmap_Click(object sender, EventArgs e)
		{
			base.PickedFunction = "nul";
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void frmSNESButtonPicker_MouseEnter(object sender, EventArgs e)
		{
			picUp.BorderStyle = BorderStyle.None;
			picDown.BorderStyle = BorderStyle.None;
			picLeft.BorderStyle = BorderStyle.None;
			picRight.BorderStyle = BorderStyle.None;
			picA.BorderStyle = BorderStyle.None;
			picB.BorderStyle = BorderStyle.None;
			picX.BorderStyle = BorderStyle.None;
			picY.BorderStyle = BorderStyle.None;
			picL.BorderStyle = BorderStyle.None;
			picR.BorderStyle = BorderStyle.None;
			picStart.BorderStyle = BorderStyle.None;
			picSelect.BorderStyle = BorderStyle.None;
			lblShowPickedFunction.Text = "";
		}

		private void picJoystick_MouseEnter(object sender, EventArgs e)
		{
			frmSNESButtonPicker_MouseEnter(sender, e);
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
			Rectangle rect = new Rectangle(0, 0, panel1.Width, panel1.Height);
			using (LinearGradientBrush brush = new LinearGradientBrush(rect, Color.White, BackColor, LinearGradientMode.Horizontal))
			{
				e.Graphics.FillRectangle(brush, rect);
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.SNES.frmSNESButtonPicker));
			this.picJoystick = new System.Windows.Forms.PictureBox();
			this.picUp = new System.Windows.Forms.PictureBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lstRetroArchFunctions = new System.Windows.Forms.ListBox();
			this.picDown = new System.Windows.Forms.PictureBox();
			this.picLeft = new System.Windows.Forms.PictureBox();
			this.picRight = new System.Windows.Forms.PictureBox();
			this.lblShowCurrentFunction = new System.Windows.Forms.Label();
			this.picA = new System.Windows.Forms.PictureBox();
			this.picB = new System.Windows.Forms.PictureBox();
			this.picStart = new System.Windows.Forms.PictureBox();
			this.lblShowPickedFunction = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.btnUnmap = new System.Windows.Forms.Button();
			this.picSelect = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.picY = new System.Windows.Forms.PictureBox();
			this.picX = new System.Windows.Forms.PictureBox();
			this.picL = new System.Windows.Forms.PictureBox();
			this.picR = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.picJoystick).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picUp).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picLeft).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picRight).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picA).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picStart).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picSelect).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.picY).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picX).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picL).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.picR).BeginInit();
			base.SuspendLayout();
			this.picJoystick.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_layout_snes;
			componentResourceManager.ApplyResources(this.picJoystick, "picJoystick");
			this.picJoystick.Name = "picJoystick";
			this.picJoystick.TabStop = false;
			this.picJoystick.MouseEnter += new System.EventHandler(picJoystick_MouseEnter);
			this.picUp.BackColor = System.Drawing.Color.Transparent;
			this.picUp.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picUp, "picUp");
			this.picUp.Name = "picUp";
			this.picUp.TabStop = false;
			this.picUp.Click += new System.EventHandler(picUp_Click);
			this.picUp.MouseEnter += new System.EventHandler(picUp_MouseEnter);
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			this.lstRetroArchFunctions.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.lstRetroArchFunctions, "lstRetroArchFunctions");
			this.lstRetroArchFunctions.Name = "lstRetroArchFunctions";
			this.lstRetroArchFunctions.SelectedIndexChanged += new System.EventHandler(lstRetroArchFunctions_SelectedIndexChanged);
			this.lstRetroArchFunctions.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(lstRetroArchFunctions_MouseDoubleClick);
			this.picDown.BackColor = System.Drawing.Color.Transparent;
			this.picDown.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picDown, "picDown");
			this.picDown.Name = "picDown";
			this.picDown.TabStop = false;
			this.picDown.Click += new System.EventHandler(picDown_Click);
			this.picDown.MouseEnter += new System.EventHandler(picDown_MouseEnter);
			this.picLeft.BackColor = System.Drawing.Color.Transparent;
			this.picLeft.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picLeft, "picLeft");
			this.picLeft.Name = "picLeft";
			this.picLeft.TabStop = false;
			this.picLeft.Click += new System.EventHandler(picLeft_Click);
			this.picLeft.MouseEnter += new System.EventHandler(picLeft_MouseEnter);
			this.picRight.BackColor = System.Drawing.Color.Transparent;
			this.picRight.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picRight, "picRight");
			this.picRight.Name = "picRight";
			this.picRight.TabStop = false;
			this.picRight.Click += new System.EventHandler(picRight_Click);
			this.picRight.MouseEnter += new System.EventHandler(picRight_MouseEnter);
			componentResourceManager.ApplyResources(this.lblShowCurrentFunction, "lblShowCurrentFunction");
			this.lblShowCurrentFunction.ForeColor = System.Drawing.Color.Green;
			this.lblShowCurrentFunction.Name = "lblShowCurrentFunction";
			this.picA.BackColor = System.Drawing.Color.Transparent;
			this.picA.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picA, "picA");
			this.picA.Name = "picA";
			this.picA.TabStop = false;
			this.picA.Click += new System.EventHandler(picA_Click);
			this.picA.MouseEnter += new System.EventHandler(picA_MouseEnter);
			this.picB.BackColor = System.Drawing.Color.Transparent;
			this.picB.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picB, "picB");
			this.picB.Name = "picB";
			this.picB.TabStop = false;
			this.picB.Click += new System.EventHandler(picB_Click);
			this.picB.MouseEnter += new System.EventHandler(picB_MouseEnter);
			this.picStart.BackColor = System.Drawing.Color.Transparent;
			this.picStart.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picStart, "picStart");
			this.picStart.Name = "picStart";
			this.picStart.TabStop = false;
			this.picStart.Click += new System.EventHandler(picStart_Click);
			this.picStart.MouseEnter += new System.EventHandler(picStart_MouseEnter);
			componentResourceManager.ApplyResources(this.lblShowPickedFunction, "lblShowPickedFunction");
			this.lblShowPickedFunction.ForeColor = System.Drawing.Color.Green;
			this.lblShowPickedFunction.Name = "lblShowPickedFunction";
			componentResourceManager.ApplyResources(this.label3, "label3");
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Name = "label3";
			this.btnUnmap.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
			componentResourceManager.ApplyResources(this.btnUnmap, "btnUnmap");
			this.btnUnmap.Name = "btnUnmap";
			this.btnUnmap.UseVisualStyleBackColor = true;
			this.btnUnmap.Click += new System.EventHandler(btnUnmap_Click);
			this.picSelect.BackColor = System.Drawing.Color.Transparent;
			this.picSelect.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picSelect, "picSelect");
			this.picSelect.Name = "picSelect";
			this.picSelect.TabStop = false;
			this.picSelect.Click += new System.EventHandler(picSelect_Click);
			this.picSelect.MouseEnter += new System.EventHandler(picSelect_MouseEnter);
			this.panel1.Controls.Add(this.lstRetroArchFunctions);
			this.panel1.Controls.Add(this.btnUnmap);
			this.panel1.Controls.Add(this.label3);
			componentResourceManager.ApplyResources(this.panel1, "panel1");
			this.panel1.Name = "panel1";
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
			this.picY.BackColor = System.Drawing.Color.Transparent;
			this.picY.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picY, "picY");
			this.picY.Name = "picY";
			this.picY.TabStop = false;
			this.picY.Click += new System.EventHandler(picY_Click);
			this.picY.MouseEnter += new System.EventHandler(picY_MouseEnter);
			this.picX.BackColor = System.Drawing.Color.Transparent;
			this.picX.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picX, "picX");
			this.picX.Name = "picX";
			this.picX.TabStop = false;
			this.picX.Click += new System.EventHandler(picX_Click);
			this.picX.MouseEnter += new System.EventHandler(picX_MouseEnter);
			this.picL.BackColor = System.Drawing.Color.Transparent;
			this.picL.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picL, "picL");
			this.picL.Name = "picL";
			this.picL.TabStop = false;
			this.picL.Click += new System.EventHandler(picL_Click);
			this.picL.MouseEnter += new System.EventHandler(picL_MouseEnter);
			this.picR.BackColor = System.Drawing.Color.Transparent;
			this.picR.Cursor = System.Windows.Forms.Cursors.Hand;
			componentResourceManager.ApplyResources(this.picR, "picR");
			this.picR.Name = "picR";
			this.picR.TabStop = false;
			this.picR.Click += new System.EventHandler(picR_Click);
			this.picR.MouseEnter += new System.EventHandler(picR_MouseEnter);
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.picL);
			base.Controls.Add(this.picR);
			base.Controls.Add(this.picY);
			base.Controls.Add(this.picX);
			base.Controls.Add(this.picSelect);
			base.Controls.Add(this.lblShowPickedFunction);
			base.Controls.Add(this.picStart);
			base.Controls.Add(this.picB);
			base.Controls.Add(this.picA);
			base.Controls.Add(this.lblShowCurrentFunction);
			base.Controls.Add(this.picRight);
			base.Controls.Add(this.picLeft);
			base.Controls.Add(this.picDown);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.picUp);
			base.Controls.Add(this.picJoystick);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmSNESButtonPicker";
			base.MouseEnter += new System.EventHandler(frmSNESButtonPicker_MouseEnter);
			((System.ComponentModel.ISupportInitialize)this.picJoystick).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picUp).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picDown).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picLeft).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picRight).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picA).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picStart).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picSelect).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.picY).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picX).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picL).EndInit();
			((System.ComponentModel.ISupportInitialize)this.picR).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
