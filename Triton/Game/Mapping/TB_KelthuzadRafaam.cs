using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TB_KelthuzadRafaam")]
	public class TB_KelthuzadRafaam : MissionEntity
	{
		public Card m_kelthuzadCard => method_3<Card>("m_kelthuzadCard");

		public Actor m_kelthuzadActor => method_3<Actor>("m_kelthuzadActor");

		public bool once => method_2<bool>("once");

		public TB_KelthuzadRafaam(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TB_KelthuzadRafaam(IntPtr address)
			: this(address, "TB_KelthuzadRafaam")
		{
		}

		public new void PreloadAssets()
		{
			method_8("PreloadAssets");
		}
	}
}
