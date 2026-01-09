using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("Hearthstone.DataModels.RewardTrackDataModel")]
	public class RewardTrackDataModel : MonoClass
	{
		public int Level => method_11<int>("get_Level", Array.Empty<object>());

		public int Xp => method_11<int>("get_Xp", Array.Empty<object>());

		public int XpNeeded => method_11<int>("get_XpNeeded", Array.Empty<object>());

		public RewardTrackDataModel(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RewardTrackDataModel(IntPtr address)
			: this(address, "RewardTrackDataModel")
		{
		}
	}
}
