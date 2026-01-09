using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSpecificVoData")]
	public class CardSpecificVoData : MonoClass
	{
		public string m_CardId => method_4("m_CardId");

		public SpellPlayerSide m_SideToSearch => method_2<SpellPlayerSide>("m_SideToSearch");

		public List<SpellZoneTag> m_ZonesToSearch => method_3<Class270<SpellZoneTag>>("m_ZonesToSearch")?.method_25();

		public string m_GameStringKey => method_4("m_GameStringKey");

		public CardSpecificVoData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSpecificVoData(IntPtr address)
			: this(address, "CardSpecificVoData")
		{
		}
	}
}
