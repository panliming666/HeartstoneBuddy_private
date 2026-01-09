using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ICC_09_Saurfang")]
	public class ICC_09_Saurfang : ICC_MissionEntity
	{
		public List<string> m_BloodBeastPlayedLines => method_3<Class272>("m_BloodBeastPlayedLines")?.method_25();

		public List<string> m_BossAttackLines => method_3<Class272>("m_BossAttackLines")?.method_25();

		public ICC_09_Saurfang(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ICC_09_Saurfang(IntPtr address)
			: this(address, "ICC_09_Saurfang")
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
