using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR01_Pantry")]
	public class KAR01_Pantry : KAR_MissionEntity
	{
		public KAR01_Pantry(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR01_Pantry(IntPtr address)
			: this(address, "KAR01_Pantry")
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
