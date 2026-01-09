using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DecorateCardTextBuilder")]
	public class DecorateCardTextBuilder : CardTextBuilder
	{
		public DecorateCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DecorateCardTextBuilder(IntPtr address)
			: this(address, "DecorateCardTextBuilder")
		{
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_13("BuildCardTextInHand", entity);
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
