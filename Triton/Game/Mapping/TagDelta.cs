using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TagDelta")]
	public class TagDelta : MonoClass
	{
		public int tag => method_2<int>("tag");

		public int oldValue => method_2<int>("oldValue");

		public int newValue => method_2<int>("newValue");

		public TagDelta(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TagDelta(IntPtr address)
			: this(address, "TagDelta")
		{
		}
	}
}
