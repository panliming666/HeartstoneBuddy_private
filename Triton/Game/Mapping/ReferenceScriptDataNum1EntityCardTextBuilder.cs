using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ReferenceScriptDataNum1EntityCardTextBuilder")]
	public class ReferenceScriptDataNum1EntityCardTextBuilder : CardTextBuilder
	{
		public ReferenceScriptDataNum1EntityCardTextBuilder(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ReferenceScriptDataNum1EntityCardTextBuilder(IntPtr address)
			: this(address, "ReferenceScriptDataNum1EntityCardTextBuilder")
		{
		}

		public new string BuildCardTextInHand(Entity entity)
		{
			return method_13("BuildCardTextInHand", entity);
		}
	}
}
