using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("OnOffToggleButton")]
	public class OnOffToggleButton : CheckBox
	{
		public string m_onLabel => method_4("m_onLabel");

		public string m_offLabel => method_4("m_offLabel");

		public OnOffToggleButton(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OnOffToggleButton(IntPtr address)
			: this(address, "OnOffToggleButton")
		{
		}

		public new void SetChecked(bool isChecked)
		{
			method_8("SetChecked", isChecked);
		}
	}
}
