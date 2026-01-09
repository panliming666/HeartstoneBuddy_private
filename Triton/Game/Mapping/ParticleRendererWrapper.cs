using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ParticleRendererWrapper")]
	public class ParticleRendererWrapper : EngineComponentWrapper
	{
		public ParticleRendererWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ParticleRendererWrapper(IntPtr address)
			: this(address, "ParticleRendererWrapper")
		{
		}
	}
}
