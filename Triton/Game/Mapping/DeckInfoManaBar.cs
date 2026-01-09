using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckInfoManaBar")]
	public class DeckInfoManaBar : MonoClass
	{
		public GameObject m_barFill => method_3<GameObject>("m_barFill");

		public int m_manaCostID => method_2<int>("m_manaCostID");

		public int m_numCards => method_2<int>("m_numCards");

		public UberText m_costText => method_3<UberText>("m_costText");

		public UberText m_numCardsText => method_3<UberText>("m_numCardsText");

		public DeckInfoManaBar(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckInfoManaBar(IntPtr address)
			: this(address, "DeckInfoManaBar")
		{
		}
	}
}
