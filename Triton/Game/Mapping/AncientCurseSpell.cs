using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AncientCurseSpell")]
	public class AncientCurseSpell : SuperSpell
	{
		public AncientCurseSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AncientCurseSpell(IntPtr address)
			: this(address, "AncientCurseSpell")
		{
		}

		public void DoHeroDamage()
		{
			method_8("DoHeroDamage");
		}
	}
}
