using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AnimationWrapper")]
	public class AnimationWrapper : EngineComponentWrapper
	{
		public AnimationWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AnimationWrapper(IntPtr address)
			: this(address, "AnimationWrapper")
		{
		}
	}
}
