using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("OptionsMenuPhone")]
	public class OptionsMenuPhone : MonoBehaviour
	{
		public OptionsMenu m_optionsMenu => method_3<OptionsMenu>("m_optionsMenu");

		public UIBButton m_doneButton => method_3<UIBButton>("m_doneButton");

		public GameObject m_mainContentsPanel => method_3<GameObject>("m_mainContentsPanel");

		public OptionsMenuPhone(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OptionsMenuPhone(IntPtr address)
			: this(address, "OptionsMenuPhone")
		{
		}

		public void Start()
		{
			method_8("Start");
		}
	}
}
