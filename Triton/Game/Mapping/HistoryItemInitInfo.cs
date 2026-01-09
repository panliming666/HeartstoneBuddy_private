using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("HistoryItemInitInfo")]
	public class HistoryItemInitInfo : MonoClass
	{
		public Entity m_entity => method_3<Entity>("m_entity");

		public Texture m_portraitTexture => method_3<Texture>("m_portraitTexture");

		public Material m_portraitGoldenMaterial => method_3<Material>("m_portraitGoldenMaterial");

		public HistoryItemInitInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HistoryItemInitInfo(IntPtr address)
			: this(address, "HistoryItemInitInfo")
		{
		}
	}
}
