using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("DataUtilities")]
	public class DataUtilities : MonoClass
	{
		public DataUtilities(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DataUtilities(IntPtr address)
			: this(address, "DataUtilities")
		{
		}
	}
}
