using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArenaTicketReward")]
	public class ArenaTicketReward : Reward
	{
		public GameObject m_ticketVisual => method_3<GameObject>("m_ticketVisual");

		public GameObject m_plusSign => method_3<GameObject>("m_plusSign");

		public UberText m_countLabel => method_3<UberText>("m_countLabel");

		public ArenaTicketReward(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArenaTicketReward(IntPtr address)
			: this(address, "ArenaTicketReward")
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
