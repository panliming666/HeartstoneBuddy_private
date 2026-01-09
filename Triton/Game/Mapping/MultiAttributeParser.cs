using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("MultiAttributeParser")]
	public class MultiAttributeParser : MonoClass
	{
		public static string TOO_FEW_ARGUMENTS_ERROR_MSG => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "MultiAttributeParser", "TOO_FEW_ARGUMENTS_ERROR_MSG");

		public static string NO_VALID_VALUE_GIVEN_ERROR_MSG => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "MultiAttributeParser", "NO_VALID_VALUE_GIVEN_ERROR_MSG");

		public Dictionary<string, string> rawDict => method_3<Class258>("rawDict")?.method_25();

		public MultiAttributeParser(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MultiAttributeParser(IntPtr address)
			: this(address, "MultiAttributeParser")
		{
		}
	}
}
