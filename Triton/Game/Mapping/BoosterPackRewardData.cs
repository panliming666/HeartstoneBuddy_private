using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoosterPackRewardData")]
	public class BoosterPackRewardData : RewardData
	{
		public int Id => method_11<int>("get_Id", Array.Empty<object>());

		public int Count => method_11<int>("get_Count", Array.Empty<object>());

		public BoosterPackRewardData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoosterPackRewardData(IntPtr address)
			: this(address, "BoosterPackRewardData")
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
