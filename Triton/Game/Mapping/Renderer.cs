using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Renderer")]
	public class Renderer : Component
	{
		public Bounds Bounds => method_11<Bounds>("get_bounds", Array.Empty<object>());

		public Renderer(IntPtr address)
			: base(address, "Renderer")
		{
		}

		public Renderer(IntPtr address, string className)
			: base(address, className)
		{
		}
	}
}
