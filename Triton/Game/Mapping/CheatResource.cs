using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CheatResource")]
	public class CheatResource : MonoClass
	{
		public CheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CheatResource(IntPtr address)
			: this(address, "CheatResource")
		{
		}
	}
}
