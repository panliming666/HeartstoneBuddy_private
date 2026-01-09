using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KAR06_Crone")]
	public class KAR06_Crone : KAR_MissionEntity
	{
		public KAR06_Crone(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KAR06_Crone(IntPtr address)
			: this(address, "KAR06_Crone")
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

		public Actor GetDorothee()
		{
			return method_14<Actor>("GetDorothee", Array.Empty<object>());
		}
	}
}
