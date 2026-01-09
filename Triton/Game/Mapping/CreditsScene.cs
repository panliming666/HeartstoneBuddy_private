using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CreditsScene")]
	public class CreditsScene : PegasusScene
	{
		public bool m_unloading => method_2<bool>("m_unloading");

		public CreditsScene(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CreditsScene(IntPtr address)
			: this(address, "CreditsScene")
		{
		}

		public new void Awake()
		{
			method_8("Awake");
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
