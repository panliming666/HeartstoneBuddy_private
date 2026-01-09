using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR_MissionEntity")]
	public class KAR_MissionEntity : MissionEntity
	{
		public KAR_MissionEntity(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR_MissionEntity(IntPtr address)
			: this(address, "KAR_MissionEntity")
		{
		}
	}
}
