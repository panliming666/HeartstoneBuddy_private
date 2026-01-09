using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Reset")]
	public class Reset : PegasusScene
	{
		public Reset(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Reset(IntPtr address)
			: this(address, "Reset")
		{
		}

		public void Start()
		{
			method_8("Start");
		}
	}
}
