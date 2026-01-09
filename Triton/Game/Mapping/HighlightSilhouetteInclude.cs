using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HighlightSilhouetteInclude")]
	public class HighlightSilhouetteInclude : MonoBehaviour
	{
		public HighlightSilhouetteInclude(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HighlightSilhouetteInclude(IntPtr address)
			: this(address, "HighlightSilhouetteInclude")
		{
		}
	}
}
