using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GhostStyleDef")]
	public class GhostStyleDef : MonoBehaviour
	{
		public GhostStyle m_missing => method_3<GhostStyle>("m_missing");

		public GhostStyle m_invalid => method_3<GhostStyle>("m_invalid");

		public GhostStyleDef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GhostStyleDef(IntPtr address)
			: this(address, "GhostStyleDef")
		{
		}
	}
}
