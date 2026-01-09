using System.Collections;
using System.Collections.Generic;

namespace ns15
{
	internal class Class72 : Class71, IEnumerable<Class78>, IEnumerable
	{
		private readonly List<Class78> list_0 = new List<Class78>();

		public override Enum11 Enum11_0 => Enum11.Object;

		public void method_0(string string_0, Class71 class71_1)
		{
			list_0.Add(new Class78
			{
				Name = new Class75(string_0, includeLength: false),
				Class71_0 = class71_1
			});
			class71_1.Class71_0 = this;
		}

		public IEnumerator<Class78> GetEnumerator()
		{
			return list_0.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
