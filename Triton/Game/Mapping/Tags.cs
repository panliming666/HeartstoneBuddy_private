using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("Tags")]
	public class Tags : MonoClass
	{
		public Tags(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Tags(IntPtr address)
			: this(address, "Tags")
		{
		}

		public static string DebugTag(int tag, int val)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "Tags", "DebugTag", tag, val);
		}
	}
}
