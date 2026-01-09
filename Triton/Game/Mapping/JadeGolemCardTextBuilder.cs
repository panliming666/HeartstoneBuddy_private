using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("JadeGolemCardTextBuilder")]
	public class JadeGolemCardTextBuilder : CardTextBuilder
	{
		public bool m_showJadeGolemStatsInPlay => method_2<bool>("m_showJadeGolemStatsInPlay");

		public JadeGolemCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public JadeGolemCardTextBuilder(IntPtr address)
			: this(address, "JadeGolemCardTextBuilder")
		{
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_12("BuildCardTextInHand", new Class276.Enum20[1] { Class276.Enum20.Class }, entity);
		}

		public string FormatJadeGolemText(string builtText, int jadeGolemValue)
		{
			return method_13("FormatJadeGolemText", builtText, jadeGolemValue);
		}

		public new string BuildCardTextInHand(EntityDef entityDef)
		{
			return method_12("BuildCardTextInHand", new Class276.Enum20[1] { Class276.Enum20.Class }, entityDef);
		}

		public new string BuildCardTextInHistory(Entity entity)
		{
			return method_13("BuildCardTextInHistory", entity);
		}

		public new CardTextHistoryData CreateCardTextHistoryData()
		{
			return method_14<CardTextHistoryData>("CreateCardTextHistoryData", Array.Empty<object>());
		}
	}
}
