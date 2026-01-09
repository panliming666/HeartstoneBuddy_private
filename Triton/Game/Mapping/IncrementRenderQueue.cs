using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("IncrementRenderQueue")]
	public class IncrementRenderQueue : MonoBehaviour
	{
		public IncrementRenderQueue(IntPtr address, string className)
			: base(address, className)
		{
		}

		public IncrementRenderQueue(IntPtr address)
			: this(address, "IncrementRenderQueue")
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
