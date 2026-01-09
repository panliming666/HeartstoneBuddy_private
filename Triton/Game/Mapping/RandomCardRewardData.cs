using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RandomCardRewardData")]
	public class RandomCardRewardData : RewardData
	{
		public RandomCardRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RandomCardRewardData(IntPtr address)
			: this(address, "RandomCardRewardData")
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
