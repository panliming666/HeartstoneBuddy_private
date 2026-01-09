using System;

namespace ns20
{
	internal static class Class193
	{
		public static int smethod_0(ulong ulong_0)
		{
			if (ulong_0 < 10000000000L)
			{
				if (ulong_0 < 10L)
				{
					return 1;
				}
				if (ulong_0 < 100L)
				{
					return 2;
				}
				if (ulong_0 < 1000L)
				{
					return 3;
				}
				if (ulong_0 < 10000L)
				{
					return 4;
				}
				if (ulong_0 < 100000L)
				{
					return 5;
				}
				if (ulong_0 < 1000000L)
				{
					return 6;
				}
				if (ulong_0 < 10000000L)
				{
					return 7;
				}
				if (ulong_0 < 100000000L)
				{
					return 8;
				}
				if (ulong_0 < 1000000000L)
				{
					return 9;
				}
				return 10;
			}
			if (ulong_0 < 100000000000L)
			{
				return 11;
			}
			if (ulong_0 < 1000000000000L)
			{
				return 12;
			}
			if (ulong_0 < 10000000000000L)
			{
				return 13;
			}
			if (ulong_0 < 100000000000000L)
			{
				return 14;
			}
			if (ulong_0 < 1000000000000000L)
			{
				return 15;
			}
			if (ulong_0 < 10000000000000000L)
			{
				return 16;
			}
			if (ulong_0 < 100000000000000000L)
			{
				return 17;
			}
			if (ulong_0 < 1000000000000000000L)
			{
				return 18;
			}
			if (ulong_0 < 10000000000000000000uL)
			{
				return 19;
			}
			return 20;
		}

		public static char smethod_1(int int_0)
		{
			if (int_0 <= 9)
			{
				return (char)(int_0 + 48);
			}
			return (char)(int_0 - 10 + 97);
		}

		public static int? smethod_2(int? nullable_0, int? nullable_1)
		{
			if (!nullable_0.HasValue)
			{
				return nullable_1;
			}
			if (!nullable_1.HasValue)
			{
				return nullable_0;
			}
			return Math.Min(nullable_0.Value, nullable_1.Value);
		}

		public static int? smethod_3(int? nullable_0, int? nullable_1)
		{
			if (!nullable_0.HasValue)
			{
				return nullable_1;
			}
			if (!nullable_1.HasValue)
			{
				return nullable_0;
			}
			return Math.Max(nullable_0.Value, nullable_1.Value);
		}

		public static double? smethod_4(double? nullable_0, double? nullable_1)
		{
			if (!nullable_0.HasValue)
			{
				return nullable_1;
			}
			if (!nullable_1.HasValue)
			{
				return nullable_0;
			}
			return Math.Max(nullable_0.Value, nullable_1.Value);
		}

		public static bool smethod_5(double double_0, double double_1)
		{
			if (double_0 == double_1)
			{
				return true;
			}
			double num = (Math.Abs(double_0) + Math.Abs(double_1) + 10.0) * 2.2204460492503131E-16;
			double num2 = double_0 - double_1;
			if (0.0 - num < num2)
			{
				return num > num2;
			}
			return false;
		}
	}
}
