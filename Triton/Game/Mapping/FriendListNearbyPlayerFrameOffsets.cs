using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FriendListNearbyPlayerFrameOffsets")]
	public class FriendListNearbyPlayerFrameOffsets : MonoClass
	{
		public Vector3 m_PlayerNameText => method_2<Vector3>("m_PlayerNameText");

		public Vector3 m_RightComponent => method_2<Vector3>("m_RightComponent");

		public FriendListNearbyPlayerFrameOffsets(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FriendListNearbyPlayerFrameOffsets(IntPtr address)
			: this(address, "FriendListNearbyPlayerFrameOffsets")
		{
		}
	}
}
