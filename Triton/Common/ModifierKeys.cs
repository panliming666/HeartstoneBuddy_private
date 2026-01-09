using System;

namespace Triton.Common
{
	[Flags]
	public enum ModifierKeys
	{
		Alt = 0x1,
		Control = 0x2,
		Shift = 0x4,
		Win = 0x8,
		NoRepeat = 0x4000
	}
}
