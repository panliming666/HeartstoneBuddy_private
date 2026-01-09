using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("OverrideCustomDiscardSpell")]
	public class OverrideCustomDiscardSpell : SuperSpell
	{
		public Spell m_CustomDiscardSpell => method_3<Spell>("m_CustomDiscardSpell");

		public OverrideCustomDiscardSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OverrideCustomDiscardSpell(IntPtr address)
			: this(address, "OverrideCustomDiscardSpell")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}
	}
}
