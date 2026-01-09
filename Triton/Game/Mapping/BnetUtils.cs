using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BnetUtils")]
	public class BnetUtils : MonoClass
	{
		public BnetUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BnetUtils(IntPtr address)
			: this(address, "BnetUtils")
		{
		}
	}
}
