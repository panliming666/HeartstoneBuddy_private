using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TrackMouseMovement")]
	public class TrackMouseMovement : MonoBehaviour
	{
		public TrackMouseMovement(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TrackMouseMovement(IntPtr address)
			: this(address, "TrackMouseMovement")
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
