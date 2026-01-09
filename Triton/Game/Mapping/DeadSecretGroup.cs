using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DeadSecretGroup")]
	public class DeadSecretGroup : MonoClass
	{
		public Card m_mainCard => method_3<Card>("m_mainCard");

		public List<Card> m_cards => method_3<Class271<Card>>("m_cards")?.method_25();

		public DeadSecretGroup(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeadSecretGroup(IntPtr address)
			: this(address, "DeadSecretGroup")
		{
		}

		public Card GetMainCard()
		{
			return method_14<Card>("GetMainCard", Array.Empty<object>());
		}

		public void SetMainCard(Card card)
		{
			method_8("SetMainCard", card);
		}

		public List<Card> GetCards()
		{
			return method_14<Class271<Card>>("GetCards", Array.Empty<object>())?.method_25();
		}

		public void AddCard(Card card)
		{
			method_8("AddCard", card);
		}
	}
}
