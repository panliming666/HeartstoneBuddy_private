using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RectTransformWrapper")]
	public class RectTransformWrapper : EngineComponentWrapper
	{
		public RectTransformWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RectTransformWrapper(IntPtr address)
			: this(address, "RectTransformWrapper")
		{
		}
	}
}
