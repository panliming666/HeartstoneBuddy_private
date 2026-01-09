using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SoundDuckingDef")]
	public class SoundDuckingDef : MonoClass
	{
		public SoundCategory m_TriggerCategory => method_2<SoundCategory>("m_TriggerCategory");

		public List<SoundDuckedCategoryDef> m_DuckedCategoryDefs => method_3<Class271<SoundDuckedCategoryDef>>("m_DuckedCategoryDefs")?.method_25();

		public SoundDuckingDef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SoundDuckingDef(IntPtr address)
			: this(address, "SoundDuckingDef")
		{
		}

		public new string ToString()
		{
			return method_13("ToString");
		}
	}
}
