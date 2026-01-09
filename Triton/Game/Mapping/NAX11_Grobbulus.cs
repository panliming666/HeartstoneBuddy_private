using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX11_Grobbulus")]
	public class NAX11_Grobbulus : NAX_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX11_Grobbulus(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX11_Grobbulus(IntPtr address)
			: this(address, "NAX11_Grobbulus")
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
