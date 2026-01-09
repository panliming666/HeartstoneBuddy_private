using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BRM06_Majordomo")]
	public class BRM06_Majordomo : BRM_MissionEntity
	{
		public BRM06_Majordomo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BRM06_Majordomo(IntPtr address)
			: this(address, "BRM06_Majordomo")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}

		public new void PlayEmoteResponse(EmoteType emoteType, CardSoundSpell emoteSpell)
		{
			method_8("PlayEmoteResponse", emoteType, emoteSpell);
		}
	}
}
