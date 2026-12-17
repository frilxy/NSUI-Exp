using System;
using New_Super_Ultimate_Injector_for_3DS.GBA;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class PatchButtonCombo
	{
		public bool UsingA;

		public bool UsingB;

		public bool UsingSelect;

		public bool UsingStart;

		public bool UsingUp;

		public bool UsingDown;

		public bool UsingLeft;

		public bool UsingRight;

		public bool UsingL;

		public bool UsingR;

		public PatchButtonCombo(PatchButtonCombo original)
		{
			UsingA = original.UsingA;
			UsingB = original.UsingB;
			UsingSelect = original.UsingSelect;
			UsingStart = original.UsingStart;
			UsingUp = original.UsingUp;
			UsingDown = original.UsingDown;
			UsingLeft = original.UsingLeft;
			UsingRight = original.UsingRight;
			UsingL = original.UsingL;
			UsingR = original.UsingR;
		}

		public PatchButtonCombo(frmGBAInject.PatchButtonComboType patchButtonComboType)
		{
			switch (patchButtonComboType)
			{
			case frmGBAInject.PatchButtonComboType.BUTTON_COMBO_REBOOT:
				UsingA = false;
				UsingB = false;
				UsingSelect = true;
				UsingStart = true;
				UsingUp = false;
				UsingDown = false;
				UsingLeft = false;
				UsingRight = false;
				UsingL = true;
				UsingR = true;
				break;
			case frmGBAInject.PatchButtonComboType.BUTTON_COMBO_WAKE_UP:
				UsingA = false;
				UsingB = false;
				UsingSelect = true;
				UsingStart = true;
				UsingUp = false;
				UsingDown = false;
				UsingLeft = false;
				UsingRight = false;
				UsingL = false;
				UsingR = false;
				break;
			case frmGBAInject.PatchButtonComboType.BUTTON_COMBO_SLEEP:
				UsingA = false;
				UsingB = false;
				UsingSelect = false;
				UsingStart = true;
				UsingUp = false;
				UsingDown = false;
				UsingLeft = false;
				UsingRight = false;
				UsingL = true;
				UsingR = true;
				break;
			}
		}

		public PatchButtonCombo(bool usingA, bool usingB, bool usingSelect, bool usingStart, bool usingUp, bool usingDown, bool usingLeft, bool usingRight, bool usingL, bool usingR)
		{
			UsingA = usingA;
			UsingB = usingB;
			UsingSelect = usingSelect;
			UsingStart = usingStart;
			UsingUp = usingUp;
			UsingDown = usingDown;
			UsingLeft = usingLeft;
			UsingRight = usingRight;
			UsingL = usingL;
			UsingR = usingR;
		}
	}
}
