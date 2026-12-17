using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS.FDS;
using New_Super_Ultimate_Injector_for_3DS.GB;
using New_Super_Ultimate_Injector_for_3DS.GBA;
using New_Super_Ultimate_Injector_for_3DS.GBC;
using New_Super_Ultimate_Injector_for_3DS.GEN;
using New_Super_Ultimate_Injector_for_3DS.NES;
using New_Super_Ultimate_Injector_for_3DS.Properties;
using New_Super_Ultimate_Injector_for_3DS.SNES;

namespace New_Super_Ultimate_Injector_for_3DS
{
	public class frmButtonRemapper : Form
	{
		public Mapping3DS FinalMapping;

		private Platform Platform;

		private NESInjectionMethod NESInjectionMethod;

		private FDSInjectionMethod FDSInjectionMethod;

		private SNESInjectionMethod SNESInjectionMethod;

		private GENInjectionMethod GENInjectionMethod;

		private IContainer components;

		private PictureBox pic3dsDPadRight;

		private PictureBox pic3dsDPadLeft;

		private PictureBox pic3dsDPadDown;

		private PictureBox pic3dsDPadUp;

		private PictureBox pic3dsDPad;

		private PictureBox pic3dsButtonSelect;

		private PictureBox pic3dsButtonStart;

		private PictureBox pic3dsButtonL;

		private PictureBox pic3dsButtonZL;

		private PictureBox pic3dsButtonR;

		private PictureBox pic3dsButtonZR;

		private PictureBox pic3dsCStickRight;

		private PictureBox pic3dsCStickLeft;

		private PictureBox pic3dsCStickDown;

		private PictureBox pic3dsCStickUp;

		private PictureBox pic3dsCirclePadRight;

		private PictureBox pic3dsCirclePadLeft;

		private PictureBox pic3dsCirclePadDown;

		private PictureBox pic3dsCirclePadUp;

		private PictureBox pic3DS;

		private PictureBox pic3dsCStick;

		private PictureBox pic3dsButtonA;

		private PictureBox pic3dsCirclePad;

		private PictureBox pic3dsButtonB;

		private PictureBox pic3dsButtonY;

		private PictureBox pic3dsButtonX;

		private Label lblShowCurrentFunction;

		private Button btnCancel;

		private Button btnOk;

		public frmButtonRemapper(Mapping3DS actual, Platform platform)
		{
			InitializeComponent();
			Text = strings.button_remapper_title;
			btnOk.Text = strings.dialog_ok;
			btnCancel.Text = strings.dialog_cancel;
			Platform = platform;
			FinalMapping = new Mapping3DS(actual);
		}

		public frmButtonRemapper(Mapping3DS actual, Platform platform, NESInjectionMethod injectionMethod)
		{
			InitializeComponent();
			Text = strings.button_remapper_title;
			btnOk.Text = strings.dialog_ok;
			btnCancel.Text = strings.dialog_cancel;
			bool num = injectionMethod == NESInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER || injectionMethod == NESInjectionMethod.METHOD_RETROARCH_QUICKNES_FORWARDER;
			NESInjectionMethod = injectionMethod;
			Platform = platform;
			FinalMapping = new Mapping3DS(actual);
			if (num)
			{
				FinalMapping = Mapping3DS.RemoveInvalidMappingsForRetroArch(FinalMapping);
				return;
			}
			FinalMapping = Mapping3DS.RemoveInvalidMappingsForVirtuaNES(FinalMapping);
			pic3dsCStick.Visible = false;
			pic3dsCStickUp.Visible = false;
			pic3dsCStickDown.Visible = false;
			pic3dsCStickLeft.Visible = false;
			pic3dsCStickRight.Visible = false;
			pic3dsDPad.Visible = false;
			pic3dsDPadUp.Visible = false;
			pic3dsDPadDown.Visible = false;
			pic3dsDPadLeft.Visible = false;
			pic3dsDPadRight.Visible = false;
			pic3dsCirclePad.Visible = false;
			pic3dsCirclePadUp.Visible = false;
			pic3dsCirclePadDown.Visible = false;
			pic3dsCirclePadLeft.Visible = false;
			pic3dsCirclePadRight.Visible = false;
		}

