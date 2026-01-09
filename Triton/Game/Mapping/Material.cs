using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Material")]
	public class Material : UnityObject
	{
		public Material(IntPtr address)
			: base(address, "Material")
		{
		}
	}
}
