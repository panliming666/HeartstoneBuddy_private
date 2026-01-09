using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("AssetFamilyPathInfo")]
	public class AssetFamilyPathInfo : MonoClass
	{
		public string format => method_4("format");

		public string sourceDir => method_4("sourceDir");

		public List<string> exts => method_3<Class249>("exts")?.method_25();

		public AssetFamilyPathInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AssetFamilyPathInfo(IntPtr address)
			: this(address, "AssetFamilyPathInfo")
		{
		}
	}
}
