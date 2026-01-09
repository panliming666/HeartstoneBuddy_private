using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HeroCheatResource")]
	public class HeroCheatResource : CheatResource
	{
		public new string ClassName => method_4("ClassName");

		public string Gametype => method_4("Gametype");

		public HeroCheatResource(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HeroCheatResource(IntPtr address)
			: this(address, "HeroCheatResource")
		{
		}
	}
}
