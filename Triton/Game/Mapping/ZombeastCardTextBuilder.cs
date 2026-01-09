using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ZombeastCardTextBuilder")]
	public class ZombeastCardTextBuilder : ModularEntityCardTextBuilder
	{
		public ZombeastCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ZombeastCardTextBuilder(IntPtr address)
			: this(address, "ZombeastCardTextBuilder")
		{
		}

		public new string GetRawCardTextInHandForCardBeingBuilt(Entity ent)
		{
			return method_13("GetRawCardTextInHandForCardBeingBuilt", ent);
		}
	}
}
