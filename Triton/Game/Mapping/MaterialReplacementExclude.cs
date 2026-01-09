using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MaterialReplacementExclude")]
	public class MaterialReplacementExclude : MonoBehaviour
	{
		public MaterialReplacementExclude(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MaterialReplacementExclude(IntPtr address)
			: this(address, "MaterialReplacementExclude")
		{
		}

		public void Start()
		{
			method_8("Start");
		}
	}
}
