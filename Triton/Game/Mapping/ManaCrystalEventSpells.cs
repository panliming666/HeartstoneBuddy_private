using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ManaCrystalEventSpells")]
	public class ManaCrystalEventSpells : MonoClass
	{
		public Spell m_proposeUsageSpell => method_3<Spell>("m_proposeUsageSpell");

		public ManaCrystalEventSpells(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ManaCrystalEventSpells(IntPtr address)
			: this(address, "ManaCrystalEventSpells")
		{
		}
	}
}
