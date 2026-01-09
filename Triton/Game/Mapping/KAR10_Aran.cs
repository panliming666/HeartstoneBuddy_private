using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR10_Aran")]
	public class KAR10_Aran : KAR_MissionEntity
	{
		public KAR10_Aran(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR10_Aran(IntPtr address)
			: this(address, "KAR10_Aran")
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
