using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX02_Faerlina")]
	public class NAX02_Faerlina : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX02_Faerlina(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX02_Faerlina(IntPtr address)
			: this(address, "NAX02_Faerlina")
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
