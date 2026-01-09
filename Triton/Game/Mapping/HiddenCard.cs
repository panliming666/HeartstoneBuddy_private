using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HiddenCard")]
	public class HiddenCard : CardDef
	{
		public HiddenCard(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HiddenCard(IntPtr address)
			: this(address, "HiddenCard")
		{
		}

		public new string DetermineActorPathForZone(Entity entity, TAG_ZONE zoneTag)
		{
			return method_13("DetermineActorPathForZone", entity, zoneTag);
		}
	}
}
