using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LightWrapper")]
	public class LightWrapper : EngineComponentWrapper
	{
		public LightWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LightWrapper(IntPtr address)
			: this(address, "LightWrapper")
		{
		}
	}
}
