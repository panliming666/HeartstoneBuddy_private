using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ICC_10_Deathwhisper")]
	public class ICC_10_Deathwhisper : ICC_MissionEntity
	{
		public List<string> m_deathwhisperHeroPowerLines => method_3<Class272>("m_deathwhisperHeroPowerLines")?.method_25();

		public ICC_10_Deathwhisper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ICC_10_Deathwhisper(IntPtr address)
			: this(address, "ICC_10_Deathwhisper")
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

		public Actor GetValithria()
		{
			return method_14<Actor>("GetValithria", Array.Empty<object>());
		}
	}
}
