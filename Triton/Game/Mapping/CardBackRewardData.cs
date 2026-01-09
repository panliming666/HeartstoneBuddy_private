using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackRewardData")]
	public class CardBackRewardData : RewardData
	{
		public int CardBackID => method_11<int>("get_CardBackID", Array.Empty<object>());

		public CardBackRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackRewardData(IntPtr address)
			: this(address, "CardBackRewardData")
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
