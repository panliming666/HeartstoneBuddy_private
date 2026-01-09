using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ZombeastEnchantmentCardTextBuilder")]
	public class ZombeastEnchantmentCardTextBuilder : CardTextBuilder
	{
		public ZombeastEnchantmentCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ZombeastEnchantmentCardTextBuilder(IntPtr address)
			: this(address, "ZombeastEnchantmentCardTextBuilder")
		{
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_13("BuildCardTextInHand", entity);
		}
	}
}
