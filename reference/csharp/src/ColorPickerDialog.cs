using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using New_Super_Ultimate_Injector_for_3DS;

public class ColorPickerDialog : Form
{
	public enum PrimaryAttrib
	{
		Hue,
		Saturation,
		Brightness,
		Red,
		Green,
		Blue
	}

	private struct InternalColor
	{
		public float h;

		public float s;

		public float v;

		public float a;

		public InternalColor(float h, float s, float v, float a)
		{
			this.h = h;
			this.s = s;
			this.v = v;
			this.a = a;
		}

		public InternalColor(Color c)
		{
			h = c.GetHSVHue();
			s = c.GetHSVSaturation();
			v = c.GetHSVBrightness();
			a = (float)(int)c.A / 255f;
		}

		public Color ToColor()
		{
			return Color.FromArgb((int)Math.Round(a * 255f), ExtMethodsSystemDrawingColor.ColorFromHSV(h, s, v));
		}
	}

	private InternalColor oldColor = new InternalColor(Color.Red);

	private InternalColor selColor = new InternalColor(Color.Red);

	private InternalColor originalColor = new InternalColor(Color.Red);

	private PrimaryAttrib primAttrib;

	private bool suspendTextEvents;

	private bool updateHex = true;

	private IContainer components;

	private ColorPanel colorPanel;

	private ColorSlider colorSlider;

	private ColorShowBox colorShowBox;

	private RadioButton radioHue;

	private RadioButton radioSaturation;

	private RadioButton radioValue;

	private RadioButton radioRed;

	private RadioButton radioBlue;

	private RadioButton radioGreen;

	private TextBox numHue;

	private TextBox numSaturation;

	private TextBox numValue;

	private TextBox numRed;

	private TextBox numGreen;

	private TextBox numBlue;

	private TextBox textBoxHex;

	private Label labelHex;

	private Label labelOld;

	private Label labelNew;

	private Button buttonCancel;

	private Button buttonOk;

	private Label labelHueUnit;

	private Label labelSaturationUnit;

	private Label labelValueUnit;

	private Button buttonRestoreOriginal;

	public Color OldColor
	{
		get
		{
			return oldColor.ToColor();
		}
		set
		{
			oldColor = new InternalColor(value);
			UpdateColorShowBox();
		}
	}

	public Color SelectedColor
	{
		get
		{
			return selColor.ToColor();
		}
		set
		{
			selColor = new InternalColor(value);
			UpdateColorControls();
		}
	}

	public Color OriginalColor
	{
		get
		{
			return originalColor.ToColor();
		}
		set
		{
			if (value == Color.Empty)
			{
				buttonRestoreOriginal.Enabled = false;
				return;
			}
			buttonRestoreOriginal.Enabled = true;
			originalColor = new InternalColor(value);
			UpdateColorControls();
		}
	}

	public PrimaryAttrib PrimaryAttribute
	{
		get
		{
			return primAttrib;
		}
		set
		{
			primAttrib = value;
			UpdateColorControls();
		}
	}

	public ColorPickerDialog()
	{
		InitializeComponent();
		Text = strings.color_picker_title;
		labelNew.Text = strings.color_picker_new_color_label;
		labelOld.Text = strings.color_picker_current_color_label;
		buttonCancel.Text = strings.dialog_cancel;
		buttonOk.Text = strings.dialog_ok;
		buttonRestoreOriginal.Text = strings.color_picker_restore_original_button;
	}

	private void UpdateColorControls()
	{
		UpdatePrimaryAttributeRadioBox();
		UpdateText();
		UpdateColorShowBox();
		UpdateColorPanelGradient();
		UpdateColorSliderGradient();
		UpdateColorPanelValue();
		UpdateColorSliderValue();
	}

	private void UpdatePrimaryAttributeRadioBox()
	{
		switch (primAttrib)
		{
		default:
			radioHue.Checked = true;
			break;
		case PrimaryAttrib.Saturation:
			radioSaturation.Checked = true;
			break;
		case PrimaryAttrib.Brightness:
			radioValue.Checked = true;
			break;
		case PrimaryAttrib.Red:
			radioRed.Checked = true;
			break;
		case PrimaryAttrib.Green:
			radioGreen.Checked = true;
			break;
		case PrimaryAttrib.Blue:
			radioBlue.Checked = true;
			break;
		}
	}

