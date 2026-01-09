using System.Collections.ObjectModel;

namespace ns21
{
	internal class Class123 : KeyedCollection<string, Class124>
	{
		protected override string GetKeyForItem(Class124 item)
		{
			return item.String_0;
		}
	}
}
