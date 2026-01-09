using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_CountCopiesOfEachCard")]
	public class DeckRule_CountCopiesOfEachCard : DeckRule
	{
		public DeckRule_CountCopiesOfEachCard(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_CountCopiesOfEachCard(IntPtr address)
			: this(address, "DeckRule_CountCopiesOfEachCard")
		{
		}
	}
}
