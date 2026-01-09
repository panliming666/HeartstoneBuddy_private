using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CardEffectDef")]
	public class CardEffectDef : MonoClass
	{
		public string m_SpellPath => method_4("m_SpellPath");

		public List<string> m_SoundSpellPaths => method_3<Class272>("m_SoundSpellPaths")?.method_25();

		public CardEffectDef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardEffectDef(IntPtr address)
			: this(address, "CardEffectDef")
		{
		}
	}
}
