using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BaseUIPrefabs")]
	public class BaseUIPrefabs : MonoClass
	{
		public ChatMgr m_ChatMgrPrefab => method_3<ChatMgr>("m_ChatMgrPrefab");

		public BaseUIPrefabs(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BaseUIPrefabs(IntPtr address)
			: this(address, "BaseUIPrefabs")
		{
		}
	}
}
