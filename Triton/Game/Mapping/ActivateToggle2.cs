using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ActivateToggle2")]
	public class ActivateToggle2 : MonoBehaviour
	{
		public GameObject obj => method_3<GameObject>("obj");

		public bool onoff => method_2<bool>("onoff");

		public ActivateToggle2(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ActivateToggle2(IntPtr address)
			: this(address, "ActivateToggle2")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void ToggleActive2()
		{
			method_8("ToggleActive2");
		}

		public void ToggleOn2()
		{
			method_8("ToggleOn2");
		}

		public void ToggleOff2()
		{
			method_8("ToggleOff2");
		}
	}
}
