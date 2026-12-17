using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace New_Super_Ultimate_Injector_for_3DS.CTR_Graphics
{
	public class ValueTypeTypeConverter : ExpandableObjectConverter
	{
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			if (propertyValues == null)
			{
				throw new ArgumentNullException("propertyValues");
			}
			object obj = Activator.CreateInstance(context.PropertyDescriptor.PropertyType);
			foreach (DictionaryEntry propertyValue in propertyValues)
			{
				PropertyInfo property = context.PropertyDescriptor.PropertyType.GetProperty(propertyValue.Key.ToString());
				if (property != null && property.CanWrite)
				{
					property.SetValue(obj, Convert.ChangeType(propertyValue.Value, property.PropertyType), null);
				}
			}
			return obj;
		}
	}
}
