using System.Xml;

namespace ns17
{
	internal class Class95 : Class93, Interface10, Interface12
	{
		private readonly XmlElement xmlElement_0;

		public Class95(XmlElement element)
			: base(element)
		{
			xmlElement_0 = element;
		}

		public void imethod_1(Interface10 interface10_0)
		{
			Class93 @class = (Class93)interface10_0;
			xmlElement_0.SetAttributeNode((XmlAttribute)@class.Object_0);
		}

		public string imethod_2(string string_0)
		{
			return xmlElement_0.GetPrefixOfNamespace(string_0);
		}
	}
}
