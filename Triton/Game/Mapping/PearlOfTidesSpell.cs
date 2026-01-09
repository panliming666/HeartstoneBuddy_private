using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PearlOfTidesSpell")]
	public class PearlOfTidesSpell : SuperSpell
	{
		public PearlOfTidesSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PearlOfTidesSpell(IntPtr address)
			: this(address, "PearlOfTidesSpell")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}
	}
}
