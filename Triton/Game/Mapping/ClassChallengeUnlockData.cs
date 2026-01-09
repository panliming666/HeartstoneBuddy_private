using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ClassChallengeUnlockData")]
	public class ClassChallengeUnlockData : RewardData
	{
		public int WingID => method_11<int>("get_WingID", Array.Empty<object>());

		public ClassChallengeUnlockData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClassChallengeUnlockData(IntPtr address)
			: this(address, "ClassChallengeUnlockData")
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
