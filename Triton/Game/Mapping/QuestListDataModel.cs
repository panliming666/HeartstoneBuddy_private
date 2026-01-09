using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("Hearthstone.DataModels.QuestListDataModel")]
	public class QuestListDataModel : MonoClass
	{
		public List<QuestDataModel> Quests => method_14<Class271<QuestDataModel>>(
			"get_Quests", Array.Empty<object>())?.method_25();

		public QuestListDataModel(IntPtr address, string className)
			: base(address, className)
		{
		}

		public QuestListDataModel(IntPtr address)
			: this(address, "QuestListDataModel")
		{
		}
	}
}
