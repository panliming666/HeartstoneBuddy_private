using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB_ChooseYourFateBuildaround")]
	public class TB_ChooseYourFateBuildaround : MissionEntity
	{
		public Notification ChooseYourFatePopup => method_3<Notification>("ChooseYourFatePopup");

		public Vector3 popUpPos => method_2<Vector3>("popUpPos");

		public string textID => method_4("textID");

		public string friendlyFate => method_4("friendlyFate");

		public string opposingFate => method_4("opposingFate");

		public TB_ChooseYourFateBuildaround(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB_ChooseYourFateBuildaround(IntPtr address)
			: this(address, "TB_ChooseYourFateBuildaround")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
