using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX06_Loatheb")]
	public class NAX06_Loatheb : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX06_Loatheb(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX06_Loatheb(IntPtr address)
			: this(address, "NAX06_Loatheb")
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
