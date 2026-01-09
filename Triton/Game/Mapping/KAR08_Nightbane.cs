using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR08_Nightbane")]
	public class KAR08_Nightbane : KAR_MissionEntity
	{
		public KAR08_Nightbane(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR08_Nightbane(IntPtr address)
			: this(address, "KAR08_Nightbane")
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
