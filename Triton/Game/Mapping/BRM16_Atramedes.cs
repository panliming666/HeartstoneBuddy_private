using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM16_Atramedes")]
	public class BRM16_Atramedes : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public int m_gongLinePlayed => method_2<int>("m_gongLinePlayed");

		public int m_weaponLinePlayed => method_2<int>("m_weaponLinePlayed");

		public BRM16_Atramedes(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM16_Atramedes(IntPtr address)
			: this(address, "BRM16_Atramedes")
		{
		}

		public new string GetAlternatePlayerName()
		{
			return method_13("GetAlternatePlayerName");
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
