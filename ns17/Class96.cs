using System.Xml;

namespace ns17
{
	internal class Class96 : Class93, Interface10, Interface13
	{
		private readonly XmlDeclaration xmlDeclaration_0;

		public string String_3 => xmlDeclaration_0.Version;

		public string String_4
		{
			get
			{
				return xmlDeclaration_0.Encoding;
			}
			set
			{
				xmlDeclaration_0.Encoding = value;
			}
		}

		public string String_5
		{
			get
			{
				return xmlDeclaration_0.Standalone;
			}
			set
			{
				xmlDeclaration_0.Standalone = value;
			}
		}

		public Class96(XmlDeclaration declaration)
			: base(declaration)
		{
			xmlDeclaration_0 = declaration;
		}
	}
}
