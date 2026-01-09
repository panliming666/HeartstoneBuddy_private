using System;
using ns27;
using Triton.Game.Mono;
using log4net;

namespace Assets
{
	public static class QuestPool
	{
		public enum RewardTrackType
		{
			// Token: 0x04011ECE RID: 73422
			NONE,
			// Token: 0x04011ECF RID: 73423
			GLOBAL,
			// Token: 0x04011ED0 RID: 73424
			BATTLEGROUNDS
		}
	}
}

namespace Triton.Game.Mapping
{
	public static class QuestPool
	{
		public enum QuestPoolType
		{
			NONE,
			DAILY,
			WEEKLY
		}
	}

	[Attribute38("QuestManager")]
	public class QuestManager : MonoClass
	{
		public QuestManager(IntPtr address, string className)
			: base(address, className)
		{
		}

		public QuestManager(IntPtr address)
			: this(address, "QuestManager")
		{
		}

		public static QuestManager Get()
		{
			return MonoClass.smethod_15<QuestManager>(TritonHs.MainAssemblyPath,
				"Hearthstone.Progression", "QuestManager", "Get", Array.Empty<object>());
		}

		public bool HasReward()
		{
			return method_11<bool>("HasReward", Array.Empty<object>());
		}

		public QuestListDataModel CreateActiveQuestsDataModel(
			QuestPool.QuestPoolType questPoolType, 
			Assets.QuestPool.RewardTrackType rewardTrackType,
			bool appendTimeUntilNextQuest)
		{
			return method_15<QuestListDataModel>("CreateActiveQuestsDataModel",
			 new Class276.Enum20[3]
			{
				Class276.Enum20.ValueType,
				Class276.Enum20.ValueType,
				Class276.Enum20.Boolean,
			}, new object[3] { questPoolType, rewardTrackType, appendTimeUntilNextQuest });
		}

		public bool RerollQuest(int questId)
		{
			return method_11<bool>("RerollQuest",new object[1] { questId });
		}
	}
}
