using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxCameraEventTable")]
	public class BoxCameraEventTable : MonoClass
	{
		public Spell m_FadeFromBlackSpell => method_3<Spell>("m_FadeFromBlackSpell");

		public Spell m_BlurSpell => method_3<Spell>("m_BlurSpell");

		public BoxCameraEventTable(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoxCameraEventTable(IntPtr address)
			: this(address, "BoxCameraEventTable")
		{
		}
	}
}
