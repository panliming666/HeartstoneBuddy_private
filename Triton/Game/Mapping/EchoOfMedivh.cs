using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("EchoOfMedivh")]
	public class EchoOfMedivh : SpawnToHandSpell
	{
		public EchoOfMedivh(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EchoOfMedivh(IntPtr address)
			: this(address, "EchoOfMedivh")
		{
		}

		public new void OnAction(SpellStateType prevStateType)
		{
			method_8("OnAction", prevStateType);
		}
	}
}