		public frmButtonRemapper(Mapping3DS actual, Platform platform, FDSInjectionMethod injectionMethod)
		{
			InitializeComponent();
			Text = strings.button_remapper_title;
			btnOk.Text = strings.dialog_ok;
			btnCancel.Text = strings.dialog_cancel;
			bool num = injectionMethod == FDSInjectionMethod.METHOD_RETROARCH_FCEUMM_FORWARDER || injectionMethod == FDSInjectionMethod.METHOD_RETROARCH_NESTOPIA_FORWARDER;
			FDSInjectionMethod = injectionMethod;
			Platform = platform;
			FinalMapping = new Mapping3DS(actual);
			if (num)
			{
				FinalMapping = Mapping3DS.RemoveInvalidMappingsForRetroArch(FinalMapping);
				return;
			}
			FinalMapping = Mapping3DS.RemoveInvalidMappingsForVirtuaNES(FinalMapping);
			pic3dsCStick.Visible = false;
			pic3dsCStickUp.Visible = false;
			pic3dsCStickDown.Visible = false;
			pic3dsCStickLeft.Visible = false;
			pic3dsCStickRight.Visible = false;
			pic3dsDPad.Visible = false;
			pic3dsDPadUp.Visible = false;
			pic3dsDPadDown.Visible = false;
			pic3dsDPadLeft.Visible = false;
			pic3dsDPadRight.Visible = false;
			pic3dsCirclePad.Visible = false;
			pic3dsCirclePadUp.Visible = false;
			pic3dsCirclePadDown.Visible = false;
			pic3dsCirclePadLeft.Visible = false;
			pic3dsCirclePadRight.Visible = false;
		}

