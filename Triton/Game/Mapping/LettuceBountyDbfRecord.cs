using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LettuceBountyDbfRecord")]
	public class LettuceBountyDbfRecord : DbfRecord
	{
		public LettuceBountyDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LettuceBountyDbfRecord(IntPtr address)
			: this(address, "LettuceBountyDbfRecord")
		{
		}
	}
}