using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("JadeGolemTriggerCardTextBuilder")]
	public class JadeGolemTriggerCardTextBuilder : JadeGolemCardTextBuilder
	{
		public JadeGolemTriggerCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public JadeGolemTriggerCardTextBuilder(IntPtr address)
			: this(address, "JadeGolemTriggerCardTextBuilder")
		{
		}
	}
}
