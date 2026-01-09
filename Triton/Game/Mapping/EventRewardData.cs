using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("EventRewardData")]
	public class EventRewardData : RewardData
	{
		public int EventType => method_11<int>("get_EventType", Array.Empty<object>());

		public EventRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EventRewardData(IntPtr address)
			: this(address, "EventRewardData")
		{
		}

		public new string ToString()
		{
			return method_13("ToString");
		}

		public new string GetAssetPath()
		{
			return method_13("GetAssetPath");
		}
	}
}
