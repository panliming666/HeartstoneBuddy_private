using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArcEndSphere")]
	public class ArcEndSphere : MonoBehaviour
	{
		public ArcEndSphere(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArcEndSphere(IntPtr address)
			: this(address, "ArcEndSphere")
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
