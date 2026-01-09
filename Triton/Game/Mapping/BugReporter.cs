using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BugReporter")]
	public class BugReporter : MonoClass
	{
		public BugReporter(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BugReporter(IntPtr address)
			: this(address, "BugReporter")
		{
		}

		public static void Init()
		{
			MonoClass.smethod_17(TritonHs.MainAssemblyPath, "", "BugReporter", "Init");
		}

		public static void OnGUI()
		{
			MonoClass.smethod_17(TritonHs.MainAssemblyPath, "", "BugReporter", "OnGUI");
		}
	}
}
