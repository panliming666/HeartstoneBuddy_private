using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MeshColliderWrapper")]
	public class MeshColliderWrapper : EngineComponentWrapper
	{
		public MeshColliderWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MeshColliderWrapper(IntPtr address)
			: this(address, "MeshColliderWrapper")
		{
		}
	}
}
