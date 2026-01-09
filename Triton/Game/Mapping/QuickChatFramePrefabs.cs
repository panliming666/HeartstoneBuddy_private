using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("QuickChatFramePrefabs")]
	public class QuickChatFramePrefabs : MonoClass
	{
		public DropdownControl m_Dropdown => method_3<DropdownControl>("m_Dropdown");

		public ChatLogFrame m_ChatLogFrame => method_3<ChatLogFrame>("m_ChatLogFrame");

		public QuickChatFramePrefabs(IntPtr address, string className)
			: base(address, className)
		{
		}

		public QuickChatFramePrefabs(IntPtr address)
			: this(address, "QuickChatFramePrefabs")
		{
		}
	}
}
