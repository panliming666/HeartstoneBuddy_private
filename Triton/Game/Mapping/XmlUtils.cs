using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("XmlUtils")]
	public class XmlUtils : MonoClass
	{
		public XmlUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public XmlUtils(IntPtr address)
			: this(address, "XmlUtils")
		{
		}

		public static string EscapeXPathSearchString(string search)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "XmlUtils", "EscapeXPathSearchString", search);
		}
	}
}
