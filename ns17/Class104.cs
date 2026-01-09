using System.Xml.Linq;

namespace ns17
{
	internal class Class104 : Class97
	{
		private XProcessingInstruction XProcessingInstruction_0 => (XProcessingInstruction)base.Object_0;

		public override string String_0 => XProcessingInstruction_0.Target;

		public override string String_1
		{
			get
			{
				return XProcessingInstruction_0.Data;
			}
			set
			{
				XProcessingInstruction_0.Data = value;
			}
		}

		public Class104(XProcessingInstruction processingInstruction)
			: base(processingInstruction)
		{
		}
	}
}
