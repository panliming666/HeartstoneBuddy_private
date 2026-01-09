using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("CheatResourceParser")]
	public class CheatResourceParser : MonoClass
	{
		public static string MISSING_VALID_RESOURCE_ERROR_MSG => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "CheatResourceParser", "MISSING_VALID_RESOURCE_ERROR_MSG");

		public static string MISSING_VALID_ATTRIBUTE_ERROR_MSG => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "CheatResourceParser", "MISSING_VALID_ATTRIBUTE_ERROR_MSG");

		public CheatResourceParser(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CheatResourceParser(IntPtr address)
			: this(address, "CheatResourceParser")
		{
		}
	}
}
