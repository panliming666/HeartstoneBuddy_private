using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CustomEditTypeUtils")]
	public class CustomEditTypeUtils : MonoClass
	{
		public CustomEditTypeUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CustomEditTypeUtils(IntPtr address)
			: this(address, "CustomEditTypeUtils")
		{
		}

		public static string GetExtension(EditType type)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "CustomEditTypeUtils", "GetExtension", type);
		}
	}
}
