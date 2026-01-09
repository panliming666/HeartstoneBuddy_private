using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SpellActionInfo")]
	public class SpellActionInfo : MonoClass
	{
		public SpellVisualShowTime m_ShowSpellVisuals => method_2<SpellVisualShowTime>("m_ShowSpellVisuals");

		public float m_StartDelayMin => method_2<float>("m_StartDelayMin");

		public float m_StartDelayMax => method_2<float>("m_StartDelayMax");

		public SpellActionInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SpellActionInfo(IntPtr address)
			: this(address, "SpellActionInfo")
		{
		}
	}
}
