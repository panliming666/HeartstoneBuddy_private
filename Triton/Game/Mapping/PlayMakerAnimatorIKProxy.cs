using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PlayMakerAnimatorIKProxy")]
	public class PlayMakerAnimatorIKProxy : MonoBehaviour
	{
		public PlayMakerAnimatorIKProxy(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PlayMakerAnimatorIKProxy(IntPtr address)
			: this(address, "PlayMakerAnimatorIKProxy")
		{
		}

		public void OnAnimatorIK(int layerIndex)
		{
			method_8("OnAnimatorIK", layerIndex);
		}
	}
}
