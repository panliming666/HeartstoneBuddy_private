using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FlareLayerWrapper")]
	public class FlareLayerWrapper : EngineComponentWrapper
	{
		public FlareLayerWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FlareLayerWrapper(IntPtr address)
			: this(address, "FlareLayerWrapper")
		{
		}
	}
}
