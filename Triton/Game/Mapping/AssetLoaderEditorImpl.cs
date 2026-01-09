using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AssetLoaderEditorImpl")]
	public class AssetLoaderEditorImpl : IAssetLoaderImpl
	{
		public AssetLoaderEditorImpl(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AssetLoaderEditorImpl(IntPtr address)
			: this(address, "AssetLoaderEditorImpl")
		{
		}
	}
}
