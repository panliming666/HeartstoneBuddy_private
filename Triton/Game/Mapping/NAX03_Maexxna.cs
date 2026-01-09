using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX03_Maexxna")]
	public class NAX03_Maexxna : NAX_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_seaGiantLinePlayed => method_2<bool>("m_seaGiantLinePlayed");

		public NAX03_Maexxna(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX03_Maexxna(IntPtr address)
			: this(address, "NAX03_Maexxna")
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
