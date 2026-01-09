using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSoundData")]
	public class CardSoundData : MonoClass
	{
		public float m_DelaySec => method_2<float>("m_DelaySec");

		public CardSoundData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSoundData(IntPtr address)
			: this(address, "CardSoundData")
		{
		}
	}
}
