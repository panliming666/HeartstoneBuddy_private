using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BackBehavior")]
	public class BackBehavior : MonoBehaviour
	{
		public BackBehavior(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BackBehavior(IntPtr address)
			: this(address, "BackBehavior")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void OnRelease()
		{
			method_8("OnRelease");
		}
	}
}
