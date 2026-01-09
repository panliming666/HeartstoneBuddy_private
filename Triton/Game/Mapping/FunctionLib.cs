using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FunctionLib")]
	public class FunctionLib : MonoBehaviour
	{
		public LightningCtrl lightningScript => method_3<LightningCtrl>("lightningScript");

		public GameObject target => method_3<GameObject>("target");

		public GameObject destination => method_3<GameObject>("destination");

		public FunctionLib(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FunctionLib(IntPtr address)
			: this(address, "FunctionLib")
		{
		}

		public void onAnimaitonEvent()
		{
			method_8("onAnimaitonEvent");
		}
	}
}
