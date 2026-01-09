using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("AccessPointInfo")]
	public class AccessPointInfo : MonoClass
	{
		public string ssid => method_4("ssid");

		public string bssid => method_4("bssid");

		public float signalStrength => method_2<float>("signalStrength");

		public AccessPointInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AccessPointInfo(IntPtr address)
			: this(address, "AccessPointInfo")
		{
		}

		public new string ToString()
		{
			return method_13("ToString");
		}

		public int CompareTo(object obj)
		{
			return method_11<int>("CompareTo", new object[1] { obj });
		}
	}
}
