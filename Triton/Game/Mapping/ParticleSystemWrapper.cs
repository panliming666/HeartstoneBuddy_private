using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ParticleSystemWrapper")]
	public class ParticleSystemWrapper : EngineComponentWrapper
	{
		public ParticleSystemWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ParticleSystemWrapper(IntPtr address)
			: this(address, "ParticleSystemWrapper")
		{
		}
	}
}
