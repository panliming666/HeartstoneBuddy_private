using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM15_Maloriak")]
	public class BRM15_Maloriak : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM15_Maloriak(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM15_Maloriak(IntPtr address)
			: this(address, "BRM15_Maloriak")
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
