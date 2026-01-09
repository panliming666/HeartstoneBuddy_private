using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NefarianTB")]
	public class NefarianTB : Spell
	{
		public NefarianTB(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NefarianTB(IntPtr address)
			: this(address, "NefarianTB")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}

		public void BlockZoneLayout()
		{
			method_8("BlockZoneLayout");
		}
	}
}
