using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CollectionManagerScene")]
	public class CollectionManagerScene : PegasusScene
	{
		public bool m_unloading => method_2<bool>("m_unloading");

		public CollectionManagerScene(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CollectionManagerScene(IntPtr address)
			: this(address, "CollectionManagerScene")
		{
		}

		public new void Awake()
		{
			method_8("Awake");
		}

		public void Update()
		{
			method_8("Update");
		}

		public new bool IsUnloading()
		{
			return method_11<bool>("IsUnloading", Array.Empty<object>());
		}

		public new void Unload()
		{
			method_8("Unload");
		}

		public void OnUIScreenLoaded(AssetReference assetRef, GameObject go, object callbackData)
		{
			method_8("OnUIScreenLoaded", assetRef, go, callbackData);
		}
	}
}
