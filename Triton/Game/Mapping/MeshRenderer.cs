using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MeshRenderer")]
	public class MeshRenderer : Renderer
	{
		public MeshRenderer(IntPtr address)
			: base(address, "MeshRenderer")
		{
		}
	}
}
