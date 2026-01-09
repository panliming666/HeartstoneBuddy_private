using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR09_Illhoof")]
	public class KAR09_Illhoof : KAR_MissionEntity
	{
		public KAR09_Illhoof(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR09_Illhoof(IntPtr address)
			: this(address, "KAR09_Illhoof")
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
