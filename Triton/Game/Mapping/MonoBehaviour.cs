using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MonoBehaviour")]
	public class MonoBehaviour : Behaviour
	{
		public MonoBehaviour(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MonoBehaviour(IntPtr address)
			: base(address, "MonoBehaviour")
		{
		}
	}
}
