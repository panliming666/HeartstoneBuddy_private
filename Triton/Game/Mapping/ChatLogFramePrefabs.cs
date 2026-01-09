using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ChatLogFramePrefabs")]
	public class ChatLogFramePrefabs : MonoClass
	{
		public PlayerIcon m_PlayerIcon => method_3<PlayerIcon>("m_PlayerIcon");

		public ChatLogFramePrefabs(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ChatLogFramePrefabs(IntPtr address)
			: this(address, "ChatLogFramePrefabs")
		{
		}
	}
}
