using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GoldCheatResource")]
	public class GoldCheatResource : CheatResource
	{
		public GoldCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GoldCheatResource(IntPtr address)
			: this(address, "GoldCheatResource")
		{
		}
	}
}
