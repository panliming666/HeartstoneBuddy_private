using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GUITexture")]
	public class GUITexture : Renderer
	{
		public GUITexture(IntPtr address)
			: base(address, "GUITexture")
		{
		}
	}
}
