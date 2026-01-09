using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("OffClickCatcher")]
	public class OffClickCatcher : PegUIElement
	{
		public OffClickCatcher(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OffClickCatcher(IntPtr address)
			: this(address, "OffClickCatcher")
		{
		}

		public new void OnRelease()
		{
			method_8("OnRelease");
		}

		public new void OnRightClick()
		{
			method_8("OnRightClick");
		}
	}
}
