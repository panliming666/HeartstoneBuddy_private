using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DbfUtils")]
	public class DbfUtils : MonoClass
	{
		public DbfUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DbfUtils(IntPtr address)
			: this(address, "DbfUtils")
		{
		}
	}
}
