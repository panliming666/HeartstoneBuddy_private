using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArcaneDustReward")]
	public class ArcaneDustReward : Reward
	{
		public GameObject m_dustJar => method_3<GameObject>("m_dustJar");

		public UberText m_dustCount => method_3<UberText>("m_dustCount");

		public ArcaneDustReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArcaneDustReward(IntPtr address)
			: this(address, "ArcaneDustReward")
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
