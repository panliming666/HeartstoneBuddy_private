using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_IsNotRotated")]
	public class DeckRule_IsNotRotated : DeckRule
	{
		public DeckRule_IsNotRotated(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_IsNotRotated(IntPtr address)
			: this(address, "DeckRule_IsNotRotated")
		{
		}

		public new bool Filter(EntityDef def)
		{
			return method_11<bool>("Filter", new object[1] { def });
		}
	}
}
