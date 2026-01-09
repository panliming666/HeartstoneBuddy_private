using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SparkScript")]
	public class SparkScript : MonoBehaviour
	{
		public SparkScript(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SparkScript(IntPtr address)
			: this(address, "SparkScript")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}
	}
}
