using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("AttackInfo")]
	public class AttackInfo : MonoClass
	{
		public Entity m_attacker => method_3<Entity>("m_attacker");

		public Entity m_defender => method_3<Entity>("m_defender");

		public Entity m_proposedAttacker => method_3<Entity>("m_proposedAttacker");

		public Entity m_proposedDefender => method_3<Entity>("m_proposedDefender");

		public AttackInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AttackInfo(IntPtr address)
			: this(address, "AttackInfo")
		{
		}
	}
}
