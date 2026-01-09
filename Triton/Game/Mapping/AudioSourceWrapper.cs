using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AudioSourceWrapper")]
	public class AudioSourceWrapper : EngineComponentWrapper
	{
		public AudioSourceWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AudioSourceWrapper(IntPtr address)
			: this(address, "AudioSourceWrapper")
		{
		}
	}
}
