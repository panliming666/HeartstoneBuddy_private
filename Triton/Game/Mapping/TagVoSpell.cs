using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TagVoSpell")]
	public class TagVoSpell : CardSoundSpell
	{
		public TagVoData m_TagVoData => method_3<TagVoData>("m_TagVoData");

		public TagVoSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TagVoSpell(IntPtr address)
			: this(address, "TagVoSpell")
		{
		}

		public bool CanPlayTagVo()
		{
			return method_11<bool>("CanPlayTagVo", Array.Empty<object>());
		}
	}
}
