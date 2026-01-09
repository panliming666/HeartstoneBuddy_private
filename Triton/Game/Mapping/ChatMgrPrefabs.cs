using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ChatMgrPrefabs")]
	public class ChatMgrPrefabs : MonoClass
	{
		public ChatBubbleFrame m_ChatBubbleOneLineFrame => method_3<ChatBubbleFrame>("m_ChatBubbleOneLineFrame");

		public ChatBubbleFrame m_ChatBubbleSmallFrame => method_3<ChatBubbleFrame>("m_ChatBubbleSmallFrame");

		public FriendListFrame m_friendListFramePrefab => method_3<FriendListFrame>("m_friendListFramePrefab");

		public ChatMgrPrefabs(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ChatMgrPrefabs(IntPtr address)
			: this(address, "ChatMgrPrefabs")
		{
		}
	}
}
