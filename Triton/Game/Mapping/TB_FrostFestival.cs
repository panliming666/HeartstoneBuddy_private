using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB_FrostFestival")]
	public class TB_FrostFestival : MissionEntity
	{
		public bool hasPlayedDropLine => method_2<bool>("hasPlayedDropLine");

		public bool hasPlayedArmorLine => method_2<bool>("hasPlayedArmorLine");

		public TB_FrostFestival(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB_FrostFestival(IntPtr address)
			: this(address, "TB_FrostFestival")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
