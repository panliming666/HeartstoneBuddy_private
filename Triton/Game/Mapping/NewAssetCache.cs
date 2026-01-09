using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("NewAssetCache")]
	public class NewAssetCache : MonoClass
	{
		public NewAssetCache(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NewAssetCache(IntPtr address)
			: this(address, "NewAssetCache")
		{
		}
	}
}
