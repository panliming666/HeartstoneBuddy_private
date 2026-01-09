using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SaleBanner")]
	public class SaleBanner : MonoClass
	{
		public GameObject m_root => method_3<GameObject>("m_root");

		public UberText m_saleText => method_3<UberText>("m_saleText");

		public SaleBanner(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SaleBanner(IntPtr address)
			: this(address, "SaleBanner")
		{
		}
	}
}
