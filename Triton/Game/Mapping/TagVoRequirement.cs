using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TagVoRequirement")]
	public class TagVoRequirement : MonoClass
	{
		public GAME_TAG m_Tag => method_2<GAME_TAG>("m_Tag");

		public int m_Value => method_2<int>("m_Value");

		public TagVoRequirement(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TagVoRequirement(IntPtr address)
			: this(address, "TagVoRequirement")
		{
		}
	}
}
