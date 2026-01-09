using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB07_FactionWars")]
	public class TB07_FactionWars : MissionEntity
	{
		public Notification GameOverPopup => method_3<Notification>("GameOverPopup");

		public string textID => method_4("textID");

		public Vector3 popUpPos => method_2<Vector3>("popUpPos");

		public TB07_FactionWars(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB07_FactionWars(IntPtr address)
			: this(address, "TB07_FactionWars")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
