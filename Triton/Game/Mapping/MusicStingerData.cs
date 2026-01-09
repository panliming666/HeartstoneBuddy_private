using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("MusicStingerData")]
	public class MusicStingerData : MonoClass
	{
		public MusicStingerData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MusicStingerData(IntPtr address)
			: this(address, "MusicStingerData")
		{
		}
	}
}
