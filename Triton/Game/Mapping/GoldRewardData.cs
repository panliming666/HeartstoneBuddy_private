using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GoldRewardData")]
	public class GoldRewardData : RewardData
	{
		public long Amount => method_11<long>("get_Amount", Array.Empty<object>());

		public GoldRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GoldRewardData(IntPtr address)
			: this(address, "GoldRewardData")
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
