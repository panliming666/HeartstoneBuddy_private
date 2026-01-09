using System;
using System.IO;
using ns10;
using ns11;

namespace ns9
{
	internal class Class55 : Interface2, Interface3, Interface4
	{
		private enum Enum6
		{
			const_0,
			const_1
		}

		internal class Class56
		{
			private readonly Struct13[] struct13_0 = new Struct13[16];

			private readonly Struct13[] struct13_1 = new Struct13[16];

			private Struct11 struct11_0;

			private Struct11 struct11_1;

			private Struct13 struct13_2 = new Struct13(8);

			public Class56()
			{
				for (uint num = 0u; num < 16; num++)
				{
					struct13_0[num] = new Struct13(3);
					struct13_1[num] = new Struct13(3);
				}
			}

			public void method_0(uint uint_0)
			{
				struct11_0.method_0();
				struct11_1.method_0();
				for (uint num = 0u; num < uint_0; num++)
				{
					struct13_0[num].method_0();
					struct13_1[num].method_0();
				}
				struct13_2.method_0();
			}

			public void method_1(Class62 class62_0, uint uint_0, uint uint_1)
			{
				if (uint_0 < 8)
				{
					struct11_0.method_2(class62_0, 0u);
					struct13_0[uint_1].method_1(class62_0, uint_0);
					return;
				}
				uint_0 -= 8;
				struct11_0.method_2(class62_0, 1u);
				if (uint_0 < 8)
				{
					struct11_1.method_2(class62_0, 0u);
					struct13_1[uint_1].method_1(class62_0, uint_0);
				}
				else
				{
					struct11_1.method_2(class62_0, 1u);
					struct13_2.method_1(class62_0, uint_0 - 8);
				}
			}

			public void method_2(uint uint_0, uint uint_1, uint[] uint_2, uint uint_3)
			{
				uint num = struct11_0.method_4();
				uint num2 = struct11_0.method_5();
				uint num3 = num2 + struct11_1.method_4();
				uint num4 = num2 + struct11_1.method_5();
				uint num5 = 0u;
				num5 = 0u;
				while (true)
				{
					if (num5 < 8)
					{
						if (num5 < uint_1)
						{
							uint_2[uint_3 + num5] = num + struct13_0[uint_0].method_3(num5);
							num5++;
							continue;
						}
						break;
					}
					while (true)
					{
						if (num5 < 16)
						{
							if (num5 < uint_1)
							{
								uint_2[uint_3 + num5] = num3 + struct13_1[uint_0].method_3(num5 - 8);
								num5++;
								continue;
							}
							break;
						}
						for (; num5 < uint_1; num5++)
						{
							uint_2[uint_3 + num5] = num4 + struct13_2.method_3(num5 - 8 - 8);
						}
						break;
					}
					break;
				}
			}
		}

		internal class Class57 : Class56
		{
			private readonly uint[] uint_0 = new uint[16];

			private readonly uint[] uint_1 = new uint[4352];

			private uint uint_2;

			public void method_3(uint uint_3)
			{
				uint_2 = uint_3;
			}

			public uint method_4(uint uint_3, uint uint_4)
			{
				return uint_1[uint_4 * 272 + uint_3];
			}

			private void method_5(uint uint_3)
			{
				method_2(uint_3, uint_2, uint_1, uint_3 * 272);
				uint_0[uint_3] = uint_2;
			}

			public void method_6(uint uint_3)
			{
				for (uint num = 0u; num < uint_3; num++)
				{
					method_5(num);
				}
			}

			public void method_7(Class62 class62_0, uint uint_3, uint uint_4)
			{
				method_1(class62_0, uint_3, uint_4);
				if (--uint_0[uint_4] == 0)
				{
					method_5(uint_4);
				}
			}
		}

		internal class Class58
		{
			public struct Struct10
			{
				private Struct11[] struct11_0;

				public void method_0()
				{
					struct11_0 = new Struct11[768];
				}

				public void method_1()
				{
					for (int i = 0; i < 768; i++)
					{
						struct11_0[i].method_0();
					}
				}

				public void method_2(Class62 class62_0, byte byte_0)
				{
					uint num = 1u;
					for (int num2 = 7; num2 >= 0; num2--)
					{
						uint num3 = (uint)(byte_0 >> num2) & 1u;
						struct11_0[num].method_2(class62_0, num3);
						num = (num << 1) | num3;
					}
				}

				public void method_3(Class62 class62_0, byte byte_0, byte byte_1)
				{
					uint num = 1u;
					bool flag = true;
					for (int num2 = 7; num2 >= 0; num2--)
					{
						uint num3 = (uint)(byte_1 >> num2) & 1u;
						uint num4 = num;
						if (flag)
						{
							uint num5 = (uint)(byte_0 >> num2) & 1u;
							num4 += 1 + num5 << 8;
							flag = num5 == num3;
						}
						struct11_0[num4].method_2(class62_0, num3);
						num = (num << 1) | num3;
					}
				}

				public uint method_4(bool bool_0, byte byte_0, byte byte_1)
				{
					uint num = 0u;
					uint num2 = 1u;
					int num3 = 7;
					if (bool_0)
					{
						while (num3 >= 0)
						{
							uint num4 = (uint)(byte_0 >> num3) & 1u;
							uint num5 = (uint)(byte_1 >> num3) & 1u;
							num += struct11_0[(1 + num4 << 8) + num2].method_3(num5);
							num2 = (num2 << 1) | num5;
							if (num4 == num5)
							{
								num3--;
								continue;
							}
							num3--;
							break;
						}
					}
					while (num3 >= 0)
					{
						uint num6 = (uint)(byte_1 >> num3) & 1u;
						num += struct11_0[num2].method_3(num6);
						num2 = (num2 << 1) | num6;
						num3--;
					}
					return num;
				}
			}

