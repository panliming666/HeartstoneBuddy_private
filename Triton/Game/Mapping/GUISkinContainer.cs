using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GUISkinContainer")]
	public class GUISkinContainer : MonoBehaviour
	{
		public GUISkinContainer(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GUISkinContainer(IntPtr address)
			: this(address, "GUISkinContainer")
		{
		}
	}
}
