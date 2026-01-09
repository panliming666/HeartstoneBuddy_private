using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSpecificMultiVoSpell")]
	public class CardSpecificMultiVoSpell : CardSoundSpell
	{
		public CardSpecificMultiVoData m_CardSpecificVoData => method_3<CardSpecificMultiVoData>("m_CardSpecificVoData");

		public int m_ActiveAudioIndex => method_2<int>("m_ActiveAudioIndex");

		public bool m_SpecificCardFound => method_2<bool>("m_SpecificCardFound");

		public CardSpecificMultiVoSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSpecificMultiVoSpell(IntPtr address)
			: this(address, "CardSpecificMultiVoSpell")
		{
		}

		public new void Play()
		{
			method_8("Play");
		}

		public void PlayNowMulti()
		{
			method_8("PlayNowMulti");
		}

		public new void Stop()
		{
			method_8("Stop");
		}

		public bool SearchForCard()
		{
			return method_11<bool>("SearchForCard", Array.Empty<object>());
		}
	}
}
