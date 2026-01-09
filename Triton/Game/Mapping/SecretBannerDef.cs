using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SecretBannerDef")]
	public class SecretBannerDef : MonoClass
	{
		public SpellClassTag m_HeroClass => method_2<SpellClassTag>("m_HeroClass");

		public Spell m_SpellPrefab => method_3<Spell>("m_SpellPrefab");

		public SecretBannerDef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SecretBannerDef(IntPtr address)
			: this(address, "SecretBannerDef")
		{
		}
	}
}
