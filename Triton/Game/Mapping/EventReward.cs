using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("EventReward")]
	public class EventReward : Reward
	{
		public EventReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EventReward(IntPtr address)
			: this(address, "EventReward")
		{
		}

		public new void InitData()
		{
			method_8("InitData");
		}

		public new void ShowReward(bool updateCacheValues)
		{
			method_8("ShowReward", updateCacheValues);
		}

		public new void HideReward()
		{
			method_8("HideReward");
		}

		public new void OnDataSet(bool updateVisuals)
		{
			method_8("OnDataSet", updateVisuals);
		}
	}
}
