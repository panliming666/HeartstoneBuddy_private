using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("NAX10_Patchwerk")]
	public class NAX10_Patchwerk : NAX_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public NAX10_Patchwerk(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NAX10_Patchwerk(IntPtr address)
			: this(address, "NAX10_Patchwerk")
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
