using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("EnumUtils")]
	public class EnumUtils : MonoClass
	{
		public EnumUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EnumUtils(IntPtr address)
			: this(address, "EnumUtils")
		{
		}
	}
}
