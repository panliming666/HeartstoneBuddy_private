using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PlayMakerAnimatorMoveProxy")]
	public class PlayMakerAnimatorMoveProxy : MonoBehaviour
	{
		public bool applyRootMotion => method_2<bool>("applyRootMotion");

		public PlayMakerAnimatorMoveProxy(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PlayMakerAnimatorMoveProxy(IntPtr address)
			: this(address, "PlayMakerAnimatorMoveProxy")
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

		public void OnAnimatorMove()
		{
			method_8("OnAnimatorMove");
		}
	}
}
