using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ChatMgrBubbleInfo")]
	public class ChatMgrBubbleInfo : MonoClass
	{
		public Transform m_Parent => method_3<Transform>("m_Parent");

		public float m_ScaleInSec => method_2<float>("m_ScaleInSec");

		public iTween.EaseType m_ScaleInEaseType => method_2<iTween.EaseType>("m_ScaleInEaseType");

		public float m_HoldSec => method_2<float>("m_HoldSec");

		public float m_FadeOutSec => method_2<float>("m_FadeOutSec");

		public iTween.EaseType m_FadeOutEaseType => method_2<iTween.EaseType>("m_FadeOutEaseType");

		public float m_MoveOverSec => method_2<float>("m_MoveOverSec");

		public iTween.EaseType m_MoveOverEaseType => method_2<iTween.EaseType>("m_MoveOverEaseType");

		public ChatMgrBubbleInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ChatMgrBubbleInfo(IntPtr address)
			: this(address, "ChatMgrBubbleInfo")
		{
		}
	}
}
