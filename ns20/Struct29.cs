using System;

namespace ns20
{
	internal struct Struct29
	{
		private readonly char[] char_0;

		private readonly int int_0;

		private readonly int int_1;

		public char[] Char_0 => char_0;

		public int Int32_0 => int_0;

		public int Int32_1 => int_1;

		public Struct29(char[] chars, int startIndex, int length)
		{
			char_0 = chars;
			int_0 = startIndex;
			int_1 = length;
		}

		public override string ToString()
		{
			return new string(char_0, int_0, int_1);
		}
	}
}
