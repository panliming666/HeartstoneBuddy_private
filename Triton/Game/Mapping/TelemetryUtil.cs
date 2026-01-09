using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("TelemetryUtil")]
	public class TelemetryUtil : MonoClass
	{
		public static string GameConnectIdentifier => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "TelemetryUtil", "GameConnectIdentifier");

		public static string AuroraConnectIdentifier => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "TelemetryUtil", "AuroraConnectIdentifier");

		public static string s_programVersion => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "TelemetryUtil", "s_programVersion");

		public TelemetryUtil(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TelemetryUtil(IntPtr address)
			: this(address, "TelemetryUtil")
		{
		}

		public static string GetClientVersion()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "TelemetryUtil", "GetClientVersion");
		}
	}
}
