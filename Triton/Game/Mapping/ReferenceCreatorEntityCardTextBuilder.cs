using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ReferenceCreatorEntityCardTextBuilder")]
	public class ReferenceCreatorEntityCardTextBuilder : CardTextBuilder
	{
		public ReferenceCreatorEntityCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ReferenceCreatorEntityCardTextBuilder(IntPtr address)
			: this(address, "ReferenceCreatorEntityCardTextBuilder")
		{
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_13("BuildCardTextInHand", entity);
		}
	}
}
