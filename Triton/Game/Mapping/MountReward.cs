using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MountReward")]
	public class MountReward : Reward
	{
		public GameObject m_mount => method_3<GameObject>("m_mount");

		public MountReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MountReward(IntPtr address)
			: this(address, "MountReward")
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
