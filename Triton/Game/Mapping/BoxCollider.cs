using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxCollider")]
	public class BoxCollider : Collider
	{
		public BoxCollider(IntPtr address)
			: base(address, "BoxCollider")
		{
		}
	}
}
