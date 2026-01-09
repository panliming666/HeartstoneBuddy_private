using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ParticleAnimatorWrapper")]
	public class ParticleAnimatorWrapper : EngineComponentWrapper
	{
		public ParticleAnimatorWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ParticleAnimatorWrapper(IntPtr address)
			: this(address, "ParticleAnimatorWrapper")
		{
		}
	}
}
