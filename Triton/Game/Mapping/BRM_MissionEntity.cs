using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM_MissionEntity")]
	public class BRM_MissionEntity : MissionEntity
	{
		public BRM_MissionEntity(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM_MissionEntity(IntPtr address)
			: this(address, "BRM_MissionEntity")
		{
		}
	}
}
