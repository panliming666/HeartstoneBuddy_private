using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FriendListFrameBasePrefabs")]
	public class FriendListFrameBasePrefabs : MonoClass
	{
		public FriendListFrameBasePrefabs(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FriendListFrameBasePrefabs(IntPtr address)
			: this(address, "FriendListFrameBasePrefabs")
		{
		}
	}
}
