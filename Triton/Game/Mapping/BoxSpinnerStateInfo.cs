using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxSpinnerStateInfo")]
	public class BoxSpinnerStateInfo : MonoClass
	{
		public float m_DegreesPerSec => method_2<float>("m_DegreesPerSec");

		public BoxSpinnerStateInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoxSpinnerStateInfo(IntPtr address)
			: this(address, "BoxSpinnerStateInfo")
		{
		}
	}
}
