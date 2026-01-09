using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM08_Drakkisath")]
	public class BRM08_Drakkisath : BRM_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM08_Drakkisath(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM08_Drakkisath(IntPtr address)
			: this(address, "BRM08_Drakkisath")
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
