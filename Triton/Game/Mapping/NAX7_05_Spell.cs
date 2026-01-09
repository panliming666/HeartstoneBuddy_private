using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX7_05_Spell")]
	public class NAX7_05_Spell : Spell
	{
		public NAX7_05_Spell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX7_05_Spell(IntPtr address)
			: this(address, "NAX7_05_Spell")
		{
		}

		public new void OnBirth(SpellStateType prevStateType)
		{
			method_8("OnBirth", prevStateType);
		}
	}
}
