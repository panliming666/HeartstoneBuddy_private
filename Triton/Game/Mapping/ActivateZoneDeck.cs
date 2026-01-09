using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ActivateZoneDeck")]
	public class ActivateZoneDeck : MonoBehaviour
	{
		public bool m_friendlyDeck => method_2<bool>("m_friendlyDeck");

		public bool onoff => method_2<bool>("onoff");

		public ActivateZoneDeck(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ActivateZoneDeck(IntPtr address)
			: this(address, "ActivateZoneDeck")
		{
		}

		public void ToggleActive()
		{
			method_8("ToggleActive");
		}
	}
}
