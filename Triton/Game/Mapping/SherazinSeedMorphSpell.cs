using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SherazinSeedMorphSpell")]
	public class SherazinSeedMorphSpell : SuperSpell
	{
		public Card m_sherazinSeedCard => method_3<Card>("m_sherazinSeedCard");

		public Entity m_newSherazin => method_3<Entity>("m_newSherazin");

		public int m_newSherazinCreationTaskIndex => method_2<int>("m_newSherazinCreationTaskIndex");

		public Spell m_CustomSpawnSpell => method_3<Spell>("m_CustomSpawnSpell");

		public SherazinSeedMorphSpell(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SherazinSeedMorphSpell(IntPtr address)
			: this(address, "SherazinSeedMorphSpell")
		{
		}

		public new bool AddPowerTargets()
		{
			return method_11<bool>("AddPowerTargets", Array.Empty<object>());
		}

		public bool FindNewSherazin()
		{
			return method_11<bool>("FindNewSherazin", Array.Empty<object>());
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}

		public void OnSpellEvent(string eventName, object eventData, object userData)
		{
			method_8("OnSpellEvent", eventName, eventData, userData);
		}
	}
}
