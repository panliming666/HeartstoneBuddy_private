using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSpecificMultiVoData")]
	public class CardSpecificMultiVoData : MonoClass
	{
		public string m_CardId => method_4("m_CardId");

		public SpellPlayerSide m_SideToSearch => method_2<SpellPlayerSide>("m_SideToSearch");

		public List<SpellZoneTag> m_ZonesToSearch => method_3<Class270<SpellZoneTag>>("m_ZonesToSearch")?.method_25();

		public List<CardSpecificMultiVoLine> m_Lines => method_3<Class251<CardSpecificMultiVoLine>>("m_Lines")?.method_25();

		public CardSpecificMultiVoData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSpecificMultiVoData(IntPtr address)
			: this(address, "CardSpecificMultiVoData")
		{
		}
	}
}
