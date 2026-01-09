using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("IAssetLoaderImpl")]
	public class IAssetLoaderImpl : MonoClass
	{
		public IAssetLoaderImpl(IntPtr address, string className)
			: base(address, className)
		{
		}

		public IAssetLoaderImpl(IntPtr address)
			: this(address, "IAssetLoaderImpl")
		{
		}
	}
}
