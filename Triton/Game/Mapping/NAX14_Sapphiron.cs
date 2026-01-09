using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX14_Sapphiron")]
	public class NAX14_Sapphiron : NAX_MissionEntity
	{
		public bool m_cardKtLinePlayed => method_2<bool>("m_cardKtLinePlayed");

		public int m_numTimesFrostBreathMisses => method_2<int>("m_numTimesFrostBreathMisses");

		public NAX14_Sapphiron(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX14_Sapphiron(IntPtr address)
			: this(address, "NAX14_Sapphiron")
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
