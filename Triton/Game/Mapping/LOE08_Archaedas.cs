using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE08_Archaedas")]
	public class LOE08_Archaedas : LOE_MissionEntity
	{
		public LOE08_Archaedas(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE08_Archaedas(IntPtr address)
			: this(address, "LOE08_Archaedas")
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
