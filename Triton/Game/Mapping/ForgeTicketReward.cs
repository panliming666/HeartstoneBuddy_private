using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ForgeTicketReward")]
	public class ForgeTicketReward : Reward
	{
		public GameObject m_rotateParent => method_3<GameObject>("m_rotateParent");

		public ForgeTicketReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ForgeTicketReward(IntPtr address)
			: this(address, "ForgeTicketReward")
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
	}
}
