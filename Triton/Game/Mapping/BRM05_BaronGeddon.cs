using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM05_BaronGeddon")]
	public class BRM05_BaronGeddon : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM05_BaronGeddon(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM05_BaronGeddon(IntPtr address)
			: this(address, "BRM05_BaronGeddon")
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
