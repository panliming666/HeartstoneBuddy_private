using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CustomChoiceSpell")]
	public class CustomChoiceSpell : Spell
	{
		public ChoiceCardMgr.ChoiceState m_choiceState => method_3<ChoiceCardMgr.ChoiceState>("m_choiceState");

		public CustomChoiceSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CustomChoiceSpell(IntPtr address)
			: this(address, "CustomChoiceSpell")
		{
		}

		public void SetChoiceState(ChoiceCardMgr.ChoiceState choiceState)
		{
			method_8("SetChoiceState", choiceState);
		}
	}
}
