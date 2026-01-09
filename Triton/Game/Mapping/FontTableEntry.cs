using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FontTableEntry")]
	public class FontTableEntry : MonoClass
	{
		public string m_FontDefName => method_4("m_FontDefName");

		public string m_FontName => method_4("m_FontName");

		public string m_FontGuid => method_4("m_FontGuid");

		public FontTableEntry(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FontTableEntry(IntPtr address)
			: this(address, "FontTableEntry")
		{
		}
	}
}
