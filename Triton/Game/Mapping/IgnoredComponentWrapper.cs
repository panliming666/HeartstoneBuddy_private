using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("IgnoredComponentWrapper")]
	public class IgnoredComponentWrapper : EngineComponentWrapper
	{
		public IgnoredComponentWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public IgnoredComponentWrapper(IntPtr address)
			: this(address, "IgnoredComponentWrapper")
		{
		}
	}
}
