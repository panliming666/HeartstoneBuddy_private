using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TextMeshWrapper")]
	public class TextMeshWrapper : EngineComponentWrapper
	{
		public TextMeshWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TextMeshWrapper(IntPtr address)
			: this(address, "TextMeshWrapper")
		{
		}
	}
}
