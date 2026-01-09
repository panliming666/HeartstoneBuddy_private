using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB11_CoOpv3")]
	public class TB11_CoOpv3 : MissionEntity
	{
		public Card m_bossCard => method_3<Card>("m_bossCard");

		public TB11_CoOpv3(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB11_CoOpv3(IntPtr address)
			: this(address, "TB11_CoOpv3")
		{
		}

		public void SetUpBossCard()
		{
			method_8("SetUpBossCard");
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}

		public new bool ShouldPlayHeroBlowUpSpells(TAG_PLAYSTATE playState)
		{
			return method_11<bool>("ShouldPlayHeroBlowUpSpells", new object[1] { playState });
		}
	}
}
