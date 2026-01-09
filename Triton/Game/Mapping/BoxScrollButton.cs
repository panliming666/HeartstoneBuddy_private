using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxScrollButton")]
	public class BoxScrollButton : BoxMenuButton
	{
		public BoxScrollButton(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoxScrollButton(IntPtr address)
			: this(address, "BoxScrollButton")
		{
		}
	}
}
