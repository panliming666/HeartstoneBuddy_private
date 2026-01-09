using System;
using ns27;
using Triton.Game.Mono;
using log4net;

namespace Triton.Game.Mapping
{
	[Attribute38("LettuceVillagePopupManager")]
	public class LettuceVillagePopupManager : MonoBehaviour
	{
		public LettuceVillageZonePortal m_zonePortal => method_3<LettuceVillageZonePortal>("m_zonePortal");

		public LettuceVillagePopupManager(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LettuceVillagePopupManager(IntPtr address)
			: this(address, "LettuceVillagePopupManager")
		{
		}

		public static LettuceVillagePopupManager Get()
		{
			return MonoClass.smethod_15<LettuceVillagePopupManager>(TritonHs.MainAssemblyPath,
				"Hearthstone", "LettuceVillagePopupManager", "Get", Array.Empty<object>());
		}

		public void ShowPVEZonePortal()
		{
			method_8("ShowPVEZonePortal");
		}

		public LettuceVillageDisplay GetDisplay()
		{
			return method_14<LettuceVillageDisplay>("GetDisplay", Array.Empty<object>());
		}
	}
}
