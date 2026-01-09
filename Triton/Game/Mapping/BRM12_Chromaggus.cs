using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM12_Chromaggus")]
	public class BRM12_Chromaggus : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public bool m_cardLinePlayed => method_2<bool>("m_cardLinePlayed");

		public BRM12_Chromaggus(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM12_Chromaggus(IntPtr address)
			: this(address, "BRM12_Chromaggus")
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
