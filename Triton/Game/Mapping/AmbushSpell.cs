using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AmbushSpell")]
	public class AmbushSpell : OverrideCustomSpawnSpell
	{
		public AmbushSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AmbushSpell(IntPtr address)
			: this(address, "AmbushSpell")
		{
		}

		public new bool AddPowerTargets()
		{
			return method_11<bool>("AddPowerTargets", Array.Empty<object>());
		}
	}
}
