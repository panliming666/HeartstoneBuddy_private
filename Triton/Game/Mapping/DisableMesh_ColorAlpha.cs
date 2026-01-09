using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DisableMesh_ColorAlpha")]
	public class DisableMesh_ColorAlpha : MonoBehaviour
	{
		public Material m_material => method_3<Material>("m_material");

		public DisableMesh_ColorAlpha(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DisableMesh_ColorAlpha(IntPtr address)
			: this(address, "DisableMesh_ColorAlpha")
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
