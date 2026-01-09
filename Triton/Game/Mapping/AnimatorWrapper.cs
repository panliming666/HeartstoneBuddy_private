using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AnimatorWrapper")]
	public class AnimatorWrapper : EngineComponentWrapper
	{
		public AnimatorWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AnimatorWrapper(IntPtr address)
			: this(address, "AnimatorWrapper")
		{
		}
	}
}