		public frmButtonRemapper(Mapping3DS actual, Platform platform, SNESInjectionMethod injectionMethod)
		{
			InitializeComponent();
			Text = strings.button_remapper_title;
			btnOk.Text = strings.dialog_ok;
			btnCancel.Text = strings.dialog_cancel;
			bool num = injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_CATSFC_FORWARDER || injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_CATSFC_PLUS_FORWARDER || injectionMethod == SNESInjectionMethod.METHOD_RETROARCH_POCKETSNES_FORWARDER;
			SNESInjectionMethod = injectionMethod;
			Platform = platform;
			FinalMapping = new Mapping3DS(actual);
			if (num)
			{
				FinalMapping = Mapping3DS.RemoveInvalidMappingsForRetroArch(FinalMapping);
				return;
			}
			FinalMapping = Mapping3DS.RemoveInvalidMappingsForSnes9x(FinalMapping);
			pic3dsCStick.Visible = false;
			pic3dsCStickUp.Visible = false;
			pic3dsCStickDown.Visible = false;
			pic3dsCStickLeft.Visible = false;
			pic3dsCStickRight.Visible = false;
			pic3dsDPad.Visible = false;
			pic3dsDPadUp.Visible = false;
			pic3dsDPadDown.Visible = false;
			pic3dsDPadLeft.Visible = false;
			pic3dsDPadRight.Visible = false;
			pic3dsCirclePad.Visible = false;
			pic3dsCirclePadUp.Visible = false;
			pic3dsCirclePadDown.Visible = false;
			pic3dsCirclePadLeft.Visible = false;
			pic3dsCirclePadRight.Visible = false;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void pic3dsCirclePadUp_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CirclePadUp, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CirclePadUp, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CirclePadUp, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CirclePadUp);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CirclePadUp);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CirclePadUp);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CirclePadUp);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CirclePadUp = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCirclePadDown_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CirclePadDown, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CirclePadDown, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CirclePadDown, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CirclePadDown);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CirclePadDown);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CirclePadDown);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CirclePadDown);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CirclePadDown = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCirclePadLeft_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CirclePadLeft, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CirclePadLeft, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CirclePadLeft, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CirclePadLeft);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CirclePadLeft);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CirclePadLeft);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CirclePadLeft);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CirclePadLeft = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCirclePadRight_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CirclePadRight, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CirclePadRight, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CirclePadRight, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CirclePadRight);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CirclePadRight);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CirclePadRight);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CirclePadRight);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CirclePadRight = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsDPadUp_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.DPadUp, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.DPadUp, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.DPadUp, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.DPadUp);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.DPadUp);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.DPadUp);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.DPadUp);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.DPadUp = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsDPadDown_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.DPadDown, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.DPadDown, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.DPadDown, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.DPadDown);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.DPadDown);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.DPadDown);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.DPadDown);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.DPadDown = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsDPadLeft_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.DPadLeft, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.DPadLeft, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.DPadLeft, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.DPadLeft);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.DPadLeft);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.DPadLeft);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.DPadLeft);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.DPadLeft = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsDPadRight_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.DPadRight, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.DPadRight, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.DPadRight, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.DPadRight);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.DPadRight);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.DPadRight);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.DPadRight);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.DPadRight = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCStickUp_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CStickUp, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CStickUp, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CStickUp, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CStickUp);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CStickUp);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CStickUp);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CStickUp);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CStickUp = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCStickDown_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CStickDown, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CStickDown, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CStickDown, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CStickDown);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CStickDown);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CStickDown);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CStickDown);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CStickDown = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCStickLeft_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CStickLeft, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CStickLeft, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CStickLeft, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CStickLeft);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CStickLeft);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CStickLeft);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CStickLeft);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CStickLeft = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCStickRight_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.CStickRight, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.CStickRight, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.CStickRight, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.CStickRight);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.CStickRight);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.CStickRight);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.CStickRight);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.CStickRight = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonX_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonX, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonX, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonX, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonX);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonX);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonX);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonX);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonX = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonA_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonA, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonA, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonA, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonA);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonA);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonA);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonA);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonA = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonB_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonB, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonB, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonB, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonB);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonB);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonB);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonB);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonB = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonY_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonY, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonY, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonY, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonY);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonY);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonY);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonY);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonY = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonStart_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonStart, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonStart, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonStart, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonStart);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonStart);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonStart);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonStart);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonStart = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonSelect_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonSelect, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonSelect, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonSelect, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonSelect);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonSelect);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonSelect);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonSelect);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonSelect = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonR_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonR, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonR, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonR, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonR);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonR);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonR);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonR);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonR = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonL_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonL, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonL, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonL, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonL);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonL);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonL);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonL);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonL = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonZL_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonZL, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonZL, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonZL, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonZL);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonZL);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonZL);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonZL);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonZL = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsButtonZR_Click(object sender, EventArgs e)
		{
			frmBaseButtonPicker frmBaseButtonPicker2 = null;
			switch (Platform)
			{
			case Platform.PLATFORM_NES:
				frmBaseButtonPicker2 = new frmNESButtonPicker(FinalMapping.ButtonZR, NESInjectionMethod);
				break;
			case Platform.PLATFORM_FDS:
				frmBaseButtonPicker2 = new frmFDSButtonPicker(FinalMapping.ButtonZR, FDSInjectionMethod);
				break;
			case Platform.PLATFORM_SNES:
				frmBaseButtonPicker2 = new frmSNESButtonPicker(FinalMapping.ButtonZR, SNESInjectionMethod);
				break;
			case Platform.PLATFORM_GB:
				frmBaseButtonPicker2 = new frmGBButtonPicker(FinalMapping.ButtonZR);
				break;
			case Platform.PLATFORM_GBC:
				frmBaseButtonPicker2 = new frmGBCButtonPicker(FinalMapping.ButtonZR);
				break;
			case Platform.PLATFORM_GBA:
				frmBaseButtonPicker2 = new frmGBAButtonPicker(FinalMapping.ButtonZR);
				break;
			case Platform.PLATFORM_GEN:
				frmBaseButtonPicker2 = new frmGENButtonPicker(FinalMapping.ButtonZR);
				break;
			}
			if (frmBaseButtonPicker2.ShowDialog() == DialogResult.OK)
			{
				FinalMapping.ButtonZR = frmBaseButtonPicker2.PickedFunction;
			}
		}

		private void pic3dsCirclePadUp_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CirclePadUp, Platform));
		}

		private void pic3dsCirclePadDown_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CirclePadDown, Platform));
		}

		private void pic3dsCirclePadLeft_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CirclePadLeft, Platform));
		}

		private void pic3dsCirclePadRight_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CirclePadRight, Platform));
		}

		private void pic3dsDPadUp_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.DPadUp, Platform));
		}

		private void pic3dsDPadDown_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.DPadDown, Platform));
		}

		private void pic3dsDPadLeft_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.DPadLeft, Platform));
		}

		private void pic3dsDPadRight_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.DPadRight, Platform));
		}

		private void pic3dsCStickUp_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CStickUp, Platform));
		}

		private void pic3dsCStickDown_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CStickDown, Platform));
		}

		private void pic3dsCStickLeft_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CStickLeft, Platform));
		}

		private void pic3dsCStickRight_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.CStickRight, Platform));
		}

		private void pic3dsButtonA_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonA, Platform));
		}

		private void pic3dsButtonB_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonB, Platform));
		}

		private void pic3dsButtonX_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonX, Platform));
		}

		private void pic3dsButtonY_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonY, Platform));
		}

		private void pic3dsButtonStart_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonStart, Platform));
		}

		private void pic3dsButtonSelect_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonSelect, Platform));
		}

		private void pic3dsButtonL_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonL, Platform));
		}

		private void pic3dsButtonR_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonR, Platform));
		}

		private void pic3dsButtonZL_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonZL, Platform));
		}

		private void pic3dsButtonZR_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = string.Format(strings.controller_current_function, Mapping3DS.TranslateFunctionToHumanReadable(FinalMapping.ButtonZR, Platform));
		}

		private void frmButtonRemapper_MouseEnter(object sender, EventArgs e)
		{
			lblShowCurrentFunction.Text = "";
		}

		private void btnSaveLayoutScheme_Click(object sender, EventArgs e)
		{
			string contents = "BUTTON_3DS_B = " + FinalMapping.ButtonB + "\nBUTTON_3DS_Y = " + FinalMapping.ButtonY + "\nBUTTON_3DS_SELECT = " + FinalMapping.ButtonSelect + "\nBUTTON_3DS_START = " + FinalMapping.ButtonStart + "\nBUTTON_3DS_DPAD_UP = " + FinalMapping.DPadUp + "\nBUTTON_3DS_DPAD_DOWN = " + FinalMapping.DPadDown + "\nBUTTON_3DS_DPAD_LEFT = " + FinalMapping.DPadLeft + "\nBUTTON_3DS_DPAD_RIGHT = " + FinalMapping.DPadRight + "\nBUTTON_3DS_A = " + FinalMapping.ButtonA + "\nBUTTON_3DS_X = " + FinalMapping.ButtonX + "\nBUTTON_3DS_L = " + FinalMapping.ButtonL + "\nBUTTON_3DS_R = " + FinalMapping.ButtonR + "\nBUTTON_3DS_ZL = " + FinalMapping.ButtonZL + "\nBUTTON_3DS_ZR = " + FinalMapping.ButtonZR + "\nBUTTON_3DS_CIRCLEPAD_UP = " + FinalMapping.CirclePadUp + "\nBUTTON_3DS_CIRCLEPAD_DOWN = " + FinalMapping.CirclePadDown + "\nBUTTON_3DS_CIRCLEPAD_LEFT = " + FinalMapping.CirclePadLeft + "\nBUTTON_3DS_CIRCLEPAD_RIGHT = " + FinalMapping.CirclePadRight + "\nBUTTON_3DS_C_STICK_UP = " + FinalMapping.CStickUp + "\nBUTTON_3DS_C_STICK_DOWN = " + FinalMapping.CStickDown + "\nBUTTON_3DS_C_STICK_LEFT = " + FinalMapping.CStickLeft + "\nBUTTON_3DS_C_STICK_RIGHT = " + FinalMapping.CStickRight + "\n";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "3DS Buttons Layout Scheme (*.ini) | *.ini; | All Files | *";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				File.WriteAllText(saveFileDialog.FileName, contents);
			}
		}

		private void btnLoadLayoutScheme_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "3DS Buttons Layout Scheme (*.ini) | *.ini; | All Files | *";
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			TextReader textReader = null;
			string text = null;
			string fileName = openFileDialog.FileName;
			if (!File.Exists(fileName))
			{
				return;
			}
			try
			{
				textReader = new StreamReader(fileName);
				text = textReader.ReadLine();
				FinalMapping.ButtonB = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonY = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonSelect = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonStart = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.DPadUp = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.DPadDown = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.DPadLeft = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.DPadRight = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonA = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonX = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonL = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonR = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonZL = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.ButtonZR = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CirclePadUp = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CirclePadDown = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CirclePadLeft = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CirclePadRight = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CStickUp = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CStickDown = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CStickLeft = text.Substring(text.IndexOf("=") + 2);
				text = textReader.ReadLine();
				FinalMapping.CStickRight = text.Substring(text.IndexOf("=") + 2);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				textReader?.Close();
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(New_Super_Ultimate_Injector_for_3DS.frmButtonRemapper));
			this.pic3dsDPadRight = new System.Windows.Forms.PictureBox();
			this.pic3dsDPadLeft = new System.Windows.Forms.PictureBox();
			this.pic3dsDPadDown = new System.Windows.Forms.PictureBox();
			this.pic3dsDPadUp = new System.Windows.Forms.PictureBox();
			this.pic3dsDPad = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonSelect = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonStart = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonL = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonZL = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonR = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonZR = new System.Windows.Forms.PictureBox();
			this.pic3dsCStickRight = new System.Windows.Forms.PictureBox();
			this.pic3dsCStickLeft = new System.Windows.Forms.PictureBox();
			this.pic3dsCStickDown = new System.Windows.Forms.PictureBox();
			this.pic3dsCStickUp = new System.Windows.Forms.PictureBox();
			this.pic3dsCirclePadRight = new System.Windows.Forms.PictureBox();
			this.pic3dsCirclePadLeft = new System.Windows.Forms.PictureBox();
			this.pic3dsCirclePadDown = new System.Windows.Forms.PictureBox();
			this.pic3dsCirclePadUp = new System.Windows.Forms.PictureBox();
			this.pic3DS = new System.Windows.Forms.PictureBox();
			this.pic3dsCStick = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonA = new System.Windows.Forms.PictureBox();
			this.pic3dsCirclePad = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonB = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonY = new System.Windows.Forms.PictureBox();
			this.pic3dsButtonX = new System.Windows.Forms.PictureBox();
			this.lblShowCurrentFunction = new System.Windows.Forms.Label();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOk = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadRight).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadLeft).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadUp).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPad).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonSelect).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonStart).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonL).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonZL).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonR).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonZR).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickRight).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickLeft).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickUp).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadRight).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadLeft).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadUp).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DS).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStick).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonA).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePad).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonB).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonY).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonX).BeginInit();
			base.SuspendLayout();
			this.pic3dsDPadRight.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsDPadRight.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_right_3ds;
			componentResourceManager.ApplyResources(this.pic3dsDPadRight, "pic3dsDPadRight");
			this.pic3dsDPadRight.Name = "pic3dsDPadRight";
			this.pic3dsDPadRight.TabStop = false;
			this.pic3dsDPadRight.Click += new System.EventHandler(pic3dsDPadRight_Click);
			this.pic3dsDPadRight.MouseEnter += new System.EventHandler(pic3dsDPadRight_MouseEnter);
			this.pic3dsDPadLeft.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsDPadLeft.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_left_3ds;
			componentResourceManager.ApplyResources(this.pic3dsDPadLeft, "pic3dsDPadLeft");
			this.pic3dsDPadLeft.Name = "pic3dsDPadLeft";
			this.pic3dsDPadLeft.TabStop = false;
			this.pic3dsDPadLeft.Click += new System.EventHandler(pic3dsDPadLeft_Click);
			this.pic3dsDPadLeft.MouseEnter += new System.EventHandler(pic3dsDPadLeft_MouseEnter);
			this.pic3dsDPadDown.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsDPadDown.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_down_3ds;
			componentResourceManager.ApplyResources(this.pic3dsDPadDown, "pic3dsDPadDown");
			this.pic3dsDPadDown.Name = "pic3dsDPadDown";
			this.pic3dsDPadDown.TabStop = false;
			this.pic3dsDPadDown.Click += new System.EventHandler(pic3dsDPadDown_Click);
			this.pic3dsDPadDown.MouseEnter += new System.EventHandler(pic3dsDPadDown_MouseEnter);
			this.pic3dsDPadUp.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsDPadUp.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_up_3ds;
			componentResourceManager.ApplyResources(this.pic3dsDPadUp, "pic3dsDPadUp");
			this.pic3dsDPadUp.Name = "pic3dsDPadUp";
			this.pic3dsDPadUp.TabStop = false;
			this.pic3dsDPadUp.Click += new System.EventHandler(pic3dsDPadUp_Click);
			this.pic3dsDPadUp.MouseEnter += new System.EventHandler(pic3dsDPadUp_MouseEnter);
			this.pic3dsDPad.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.d_pad_3ds;
			componentResourceManager.ApplyResources(this.pic3dsDPad, "pic3dsDPad");
			this.pic3dsDPad.Name = "pic3dsDPad";
			this.pic3dsDPad.TabStop = false;
			this.pic3dsButtonSelect.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonSelect.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_select_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonSelect, "pic3dsButtonSelect");
			this.pic3dsButtonSelect.Name = "pic3dsButtonSelect";
			this.pic3dsButtonSelect.TabStop = false;
			this.pic3dsButtonSelect.Click += new System.EventHandler(pic3dsButtonSelect_Click);
			this.pic3dsButtonSelect.MouseEnter += new System.EventHandler(pic3dsButtonSelect_MouseEnter);
			this.pic3dsButtonStart.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonStart.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_start_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonStart, "pic3dsButtonStart");
			this.pic3dsButtonStart.Name = "pic3dsButtonStart";
			this.pic3dsButtonStart.TabStop = false;
			this.pic3dsButtonStart.Click += new System.EventHandler(pic3dsButtonStart_Click);
			this.pic3dsButtonStart.MouseEnter += new System.EventHandler(pic3dsButtonStart_MouseEnter);
			this.pic3dsButtonL.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonL.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_l_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonL, "pic3dsButtonL");
			this.pic3dsButtonL.Name = "pic3dsButtonL";
			this.pic3dsButtonL.TabStop = false;
			this.pic3dsButtonL.Click += new System.EventHandler(pic3dsButtonL_Click);
			this.pic3dsButtonL.MouseEnter += new System.EventHandler(pic3dsButtonL_MouseEnter);
			this.pic3dsButtonZL.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonZL.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_zl_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonZL, "pic3dsButtonZL");
			this.pic3dsButtonZL.Name = "pic3dsButtonZL";
			this.pic3dsButtonZL.TabStop = false;
			this.pic3dsButtonZL.Click += new System.EventHandler(pic3dsButtonZL_Click);
			this.pic3dsButtonZL.MouseEnter += new System.EventHandler(pic3dsButtonZL_MouseEnter);
			this.pic3dsButtonR.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonR.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_r_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonR, "pic3dsButtonR");
			this.pic3dsButtonR.Name = "pic3dsButtonR";
			this.pic3dsButtonR.TabStop = false;
			this.pic3dsButtonR.Click += new System.EventHandler(pic3dsButtonR_Click);
			this.pic3dsButtonR.MouseEnter += new System.EventHandler(pic3dsButtonR_MouseEnter);
			this.pic3dsButtonZR.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonZR.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_zr_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonZR, "pic3dsButtonZR");
			this.pic3dsButtonZR.Name = "pic3dsButtonZR";
			this.pic3dsButtonZR.TabStop = false;
			this.pic3dsButtonZR.Click += new System.EventHandler(pic3dsButtonZR_Click);
			this.pic3dsButtonZR.MouseEnter += new System.EventHandler(pic3dsButtonZR_MouseEnter);
			this.pic3dsCStickRight.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCStickRight.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_right_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCStickRight, "pic3dsCStickRight");
			this.pic3dsCStickRight.Name = "pic3dsCStickRight";
			this.pic3dsCStickRight.TabStop = false;
			this.pic3dsCStickRight.Click += new System.EventHandler(pic3dsCStickRight_Click);
			this.pic3dsCStickRight.MouseEnter += new System.EventHandler(pic3dsCStickRight_MouseEnter);
			this.pic3dsCStickLeft.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCStickLeft.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_left_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCStickLeft, "pic3dsCStickLeft");
			this.pic3dsCStickLeft.Name = "pic3dsCStickLeft";
			this.pic3dsCStickLeft.TabStop = false;
			this.pic3dsCStickLeft.Click += new System.EventHandler(pic3dsCStickLeft_Click);
			this.pic3dsCStickLeft.MouseEnter += new System.EventHandler(pic3dsCStickLeft_MouseEnter);
			this.pic3dsCStickDown.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCStickDown.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_down_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCStickDown, "pic3dsCStickDown");
			this.pic3dsCStickDown.Name = "pic3dsCStickDown";
			this.pic3dsCStickDown.TabStop = false;
			this.pic3dsCStickDown.Click += new System.EventHandler(pic3dsCStickDown_Click);
			this.pic3dsCStickDown.MouseEnter += new System.EventHandler(pic3dsCStickDown_MouseEnter);
			this.pic3dsCStickUp.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCStickUp.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_up_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCStickUp, "pic3dsCStickUp");
			this.pic3dsCStickUp.Name = "pic3dsCStickUp";
			this.pic3dsCStickUp.TabStop = false;
			this.pic3dsCStickUp.Click += new System.EventHandler(pic3dsCStickUp_Click);
			this.pic3dsCStickUp.MouseEnter += new System.EventHandler(pic3dsCStickUp_MouseEnter);
			this.pic3dsCirclePadRight.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCirclePadRight.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_right_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCirclePadRight, "pic3dsCirclePadRight");
			this.pic3dsCirclePadRight.Name = "pic3dsCirclePadRight";
			this.pic3dsCirclePadRight.TabStop = false;
			this.pic3dsCirclePadRight.Click += new System.EventHandler(pic3dsCirclePadRight_Click);
			this.pic3dsCirclePadRight.MouseEnter += new System.EventHandler(pic3dsCirclePadRight_MouseEnter);
			this.pic3dsCirclePadLeft.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCirclePadLeft.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_left_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCirclePadLeft, "pic3dsCirclePadLeft");
			this.pic3dsCirclePadLeft.Name = "pic3dsCirclePadLeft";
			this.pic3dsCirclePadLeft.TabStop = false;
			this.pic3dsCirclePadLeft.Click += new System.EventHandler(pic3dsCirclePadLeft_Click);
			this.pic3dsCirclePadLeft.MouseEnter += new System.EventHandler(pic3dsCirclePadLeft_MouseEnter);
			this.pic3dsCirclePadDown.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCirclePadDown.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_down_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCirclePadDown, "pic3dsCirclePadDown");
			this.pic3dsCirclePadDown.Name = "pic3dsCirclePadDown";
			this.pic3dsCirclePadDown.TabStop = false;
			this.pic3dsCirclePadDown.Click += new System.EventHandler(pic3dsCirclePadDown_Click);
			this.pic3dsCirclePadDown.MouseEnter += new System.EventHandler(pic3dsCirclePadDown_MouseEnter);
			this.pic3dsCirclePadUp.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsCirclePadUp.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.arrow_up_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCirclePadUp, "pic3dsCirclePadUp");
			this.pic3dsCirclePadUp.Name = "pic3dsCirclePadUp";
			this.pic3dsCirclePadUp.TabStop = false;
			this.pic3dsCirclePadUp.Click += new System.EventHandler(pic3dsCirclePadUp_Click);
			this.pic3dsCirclePadUp.MouseEnter += new System.EventHandler(pic3dsCirclePadUp_MouseEnter);
			this.pic3DS.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_layout_3ds;
			componentResourceManager.ApplyResources(this.pic3DS, "pic3DS");
			this.pic3DS.Name = "pic3DS";
			this.pic3DS.TabStop = false;
			this.pic3dsCStick.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.c_stick_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCStick, "pic3dsCStick");
			this.pic3dsCStick.Name = "pic3dsCStick";
			this.pic3dsCStick.TabStop = false;
			this.pic3dsButtonA.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonA.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_a_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonA, "pic3dsButtonA");
			this.pic3dsButtonA.Name = "pic3dsButtonA";
			this.pic3dsButtonA.TabStop = false;
			this.pic3dsButtonA.Click += new System.EventHandler(pic3dsButtonA_Click);
			this.pic3dsButtonA.MouseEnter += new System.EventHandler(pic3dsButtonA_MouseEnter);
			this.pic3dsCirclePad.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.circle_pad_3ds;
			componentResourceManager.ApplyResources(this.pic3dsCirclePad, "pic3dsCirclePad");
			this.pic3dsCirclePad.Name = "pic3dsCirclePad";
			this.pic3dsCirclePad.TabStop = false;
			this.pic3dsButtonB.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonB.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_b_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonB, "pic3dsButtonB");
			this.pic3dsButtonB.Name = "pic3dsButtonB";
			this.pic3dsButtonB.TabStop = false;
			this.pic3dsButtonB.Click += new System.EventHandler(pic3dsButtonB_Click);
			this.pic3dsButtonB.MouseEnter += new System.EventHandler(pic3dsButtonB_MouseEnter);
			this.pic3dsButtonY.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonY.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_y_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonY, "pic3dsButtonY");
			this.pic3dsButtonY.Name = "pic3dsButtonY";
			this.pic3dsButtonY.TabStop = false;
			this.pic3dsButtonY.Click += new System.EventHandler(pic3dsButtonY_Click);
			this.pic3dsButtonY.MouseEnter += new System.EventHandler(pic3dsButtonY_MouseEnter);
			this.pic3dsButtonX.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pic3dsButtonX.Image = New_Super_Ultimate_Injector_for_3DS.Properties.Resources.button_x_3ds;
			componentResourceManager.ApplyResources(this.pic3dsButtonX, "pic3dsButtonX");
			this.pic3dsButtonX.Name = "pic3dsButtonX";
			this.pic3dsButtonX.TabStop = false;
			this.pic3dsButtonX.Click += new System.EventHandler(pic3dsButtonX_Click);
			this.pic3dsButtonX.MouseEnter += new System.EventHandler(pic3dsButtonX_MouseEnter);
			componentResourceManager.ApplyResources(this.lblShowCurrentFunction, "lblShowCurrentFunction");
			this.lblShowCurrentFunction.ForeColor = System.Drawing.Color.Green;
			this.lblShowCurrentFunction.Name = "lblShowCurrentFunction";
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			componentResourceManager.ApplyResources(this.btnCancel, "btnCancel");
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.UseMnemonic = false;
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			componentResourceManager.ApplyResources(this.btnOk, "btnOk");
			this.btnOk.Name = "btnOk";
			this.btnOk.UseMnemonic = false;
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(btnOk_Click);
			base.AcceptButton = this.btnOk;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.btnCancel;
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOk);
			base.Controls.Add(this.lblShowCurrentFunction);
			base.Controls.Add(this.pic3dsDPadRight);
			base.Controls.Add(this.pic3dsDPadLeft);
			base.Controls.Add(this.pic3dsDPadDown);
			base.Controls.Add(this.pic3dsDPadUp);
			base.Controls.Add(this.pic3dsDPad);
			base.Controls.Add(this.pic3dsButtonSelect);
			base.Controls.Add(this.pic3dsButtonStart);
			base.Controls.Add(this.pic3dsButtonL);
			base.Controls.Add(this.pic3dsButtonZL);
			base.Controls.Add(this.pic3dsButtonR);
			base.Controls.Add(this.pic3dsButtonZR);
			base.Controls.Add(this.pic3dsCStickRight);
			base.Controls.Add(this.pic3dsCStickLeft);
			base.Controls.Add(this.pic3dsCStickDown);
			base.Controls.Add(this.pic3dsCStickUp);
			base.Controls.Add(this.pic3dsCirclePadRight);
			base.Controls.Add(this.pic3dsCirclePadLeft);
			base.Controls.Add(this.pic3dsCirclePadDown);
			base.Controls.Add(this.pic3dsCirclePadUp);
			base.Controls.Add(this.pic3DS);
			base.Controls.Add(this.pic3dsCStick);
			base.Controls.Add(this.pic3dsButtonA);
			base.Controls.Add(this.pic3dsCirclePad);
			base.Controls.Add(this.pic3dsButtonB);
			base.Controls.Add(this.pic3dsButtonY);
			base.Controls.Add(this.pic3dsButtonX);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmButtonRemapper";
			base.MouseEnter += new System.EventHandler(frmButtonRemapper_MouseEnter);
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadRight).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadLeft).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadDown).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPadUp).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsDPad).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonSelect).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonStart).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonL).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonZL).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonR).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonZR).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickRight).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickLeft).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickDown).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStickUp).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadRight).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadLeft).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadDown).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePadUp).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3DS).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCStick).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonA).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsCirclePad).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonB).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonY).EndInit();
			((System.ComponentModel.ISupportInitialize)this.pic3dsButtonX).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