			private Struct10[] struct10_0;

			private int int_0;

			private int int_1;

			private uint uint_0;

			public void method_0(int int_2, int int_3)
			{
				if (struct10_0 == null || int_1 != int_3 || int_0 != int_2)
				{
					int_0 = int_2;
					uint_0 = (uint)((1 << int_2) - 1);
					int_1 = int_3;
					uint num = (uint)(1 << int_1 + int_0);
					struct10_0 = new Struct10[num];
					for (uint num2 = 0u; num2 < num; num2++)
					{
						struct10_0[num2].method_0();
					}
				}
			}

			public void method_1()
			{
				uint num = (uint)(1 << int_1 + int_0);
				for (uint num2 = 0u; num2 < num; num2++)
				{
					struct10_0[num2].method_1();
				}
			}

			public Struct10 method_2(uint uint_1, byte byte_0)
			{
				return struct10_0[(int)((uint_1 & uint_0) << int_1) + (byte_0 >> 8 - int_1)];
			}
		}

		internal class Class59
		{
			public uint uint_0;

			public uint uint_1;

			public uint uint_2;

			public uint uint_3;

			public uint uint_4;

			public uint uint_5;

			public uint uint_6;

			public uint uint_7;

			public bool bool_0;

			public bool bool_1;

			public uint uint_8;

			public Class51.Struct8 struct8_0;

			public void method_0()
			{
				uint_0 = uint.MaxValue;
				bool_0 = false;
			}

			public void method_1()
			{
				uint_0 = 0u;
				bool_0 = false;
			}

			public bool method_2()
			{
				return uint_0 == 0;
			}
		}

		private const int int_0 = 22;

		private const uint uint_0 = 268435455u;

		private const uint uint_1 = 32u;

		private const uint uint_2 = 16u;

		private const uint uint_3 = 4096u;

		private const int int_1 = 5;

		private static readonly byte[] byte_0;

		private static readonly string[] string_0;

		private readonly uint[] uint_4 = new uint[16];

		private readonly uint[] uint_5 = new uint[512];

		private readonly Struct11[] struct11_0 = new Struct11[192];

		private readonly Struct11[] struct11_1 = new Struct11[12];

		private readonly Struct11[] struct11_2 = new Struct11[192];

		private readonly Struct11[] struct11_3 = new Struct11[12];

		private readonly Struct11[] struct11_4 = new Struct11[12];

		private readonly Struct11[] struct11_5 = new Struct11[12];

		private readonly Class57 class57_0 = new Class57();

		private readonly Class58 class58_0 = new Class58();

		private readonly uint[] uint_6 = new uint[548];

		private readonly Class59[] class59_0 = new Class59[4096];

		private readonly Struct11[] struct11_6 = new Struct11[114];

		private readonly Struct13[] struct13_0 = new Struct13[4];

		private readonly uint[] uint_7 = new uint[256];

		private readonly Class62 class62_0 = new Class62();

		private readonly uint[] uint_8 = new uint[4];

		private readonly Class57 class57_1 = new Class57();

		private readonly byte[] byte_1 = new byte[5];

		private readonly uint[] uint_9 = new uint[4];

		private readonly uint[] uint_10 = new uint[4];

		private readonly uint[] uint_11 = new uint[128];

		private uint uint_12;

		private uint uint_13;

		private uint uint_14 = 4194304u;

		private uint uint_15 = uint.MaxValue;

		private uint uint_16 = 44u;

		private bool bool_0;

		private Stream stream_0;

		private uint uint_17;

		private bool bool_1;

		private Interface7 interface7_0;

		private Enum6 enum6_0 = Enum6.const_1;

		private uint uint_18;

		private bool bool_2;

		private uint uint_19;

		private uint uint_20 = 32u;

		private uint uint_21 = uint.MaxValue;

		private int int_2 = 3;

		private int int_3;

		private uint uint_22;

		private uint uint_23;

		private Struct13 struct13_1 = new Struct13(4);

		private int int_4 = 2;

		private uint uint_24 = 3u;

		private byte byte_2;

		private Class51.Struct8 struct8_0;

		private bool bool_3;

		private long long_0;

		static Class55()
		{
			byte_0 = new byte[2048];
			string_0 = new string[2] { "BT2", "BT4" };
			int num = 2;
			byte_0[0] = 0;
			byte_0[1] = 1;
			for (byte b = 2; b < 22; b = (byte)(b + 1))
			{
				uint num2 = (uint)(1 << (b >> 1) - 1);
				uint num3 = 0u;
				while (num3 < num2)
				{
					byte_0[num] = b;
					num3++;
					num++;
				}
			}
		}

		public Class55()
		{
			for (int i = 0; i < 4096L; i++)
			{
				class59_0[i] = new Class59();
			}
			for (int j = 0; j < 4L; j++)
			{
				struct13_0[j] = new Struct13(6);
			}
		}

		public void imethod_0(Stream stream_1, Stream stream_2, long long_1, long long_2, Interface1 interface1_0)
		{
			bool_2 = false;
			try
			{
				method_20(stream_1, stream_2, long_1, long_2);
				while (true)
				{
					method_15(out var long_3, out var long_4, out var bool_);
					if (!bool_)
					{
						interface1_0?.imethod_0(long_3, long_4);
						continue;
					}
					break;
				}
			}
			finally
			{
				method_19();
			}
		}

