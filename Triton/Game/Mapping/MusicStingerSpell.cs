using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MusicStingerSpell")]
	public class MusicStingerSpell : CardSoundSpell
	{
		public MusicStingerData m_MusicStingerData => method_3<MusicStingerData>("m_MusicStingerData");

		public MusicStingerSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MusicStingerSpell(IntPtr address)
			: this(address, "MusicStingerSpell")
		{
		}

		public bool CanPlay()
		{
			return method_11<bool>("CanPlay", Array.Empty<object>());
		}
	}
}
