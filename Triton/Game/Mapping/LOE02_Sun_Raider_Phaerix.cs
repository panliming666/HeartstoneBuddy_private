using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE02_Sun_Raider_Phaerix")]
	public class LOE02_Sun_Raider_Phaerix : LOE_MissionEntity
	{
		public int m_staffLinesPlayed => method_2<int>("m_staffLinesPlayed");

		public bool m_damageLinePlayed => method_2<bool>("m_damageLinePlayed");

		public LOE02_Sun_Raider_Phaerix(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE02_Sun_Raider_Phaerix(IntPtr address)
			: this(address, "LOE02_Sun_Raider_Phaerix")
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
