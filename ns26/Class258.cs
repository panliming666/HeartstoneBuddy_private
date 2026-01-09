using System;
using System.Collections.Generic;
using Triton.Game;
using Triton.Game.Mono;

namespace ns26
{
	internal class Class258 : MonoClass
	{
		public int Int32_0 => method_11<int>("get_Count", Array.Empty<object>());

		internal Class258(IntPtr address)
			: base(TritonHs.MainAssemblyDir + "\\mscorlib.dll", "System.Collections.Generic", "Dictionary<" + typeof(string).FullName + ", " + typeof(string).FullName + ">")
		{
			base.Address = address;
			base.UInt32_0 = MonoClass.Class276_0.method_10(address, bool_0: true);
		}

		private Class267 method_24()
		{
			return method_14<Class267>(Class275.string_0, Array.Empty<object>());
		}

		public Dictionary<string, string> method_25()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Class267 @class = method_24();
			while (@class.method_26())
			{
				dictionary.Add(@class.String_0, @class.String_1);
			}
			@class.method_24();
			return dictionary;
		}
	}
}
