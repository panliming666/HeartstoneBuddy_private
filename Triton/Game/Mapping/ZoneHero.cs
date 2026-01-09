using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ZoneHero")]
	public class ZoneHero : Zone
	{
		public ZoneHero(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ZoneHero(IntPtr address)
			: this(address, "ZoneHero")
		{
		}

		public new string ToString()
		{
			return method_13("ToString");
		}

		public new bool CanAcceptTags(int controllerId, TAG_ZONE zoneTag, TAG_CARDTYPE cardType)
		{
			return method_11<bool>("CanAcceptTags", new object[3] { controllerId, zoneTag, cardType });
		}
	}
}
