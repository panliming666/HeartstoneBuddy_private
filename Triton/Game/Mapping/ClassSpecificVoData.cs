using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ClassSpecificVoData")]
	public class ClassSpecificVoData : MonoClass
	{
		public List<ClassSpecificVoLine> m_Lines => method_3<Class271<ClassSpecificVoLine>>("m_Lines")?.method_25();

		public SpellPlayerSide m_SideToSearch => method_2<SpellPlayerSide>("m_SideToSearch");

		public List<SpellZoneTag> m_ZonesToSearch => method_3<Class270<SpellZoneTag>>("m_ZonesToSearch")?.method_25();

		public ClassSpecificVoData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClassSpecificVoData(IntPtr address)
			: this(address, "ClassSpecificVoData")
		{
		}
	}
}
