using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace ns17
{
	internal class Class97 : Interface10
	{
		private readonly XObject xobject_0;

		public object Object_0 => xobject_0;

		public virtual XmlNodeType XmlNodeType_0 => xobject_0.NodeType;

		public virtual string String_0 => null;

		public virtual IList<Interface10> Prop_0 => new List<Interface10>();

		public virtual IList<Interface10> Prop_1 => null;

		public virtual Interface10 Interface10_0 => null;

		public virtual string String_1
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		public virtual string String_2 => null;

		public Class97(XObject xmlObject)
		{
			xobject_0 = xmlObject;
		}

		public virtual Interface10 imethod_0(Interface10 interface10_0)
		{
			throw new InvalidOperationException();
		}
	}
}
