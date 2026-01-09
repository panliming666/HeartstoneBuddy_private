using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KelThuzad_StealTurn")]
	public class KelThuzad_StealTurn : Spell
	{
		public GameObject m_Lightning => method_3<GameObject>("m_Lightning");

		public KelThuzad_StealTurn(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KelThuzad_StealTurn(IntPtr address)
			: this(address, "KelThuzad_StealTurn")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}
	}
}
