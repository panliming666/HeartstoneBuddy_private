using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM03_Thaurissan")]
	public class BRM03_Thaurissan : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public bool m_moiraDead => method_2<bool>("m_moiraDead");

		public BRM03_Thaurissan(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM03_Thaurissan(IntPtr address)
			: this(address, "BRM03_Thaurissan")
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
