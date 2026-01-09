using System;
using System.Collections.Generic;
using ns26;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("BannerManager")]
	public class BannerManager : MonoClass
	{
		public bool m_bannerWasAcknowledged => method_2<bool>("m_bannerWasAcknowledged");

		public List<int> m_seenBanners => method_3<Class270<int>>("m_seenBanners")?.method_25();

		public bool m_isShowing => method_2<bool>("m_isShowing");

		public bool IsShowing => method_11<bool>("get_IsShowing", Array.Empty<object>());

		public BannerManager(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BannerManager(IntPtr address)
			: this(address, "BannerManager")
		{
		}

		public static BannerManager Get()
		{
			return MonoClass.smethod_15<BannerManager>(TritonHs.MainAssemblyPath, "", "BannerManager", "Get", Array.Empty<object>());
		}

		public int GetOutstandingDisplayBannerId()
		{
			return method_11<int>("GetOutstandingDisplayBannerId", Array.Empty<object>());
		}

		public bool AcknowledgeBanner(int banner)
		{
			return method_11<bool>("AcknowledgeBanner", new object[1] { banner });
		}

		public void Cheat_ClearSeenBannersNewerThan(int bannerId)
		{
			method_8("Cheat_ClearSeenBannersNewerThan", bannerId);
		}

		public void Cheat_ClearSeenBanners()
		{
			method_8("Cheat_ClearSeenBanners");
		}

		public void OnBannerClose()
		{
			method_8("OnBannerClose");
		}
	}
}
