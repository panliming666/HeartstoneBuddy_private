using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ClipboardUtils")]
	public class ClipboardUtils : MonoClass
	{
		public static string PastedStringFromClipboard => MonoClass.smethod_12(TritonHs.MainAssemblyPath, "", "ClipboardUtils", "get_PastedStringFromClipboard");

		public ClipboardUtils(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClipboardUtils(IntPtr address)
			: this(address, "ClipboardUtils")
		{
		}

		public static void CopyToClipboard(string copyText)
		{
			MonoClass.smethod_18(TritonHs.MainAssemblyPath, "", "ClipboardUtils", "CopyToClipboard", copyText);
		}
	}
}
