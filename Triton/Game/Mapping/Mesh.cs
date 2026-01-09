using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Mesh")]
	public class Mesh : UnityObject
	{
		public Mesh(IntPtr address)
			: base(address, "Mesh")
		{
		}
	}
}
