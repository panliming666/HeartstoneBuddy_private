using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GoldReward")]
	public class GoldReward : Reward
	{
		public GameObject m_coin => method_3<GameObject>("m_coin");

		public bool m_RotateIn => method_2<bool>("m_RotateIn");

		public GoldReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GoldReward(IntPtr address)
			: this(address, "GoldReward")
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
