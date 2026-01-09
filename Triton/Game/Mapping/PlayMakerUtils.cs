using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("PlayMakerUtils")]
	public class PlayMakerUtils : MonoClass
	{
		public PlayMakerUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PlayMakerUtils(IntPtr address)
			: this(address, "PlayMakerUtils")
		{
		}
	}
}
