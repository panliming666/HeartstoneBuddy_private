using System.ComponentModel;
using System.Resources;

namespace Triton.Common.Localization
{
	public class LocalizedDescriptionAttribute : DescriptionAttribute
	{
		private readonly string string_0;

		private readonly ResourceManager resourceManager_0;

		public override string Description => resourceManager_0.GetString(string_0);

		public LocalizedDescriptionAttribute(string resourceName)
		{
			string_0 = resourceName;
			resourceManager_0 = Globalization.ResourceManager;
		}
	}
}
