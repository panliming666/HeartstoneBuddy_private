using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LettuceBountySetDbfRecord")]
	public class LettuceBountySetDbfRecord : DbfRecord
	{
		public LettuceBountySetDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LettuceBountySetDbfRecord(IntPtr address)
			: this(address, "LettuceBountySetDbfRecord")
		{
		}
	}
}
