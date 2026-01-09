using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR04_Julianne")]
	public class KAR04_Julianne : KAR_MissionEntity
	{
		public KAR04_Julianne(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR04_Julianne(IntPtr address)
			: this(address, "KAR04_Julianne")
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

		public Actor GetRomulo()
		{
			return method_14<Actor>("GetRomulo", Array.Empty<object>());
		}
	}
}
