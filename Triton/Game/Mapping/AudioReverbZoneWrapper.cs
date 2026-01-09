using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AudioReverbZoneWrapper")]
	public class AudioReverbZoneWrapper : EngineComponentWrapper
	{
		public AudioReverbZoneWrapper(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AudioReverbZoneWrapper(IntPtr address)
			: this(address, "AudioReverbZoneWrapper")
		{
		}
	}
}
