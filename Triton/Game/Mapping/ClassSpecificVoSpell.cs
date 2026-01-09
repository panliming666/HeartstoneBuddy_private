using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ClassSpecificVoSpell")]
	public class ClassSpecificVoSpell : CardSoundSpell
	{
		public ClassSpecificVoData m_ClassSpecificVoData => method_3<ClassSpecificVoData>("m_ClassSpecificVoData");

		public ClassSpecificVoSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClassSpecificVoSpell(IntPtr address)
			: this(address, "ClassSpecificVoSpell")
		{
		}
	}
}
