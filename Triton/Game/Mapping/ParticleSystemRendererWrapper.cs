using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ParticleSystemRendererWrapper")]
	public class ParticleSystemRendererWrapper : EngineComponentWrapper
	{
		public ParticleSystemRendererWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ParticleSystemRendererWrapper(IntPtr address)
			: this(address, "ParticleSystemRendererWrapper")
		{
		}
	}
}