		public void imethod_1(Enum5[] enum5_0, object[] object_0)
		{
			for (uint num = 0u; num < object_0.Length; num++)
			{
				object obj = object_0[num];
				switch (enum5_0[num])
				{
				case Enum5.const_1:
					if (obj is int)
					{
						int num3 = (int)obj;
						if (num3 >= 1L && num3 <= 1073741824L)
						{
							uint_14 = (uint)num3;
							int i;
							for (i = 0; i < 30L && num3 > (uint)(1 << i); i++)
							{
							}
							uint_16 = (uint)(i * 2);
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_5:
					if (obj is int)
					{
						int num7 = (int)obj;
						if (num7 >= 0 && num7 <= 4L)
						{
							int_4 = num7;
							uint_24 = (uint)((1 << int_4) - 1);
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_6:
					if (obj is int)
					{
						int num2 = (int)obj;
						if (num2 >= 0 && num2 <= 8L)
						{
							int_2 = num2;
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_7:
					if (obj is int)
					{
						int num6 = (int)obj;
						if (num6 >= 0 && num6 <= 4L)
						{
							int_3 = num6;
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_8:
					if (obj is int)
					{
						int num5 = (int)obj;
						if (num5 >= 5 && num5 <= 273L)
						{
							uint_20 = (uint)num5;
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_9:
					if (obj is string)
					{
						Enum6 @enum = enum6_0;
						int num4 = smethod_2(((string)obj).ToUpper());
						if (num4 >= 0)
						{
							enum6_0 = (Enum6)num4;
							if (interface7_0 != null && @enum != enum6_0)
							{
								uint_15 = uint.MaxValue;
								interface7_0 = null;
							}
							break;
						}
						throw new Exception1();
					}
					throw new Exception1();
				case Enum5.const_14:
					if (obj is bool)
					{
						method_2((bool)obj);
						break;
					}
					throw new Exception1();
				case Enum5.const_12:
					break;
				default:
					throw new Exception1();
				}
			}
		}

		public void imethod_2(Stream stream_1)
		{
			byte_1[0] = (byte)((int_4 * 5 + int_3) * 9 + int_2);
			for (int i = 0; i < 4; i++)
			{
				byte_1[1 + i] = (byte)(uint_14 >> 8 * i);
			}
			stream_1.Write(byte_1, 0, 5);
		}

		private static uint smethod_0(uint uint_25)
		{
			if (uint_25 < 2048)
			{
				return byte_0[uint_25];
			}
			if (uint_25 < 2097152)
			{
				return (uint)(byte_0[uint_25 >> 10] + 20);
			}
			return (uint)(byte_0[uint_25 >> 20] + 40);
		}

		private static uint smethod_1(uint uint_25)
		{
			if (uint_25 < 131072)
			{
				return (uint)(byte_0[uint_25 >> 6] + 12);
			}
			if (uint_25 < 134217728)
			{
				return (uint)(byte_0[uint_25 >> 16] + 32);
			}
			return (uint)(byte_0[uint_25 >> 26] + 52);
		}

		private void method_0()
		{
			struct8_0.method_0();
			byte_2 = 0;
			for (uint num = 0u; num < 4; num++)
			{
				uint_8[num] = 0u;
			}
		}

		private void method_1()
		{
			if (interface7_0 == null)
			{
				Class50 @class = new Class50();
				int num = 4;
				if (enum6_0 == Enum6.const_0)
				{
					num = 2;
				}
				@class.method_11(num);
				interface7_0 = @class;
			}
			class58_0.method_0(int_3, int_2);
			if (uint_14 != uint_15 || uint_21 != uint_20)
			{
				interface7_0.imethod_6(uint_14, 4096u, uint_20, 274u);
				uint_15 = uint_14;
				uint_21 = uint_20;
			}
		}

		private void method_2(bool bool_4)
		{
			bool_3 = bool_4;
		}

		private void method_3()
		{
			method_0();
			class62_0.method_2();
			for (uint num = 0u; num < 12; num++)
			{
				for (uint num2 = 0u; num2 <= uint_24; num2++)
				{
					uint num3 = (num << 4) + num2;
					struct11_0[num3].method_0();
					struct11_2[num3].method_0();
				}
				struct11_1[num].method_0();
				struct11_3[num].method_0();
				struct11_4[num].method_0();
				struct11_5[num].method_0();
			}
			class58_0.method_1();
			for (uint num = 0u; num < 4; num++)
			{
				struct13_0[num].method_0();
			}
			for (uint num = 0u; num < 114; num++)
			{
				struct11_6[num].method_0();
			}
			class57_0.method_0((uint)(1 << int_4));
			class57_1.method_0((uint)(1 << int_4));
			struct13_1.method_0();
			bool_1 = false;
			uint_23 = 0u;
			uint_22 = 0u;
			uint_12 = 0u;
		}

		private void method_4(out uint uint_25, out uint uint_26)
		{
			uint_25 = 0u;
			uint_26 = interface7_0.imethod_7(uint_6);
			if (uint_26 != 0)
			{
				uint_25 = uint_6[uint_26 - 2];
				if (uint_25 == uint_20)
				{
					uint_25 += interface7_0.imethod_4((int)(uint_25 - 1), uint_6[uint_26 - 1], 273 - uint_25);
				}
			}
			uint_12++;
		}

		private void method_5(uint uint_25)
		{
			if (uint_25 != 0)
			{
				interface7_0.imethod_8(uint_25);
				uint_12 += uint_25;
			}
		}

		private uint method_6(Class51.Struct8 struct8_1, uint uint_25)
		{
			return struct11_3[struct8_1.uint_0].method_4() + struct11_2[(struct8_1.uint_0 << 4) + uint_25].method_4();
		}

		private uint method_7(uint uint_25, Class51.Struct8 struct8_1, uint uint_26)
		{
			uint num;
			if (uint_25 == 0)
			{
				num = struct11_3[struct8_1.uint_0].method_4();
				return num + struct11_2[(struct8_1.uint_0 << 4) + uint_26].method_5();
			}
			num = struct11_3[struct8_1.uint_0].method_5();
			if (uint_25 == 1)
			{
				return num + struct11_4[struct8_1.uint_0].method_4();
			}
			num += struct11_4[struct8_1.uint_0].method_5();
			return num + struct11_5[struct8_1.uint_0].method_3(uint_25 - 2);
		}

		private uint method_8(uint uint_25, uint uint_26, Class51.Struct8 struct8_1, uint uint_27)
		{
			return class57_1.method_4(uint_26 - 2, uint_27) + method_7(uint_25, struct8_1, uint_27);
		}

		private uint method_9(uint uint_25, uint uint_26, uint uint_27)
		{
			uint num = Class51.smethod_0(uint_26);
			uint num2 = ((uint_25 >= 128) ? (uint_7[(num << 6) + smethod_1(uint_25)] + uint_4[uint_25 & 0xF]) : uint_5[num * 128 + uint_25]);
			return num2 + class57_0.method_4(uint_26 - 2, uint_27);
		}

		private uint method_10(out uint uint_25, uint uint_26)
		{
			uint_23 = uint_26;
			uint num = class59_0[uint_26].uint_6;
			uint num2 = class59_0[uint_26].uint_0;
			do
			{
				if (class59_0[uint_26].bool_0)
				{
					class59_0[num].method_0();
					class59_0[num].uint_6 = num - 1;
					if (class59_0[uint_26].bool_1)
					{
						class59_0[num - 1].bool_0 = false;
						class59_0[num - 1].uint_6 = class59_0[uint_26].uint_7;
						class59_0[num - 1].uint_0 = class59_0[uint_26].uint_1;
					}
				}
				uint num3 = num;
				uint num4 = num2;
				num2 = class59_0[num3].uint_0;
				num = class59_0[num3].uint_6;
				class59_0[num3].uint_0 = num4;
				class59_0[num3].uint_6 = uint_26;
				uint_26 = num3;
			}
			while (uint_26 != 0);
			uint_25 = class59_0[0].uint_0;
			uint_22 = class59_0[0].uint_6;
			return uint_22;
		}

		private uint method_11(uint uint_25, out uint uint_26)
		{
			if (uint_23 != uint_22)
			{
				uint result = class59_0[uint_22].uint_6 - uint_22;
				uint_26 = class59_0[uint_22].uint_0;
				uint_22 = class59_0[uint_22].uint_6;
				return result;
			}
			uint_23 = 0u;
			uint_22 = 0u;
			uint uint_27;
			uint uint_28;
			if (!bool_1)
			{
				method_4(out uint_27, out uint_28);
			}
			else
			{
				uint_27 = uint_17;
				uint_28 = uint_19;
				bool_1 = false;
			}
			uint num = interface7_0.imethod_5() + 1;
			if (num < 2)
			{
				uint_26 = uint.MaxValue;
				return 1u;
			}
			if (num > 273)
			{
				num = 273u;
			}
			uint num2 = 0u;
			for (uint num3 = 0u; num3 < 4; num3++)
			{
				uint_10[num3] = uint_8[num3];
				uint_9[num3] = interface7_0.imethod_4(-1, uint_10[num3], 273u);
				if (uint_9[num3] > uint_9[num2])
				{
					num2 = num3;
				}
			}
			if (uint_9[num2] >= uint_20)
			{
				uint_26 = num2;
				uint num4 = uint_9[num2];
				method_5(num4 - 1);
				return num4;
			}
			if (uint_27 >= uint_20)
			{
				uint_26 = uint_6[uint_28 - 1] + 4;
				method_5(uint_27 - 1);
				return uint_27;
			}
			byte b = interface7_0.imethod_3(-1);
			byte b2 = interface7_0.imethod_3((int)(0 - uint_8[0] - 1 - 1));
			if (uint_27 < 2 && b != b2 && uint_9[num2] < 2)
			{
				uint_26 = uint.MaxValue;
				return 1u;
			}
			class59_0[0].struct8_0 = struct8_0;
			uint num5 = uint_25 & uint_24;
			class59_0[1].uint_8 = struct11_0[(struct8_0.uint_0 << 4) + num5].method_4() + class58_0.method_2(uint_25, byte_2).method_4(!struct8_0.method_5(), b2, b);
			class59_0[1].method_0();
			uint num6 = struct11_0[(struct8_0.uint_0 << 4) + num5].method_5();
			uint num7 = num6 + struct11_1[struct8_0.uint_0].method_5();
			if (b2 == b)
			{
				uint num8 = num7 + method_6(struct8_0, num5);
				if (num8 < class59_0[1].uint_8)
				{
					class59_0[1].uint_8 = num8;
					class59_0[1].method_1();
				}
			}
			uint num9 = ((uint_27 >= uint_9[num2]) ? uint_27 : uint_9[num2]);
			if (num9 < 2)
			{
				uint_26 = class59_0[1].uint_0;
				return 1u;
			}
			class59_0[1].uint_6 = 0u;
			class59_0[0].uint_2 = uint_10[0];
			class59_0[0].uint_3 = uint_10[1];
			class59_0[0].uint_4 = uint_10[2];
			class59_0[0].uint_5 = uint_10[3];
			uint num10 = num9;
			do
			{
				class59_0[num10--].uint_8 = 268435455u;
			}
			while (num10 >= 2);
			for (uint num3 = 0u; num3 < 4; num3++)
			{
				uint num11 = uint_9[num3];
				if (num11 < 2)
				{
					continue;
				}
				uint num12 = num7 + method_7(num3, struct8_0, num5);
				do
				{
					uint num13 = num12 + class57_1.method_4(num11 - 2, num5);
					Class59 @class = class59_0[num11];
					if (num13 < @class.uint_8)
					{
						@class.uint_8 = num13;
						@class.uint_6 = 0u;
						@class.uint_0 = num3;
						@class.bool_0 = false;
					}
				}
				while (--num11 >= 2);
			}
			uint num14 = num6 + struct11_1[struct8_0.uint_0].method_4();
			num10 = ((uint_9[0] >= 2) ? (uint_9[0] + 1) : 2u);
			if (num10 <= uint_27)
			{
				uint num15;
				for (num15 = 0u; num10 > uint_6[num15]; num15 += 2)
				{
				}
				while (true)
				{
					uint num16 = uint_6[num15 + 1];
					uint num17 = num14 + method_9(num16, num10, num5);
					Class59 class2 = class59_0[num10];
					if (num17 < class2.uint_8)
					{
						class2.uint_8 = num17;
						class2.uint_6 = 0u;
						class2.uint_0 = num16 + 4;
						class2.bool_0 = false;
					}
					if (num10 == uint_6[num15])
					{
						num15 += 2;
						if (num15 == uint_28)
						{
							break;
						}
					}
					num10++;
				}
			}
			uint num18 = 0u;
			uint uint_29;
			while (true)
			{
				num18++;
				if (num18 != num9)
				{
					method_4(out uint_29, out uint_28);
					if (uint_29 >= uint_20)
					{
						break;
					}
					uint_25++;
					uint num19 = class59_0[num18].uint_6;
					Class51.Struct8 @struct;
					if (class59_0[num18].bool_0)
					{
						num19--;
						if (class59_0[num18].bool_1)
						{
							@struct = class59_0[class59_0[num18].uint_7].struct8_0;
							if (class59_0[num18].uint_1 < 4)
							{
								@struct.method_3();
							}
							else
							{
								@struct.method_2();
							}
						}
						else
						{
							@struct = class59_0[num19].struct8_0;
						}
						@struct.method_1();
					}
					else
					{
						@struct = class59_0[num19].struct8_0;
					}
					if (num19 == num18 - 1)
					{
						if (class59_0[num18].method_2())
						{
							@struct.method_4();
						}
						else
						{
							@struct.method_1();
						}
					}
					else
					{
						uint num20;
						if (class59_0[num18].bool_0 && class59_0[num18].bool_1)
						{
							num19 = class59_0[num18].uint_7;
							num20 = class59_0[num18].uint_1;
							@struct.method_3();
						}
						else
						{
							num20 = class59_0[num18].uint_0;
							if (num20 < 4)
							{
								@struct.method_3();
							}
							else
							{
								@struct.method_2();
							}
						}
						Class59 class3 = class59_0[num19];
						switch (num20)
						{
						case 0u:
							uint_10[0] = class3.uint_2;
							uint_10[1] = class3.uint_3;
							uint_10[2] = class3.uint_4;
							uint_10[3] = class3.uint_5;
							break;
						case 1u:
							uint_10[0] = class3.uint_3;
							uint_10[1] = class3.uint_2;
							uint_10[2] = class3.uint_4;
							uint_10[3] = class3.uint_5;
							break;
						case 2u:
							uint_10[0] = class3.uint_4;
							uint_10[1] = class3.uint_2;
							uint_10[2] = class3.uint_3;
							uint_10[3] = class3.uint_5;
							break;
						case 3u:
							uint_10[0] = class3.uint_5;
							uint_10[1] = class3.uint_2;
							uint_10[2] = class3.uint_3;
							uint_10[3] = class3.uint_4;
							break;
						default:
							uint_10[0] = num20 - 4;
							uint_10[1] = class3.uint_2;
							uint_10[2] = class3.uint_3;
							uint_10[3] = class3.uint_4;
							break;
						}
					}
					class59_0[num18].struct8_0 = @struct;
					class59_0[num18].uint_2 = uint_10[0];
					class59_0[num18].uint_3 = uint_10[1];
					class59_0[num18].uint_4 = uint_10[2];
					class59_0[num18].uint_5 = uint_10[3];
					uint num21 = class59_0[num18].uint_8;
					b = interface7_0.imethod_3(-1);
					b2 = interface7_0.imethod_3((int)(0 - uint_10[0] - 1 - 1));
					num5 = uint_25 & uint_24;
					uint num22 = num21 + struct11_0[(@struct.uint_0 << 4) + num5].method_4() + class58_0.method_2(uint_25, interface7_0.imethod_3(-2)).method_4(!@struct.method_5(), b2, b);
					Class59 class4 = class59_0[num18 + 1];
					bool flag = false;
					if (num22 < class4.uint_8)
					{
						class4.uint_8 = num22;
						class4.uint_6 = num18;
						class4.method_0();
						flag = true;
					}
					num6 = num21 + struct11_0[(@struct.uint_0 << 4) + num5].method_5();
					num7 = num6 + struct11_1[@struct.uint_0].method_5();
					if (b2 == b && (class4.uint_6 >= num18 || class4.uint_0 != 0))
					{
						uint num23 = num7 + method_6(@struct, num5);
						if (num23 <= class4.uint_8)
						{
							class4.uint_8 = num23;
							class4.uint_6 = num18;
							class4.method_1();
							flag = true;
						}
					}
					uint val = interface7_0.imethod_5() + 1;
					val = Math.Min(4095 - num18, val);
					num = val;
					if (num < 2)
					{
						continue;
					}
					if (num > uint_20)
					{
						num = uint_20;
					}
					if (!flag && b2 != b)
					{
						uint num24 = Math.Min(val - 1, uint_20);
						uint num25 = interface7_0.imethod_4(0, uint_10[0], num24);
						if (num25 >= 2)
						{
							Class51.Struct8 struct8_ = @struct;
							struct8_.method_1();
							uint num26 = (uint_25 + 1) & uint_24;
							uint num27 = num22 + struct11_0[(struct8_.uint_0 << 4) + num26].method_5() + struct11_1[struct8_.uint_0].method_5();
							uint num28 = num18 + 1 + num25;
							while (num9 < num28)
							{
								class59_0[++num9].uint_8 = 268435455u;
							}
							uint num29 = num27 + method_8(0u, num25, struct8_, num26);
							Class59 class5 = class59_0[num28];
							if (num29 < class5.uint_8)
							{
								class5.uint_8 = num29;
								class5.uint_6 = num18 + 1;
								class5.uint_0 = 0u;
								class5.bool_0 = true;
								class5.bool_1 = false;
							}
						}
					}
					uint num30 = 2u;
					for (uint num31 = 0u; num31 < 4; num31++)
					{
						uint num32 = interface7_0.imethod_4(-1, uint_10[num31], num);
						if (num32 < 2)
						{
							continue;
						}
						uint num33 = num32;
						while (true)
						{
							if (num9 < num18 + num32)
							{
								class59_0[++num9].uint_8 = 268435455u;
								continue;
							}
							uint num34 = num7 + method_8(num31, num32, @struct, num5);
							Class59 class6 = class59_0[num18 + num32];
							if (num34 < class6.uint_8)
							{
								class6.uint_8 = num34;
								class6.uint_6 = num18;
								class6.uint_0 = num31;
								class6.bool_0 = false;
							}
							if (--num32 < 2)
							{
								break;
							}
						}
						num32 = num33;
						if (num31 == 0)
						{
							num30 = num32 + 1;
						}
						if (num32 >= val)
						{
							continue;
						}
						uint num35 = Math.Min(val - 1 - num32, uint_20);
						uint num36 = interface7_0.imethod_4((int)num32, uint_10[num31], num35);
						if (num36 >= 2)
						{
							Class51.Struct8 struct8_2 = @struct;
							struct8_2.method_3();
							uint num37 = (uint_25 + num32) & uint_24;
							uint num38 = num7 + method_8(num31, num32, @struct, num5) + struct11_0[(struct8_2.uint_0 << 4) + num37].method_4() + class58_0.method_2(uint_25 + num32, interface7_0.imethod_3((int)(num32 - 1 - 1))).method_4(bool_0: true, interface7_0.imethod_3((int)(num32 - 1 - (uint_10[num31] + 1))), interface7_0.imethod_3((int)(num32 - 1)));
							struct8_2.method_1();
							num37 = (uint_25 + num32 + 1) & uint_24;
							uint num39 = num38 + struct11_0[(struct8_2.uint_0 << 4) + num37].method_5() + struct11_1[struct8_2.uint_0].method_5();
							uint num40 = num32 + 1 + num36;
							while (num9 < num18 + num40)
							{
								class59_0[++num9].uint_8 = 268435455u;
							}
							uint num41 = num39 + method_8(0u, num36, struct8_2, num37);
							Class59 class7 = class59_0[num18 + num40];
							if (num41 < class7.uint_8)
							{
								class7.uint_8 = num41;
								class7.uint_6 = num18 + num32 + 1;
								class7.uint_0 = 0u;
								class7.bool_0 = true;
								class7.bool_1 = true;
								class7.uint_7 = num18;
								class7.uint_1 = num31;
							}
						}
					}
					if (uint_29 > num)
					{
						uint_29 = num;
						for (uint_28 = 0u; uint_29 > uint_6[uint_28]; uint_28 += 2)
						{
						}
						uint_6[uint_28] = uint_29;
						uint_28 += 2;
					}
					if (uint_29 < num30)
					{
						continue;
					}
					num14 = num6 + struct11_1[@struct.uint_0].method_4();
					while (num9 < num18 + uint_29)
					{
						class59_0[++num9].uint_8 = 268435455u;
					}
					uint num42;
					for (num42 = 0u; num30 > uint_6[num42]; num42 += 2)
					{
					}
					uint num43 = num30;
					while (true)
					{
						uint num44 = uint_6[num42 + 1];
						uint num45 = num14 + method_9(num44, num43, num5);
						Class59 class8 = class59_0[num18 + num43];
						if (num45 < class8.uint_8)
						{
							class8.uint_8 = num45;
							class8.uint_6 = num18;
							class8.uint_0 = num44 + 4;
							class8.bool_0 = false;
						}
						if (num43 == uint_6[num42])
						{
							if (num43 < val)
							{
								uint num46 = Math.Min(val - 1 - num43, uint_20);
								uint num47 = interface7_0.imethod_4((int)num43, num44, num46);
								if (num47 >= 2)
								{
									Class51.Struct8 struct8_3 = @struct;
									struct8_3.method_2();
									uint num48 = (uint_25 + num43) & uint_24;
									uint num49 = num45 + struct11_0[(struct8_3.uint_0 << 4) + num48].method_4() + class58_0.method_2(uint_25 + num43, interface7_0.imethod_3((int)(num43 - 1 - 1))).method_4(bool_0: true, interface7_0.imethod_3((int)(num43 - (num44 + 1) - 1)), interface7_0.imethod_3((int)(num43 - 1)));
									struct8_3.method_1();
									num48 = (uint_25 + num43 + 1) & uint_24;
									uint num50 = num49 + struct11_0[(struct8_3.uint_0 << 4) + num48].method_5() + struct11_1[struct8_3.uint_0].method_5();
									uint num51 = num43 + 1 + num47;
									while (num9 < num18 + num51)
									{
										class59_0[++num9].uint_8 = 268435455u;
									}
									num45 = num50 + method_8(0u, num47, struct8_3, num48);
									class8 = class59_0[num18 + num51];
									if (num45 < class8.uint_8)
									{
										class8.uint_8 = num45;
										class8.uint_6 = num18 + num43 + 1;
										class8.uint_0 = 0u;
										class8.bool_0 = true;
										class8.bool_1 = true;
										class8.uint_7 = num18;
										class8.uint_1 = num44 + 4;
									}
								}
							}
							num42 += 2;
							if (num42 == uint_28)
							{
								break;
							}
						}
						num43++;
					}
					continue;
				}
				return method_10(out uint_26, num18);
			}
			uint_19 = uint_28;
			uint_17 = uint_29;
			bool_1 = true;
			return method_10(out uint_26, num18);
		}

		private bool method_12(uint uint_25, uint uint_26)
		{
			if (uint_25 < 33554432)
			{
				return uint_26 >= uint_25 << 7;
			}
			return false;
		}

		private void method_13(uint uint_25)
		{
			if (bool_3)
			{
				struct11_0[(struct8_0.uint_0 << 4) + uint_25].method_2(class62_0, 1u);
				struct11_1[struct8_0.uint_0].method_2(class62_0, 0u);
				struct8_0.method_2();
				class57_0.method_7(class62_0, 0u, uint_25);
				uint num = Class51.smethod_0(2u);
				struct13_0[num].method_1(class62_0, 63u);
				class62_0.method_8(67108863u, 26);
				struct13_1.method_2(class62_0, 15u);
			}
		}

		private void method_14(uint uint_25)
		{
			method_16();
			method_13(uint_25 & uint_24);
			class62_0.method_3();
			class62_0.method_4();
		}

		public void method_15(out long long_1, out long long_2, out bool bool_4)
		{
			long_1 = 0L;
			long_2 = 0L;
			bool_4 = true;
			if (stream_0 != null)
			{
				interface7_0.imethod_0(stream_0);
				interface7_0.imethod_1();
				bool_2 = true;
				stream_0 = null;
			}
			if (bool_0)
			{
				return;
			}
			bool_0 = true;
			long num = long_0;
			if (long_0 == 0L)
			{
				if (interface7_0.imethod_5() == 0)
				{
					method_14((uint)long_0);
					return;
				}
				method_4(out var _, out var _);
				uint num2 = (uint)(int)long_0 & uint_24;
				struct11_0[(struct8_0.uint_0 << 4) + num2].method_2(class62_0, 0u);
				struct8_0.method_1();
				byte b = interface7_0.imethod_3((int)(0 - uint_12));
				class58_0.method_2((uint)long_0, byte_2).method_2(class62_0, b);
				byte_2 = b;
				uint_12--;
				long_0++;
			}
			if (interface7_0.imethod_5() == 0)
			{
				method_14((uint)long_0);
				return;
			}
			while (true)
			{
				uint uint_3;
				uint num3 = method_11((uint)long_0, out uint_3);
				uint num4 = (uint)(int)long_0 & uint_24;
				uint num5 = (struct8_0.uint_0 << 4) + num4;
				if (num3 != 1 || uint_3 != uint.MaxValue)
				{
					struct11_0[num5].method_2(class62_0, 1u);
					if (uint_3 < 4)
					{
						struct11_1[struct8_0.uint_0].method_2(class62_0, 1u);
						if (uint_3 == 0)
						{
							struct11_3[struct8_0.uint_0].method_2(class62_0, 0u);
							if (num3 == 1)
							{
								struct11_2[num5].method_2(class62_0, 0u);
							}
							else
							{
								struct11_2[num5].method_2(class62_0, 1u);
							}
						}
						else
						{
							struct11_3[struct8_0.uint_0].method_2(class62_0, 1u);
							if (uint_3 == 1)
							{
								struct11_4[struct8_0.uint_0].method_2(class62_0, 0u);
							}
							else
							{
								struct11_4[struct8_0.uint_0].method_2(class62_0, 1u);
								struct11_5[struct8_0.uint_0].method_2(class62_0, uint_3 - 2);
							}
						}
						if (num3 == 1)
						{
							struct8_0.method_4();
						}
						else
						{
							class57_1.method_7(class62_0, num3 - 2, num4);
							struct8_0.method_3();
						}
						uint num6 = uint_8[uint_3];
						if (uint_3 != 0)
						{
							for (uint num7 = uint_3; num7 >= 1; num7--)
							{
								uint_8[num7] = uint_8[num7 - 1];
							}
							uint_8[0] = num6;
						}
					}
					else
					{
						struct11_1[struct8_0.uint_0].method_2(class62_0, 0u);
						struct8_0.method_2();
						class57_0.method_7(class62_0, num3 - 2, num4);
						uint_3 -= 4;
						uint num8 = smethod_0(uint_3);
						uint num9 = Class51.smethod_0(num3);
						struct13_0[num9].method_1(class62_0, num8);
						if (num8 >= 4)
						{
							int num10 = (int)((num8 >> 1) - 1);
							uint num11 = (2 | (num8 & 1)) << num10;
							uint num12 = uint_3 - num11;
							if (num8 < 14)
							{
								Struct13.smethod_1(struct11_6, num11 - num8 - 1, class62_0, num10, num12);
							}
							else
							{
								class62_0.method_8(num12 >> 4, num10 - 4);
								struct13_1.method_2(class62_0, num12 & 0xFu);
								uint_13++;
							}
						}
						uint num13 = uint_3;
						for (uint num14 = 3u; num14 >= 1; num14--)
						{
							uint_8[num14] = uint_8[num14 - 1];
						}
						uint_8[0] = num13;
						uint_18++;
					}
					byte_2 = interface7_0.imethod_3((int)(num3 - 1 - uint_12));
				}
				else
				{
					struct11_0[num5].method_2(class62_0, 0u);
					byte b2 = interface7_0.imethod_3((int)(0 - uint_12));
					Class58.Struct10 @struct = class58_0.method_2((uint)long_0, byte_2);
					if (!struct8_0.method_5())
					{
						byte b3 = interface7_0.imethod_3((int)(0 - uint_8[0] - 1 - uint_12));
						@struct.method_3(class62_0, b3, b2);
					}
					else
					{
						@struct.method_2(class62_0, b2);
					}
					byte_2 = b2;
					struct8_0.method_1();
				}
				uint_12 -= num3;
				long_0 += num3;
				if (uint_12 == 0)
				{
					if (uint_18 >= 128)
					{
						method_21();
					}
					if (uint_13 >= 16)
					{
						method_22();
					}
					long_1 = long_0;
					long_2 = class62_0.method_10();
					if (interface7_0.imethod_5() == 0)
					{
						break;
					}
					if (long_0 - num >= 4096L)
					{
						bool_0 = false;
						bool_4 = false;
						return;
					}
				}
			}
			method_14((uint)long_0);
		}

		private void method_16()
		{
			if (interface7_0 != null && bool_2)
			{
				interface7_0.imethod_2();
				bool_2 = false;
			}
		}

		private void method_17(Stream stream_1)
		{
			class62_0.method_0(stream_1);
		}

		private void method_18()
		{
			class62_0.method_1();
		}

		private void method_19()
		{
			method_16();
			method_18();
		}

		private void method_20(Stream stream_1, Stream stream_2, long long_1, long long_2)
		{
			stream_0 = stream_1;
			bool_0 = false;
			method_1();
			method_17(stream_2);
			method_3();
			method_21();
			method_22();
			class57_0.method_3(uint_20 + 1 - 2);
			class57_0.method_6((uint)(1 << int_4));
			class57_1.method_3(uint_20 + 1 - 2);
			class57_1.method_6((uint)(1 << int_4));
			long_0 = 0L;
		}

		private void method_21()
		{
			for (uint num = 4u; num < 128; num++)
			{
				uint num2 = smethod_0(num);
				int num3 = (int)((num2 >> 1) - 1);
				uint num4 = (2 | (num2 & 1)) << num3;
				uint_11[num] = Struct13.smethod_0(struct11_6, num4 - num2 - 1, num3, num - num4);
			}
			for (uint num5 = 0u; num5 < 4; num5++)
			{
				Struct13 @struct = struct13_0[num5];
				uint num6 = num5 << 6;
				for (uint num7 = 0u; num7 < uint_16; num7++)
				{
					uint_7[num6 + num7] = @struct.method_3(num7);
				}
				for (uint num7 = 14u; num7 < uint_16; num7++)
				{
					uint_7[num6 + num7] += (num7 >> 1) - 1 - 4 << 6;
				}
				uint num8 = num5 * 128;
				uint num9;
				for (num9 = 0u; num9 < 4; num9++)
				{
					uint_5[num8 + num9] = uint_7[num6 + num9];
				}
				for (; num9 < 128; num9++)
				{
					uint_5[num8 + num9] = uint_7[num6 + smethod_0(num9)] + uint_11[num9];
				}
			}
			uint_18 = 0u;
		}

		private void method_22()
		{
			for (uint num = 0u; num < 16; num++)
			{
				uint_4[num] = struct13_1.method_4(num);
			}
			uint_13 = 0u;
		}

		private static int smethod_2(string string_1)
		{
			int num = 0;
			while (true)
			{
				if (num < string_0.Length)
				{
					if (string_1 == string_0[num])
					{
						break;
					}
					num++;
					continue;
				}
				return -1;
			}
			return num;
		}
	}
}
