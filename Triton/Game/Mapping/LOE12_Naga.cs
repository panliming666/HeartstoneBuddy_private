using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE12_Naga")]
	public class LOE12_Naga : LOE_MissionEntity
	{
		public bool m_pearlLinePlayed => method_2<bool>("m_pearlLinePlayed");

		public LOE12_Naga(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE12_Naga(IntPtr address)
			: this(address, "LOE12_Naga")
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
