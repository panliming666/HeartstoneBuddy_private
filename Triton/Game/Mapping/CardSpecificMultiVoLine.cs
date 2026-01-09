using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSpecificMultiVoLine")]
	public class CardSpecificMultiVoLine : MonoClass
	{
		public float m_DelaySec => method_2<float>("m_DelaySec");

		public CardSpecificMultiVoLine(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSpecificMultiVoLine(IntPtr address)
			: this(address, "CardSpecificMultiVoLine")
		{
		}
	}
}
