using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DecorateCardTextHistoryData")]
	public class DecorateCardTextHistoryData : CardTextHistoryData
	{
		public int m_decorationProgress => method_2<int>("m_decorationProgress");

		public int m_cost => method_2<int>("m_cost");

		public DecorateCardTextHistoryData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DecorateCardTextHistoryData(IntPtr address)
			: this(address, "DecorateCardTextHistoryData")
		{
		}

		public new void SetHistoryData(Entity entity, HistoryInfo historyInfo)
		{
			method_8("SetHistoryData", entity, historyInfo);
		}
	}
}
