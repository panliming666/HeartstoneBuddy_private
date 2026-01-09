using System.Collections.ObjectModel;

namespace ns20
{
	internal class Class189<T> : KeyedCollection<string, Class188<T>> where T : struct
	{
		protected override string GetKeyForItem(Class188<T> item)
		{
			return item.Name;
		}
	}
}
