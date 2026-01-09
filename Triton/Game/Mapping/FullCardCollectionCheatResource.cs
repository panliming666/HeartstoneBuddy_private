using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FullCardCollectionCheatResource")]
	public class FullCardCollectionCheatResource : CheatResource
	{
		public FullCardCollectionCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FullCardCollectionCheatResource(IntPtr address)
			: this(address, "FullCardCollectionCheatResource")
		{
		}
	}
}
