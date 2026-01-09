using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FriendListFriendFrameBones")]
	public class FriendListFriendFrameBones : MonoClass
	{
		public Transform m_PlayerNameText => method_3<Transform>("m_PlayerNameText");

		public Transform m_StatusText => method_3<Transform>("m_StatusText");

		public Transform m_RightComponent => method_3<Transform>("m_RightComponent");

		public Transform m_Medal => method_3<Transform>("m_Medal");

		public FriendListFriendFrameBones(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FriendListFriendFrameBones(IntPtr address)
			: this(address, "FriendListFriendFrameBones")
		{
		}
	}
}
