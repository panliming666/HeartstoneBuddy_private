using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DustCheatResource")]
	public class DustCheatResource : CheatResource
	{
		public DustCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DustCheatResource(IntPtr address)
			: this(address, "DustCheatResource")
		{
		}
	}
}
