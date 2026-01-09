using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Disable_LowQuality")]
	public class Disable_LowQuality : MonoBehaviour
	{
		public Disable_LowQuality(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Disable_LowQuality(IntPtr address)
			: this(address, "Disable_LowQuality")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void OnDestroy()
		{
			method_8("OnDestroy");
		}
	}
}
