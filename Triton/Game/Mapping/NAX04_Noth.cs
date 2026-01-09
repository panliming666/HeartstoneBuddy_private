using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX04_Noth")]
	public class NAX04_Noth : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX04_Noth(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX04_Noth(IntPtr address)
			: this(address, "NAX04_Noth")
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
