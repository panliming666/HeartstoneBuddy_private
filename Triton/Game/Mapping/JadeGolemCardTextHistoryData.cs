using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("JadeGolemCardTextHistoryData")]
	public class JadeGolemCardTextHistoryData : CardTextHistoryData
	{
		public int m_jadeGolem => method_2<int>("m_jadeGolem");

		public bool m_wasInPlay => method_2<bool>("m_wasInPlay");

		public JadeGolemCardTextHistoryData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public JadeGolemCardTextHistoryData(IntPtr address)
			: this(address, "JadeGolemCardTextHistoryData")
		{
		}

		public new void SetHistoryData(Entity entity, HistoryInfo historyInfo)
		{
			method_8("SetHistoryData", entity, historyInfo);
		}
	}
}
