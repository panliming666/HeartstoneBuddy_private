using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("StandardGameEntity")]
	public class StandardGameEntity : GameEntity
	{
		public StandardGameEntity(IntPtr address, string className)
			: base(address, className)
		{
		}

		public StandardGameEntity(IntPtr address)
			: this(address, "StandardGameEntity")
		{
		}

		public new void OnTagChanged(TagDelta change)
		{
			method_8("OnTagChanged", change);
		}
	}
}
