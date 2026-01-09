using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBurstCommon")]
	public class CardBurstCommon : Spell
	{
		public GameObject m_EdgeGlow => method_3<GameObject>("m_EdgeGlow");

		public CardBurstCommon(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBurstCommon(IntPtr address)
			: this(address, "CardBurstCommon")
		{
		}

		public new void OnBirth(SpellStateType prevStateType)
		{
			method_8("OnBirth", prevStateType);
		}
	}
}
