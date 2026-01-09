using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR03_Chess")]
	public class KAR03_Chess : KAR_MissionEntity
	{
		public KAR03_Chess(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR03_Chess(IntPtr address)
			: this(address, "KAR03_Chess")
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
