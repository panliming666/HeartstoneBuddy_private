using System;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	public class TypeWrapper : MonoClass
	{
		public TypeWrapper(IntPtr address)
			: base(address, "TypeWrapper")
		{
		}
	}
}
