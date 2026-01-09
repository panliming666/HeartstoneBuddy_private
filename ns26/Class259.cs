using System;
using System.Collections.Generic;
using Triton.Game;
using Triton.Game.Mono;

namespace ns26
{
	internal class Class259<T> : MonoClass where T : class
	{
		public int Int32_0 => method_11<int>("get_Count", Array.Empty<object>());

		internal Class259(IntPtr address)
			: base(TritonHs.MainAssemblyDir + "\\mscorlib.dll", "System.Collections.Generic", "Dictionary<" + typeof(string).FullName + ", " + typeof(T).FullName + ">")
		{
			base.Address = address;
			base.UInt32_0 = MonoClass.Class276_0.method_10(address, bool_0: true);
		}

		private Class268<T> method_24()
		{
			return method_14<Class268<T>>(Class275.string_0, Array.Empty<object>());
		}

		public Dictionary<string, T> method_25()
		{
			Dictionary<string, T> dictionary = new Dictionary<string, T>();
			Class268<T> @class = method_24();
			while (@class.method_26())
			{
				dictionary.Add(@class.String_0, @class.Prop_0);
			}
			@class.method_24();
			return dictionary;
		}
	}
}
