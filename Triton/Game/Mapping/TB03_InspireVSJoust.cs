using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB03_InspireVSJoust")]
	public class TB03_InspireVSJoust : MissionEntity
	{
		public TB03_InspireVSJoust(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB03_InspireVSJoust(IntPtr address)
			: this(address, "TB03_InspireVSJoust")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
