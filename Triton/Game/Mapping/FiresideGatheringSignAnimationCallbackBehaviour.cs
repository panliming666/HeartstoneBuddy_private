using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FiresideGatheringSignAnimationCallbackBehaviour")]
	public class FiresideGatheringSignAnimationCallbackBehaviour : MonoBehaviour
	{
		public FiresideGatheringSign m_ParentSign => method_3<FiresideGatheringSign>("m_ParentSign");

		public FiresideGatheringSignAnimationCallbackBehaviour(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FiresideGatheringSignAnimationCallbackBehaviour(IntPtr address)
			: this(address, "FiresideGatheringSignAnimationCallbackBehaviour")
		{
		}

		public void EnableShadowOnSign()
		{
			method_8("EnableShadowOnSign");
		}

		public void DisableShadowOnSign()
		{
			method_8("DisableShadowOnSign");
		}

		public void OnSignSocketAnimationComplete()
		{
			method_8("OnSignSocketAnimationComplete");
		}
	}
}
