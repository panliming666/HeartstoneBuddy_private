using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DarkBargainSpell")]
	public class DarkBargainSpell : OverrideCustomDeathSpell
	{
		public DarkBargainSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DarkBargainSpell(IntPtr address)
			: this(address, "DarkBargainSpell")
		{
		}

		public new bool AddPowerTargets()
		{
			return method_11<bool>("AddPowerTargets", Array.Empty<object>());
		}
	}
}
