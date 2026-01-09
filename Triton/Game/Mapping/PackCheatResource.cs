using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PackCheatResource")]
	public class PackCheatResource : CheatResource
	{
		public PackCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PackCheatResource(IntPtr address)
			: this(address, "PackCheatResource")
		{
		}
	}
}
