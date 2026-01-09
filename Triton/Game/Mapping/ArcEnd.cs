using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ArcEnd")]
	public class ArcEnd : MonoBehaviour
	{
		public Vector3 s => method_2<Vector3>("s");

		public ArcEnd(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ArcEnd(IntPtr address)
			: this(address, "ArcEnd")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void FixedUpdate()
		{
			method_8("FixedUpdate");
		}
	}
}
