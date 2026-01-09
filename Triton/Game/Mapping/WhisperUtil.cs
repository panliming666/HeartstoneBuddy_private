using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("WhisperUtil")]
	public class WhisperUtil : MonoClass
	{
		public WhisperUtil(IntPtr address, string className)
			: base(address, className)
		{
		}

		public WhisperUtil(IntPtr address)
			: this(address, "WhisperUtil")
		{
		}
	}
}
