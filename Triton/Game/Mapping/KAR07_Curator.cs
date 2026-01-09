using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR07_Curator")]
	public class KAR07_Curator : KAR_MissionEntity
	{
		public KAR07_Curator(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR07_Curator(IntPtr address)
			: this(address, "KAR07_Curator")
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
