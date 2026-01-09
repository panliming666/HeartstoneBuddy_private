using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SpecialEventVisualDef")]
	public class SpecialEventVisualDef : MonoClass
	{
		public SpecialEventType m_EventType => method_2<SpecialEventType>("m_EventType");

		public string m_Prefab => method_4("m_Prefab");

		public SpecialEventVisualDef(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SpecialEventVisualDef(IntPtr address)
			: this(address, "SpecialEventVisualDef")
		{
		}
	}
}
