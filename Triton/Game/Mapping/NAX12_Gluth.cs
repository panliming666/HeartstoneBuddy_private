using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX12_Gluth")]
	public class NAX12_Gluth : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public int m_heroPowerLinePlayed => method_2<int>("m_heroPowerLinePlayed");

		public bool m_achievementTauntPlayed => method_2<bool>("m_achievementTauntPlayed");

		public NAX12_Gluth(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX12_Gluth(IntPtr address)
			: this(address, "NAX12_Gluth")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}

		public new void InitEmoteResponses()
		{
			method_8("InitEmoteResponses");
		}
	}
}
