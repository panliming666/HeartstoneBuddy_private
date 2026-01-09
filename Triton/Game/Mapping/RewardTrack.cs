using System;
using ns27;
using Triton.Game.Mono;
using log4net;

namespace Triton.Game.Mapping
{
	[Attribute38("RewardTrack")]
	public class RewardTrack : MonoClass
	{
		public RewardTrack(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RewardTrack(IntPtr address)
			: this(address, "RewardTrack")
		{
		}

		public RewardTrackDataModel TrackDataModel=> 
			method_14<RewardTrackDataModel>("get_TrackDataModel");
	}
}
