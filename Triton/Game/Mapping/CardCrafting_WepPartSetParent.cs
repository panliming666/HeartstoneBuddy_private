using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardCrafting_WepPartSetParent")]
	public class CardCrafting_WepPartSetParent : MonoBehaviour
	{
		public GameObject m_Parent => method_3<GameObject>("m_Parent");

		public GameObject m_WepParts => method_3<GameObject>("m_WepParts");

		public CardCrafting_WepPartSetParent(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardCrafting_WepPartSetParent(IntPtr address)
			: this(address, "CardCrafting_WepPartSetParent")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void SetParentWepParts()
		{
			method_8("SetParentWepParts");
		}
	}
}
