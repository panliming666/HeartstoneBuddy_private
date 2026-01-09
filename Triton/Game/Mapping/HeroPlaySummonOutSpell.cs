using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HeroPlaySummonOutSpell")]
	public class HeroPlaySummonOutSpell : Spell
	{
		public HeroPlaySummonOutSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HeroPlaySummonOutSpell(IntPtr address)
			: this(address, "HeroPlaySummonOutSpell")
		{
		}

		public new void OnBirth(SpellStateType prevStateType)
		{
			method_8("OnBirth", prevStateType);
		}

		public void ShowOriginalHero()
		{
			method_8("ShowOriginalHero");
		}
	}
}
