using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TextMesh")]
	public class TextMesh : Component
	{
		public TextMesh(IntPtr address)
			: base(address, "TextMesh")
		{
		}
	}
}
