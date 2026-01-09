using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("OptionDataTables")]
	public class OptionDataTables : MonoClass
	{
		public OptionDataTables(IntPtr address, string className)
			: base(address, className)
		{
		}

		public OptionDataTables(IntPtr address)
			: this(address, "OptionDataTables")
		{
		}
	}
}
