using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX01_AnubRekhan")]
	public class NAX01_AnubRekhan : NAX_MissionEntity
	{
		public bool m_locustSwarmLinePlayed => method_2<bool>("m_locustSwarmLinePlayed");

		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX01_AnubRekhan(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX01_AnubRekhan(IntPtr address)
			: this(address, "NAX01_AnubRekhan")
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
