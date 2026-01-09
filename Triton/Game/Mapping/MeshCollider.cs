using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MeshCollider")]
	public class MeshCollider : Collider
	{
		public MeshCollider(IntPtr address)
			: base(address, "MeshCollider")
		{
		}
	}
}
