using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ICC_06_Marrowgar")]
	public class ICC_06_Marrowgar : ICC_MissionEntity
	{
		public List<string> m_BoneSpikeLines => method_3<Class272>("m_BoneSpikeLines")?.method_25();

		public List<string> m_BoneStormLines => method_3<Class272>("m_BoneStormLines")?.method_25();

		public ICC_06_Marrowgar(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ICC_06_Marrowgar(IntPtr address)
			: this(address, "ICC_06_Marrowgar")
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
