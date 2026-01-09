using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TestFramework")]
	public class TestFramework : MonoBehaviour
	{
		public TestFramework(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TestFramework(IntPtr address)
			: this(address, "TestFramework")
		{
		}
	}
}
