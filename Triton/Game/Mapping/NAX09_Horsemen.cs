using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX09_Horsemen")]
	public class NAX09_Horsemen : NAX_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_introSequenceComplete => method_2<bool>("m_introSequenceComplete");

		public NAX09_Horsemen(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX09_Horsemen(IntPtr address)
			: this(address, "NAX09_Horsemen")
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
