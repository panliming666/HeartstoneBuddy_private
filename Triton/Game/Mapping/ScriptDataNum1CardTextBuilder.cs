using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ScriptDataNum1CardTextBuilder")]
	public class ScriptDataNum1CardTextBuilder : CardTextBuilder
	{
		public ScriptDataNum1CardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ScriptDataNum1CardTextBuilder(IntPtr address)
			: this(address, "ScriptDataNum1CardTextBuilder")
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

		public new void OnTagChange(Card card, TagDelta tagChange)
		{
			method_8("OnTagChange", card, tagChange);
		}
	}
}
