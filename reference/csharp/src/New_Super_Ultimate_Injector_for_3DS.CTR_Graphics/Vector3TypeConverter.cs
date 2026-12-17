using System;
using System.ComponentModel;
using System.Globalization;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class Vector3TypeConverter : ValueTypeTypeConverter
	{
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
			{
				return true;
			}
			return base.CanConvertFrom(context, sourceType);
		}

		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value.GetType() == typeof(string))
			{
				string[] array = ((string)value).Trim('(', ')', ' ').Split(';');
				if (array.Length != 3)
				{
					throw new Exception("Wrong formatting!");
				}
				return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}
