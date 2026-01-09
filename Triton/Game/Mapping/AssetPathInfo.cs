using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("AssetPathInfo")]
	public class AssetPathInfo : MonoClass
	{
		public AssetPathInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AssetPathInfo(IntPtr address)
			: this(address, "AssetPathInfo")
		{
		}
	}
}
