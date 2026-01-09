using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArenaCheatResource")]
	public class ArenaCheatResource : CheatResource
	{
		public ArenaCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArenaCheatResource(IntPtr address)
			: this(address, "ArenaCheatResource")
		{
		}
	}
}
