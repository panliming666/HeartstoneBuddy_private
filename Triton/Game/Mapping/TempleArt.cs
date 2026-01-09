using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TempleArt")]
	public class TempleArt : MonoBehaviour
	{
		public Spell m_portraitSwapSpell => method_3<Spell>("m_portraitSwapSpell");

		public float m_portraitSwapDelay => method_2<float>("m_portraitSwapDelay");

		public TempleArt(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TempleArt(IntPtr address)
			: this(address, "TempleArt")
		{
		}

		public void DoPortraitSwap(Actor actor, int turn)
		{
			method_8("DoPortraitSwap", actor, turn);
		}
	}
}
