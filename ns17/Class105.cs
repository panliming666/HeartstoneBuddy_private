using System.Xml.Linq;

namespace ns17
{
	internal class Class105 : Class97
	{
		private XAttribute XAttribute_0 => (XAttribute)base.Object_0;

		public override string String_1
		{
			get
			{
				return XAttribute_0.Value;
			}
			set
			{
				XAttribute_0.Value = value;
			}
		}

		public override string String_0 => XAttribute_0.Name.LocalName;

		public override string String_2 => XAttribute_0.Name.NamespaceName;

		public override Interface10 Interface10_0
		{
			get
			{
				if (XAttribute_0.Parent == null)
				{
					return null;
				}
				return Class99.smethod_0(XAttribute_0.Parent);
			}
		}

		public Class105(XAttribute attribute)
			: base(attribute)
		{
		}
	}
}
