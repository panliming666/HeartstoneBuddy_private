using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CameraWrapper")]
	public class CameraWrapper : EngineComponentWrapper
	{
		public CameraWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CameraWrapper(IntPtr address)
			: this(address, "CameraWrapper")
		{
		}
	}
}
