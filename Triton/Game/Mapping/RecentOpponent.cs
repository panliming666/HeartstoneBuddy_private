using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("RecentOpponent")]
	public class RecentOpponent : MonoClass
	{
		public PegUIElement button => method_3<PegUIElement>("button");

		public UberText nameText => method_3<UberText>("nameText");

		public RecentOpponent(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RecentOpponent(IntPtr address)
			: this(address, "RecentOpponent")
		{
		}
	}
}
