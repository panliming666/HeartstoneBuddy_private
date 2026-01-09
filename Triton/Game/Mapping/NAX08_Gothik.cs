using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX08_Gothik")]
	public class NAX08_Gothik : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_unrelentingMinionLinePlayed => method_2<bool>("m_unrelentingMinionLinePlayed");

		public bool m_deadReturnLinePlayed => method_2<bool>("m_deadReturnLinePlayed");

		public NAX08_Gothik(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX08_Gothik(IntPtr address)
			: this(address, "NAX08_Gothik")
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
