using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AdventureBossDefVariableIntroLines")]
	public class AdventureBossDefVariableIntroLines : AdventureBossDef
	{
		public string m_IntroLineAchievementProgress => method_4("m_IntroLineAchievementProgress");

		public string m_IntroLineAchievementComplete => method_4("m_IntroLineAchievementComplete");

		public AchievementDbId m_IntroLineReferenceAchievement => method_2<AchievementDbId>("m_IntroLineReferenceAchievement");

		public AdventureBossDefVariableIntroLines(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AdventureBossDefVariableIntroLines(IntPtr address)
			: this(address, "AdventureBossDefVariableIntroLines")
		{
		}

		public new string GetIntroLine()
		{
			return method_13("GetIntroLine");
		}
	}
}
