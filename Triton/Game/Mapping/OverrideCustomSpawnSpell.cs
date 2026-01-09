using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("OverrideCustomSpawnSpell")]
	public class OverrideCustomSpawnSpell : SuperSpell
	{
		public Spell m_CustomSpawnSpell => method_3<Spell>("m_CustomSpawnSpell");

		public OverrideCustomSpawnSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OverrideCustomSpawnSpell(IntPtr address)
			: this(address, "OverrideCustomSpawnSpell")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}
	}
}
