using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HiddenChoiceCardTextBuilder")]
	public class HiddenChoiceCardTextBuilder : CardTextBuilder
	{
		public HiddenChoiceCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HiddenChoiceCardTextBuilder(IntPtr address)
			: this(address, "HiddenChoiceCardTextBuilder")
		{
		}

		public string GetCorrectSubstring(string text, int hiddenChoiceValue)
		{
			return method_13("GetCorrectSubstring", text, hiddenChoiceValue);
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
