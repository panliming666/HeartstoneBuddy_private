using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE_MissionEntity")]
	public class LOE_MissionEntity : MissionEntity
	{
		public LOE_MissionEntity(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE_MissionEntity(IntPtr address)
			: this(address, "LOE_MissionEntity")
		{
		}
	}
}
