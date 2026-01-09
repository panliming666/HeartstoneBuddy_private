using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_IsInAnySubset")]
	public class DeckRule_IsInAnySubset : DeckRule
	{
		public DeckRule_IsInAnySubset(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_IsInAnySubset(IntPtr address)
			: this(address, "DeckRule_IsInAnySubset")
		{
		}

		public new bool Filter(EntityDef def)
		{
			return method_11<bool>("Filter", new object[1] { def });
		}
	}
}
