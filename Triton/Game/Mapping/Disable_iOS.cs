using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("Disable_iOS")]
	public class Disable_iOS : MonoBehaviour
	{
		public Material m_material => method_3<Material>("m_material");

		public Disable_iOS(IntPtr address, string className)
			: base(address, className)
		{
		}

		public Disable_iOS(IntPtr address)
			: this(address, "Disable_iOS")
		{
		}

		public void Awake()
		{
			method_8("Awake");
		}

		public void Update()
		{
			method_8("Update");
		}
	}
}
