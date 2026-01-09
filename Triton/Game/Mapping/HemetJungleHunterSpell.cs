using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HemetJungleHunterSpell")]
	public class HemetJungleHunterSpell : Spell
	{
		public int m_cardsDestroyed => method_2<int>("m_cardsDestroyed");

		public HemetJungleHunterSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HemetJungleHunterSpell(IntPtr address)
			: this(address, "HemetJungleHunterSpell")
		{
		}

		public new bool AddPowerTargets()
		{
			return method_11<bool>("AddPowerTargets", Array.Empty<object>());
		}

		public new void OnAttachPowerTaskList()
		{
			method_8("OnAttachPowerTaskList");
		}
	}
}
