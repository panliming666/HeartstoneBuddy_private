using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX_MissionEntity")]
	public class NAX_MissionEntity : MissionEntity
	{
		public NAX_MissionEntity(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX_MissionEntity(IntPtr address)
			: this(address, "NAX_MissionEntity")
		{
		}
	}
}
