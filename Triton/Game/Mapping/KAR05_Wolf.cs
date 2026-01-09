using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR05_Wolf")]
	public class KAR05_Wolf : KAR_MissionEntity
	{
		public KAR05_Wolf(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR05_Wolf(IntPtr address)
			: this(address, "KAR05_Wolf")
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

		public Actor GetDireWolf()
		{
			return method_14<Actor>("GetDireWolf", Array.Empty<object>());
		}
	}
}
