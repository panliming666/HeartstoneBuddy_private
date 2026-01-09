using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Texture")]
	public class Texture : Renderer
	{
		public Texture(IntPtr address)
			: base(address, "Texture")
		{
		}
	}
}
