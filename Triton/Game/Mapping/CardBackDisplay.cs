using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackDisplay")]
	public class CardBackDisplay : MonoBehaviour
	{
		public Actor m_Actor => method_3<Actor>("m_Actor");

		public CardBackManager m_CardBackManager => method_3<CardBackManager>("m_CardBackManager");

		public bool m_FriendlySide => method_2<bool>("m_FriendlySide");

		public CardBackDisplay(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackDisplay(IntPtr address)
			: this(address, "CardBackDisplay")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void UpdateCardBack()
		{
			method_8("UpdateCardBack");
		}

		public void SetCardBack(bool friendlySide)
		{
			method_8("SetCardBack", friendlySide);
		}
	}
}
