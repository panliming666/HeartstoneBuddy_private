using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ICC_07_Putricide")]
	public class ICC_07_Putricide : ICC_MissionEntity
	{
		public List<string> m_BossEquipWeaponLines => method_3<Class272>("m_BossEquipWeaponLines")?.method_25();

		public ICC_07_Putricide(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ICC_07_Putricide(IntPtr address)
			: this(address, "ICC_07_Putricide")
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
