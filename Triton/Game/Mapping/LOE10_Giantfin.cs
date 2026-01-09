using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE10_Giantfin")]
	public class LOE10_Giantfin : LOE_MissionEntity
	{
		public bool m_cardLinePlayed1 => method_2<bool>("m_cardLinePlayed1");

		public bool m_cardLinePlayed2 => method_2<bool>("m_cardLinePlayed2");

		public bool m_nyahLinePlayed => method_2<bool>("m_nyahLinePlayed");

		public int m_turnToPlayFoundLine => method_2<int>("m_turnToPlayFoundLine");

		public LOE10_Giantfin(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE10_Giantfin(IntPtr address)
			: this(address, "LOE10_Giantfin")
		{
		}

		public new void StartGameplaySoundtracks()
		{
			method_8("StartGameplaySoundtracks");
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
