using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR02_Mirror")]
	public class KAR02_Mirror : KAR_MissionEntity
	{
		public KAR02_Mirror(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR02_Mirror(IntPtr address)
			: this(address, "KAR02_Mirror")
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
