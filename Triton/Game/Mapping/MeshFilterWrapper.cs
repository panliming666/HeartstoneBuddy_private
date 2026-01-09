using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MeshFilterWrapper")]
	public class MeshFilterWrapper : EngineComponentWrapper
	{
		public MeshFilterWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MeshFilterWrapper(IntPtr address)
			: this(address, "MeshFilterWrapper")
		{
		}
	}
}
