using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("WeaponUVWorldspace")]
	public class WeaponUVWorldspace : MonoBehaviour
	{
		public float xOffset => method_2<float>("xOffset");

		public float yOffset => method_2<float>("yOffset");

		public WeaponUVWorldspace(IntPtr address, string className)
			: base(address, className)
		{
		}

		public WeaponUVWorldspace(IntPtr address)
			: this(address, "WeaponUVWorldspace")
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
