using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CanvasWrapper")]
	public class CanvasWrapper : EngineComponentWrapper
	{
		public CanvasWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CanvasWrapper(IntPtr address)
			: this(address, "CanvasWrapper")
		{
		}
	}
}
