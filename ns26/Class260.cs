using System;
using System.Collections.Generic;
using Triton.Game;
using Triton.Game.Mono;

namespace ns26
{
	internal class Class260<T> : MonoClass where T : struct
	{
		public int Int32_0 => method_11<int>("get_Count", Array.Empty<object>());

		internal Class260(IntPtr address)
			: base(TritonHs.MainAssemblyDir + "\\mscorlib.dll", "System.Collections.Generic", "Dictionary<" + typeof(string).FullName + ", " + typeof(T).FullName + ">")
		{
			base.Address = address;
			base.UInt32_0 = MonoClass.Class276_0.method_10(address, bool_0: true);
		}

		private Class269<T> method_24()
		{
			return method_14<Class269<T>>(Class275.string_0, Array.Empty<object>());
		}

		public Dictionary<string, T> method_25()
		{
			Dictionary<string, T> dictionary = new Dictionary<string, T>();
			Class269<T> @class = method_24();
			while (@class.method_26())
			{
				dictionary.Add(@class.String_0, @class.Prop_0);
			}
			@class.method_24();
			return dictionary;
		}
	}
}
