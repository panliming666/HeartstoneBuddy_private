using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("LightFileInfo")]
	public class LightFileInfo : MonoClass
	{
		public string FullName => method_4("FullName");

		public string Name => method_4("Name");

		public string DirectoryName => method_4("DirectoryName");

		public string Path => method_13("get_Path");

		public LightFileInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LightFileInfo(IntPtr address)
			: this(address, "LightFileInfo")
		{
		}
	}
}
