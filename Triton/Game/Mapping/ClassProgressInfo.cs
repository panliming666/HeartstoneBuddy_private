using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("ClassProgressInfo")]
	public class ClassProgressInfo : MonoClass
	{
		public GameObject m_bone => method_3<GameObject>("m_bone");

		public TAG_CLASS m_class => method_2<TAG_CLASS>("m_class");

		public Material m_iconMaterial => method_3<Material>("m_iconMaterial");

		public ClassProgressInfo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ClassProgressInfo(IntPtr address)
			: this(address, "ClassProgressInfo")
		{
		}
	}
}
