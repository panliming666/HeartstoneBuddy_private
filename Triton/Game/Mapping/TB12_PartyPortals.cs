using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB12_PartyPortals")]
	public class TB12_PartyPortals : MissionEntity
	{
		public Card m_bossCard => method_3<Card>("m_bossCard");

		public Card m_mediva => method_3<Card>("m_mediva");

		public int times_emoted => method_2<int>("times_emoted");

		public List<bool> last_time_emoted => method_3<Class250<bool>>("last_time_emoted")?.method_25();

		public TB12_PartyPortals(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB12_PartyPortals(IntPtr address)
			: this(address, "TB12_PartyPortals")
		{
		}

		public void GetMediva()
		{
			method_8("GetMediva");
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
