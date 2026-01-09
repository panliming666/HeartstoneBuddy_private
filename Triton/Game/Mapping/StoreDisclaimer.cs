using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("StoreDisclaimer")]
	public class StoreDisclaimer : MonoBehaviour
	{
		public UberText m_headlineText => method_3<UberText>("m_headlineText");

		public UberText m_warningText => method_3<UberText>("m_warningText");

		public UberText m_detailsText => method_3<UberText>("m_detailsText");

		public GameObject m_root => method_3<GameObject>("m_root");

		public StoreDisclaimer(IntPtr address, string className)
			: base(address, className)
		{
		}

		public StoreDisclaimer(IntPtr address)
			: this(address, "StoreDisclaimer")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void UpdateTextSize()
		{
			method_8("UpdateTextSize");
		}

		public void SetDetailsText(string detailsText)
		{
			method_8("SetDetailsText", detailsText);
		}
	}
}
