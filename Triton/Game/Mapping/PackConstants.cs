using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("PackConstants")]
	public class PackConstants : MonoClass
	{
		public static int CARDS_PER_PACK => MonoClass.smethod_6<int>(TritonHs.MainAssemblyPath, "", "PackConstants", "CARDS_PER_PACK");

		public PackConstants(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PackConstants(IntPtr address)
			: this(address, "PackConstants")
		{
		}
	}
}
