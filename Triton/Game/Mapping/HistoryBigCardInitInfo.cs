using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HistoryBigCardInitInfo")]
	public class HistoryBigCardInitInfo : HistoryItemInitInfo
	{
		public HistoryInfoType m_historyInfoType => method_2<HistoryInfoType>("m_historyInfoType");

		public bool m_countered => method_2<bool>("m_countered");

		public bool m_waitForSecretSpell => method_2<bool>("m_waitForSecretSpell");

		public bool m_fromMetaData => method_2<bool>("m_fromMetaData");

		public Entity m_postTransformedEntity => method_3<Entity>("m_postTransformedEntity");

		public int m_displayTimeMS => method_2<int>("m_displayTimeMS");

		public HistoryBigCardInitInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HistoryBigCardInitInfo(IntPtr address)
			: this(address, "HistoryBigCardInitInfo")
		{
		}
	}
}
