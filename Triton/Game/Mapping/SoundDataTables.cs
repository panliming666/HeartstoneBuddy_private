using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("SoundDataTables")]
	public class SoundDataTables : MonoClass
	{
		public SoundDataTables(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SoundDataTables(IntPtr address)
			: this(address, "SoundDataTables")
		{
		}
	}
}
