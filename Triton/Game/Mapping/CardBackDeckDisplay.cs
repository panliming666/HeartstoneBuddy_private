using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackDeckDisplay")]
	public class CardBackDeckDisplay : MonoBehaviour
	{
		public bool m_FriendlyDeck => method_2<bool>("m_FriendlyDeck");

		public CardBackManager m_CardBackManager => method_3<CardBackManager>("m_CardBackManager");

		public CardBackDeckDisplay(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackDeckDisplay(IntPtr address)
			: this(address, "CardBackDeckDisplay")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void UpdateDeckCardBacks()
		{
			method_8("UpdateDeckCardBacks");
		}
	}
}
