using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DragRotatorInfo")]
	public class DragRotatorInfo : MonoClass
	{
		public DragRotatorAxisInfo m_PitchInfo => method_3<DragRotatorAxisInfo>("m_PitchInfo");

		public DragRotatorAxisInfo m_RollInfo => method_3<DragRotatorAxisInfo>("m_RollInfo");

		public DragRotatorInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DragRotatorInfo(IntPtr address)
			: this(address, "DragRotatorInfo")
		{
		}
	}
}
