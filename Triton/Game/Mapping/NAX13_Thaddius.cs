using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX13_Thaddius")]
	public class NAX13_Thaddius : NAX_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX13_Thaddius(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX13_Thaddius(IntPtr address)
			: this(address, "NAX13_Thaddius")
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
