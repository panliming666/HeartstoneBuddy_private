using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ZoneHeroPower")]
	public class ZoneHeroPower : Zone
	{
		public ZoneHeroPower(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ZoneHeroPower(IntPtr address)
			: this(address, "ZoneHeroPower")
		{
		}

		public void Awake()
		{
			method_8("Awake");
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
