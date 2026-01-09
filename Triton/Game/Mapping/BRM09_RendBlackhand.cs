using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM09_RendBlackhand")]
	public class BRM09_RendBlackhand : BRM_MissionEntity
	{
		public bool m_heroPower1LinePlayed => method_2<bool>("m_heroPower1LinePlayed");

		public bool m_heroPower2LinePlayed => method_2<bool>("m_heroPower2LinePlayed");

		public bool m_heroPower3LinePlayed => method_2<bool>("m_heroPower3LinePlayed");

		public bool m_heroPower4LinePlayed => method_2<bool>("m_heroPower4LinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM09_RendBlackhand(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM09_RendBlackhand(IntPtr address)
			: this(address, "BRM09_RendBlackhand")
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
