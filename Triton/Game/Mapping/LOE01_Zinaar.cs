using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE01_Zinaar")]
	public class LOE01_Zinaar : LOE_MissionEntity
	{
		public bool m_wishMoreWishesLinePlayed => method_2<bool>("m_wishMoreWishesLinePlayed");

		public LOE01_Zinaar(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE01_Zinaar(IntPtr address)
			: this(address, "LOE01_Zinaar")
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
