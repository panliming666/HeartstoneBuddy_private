using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB15_BossBattleRoyale")]
	public class TB15_BossBattleRoyale : MissionEntity
	{
		public TB15_BossBattleRoyale(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB15_BossBattleRoyale(IntPtr address)
			: this(address, "TB15_BossBattleRoyale")
		{
		}
	}
}
