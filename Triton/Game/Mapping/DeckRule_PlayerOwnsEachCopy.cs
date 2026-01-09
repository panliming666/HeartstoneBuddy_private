using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_PlayerOwnsEachCopy")]
	public class DeckRule_PlayerOwnsEachCopy : DeckRule
	{
		public DeckRule_PlayerOwnsEachCopy(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_PlayerOwnsEachCopy(IntPtr address)
			: this(address, "DeckRule_PlayerOwnsEachCopy")
		{
		}
	}
}
