using System;
using System.Collections.Generic;
using Triton.Game;
using Triton.Game.Mono;

namespace ns26
{
	internal class Class249 : MonoClass
	{
		public int Int32_0 => method_17();

		internal Class249(IntPtr address)
			: base(TritonHs.MainAssemblyDir + "\\mscorlib.dll", "System.Array", "Array<" + typeof(string).FullName + ">")
		{
			base.Address = address;
			base.UInt32_0 = MonoClass.Class276_0.method_10(address, bool_0: true);
		}

		public string method_24(int int_1)
		{
			return method_23(int_1);
		}

		public List<string> method_25()
		{
			List<string> list = new List<string>();
			int int32_ = Int32_0;
			for (int i = 0; i < int32_; i++)
			{
				list.Add(method_24(i));
			}
			return list;
		}
	}
}
