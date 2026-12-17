using System;

namespace New_Super_Ultimate_Injector_for_3DS
{
	[Serializable]
	public class OverscanCropInfo
	{
		private bool _enable;

		private bool _overscan_h;

		private bool _overscan_v;

		private int _clipUp;

		private int _clipDown;

		private int _clipLeft;

		private int _clipRight;

		public bool _stretchToFill;

		public bool Enable
		{
			get
			{
				return _enable;
			}
			set
			{
				_enable = value;
			}
		}

		public bool OverscanH
		{
			get
			{
				return _overscan_h;
			}
			set
			{
				_overscan_h = value;
			}
		}

		public bool OverscanV
		{
			get
			{
				return _overscan_v;
			}
			set
			{
				_overscan_v = value;
			}
		}

		public int ClipUp
		{
			get
			{
				return _clipUp;
			}
			set
			{
				_clipUp = value;
			}
		}

		public int ClipDown
		{
			get
			{
				return _clipDown;
			}
			set
			{
				_clipDown = value;
			}
		}

		public int ClipLeft
		{
			get
			{
				return _clipLeft;
			}
			set
			{
				_clipLeft = value;
			}
		}

		public int ClipRight
		{
			get
			{
				return _clipRight;
			}
			set
			{
				_clipRight = value;
			}
		}

		public bool StretchToFill
		{
			get
			{
				return _stretchToFill;
			}
			set
			{
				_stretchToFill = value;
			}
		}

		public OverscanCropInfo()
		{
			_enable = false;
			_overscan_h = false;
			_overscan_v = true;
			_clipUp = 8;
			_clipDown = 8;
			_clipLeft = 0;
			_clipRight = 0;
			_stretchToFill = false;
		}

		public OverscanCropInfo(bool enable, bool overscan_h, bool overscan_v, int clipUp, int clipDown, int clipLeft, int clipRight, bool stretchToFill)
		{
			_enable = enable;
			_overscan_h = overscan_h;
			_overscan_v = overscan_v;
			_clipUp = clipUp;
			_clipDown = clipDown;
			_clipLeft = clipLeft;
			_clipRight = clipRight;
			_stretchToFill = stretchToFill;
		}

		public OverscanCropInfo(OverscanCropInfo original)
		{
			_enable = original._enable;
			_overscan_h = original._overscan_h;
			_overscan_v = original._overscan_v;
			_clipUp = original._clipUp;
			_clipDown = original._clipDown;
			_clipLeft = original._clipLeft;
			_clipRight = original._clipRight;
			_stretchToFill = original._stretchToFill;
		}
	}
}
