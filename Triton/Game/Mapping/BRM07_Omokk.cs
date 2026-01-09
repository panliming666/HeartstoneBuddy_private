using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM07_Omokk")]
	public class BRM07_Omokk : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM07_Omokk(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM07_Omokk(IntPtr address)
			: this(address, "BRM07_Omokk")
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
