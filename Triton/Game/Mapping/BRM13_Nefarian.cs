using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM13_Nefarian")]
	public class BRM13_Nefarian : BRM_MissionEntity
	{
		public bool m_heroPowerLinePlayed => method_2<bool>("m_heroPowerLinePlayed");

		public int m_ragLine => method_2<int>("m_ragLine");

		public Vector3 ragLinePosition => method_2<Vector3>("ragLinePosition");

		public BRM13_Nefarian(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM13_Nefarian(IntPtr address)
			: this(address, "BRM13_Nefarian")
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
