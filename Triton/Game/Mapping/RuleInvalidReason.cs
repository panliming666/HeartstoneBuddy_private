using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("RuleInvalidReason")]
	public class RuleInvalidReason : MonoClass
	{
		public string DisplayError => method_4("DisplayError");

		public int CountParam => method_2<int>("CountParam");

		public bool IsMinimum => method_2<bool>("IsMinimum");

		public RuleInvalidReason(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RuleInvalidReason(IntPtr address)
			: this(address, "RuleInvalidReason")
		{
		}
	}
}
