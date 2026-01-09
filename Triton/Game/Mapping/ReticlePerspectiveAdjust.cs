using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ReticlePerspectiveAdjust")]
	public class ReticlePerspectiveAdjust : MonoBehaviour
	{
		public float m_HorizontalAdjustment => method_2<float>("m_HorizontalAdjustment");

		public float m_VertialAdjustment => method_2<float>("m_VertialAdjustment");

		public ReticlePerspectiveAdjust(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ReticlePerspectiveAdjust(IntPtr address)
			: this(address, "ReticlePerspectiveAdjust")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void Update()
		{
			method_8("Update");
		}
	}
}
