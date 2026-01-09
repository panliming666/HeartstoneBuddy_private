using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SpellAreaEffectInfo")]
	public class SpellAreaEffectInfo : MonoClass
	{
		public bool m_Enabled => method_2<bool>("m_Enabled");

		public Spell m_Prefab => method_3<Spell>("m_Prefab");

		public bool m_UseSuperSpellLocation => method_2<bool>("m_UseSuperSpellLocation");

		public SpellLocation m_Location => method_2<SpellLocation>("m_Location");

		public bool m_SetParentToLocation => method_2<bool>("m_SetParentToLocation");

		public SpellFacing m_Facing => method_2<SpellFacing>("m_Facing");

		public SpellFacingOptions m_FacingOptions => method_3<SpellFacingOptions>("m_FacingOptions");

		public float m_SpawnDelaySecMin => method_2<float>("m_SpawnDelaySecMin");

		public float m_SpawnDelaySecMax => method_2<float>("m_SpawnDelaySecMax");

		public SpellAreaEffectInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SpellAreaEffectInfo(IntPtr address)
			: this(address, "SpellAreaEffectInfo")
		{
		}
	}
}
