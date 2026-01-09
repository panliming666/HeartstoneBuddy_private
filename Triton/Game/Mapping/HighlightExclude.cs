using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HighlightExclude")]
	public class HighlightExclude : MonoBehaviour
	{
		public bool ExcludeChildren => method_2<bool>("ExcludeChildren");

		public HighlightExclude(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HighlightExclude(IntPtr address)
			: this(address, "HighlightExclude")
		{
		}
	}
}
