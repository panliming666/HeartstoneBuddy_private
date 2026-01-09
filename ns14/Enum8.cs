using System;

namespace ns14
{
	[Flags]
	internal enum Enum8
	{
		Default = 0x1,
		Itself = 0x1,
		Members = 0x2,
		WithMembers = 0x3
	}
}
