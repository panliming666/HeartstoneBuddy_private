using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ParticleEmitterWrapper")]
	public class ParticleEmitterWrapper : EngineComponentWrapper
	{
		public ParticleEmitterWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ParticleEmitterWrapper(IntPtr address)
			: this(address, "ParticleEmitterWrapper")
		{
		}
	}
}
