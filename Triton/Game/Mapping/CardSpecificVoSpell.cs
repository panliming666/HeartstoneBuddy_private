using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSpecificVoSpell")]
	public class CardSpecificVoSpell : CardSoundSpell
	{
		public List<CardSpecificVoData> m_CardSpecificVoDataList => method_3<Class271<CardSpecificVoData>>("m_CardSpecificVoDataList")?.method_25();

		public CardSpecificVoSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSpecificVoSpell(IntPtr address)
			: this(address, "CardSpecificVoSpell")
		{
		}

		public CardSpecificVoData GetBestVoiceData()
		{
			return method_14<CardSpecificVoData>("GetBestVoiceData", Array.Empty<object>());
		}

		public bool SearchForCard(CardSpecificVoData cardVOData)
		{
			return method_11<bool>("SearchForCard", new object[1] { cardVOData });
		}
	}
}
