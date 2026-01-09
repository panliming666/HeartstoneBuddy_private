using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX07_Razuvious")]
	public class NAX07_Razuvious : NAX_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX07_Razuvious(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX07_Razuvious(IntPtr address)
			: this(address, "NAX07_Razuvious")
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
