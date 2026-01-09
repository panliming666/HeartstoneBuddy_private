using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackSummon")]
	public class CardBackSummon : MonoBehaviour
	{
		public CardBackManager m_CardBackManager => method_3<CardBackManager>("m_CardBackManager");

		public Actor m_Actor => method_3<Actor>("m_Actor");

		public CardBackSummon(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackSummon(IntPtr address)
			: this(address, "CardBackSummon")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void UpdateEffect()
		{
			method_8("UpdateEffect");
		}

		public void UpdateEchoTexture()
		{
			method_8("UpdateEchoTexture");
		}
	}
}
