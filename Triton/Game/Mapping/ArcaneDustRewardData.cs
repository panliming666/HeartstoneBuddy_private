using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArcaneDustRewardData")]
	public class ArcaneDustRewardData : RewardData
	{
		public int Amount => method_11<int>("get_Amount", Array.Empty<object>());

		public ArcaneDustRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArcaneDustRewardData(IntPtr address)
			: this(address, "ArcaneDustRewardData")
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
