using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TagVoData")]
	public class TagVoData : MonoClass
	{
		public List<TagVoRequirement> m_TagRequirements => method_3<Class271<TagVoRequirement>>("m_TagRequirements")?.method_25();

		public TagVoData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TagVoData(IntPtr address)
			: this(address, "TagVoData")
		{
		}
	}
}
