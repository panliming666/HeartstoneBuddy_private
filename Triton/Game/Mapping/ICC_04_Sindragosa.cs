using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ICC_04_Sindragosa")]
	public class ICC_04_Sindragosa : ICC_MissionEntity
	{
		public ICC_04_Sindragosa(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ICC_04_Sindragosa(IntPtr address)
			: this(address, "ICC_04_Sindragosa")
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
