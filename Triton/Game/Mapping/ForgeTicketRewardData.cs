using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ForgeTicketRewardData")]
	public class ForgeTicketRewardData : RewardData
	{
		public int Quantity => method_11<int>("get_Quantity", Array.Empty<object>());

		public ForgeTicketRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ForgeTicketRewardData(IntPtr address)
			: this(address, "ForgeTicketRewardData")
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
