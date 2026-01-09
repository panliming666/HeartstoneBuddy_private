using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialCheatResource")]
	public class TutorialCheatResource : CheatResource
	{
		public TutorialCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialCheatResource(IntPtr address)
			: this(address, "TutorialCheatResource")
		{
		}
	}
}
