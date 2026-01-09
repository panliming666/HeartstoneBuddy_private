using System.Collections;
using System.Collections.Generic;

namespace ns15
{
	internal class Class73 : Class71, IEnumerable<Class71>, IEnumerable
	{
		private readonly List<Class71> list_0 = new List<Class71>();

		public override Enum11 Enum11_0 => Enum11.Array;

		public void method_0(Class71 class71_1)
		{
			list_0.Add(class71_1);
			class71_1.Class71_0 = this;
		}

		public IEnumerator<Class71> GetEnumerator()
		{
			return list_0.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
