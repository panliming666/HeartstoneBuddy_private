using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxColliderWrapper")]
	public class BoxColliderWrapper : EngineComponentWrapper
	{
		public BoxColliderWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoxColliderWrapper(IntPtr address)
			: this(address, "BoxColliderWrapper")
		{
		}
	}
}
