using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KazakusPotionEffectCardTextBuilder")]
	public class KazakusPotionEffectCardTextBuilder : CardTextBuilder
	{
		public KazakusPotionEffectCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KazakusPotionEffectCardTextBuilder(IntPtr address)
			: this(address, "KazakusPotionEffectCardTextBuilder")
		{
		}

		public string GetCorrectSubstring(string text)
		{
			return method_13("GetCorrectSubstring", text);
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_12("BuildCardTextInHand", new Class276.Enum20[1] { Class276.Enum20.Class }, entity);
		}

		public new string BuildCardTextInHand(EntityDef entityDef)
		{
			return method_12("BuildCardTextInHand", new Class276.Enum20[1] { Class276.Enum20.Class }, entityDef);
		}

		public new string BuildCardTextInHistory(Entity entity)
		{
			return method_13("BuildCardTextInHistory", entity);
		}
	}
}
