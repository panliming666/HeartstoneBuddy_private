using System.Xml.Linq;

namespace ns17
{
	internal class Class102 : Class97
	{
		private XText XText_0 => (XText)base.Object_0;

		public override string String_1
		{
			get
			{
				return XText_0.Value;
			}
			set
			{
				XText_0.Value = value;
			}
		}

		public override Interface10 Interface10_0
		{
			get
			{
				if (XText_0.Parent == null)
				{
					return null;
				}
				return Class99.smethod_0(XText_0.Parent);
			}
		}

		public Class102(XText text)
			: base(text)
		{
		}
	}
}
