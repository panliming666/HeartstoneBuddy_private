using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_CountCardsInDeck")]
	public class DeckRule_CountCardsInDeck : DeckRule
	{
		public DeckRule_CountCardsInDeck(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_CountCardsInDeck(IntPtr address)
			: this(address, "DeckRule_CountCardsInDeck")
		{
		}
	}
}
