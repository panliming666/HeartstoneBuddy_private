using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GetWorldSpace")]
	public class GetWorldSpace : MonoBehaviour
	{
		public GetWorldSpace(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GetWorldSpace(IntPtr address)
			: this(address, "GetWorldSpace")
		{
		}

		public void GetWorldXforms()
		{
			method_8("GetWorldXforms");
		}
	}
}
