using System;
using System.Collections.Generic;
using Triton.Game;
using Triton.Game.Mono;

namespace ns26
{
	internal class Class254<T> : MonoClass where T : struct
	{
		public int Int32_0 => method_11<int>("get_Count", Array.Empty<object>());

		internal Class254(IntPtr address)
			: base(TritonHs.MainAssemblyDir + "\\mscorlib.dll", "System.Collections.Generic", "Dictionary<" + typeof(T).FullName + ", " + typeof(string).FullName + ">")
		{
			base.Address = address;
			base.UInt32_0 = MonoClass.Class276_0.method_10(address, bool_0: true);
		}

		private Class263<T> method_24()
		{
			return method_14<Class263<T>>(Class275.string_0, Array.Empty<object>());
		}

		public Dictionary<T, string> method_25()
		{
			Dictionary<T, string> dictionary = new Dictionary<T, string>();
			Class263<T> @class = method_24();
			while (@class.method_26())
			{
				dictionary.Add(@class.Prop_0, @class.String_0);
			}
			@class.method_24();
			return dictionary;
		}
	}
}
