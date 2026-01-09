using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AnimatedLeavingSoonSign")]
	public class AnimatedLeavingSoonSign : AnimatedLowPolyPack
	{
		public UIBButton m_leavingSoonButton => method_3<UIBButton>("m_leavingSoonButton");

		public AnimatedLeavingSoonSign(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AnimatedLeavingSoonSign(IntPtr address)
			: this(address, "AnimatedLeavingSoonSign")
		{
		}
	}
}
