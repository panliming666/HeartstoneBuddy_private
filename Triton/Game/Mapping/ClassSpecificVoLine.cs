using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ClassSpecificVoLine")]
	public class ClassSpecificVoLine : MonoClass
	{
		public SpellClassTag m_Class => method_2<SpellClassTag>("m_Class");

		public ClassSpecificVoLine(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClassSpecificVoLine(IntPtr address)
			: this(address, "ClassSpecificVoLine")
		{
		}
	}
}
