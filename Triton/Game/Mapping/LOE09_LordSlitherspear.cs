using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LOE09_LordSlitherspear")]
	public class LOE09_LordSlitherspear : LOE_MissionEntity
	{
		public bool m_finley_death_line => method_2<bool>("m_finley_death_line");

		public bool m_finley_saved => method_2<bool>("m_finley_saved");

		public Card m_cauldronCard => method_3<Card>("m_cauldronCard");

		public LOE09_LordSlitherspear(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LOE09_LordSlitherspear(IntPtr address)
			: this(address, "LOE09_LordSlitherspear")
		{
		}

		public new void StartGameplaySoundtracks()
		{
			method_8("StartGameplaySoundtracks");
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
