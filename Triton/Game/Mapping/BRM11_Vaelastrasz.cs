using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM11_Vaelastrasz")]
	public class BRM11_Vaelastrasz : BRM_MissionEntity
	{
		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM11_Vaelastrasz(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM11_Vaelastrasz(IntPtr address)
			: this(address, "BRM11_Vaelastrasz")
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
