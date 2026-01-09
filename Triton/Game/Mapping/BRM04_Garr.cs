using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM04_Garr")]
	public class BRM04_Garr : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM04_Garr(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM04_Garr(IntPtr address)
			: this(address, "BRM04_Garr")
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
