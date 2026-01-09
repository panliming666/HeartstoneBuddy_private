using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB01_RagVsNef")]
	public class TB01_RagVsNef : MissionEntity
	{
		public Card m_ragnarosCard => method_3<Card>("m_ragnarosCard");

		public TB01_RagVsNef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB01_RagVsNef(IntPtr address)
			: this(address, "TB01_RagVsNef")
		{
		}
	}
}
