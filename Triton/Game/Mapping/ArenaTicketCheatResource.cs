using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArenaTicketCheatResource")]
	public class ArenaTicketCheatResource : CheatResource
	{
		public ArenaTicketCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArenaTicketCheatResource(IntPtr address)
			: this(address, "ArenaTicketCheatResource")
		{
		}
	}
}
