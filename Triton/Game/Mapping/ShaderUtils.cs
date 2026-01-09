using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ShaderUtils")]
	public class ShaderUtils : MonoClass
	{
		public ShaderUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ShaderUtils(IntPtr address)
			: this(address, "ShaderUtils")
		{
		}
	}
}
