using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MaterialContainer")]
	public class MaterialContainer : MonoBehaviour
	{
		public Material m_material => method_3<Material>("m_material");

		public MaterialContainer(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MaterialContainer(IntPtr address)
			: this(address, "MaterialContainer")
		{
		}
	}
}
