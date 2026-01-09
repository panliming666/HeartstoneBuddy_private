using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR11_Netherspite")]
	public class KAR11_Netherspite : KAR_MissionEntity
	{
		public KAR11_Netherspite(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR11_Netherspite(IntPtr address)
			: this(address, "KAR11_Netherspite")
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
