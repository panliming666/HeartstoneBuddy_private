using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_DeckSize")]
	public class DeckRule_DeckSize : DeckRule
	{
		public DeckRule_DeckSize(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_DeckSize(IntPtr address)
			: this(address, "DeckRule_DeckSize")
		{
		}

		public int GetDeckSize()
		{
			return method_11<int>("GetDeckSize", Array.Empty<object>());
		}
	}
}
