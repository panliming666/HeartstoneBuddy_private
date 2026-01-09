using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX05_Heigan")]
	public class NAX05_Heigan : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX05_Heigan(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX05_Heigan(IntPtr address)
			: this(address, "NAX05_Heigan")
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
