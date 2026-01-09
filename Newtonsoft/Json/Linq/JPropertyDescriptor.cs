using System;
using System.ComponentModel;
using ns20;

namespace Newtonsoft.Json.Linq
{
	public class JPropertyDescriptor : PropertyDescriptor
	{
		private readonly Type type_0;

		public override Type ComponentType => typeof(JObject);

		public override bool IsReadOnly => false;

		public override Type PropertyType => type_0;

		protected override int NameHashCode => base.NameHashCode;

		public JPropertyDescriptor(string name, Type propertyType)
			: base(name, null)
		{
			Class204.smethod_2(name, "name");
			Class204.smethod_2(propertyType, "propertyType");
			type_0 = propertyType;
		}

		private static JObject smethod_0(object object_0)
		{
			return (JObject)object_0;
		}

		public override bool CanResetValue(object component)
		{
			return false;
		}

		public override object GetValue(object component)
		{
			return smethod_0(component)[Name];
		}

		public override void ResetValue(object component)
		{
		}

		public override void SetValue(object component, object value)
		{
			JToken value2 = ((value is JToken) ? ((JToken)value) : new JValue(value));
			smethod_0(component)[Name] = value2;
		}

		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}
	}
}