	private void UpdateText()
	{
		Color color = selColor.ToColor();
		suspendTextEvents = true;
		if (updateHex)
		{
			textBoxHex.Text = color.R.ToString("x2") + color.G.ToString("x2") + color.B.ToString("x2");
		}
		numRed.Text = color.R.ToString();
		numGreen.Text = color.G.ToString();
		numBlue.Text = color.B.ToString();
		numHue.Text = Convert.ToUInt32(selColor.h * 360f).ToString();
		numSaturation.Text = Convert.ToUInt32(selColor.s * 100f).ToString();
		numValue.Text = Convert.ToUInt32(selColor.v * 100f).ToString();
		suspendTextEvents = false;
	}

	private void UpdateColorShowBox()
	{
		colorShowBox.LowerColor = Color.FromArgb(255, oldColor.ToColor());
		colorShowBox.UpperColor = Color.FromArgb(255, selColor.ToColor());
	}

	private void UpdateColorPanelGradient()
	{
		switch (primAttrib)
		{
		default:
			colorPanel.SetupXYGradient(Color.White, ExtMethodsSystemDrawingColor.ColorFromHSV(selColor.h, 1f, 1f), Color.Black, Color.Transparent);
			break;
		case PrimaryAttrib.Saturation:
			colorPanel.SetupHueBrightnessGradient(selColor.s);
			break;
		case PrimaryAttrib.Brightness:
			colorPanel.SetupHueSaturationGradient(selColor.v);
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			colorPanel.SetupGradient(Color.FromArgb(255, color.R, 255, 0), Color.FromArgb(255, color.R, 255, 255), Color.FromArgb(255, color.R, 0, 0), Color.FromArgb(255, color.R, 0, 255), 32);
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			colorPanel.SetupGradient(Color.FromArgb(255, 255, color.G, 0), Color.FromArgb(255, 255, color.G, 255), Color.FromArgb(255, 0, color.G, 0), Color.FromArgb(255, 0, color.G, 255), 32);
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			colorPanel.SetupGradient(Color.FromArgb(255, 255, 0, color.B), Color.FromArgb(255, 255, 255, color.B), Color.FromArgb(255, 0, 0, color.B), Color.FromArgb(255, 0, 255, color.B), 32);
			break;
		}
		}
	}

	private void UpdateColorPanelValue()
	{
		switch (primAttrib)
		{
		default:
			colorPanel.ValuePercentual = new PointF(selColor.s, selColor.v);
			break;
		case PrimaryAttrib.Saturation:
			colorPanel.ValuePercentual = new PointF(selColor.h, selColor.v);
			break;
		case PrimaryAttrib.Brightness:
			colorPanel.ValuePercentual = new PointF(selColor.h, selColor.s);
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			colorPanel.ValuePercentual = new PointF((float)(int)color.B / 255f, (float)(int)color.G / 255f);
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			colorPanel.ValuePercentual = new PointF((float)(int)color.B / 255f, (float)(int)color.R / 255f);
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			colorPanel.ValuePercentual = new PointF((float)(int)color.G / 255f, (float)(int)color.R / 255f);
			break;
		}
		}
	}

	private void UpdateColorSliderGradient()
	{
		switch (primAttrib)
		{
		default:
			colorSlider.SetupHueGradient();
			break;
		case PrimaryAttrib.Saturation:
			colorSlider.SetupGradient(ExtMethodsSystemDrawingColor.ColorFromHSV(selColor.h, 0f, selColor.v), ExtMethodsSystemDrawingColor.ColorFromHSV(selColor.h, 1f, selColor.v));
			break;
		case PrimaryAttrib.Brightness:
			colorSlider.SetupGradient(ExtMethodsSystemDrawingColor.ColorFromHSV(selColor.h, selColor.s, 0f), ExtMethodsSystemDrawingColor.ColorFromHSV(selColor.h, selColor.s, 1f));
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			colorSlider.SetupGradient(Color.FromArgb(255, 0, color.G, color.B), Color.FromArgb(255, 255, color.G, color.B));
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			colorSlider.SetupGradient(Color.FromArgb(255, color.R, 0, color.B), Color.FromArgb(255, color.R, 255, color.B));
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			colorSlider.SetupGradient(Color.FromArgb(255, color.R, color.G, 0), Color.FromArgb(255, color.R, color.G, 255));
			break;
		}
		}
	}

	private void UpdateColorSliderValue()
	{
		switch (primAttrib)
		{
		default:
			colorSlider.ValuePercentual = selColor.h;
			break;
		case PrimaryAttrib.Saturation:
			colorSlider.ValuePercentual = selColor.s;
			break;
		case PrimaryAttrib.Brightness:
			colorSlider.ValuePercentual = selColor.v;
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			colorSlider.ValuePercentual = (float)(int)color.R / 255f;
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			colorSlider.ValuePercentual = (float)(int)color.G / 255f;
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			colorSlider.ValuePercentual = (float)(int)color.B / 255f;
			break;
		}
		}
	}

	private void UpdateSelectedColorFromSliderValue()
	{
		switch (primAttrib)
		{
		default:
			selColor.h = colorSlider.ValuePercentual;
			break;
		case PrimaryAttrib.Saturation:
			selColor.s = colorSlider.ValuePercentual;
			break;
		case PrimaryAttrib.Brightness:
			selColor.v = colorSlider.ValuePercentual;
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, (int)Math.Round(colorSlider.ValuePercentual * 255f), color.G, color.B));
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, color.R, (int)Math.Round(colorSlider.ValuePercentual * 255f), color.B));
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, color.R, color.G, (int)Math.Round(colorSlider.ValuePercentual * 255f)));
			break;
		}
		}
	}

	private void UpdateSelectedColorFromPanelValue()
	{
		switch (primAttrib)
		{
		default:
			selColor.s = colorPanel.ValuePercentual.X;
			selColor.v = colorPanel.ValuePercentual.Y;
			break;
		case PrimaryAttrib.Saturation:
			selColor.h = colorPanel.ValuePercentual.X;
			selColor.v = colorPanel.ValuePercentual.Y;
			break;
		case PrimaryAttrib.Brightness:
			selColor.h = colorPanel.ValuePercentual.X;
			selColor.s = colorPanel.ValuePercentual.Y;
			break;
		case PrimaryAttrib.Red:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, color.R, (int)Math.Round(colorPanel.ValuePercentual.Y * 255f), (int)Math.Round(colorPanel.ValuePercentual.X * 255f)));
			break;
		}
		case PrimaryAttrib.Green:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, (int)Math.Round(colorPanel.ValuePercentual.Y * 255f), color.G, (int)Math.Round(colorPanel.ValuePercentual.X * 255f)));
			break;
		}
		case PrimaryAttrib.Blue:
		{
			Color color = selColor.ToColor();
			selColor = new InternalColor(Color.FromArgb(color.A, (int)Math.Round(colorPanel.ValuePercentual.Y * 255f), (int)Math.Round(colorPanel.ValuePercentual.X * 255f), color.B));
			break;
		}
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		selColor = oldColor;
		UpdateColorControls();
	}

	private void radioHue_CheckedChanged(object sender, EventArgs e)
	{
		if (radioHue.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Hue;
		}
	}

	private void radioSaturation_CheckedChanged(object sender, EventArgs e)
	{
		if (radioSaturation.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Saturation;
		}
	}

	private void radioValue_CheckedChanged(object sender, EventArgs e)
	{
		if (radioValue.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Brightness;
		}
	}

	private void radioRed_CheckedChanged(object sender, EventArgs e)
	{
		if (radioRed.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Red;
		}
	}

	private void radioGreen_CheckedChanged(object sender, EventArgs e)
	{
		if (radioGreen.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Green;
		}
	}

	private void radioBlue_CheckedChanged(object sender, EventArgs e)
	{
		if (radioBlue.Checked)
		{
			PrimaryAttribute = PrimaryAttrib.Blue;
		}
	}

	private void colorPanel_PercentualValueChanged(object sender, EventArgs e)
	{
		if (base.ContainsFocus)
		{
			UpdateSelectedColorFromPanelValue();
		}
		UpdateColorSliderGradient();
		UpdateColorShowBox();
		UpdateText();
	}

	private void colorSlider_PercentualValueChanged(object sender, EventArgs e)
	{
		if (base.ContainsFocus)
		{
			UpdateSelectedColorFromSliderValue();
		}
		UpdateColorPanelGradient();
		UpdateColorShowBox();
		UpdateText();
	}

	private void numHue_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numHue.Text))
		{
			uint value = Convert.ToUInt32(numHue.Text);
			if (isInRange(value, 0u, 360u) && !suspendTextEvents)
			{
				selColor.h = Convert.ToSingle(value) / 360f;
				UpdateColorControls();
			}
		}
	}

	private void numSaturation_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numSaturation.Text))
		{
			uint value = Convert.ToUInt32(numSaturation.Text);
			if (isInRange(value, 0u, 100u) && !suspendTextEvents)
			{
				selColor.s = Convert.ToSingle(value) / 100f;
				UpdateColorControls();
			}
		}
	}

	private void numValue_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numValue.Text))
		{
			uint value = Convert.ToUInt32(numValue.Text);
			if (isInRange(value, 0u, 100u) && !suspendTextEvents)
			{
				selColor.v = Convert.ToSingle(value) / 100f;
				UpdateColorControls();
			}
		}
	}

	private void numRed_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numRed.Text))
		{
			uint value = Convert.ToUInt32(numRed.Text);
			if (isInRange(value, 0u, 255u) && !suspendTextEvents)
			{
				Color color = selColor.ToColor();
				selColor = new InternalColor(Color.FromArgb(color.A, Convert.ToByte(value), color.G, color.B));
				UpdateColorControls();
			}
		}
	}

	private void numGreen_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numGreen.Text))
		{
			uint value = Convert.ToUInt32(numGreen.Text);
			if (isInRange(value, 0u, 255u) && !suspendTextEvents)
			{
				Color color = selColor.ToColor();
				selColor = new InternalColor(Color.FromArgb(color.A, color.R, Convert.ToByte(value), color.B));
				UpdateColorControls();
			}
		}
	}

	private void numBlue_TextChanged(object sender, EventArgs e)
	{
		if (isNumeric(numBlue.Text))
		{
			uint value = Convert.ToUInt32(numBlue.Text);
			if (isInRange(value, 0u, 255u) && !suspendTextEvents)
			{
				Color color = selColor.ToColor();
				selColor = new InternalColor(Color.FromArgb(color.A, color.R, color.G, Convert.ToByte(value)));
				UpdateColorControls();
			}
		}
	}

	private void textBoxHex_TextChanged(object sender, EventArgs e)
	{
		if (isHexNumeric(textBoxHex.Text) && !suspendTextEvents && int.TryParse(textBoxHex.Text, NumberStyles.HexNumber, CultureInfo.CurrentUICulture, out var result))
		{
			Color c = Color.FromArgb(255, Color.FromArgb(result));
			selColor = new InternalColor(c);
			updateHex = false;
			UpdateColorControls();
			updateHex = true;
		}
	}

	private void colorShowBox_UpperClick(object sender, EventArgs e)
	{
		selColor = oldColor;
		UpdateColorControls();
	}

	private void buttonOk_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
		Hide();
	}

	private void ColorPickerDialog_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (base.DialogResult == DialogResult.Cancel)
		{
			SelectedColor = OldColor;
		}
	}

	private void numHue_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numHue.Text))
		{
			uint num = Convert.ToUInt32(numHue.Text);
			if (num < 0)
			{
				numHue.Text = "0";
			}
			else if (num > 360)
			{
				numHue.Text = "360";
			}
		}
		else
		{
			numHue.Text = Convert.ToUInt32(selColor.h * 360f).ToString();
		}
	}

	private void numSaturation_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numSaturation.Text))
		{
			uint num = Convert.ToUInt32(numSaturation.Text);
			if (num < 0)
			{
				numSaturation.Text = "0";
			}
			else if (num > 100)
			{
				numSaturation.Text = "100";
			}
		}
		else
		{
			numSaturation.Text = Convert.ToUInt32(selColor.s * 100f).ToString();
		}
	}

	private void numValue_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numValue.Text))
		{
			uint num = Convert.ToUInt32(numValue.Text);
			if (num < 0)
			{
				numValue.Text = "0";
			}
			else if (num > 100)
			{
				numValue.Text = "100";
			}
		}
		else
		{
			numValue.Text = Convert.ToUInt32(selColor.v * 100f).ToString();
		}
	}

	private void numRed_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numRed.Text))
		{
			uint num = Convert.ToUInt32(numRed.Text);
			if (num < 0)
			{
				numRed.Text = "0";
			}
			else if (num > 255)
			{
				numRed.Text = "255";
			}
		}
		else
		{
			Color color = selColor.ToColor();
			numRed.Text = color.R.ToString();
		}
	}

	private void numGreen_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numGreen.Text))
		{
			uint num = Convert.ToUInt32(numGreen.Text);
			if (num < 0)
			{
				numGreen.Text = "0";
			}
			else if (num > 255)
			{
				numGreen.Text = "255";
			}
		}
		else
		{
			Color color = selColor.ToColor();
			numGreen.Text = color.G.ToString();
		}
	}

	private void numBlue_Leave(object sender, EventArgs e)
	{
		if (isNumeric(numBlue.Text))
		{
			uint num = Convert.ToUInt32(numBlue.Text);
			if (num < 0)
			{
				numBlue.Text = "0";
			}
			else if (num > 255)
			{
				numBlue.Text = "255";
			}
		}
		else
		{
			Color color = selColor.ToColor();
			numBlue.Text = color.B.ToString();
		}
	}

	private void textBoxHex_Leave(object sender, EventArgs e)
	{
		Color color = selColor.ToColor();
		textBoxHex.Text = color.R.ToString("x2") + color.G.ToString("x2") + color.B.ToString("x2");
	}

	private void numHue_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void textBoxHex_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsControl(e.KeyChar) && !Utils.IsHex(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private bool isNumeric(string value)
	{
		uint result;
		return uint.TryParse(value, out result);
	}

	private bool isInRange(uint value, uint min, uint max)
	{
		if (value >= min)
		{
			return value <= max;
		}
		return false;
	}

	private bool isHexNumeric(string value)
	{
		uint result;
		return uint.TryParse(value, NumberStyles.HexNumber, CultureInfo.CurrentUICulture, out result);
	}

	private void buttonRestoreOriginal_Click(object sender, EventArgs e)
	{
		selColor = originalColor;
		UpdateColorControls();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorPickerDialog));
		this.radioHue = new System.Windows.Forms.RadioButton();
		this.radioSaturation = new System.Windows.Forms.RadioButton();
		this.radioValue = new System.Windows.Forms.RadioButton();
		this.radioRed = new System.Windows.Forms.RadioButton();
		this.radioBlue = new System.Windows.Forms.RadioButton();
		this.radioGreen = new System.Windows.Forms.RadioButton();
		this.numHue = new System.Windows.Forms.TextBox();
		this.numSaturation = new System.Windows.Forms.TextBox();
		this.numValue = new System.Windows.Forms.TextBox();
		this.numRed = new System.Windows.Forms.TextBox();
		this.numGreen = new System.Windows.Forms.TextBox();
		this.numBlue = new System.Windows.Forms.TextBox();
		this.textBoxHex = new System.Windows.Forms.TextBox();
		this.labelHex = new System.Windows.Forms.Label();
		this.labelOld = new System.Windows.Forms.Label();
		this.labelNew = new System.Windows.Forms.Label();
		this.buttonCancel = new System.Windows.Forms.Button();
		this.buttonOk = new System.Windows.Forms.Button();
		this.labelHueUnit = new System.Windows.Forms.Label();
		this.labelSaturationUnit = new System.Windows.Forms.Label();
		this.labelValueUnit = new System.Windows.Forms.Label();
		this.colorShowBox = new ColorShowBox();
		this.colorSlider = new ColorSlider();
		this.colorPanel = new ColorPanel();
		this.buttonRestoreOriginal = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.radioHue.Checked = true;
		resources.ApplyResources(this.radioHue, "radioHue");
		this.radioHue.Name = "radioHue";
		this.radioHue.TabStop = true;
		this.radioHue.UseVisualStyleBackColor = true;
		this.radioHue.CheckedChanged += new System.EventHandler(radioHue_CheckedChanged);
		resources.ApplyResources(this.radioSaturation, "radioSaturation");
		this.radioSaturation.Name = "radioSaturation";
		this.radioSaturation.UseVisualStyleBackColor = true;
		this.radioSaturation.CheckedChanged += new System.EventHandler(radioSaturation_CheckedChanged);
		resources.ApplyResources(this.radioValue, "radioValue");
		this.radioValue.Name = "radioValue";
		this.radioValue.UseVisualStyleBackColor = true;
		this.radioValue.CheckedChanged += new System.EventHandler(radioValue_CheckedChanged);
		resources.ApplyResources(this.radioRed, "radioRed");
		this.radioRed.Name = "radioRed";
		this.radioRed.UseVisualStyleBackColor = true;
		this.radioRed.CheckedChanged += new System.EventHandler(radioRed_CheckedChanged);
		resources.ApplyResources(this.radioBlue, "radioBlue");
		this.radioBlue.Name = "radioBlue";
		this.radioBlue.UseVisualStyleBackColor = true;
		this.radioBlue.CheckedChanged += new System.EventHandler(radioBlue_CheckedChanged);
		resources.ApplyResources(this.radioGreen, "radioGreen");
		this.radioGreen.Name = "radioGreen";
		this.radioGreen.UseVisualStyleBackColor = true;
		this.radioGreen.CheckedChanged += new System.EventHandler(radioGreen_CheckedChanged);
		resources.ApplyResources(this.numHue, "numHue");
		this.numHue.Name = "numHue";
		this.numHue.TextChanged += new System.EventHandler(numHue_TextChanged);
		this.numHue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numHue.Leave += new System.EventHandler(numHue_Leave);
		resources.ApplyResources(this.numSaturation, "numSaturation");
		this.numSaturation.Name = "numSaturation";
		this.numSaturation.TextChanged += new System.EventHandler(numSaturation_TextChanged);
		this.numSaturation.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numSaturation.Leave += new System.EventHandler(numSaturation_Leave);
		resources.ApplyResources(this.numValue, "numValue");
		this.numValue.Name = "numValue";
		this.numValue.TextChanged += new System.EventHandler(numValue_TextChanged);
		this.numValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numValue.Leave += new System.EventHandler(numValue_Leave);
		resources.ApplyResources(this.numRed, "numRed");
		this.numRed.Name = "numRed";
		this.numRed.TextChanged += new System.EventHandler(numRed_TextChanged);
		this.numRed.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numRed.Leave += new System.EventHandler(numRed_Leave);
		resources.ApplyResources(this.numGreen, "numGreen");
		this.numGreen.Name = "numGreen";
		this.numGreen.TextChanged += new System.EventHandler(numGreen_TextChanged);
		this.numGreen.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numGreen.Leave += new System.EventHandler(numGreen_Leave);
		resources.ApplyResources(this.numBlue, "numBlue");
		this.numBlue.Name = "numBlue";
		this.numBlue.TextChanged += new System.EventHandler(numBlue_TextChanged);
		this.numBlue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(numHue_KeyPress);
		this.numBlue.Leave += new System.EventHandler(numBlue_Leave);
		resources.ApplyResources(this.textBoxHex, "textBoxHex");
		this.textBoxHex.Name = "textBoxHex";
		this.textBoxHex.TextChanged += new System.EventHandler(textBoxHex_TextChanged);
		this.textBoxHex.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxHex_KeyPress);
		this.textBoxHex.Leave += new System.EventHandler(textBoxHex_Leave);
		resources.ApplyResources(this.labelHex, "labelHex");
		this.labelHex.Name = "labelHex";
		this.labelOld.BackColor = System.Drawing.SystemColors.ButtonFace;
		resources.ApplyResources(this.labelOld, "labelOld");
		this.labelOld.Name = "labelOld";
		this.labelNew.BackColor = System.Drawing.SystemColors.ButtonFace;
		resources.ApplyResources(this.labelNew, "labelNew");
		this.labelNew.Name = "labelNew";
		this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		resources.ApplyResources(this.buttonCancel, "buttonCancel");
		this.buttonCancel.Name = "buttonCancel";
		this.buttonCancel.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.buttonOk, "buttonOk");
		this.buttonOk.Name = "buttonOk";
		this.buttonOk.UseVisualStyleBackColor = true;
		this.buttonOk.Click += new System.EventHandler(buttonOk_Click);
		resources.ApplyResources(this.labelHueUnit, "labelHueUnit");
		this.labelHueUnit.Name = "labelHueUnit";
		resources.ApplyResources(this.labelSaturationUnit, "labelSaturationUnit");
		this.labelSaturationUnit.Name = "labelSaturationUnit";
		resources.ApplyResources(this.labelValueUnit, "labelValueUnit");
		this.labelValueUnit.Name = "labelValueUnit";
		this.colorShowBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.colorShowBox.Color = System.Drawing.Color.DarkRed;
		resources.ApplyResources(this.colorShowBox, "colorShowBox");
		this.colorShowBox.LowerColor = System.Drawing.Color.Maroon;
		this.colorShowBox.Name = "colorShowBox";
		this.colorShowBox.Orientation = System.Windows.Forms.Orientation.Vertical;
		this.colorShowBox.UpperColor = System.Drawing.Color.DarkRed;
		this.colorShowBox.UpperClick += new System.EventHandler(colorShowBox_UpperClick);
		resources.ApplyResources(this.colorSlider, "colorSlider");
		this.colorSlider.Name = "colorSlider";
		this.colorSlider.PercentualValueChanged += new System.EventHandler(colorSlider_PercentualValueChanged);
		this.colorPanel.BottomLeftColor = System.Drawing.Color.Black;
		this.colorPanel.BottomRightColor = System.Drawing.Color.Black;
		resources.ApplyResources(this.colorPanel, "colorPanel");
		this.colorPanel.Name = "colorPanel";
		this.colorPanel.TopLeftColor = System.Drawing.Color.White;
		this.colorPanel.TopRightColor = System.Drawing.Color.Red;
		this.colorPanel.ValuePercentual = (System.Drawing.PointF)resources.GetObject("colorPanel.ValuePercentual");
		this.colorPanel.PercentualValueChanged += new System.EventHandler(colorPanel_PercentualValueChanged);
		resources.ApplyResources(this.buttonRestoreOriginal, "buttonRestoreOriginal");
		this.buttonRestoreOriginal.Name = "buttonRestoreOriginal";
		this.buttonRestoreOriginal.UseVisualStyleBackColor = true;
		this.buttonRestoreOriginal.Click += new System.EventHandler(buttonRestoreOriginal_Click);
		base.AcceptButton = this.buttonOk;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.buttonCancel;
		base.Controls.Add(this.buttonRestoreOriginal);
		base.Controls.Add(this.buttonCancel);
		base.Controls.Add(this.labelValueUnit);
		base.Controls.Add(this.labelSaturationUnit);
		base.Controls.Add(this.labelHueUnit);
		base.Controls.Add(this.buttonOk);
		base.Controls.Add(this.labelNew);
		base.Controls.Add(this.labelOld);
		base.Controls.Add(this.labelHex);
		base.Controls.Add(this.textBoxHex);
		base.Controls.Add(this.numBlue);
		base.Controls.Add(this.numGreen);
		base.Controls.Add(this.numRed);
		base.Controls.Add(this.numValue);
		base.Controls.Add(this.numSaturation);
		base.Controls.Add(this.numHue);
		base.Controls.Add(this.radioGreen);
		base.Controls.Add(this.radioBlue);
		base.Controls.Add(this.radioRed);
		base.Controls.Add(this.radioValue);
		base.Controls.Add(this.radioSaturation);
		base.Controls.Add(this.radioHue);
		base.Controls.Add(this.colorShowBox);
		base.Controls.Add(this.colorSlider);
		base.Controls.Add(this.colorPanel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ColorPickerDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(ColorPickerDialog_FormClosed);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
