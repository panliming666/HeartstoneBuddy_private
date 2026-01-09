using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("NydusLink")]
	public class NydusLink : MonoClass
	{
		public static string DevHost => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "NydusLink", "DevHost");

		public static string ProdHost => MonoClass.smethod_8(TritonHs.MainAssemblyPath, "", "NydusLink", "ProdHost");

		public NydusLink(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NydusLink(IntPtr address)
			: this(address, "NydusLink")
		{
		}

		public static string GetSetRotationInfoLink()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetSetRotationInfoLink");
		}

		public static string GetBreakingNewsLink()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetBreakingNewsLink");
		}

		public static string GetAccountCreationLink()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetAccountCreationLink");
		}

		public static string GetAccountLandingLink()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetAccountLandingLink");
		}

		public static string GetFSGLink()
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetFSGLink");
		}

		public static string GetAccountHealUpLink(TemporaryAccountManager.HealUpReason reason)
		{
			return MonoClass.smethod_13(TritonHs.MainAssemblyPath, "", "NydusLink", "GetAccountHealUpLink", new Class276.Enum20[1] { Class276.Enum20.ValueType }, reason);
		}

		public static string GetAccountHealUpLink(TemporaryAccountManager.HealUpReason reason, int wins)
		{
			return MonoClass.smethod_13(TritonHs.MainAssemblyPath, "", "NydusLink", "GetAccountHealUpLink", new Class276.Enum20[2]
			{
				Class276.Enum20.ValueType,
				Class276.Enum20.I4
			}, reason, wins);
		}

		public static string GetLink(string linkType, bool isMobile)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetLink", linkType, isMobile);
		}

		public static string GetSupportLink(string linkType, bool isMobile)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetSupportLink", linkType, isMobile);
		}

		public static string GetAccountLink(string linkType, bool isMobile)
		{
			return MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "NydusLink", "GetAccountLink", linkType, isMobile);
		}
	}
}
