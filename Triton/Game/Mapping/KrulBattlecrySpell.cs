using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KrulBattlecrySpell")]
	public class KrulBattlecrySpell : Spell
	{
		public KrulBattlecrySpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KrulBattlecrySpell(IntPtr address)
			: this(address, "KrulBattlecrySpell")
		{
		}

		public new void OnDeath(SpellStateType prevStateType)
		{
			method_8("OnDeath", prevStateType);
		}
	}
}
