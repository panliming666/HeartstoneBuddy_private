using System.Xml.Linq;

namespace ns17
{
	internal class Class103 : Class97
	{
		private XComment XComment_0 => (XComment)base.Object_0;

		public override string String_1
		{
			get
			{
				return XComment_0.Value;
			}
			set
			{
				XComment_0.Value = value;
			}
		}

		public override Interface10 Interface10_0
		{
			get
			{
				if (XComment_0.Parent == null)
				{
					return null;
				}
				return Class99.smethod_0(XComment_0.Parent);
			}
		}

		public Class103(XComment text)
			: base(text)
		{
		}
	}
}
