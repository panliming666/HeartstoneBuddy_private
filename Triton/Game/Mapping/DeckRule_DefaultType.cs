using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_DefaultType")]
	public class DeckRule_DefaultType : DeckRule
	{
		public DeckRule_DefaultType(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_DefaultType(IntPtr address)
			: this(address, "DeckRule_DefaultType")
		{
		}
	}
}
