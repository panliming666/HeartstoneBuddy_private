using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("GentleReminderWarning")]
	public class GentleReminderWarning : MonoClass
	{
		public GentleReminderWarning(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GentleReminderWarning(IntPtr address)
			: this(address, "GentleReminderWarning")
		{
		}
	}
}
