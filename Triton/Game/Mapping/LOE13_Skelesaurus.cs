using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE13_Skelesaurus")]
	public class LOE13_Skelesaurus : LOE_MissionEntity
	{
		public LOE13_Skelesaurus(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE13_Skelesaurus(IntPtr address)
			: this(address, "LOE13_Skelesaurus")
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
