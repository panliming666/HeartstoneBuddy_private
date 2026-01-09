using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckPickerHero")]
	public class DeckPickerHero : MonoBehaviour
	{
		public GameObject m_PortraitMesh => method_3<GameObject>("m_PortraitMesh");

		public DeckPickerHero(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckPickerHero(IntPtr address)
			: this(address, "DeckPickerHero")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
