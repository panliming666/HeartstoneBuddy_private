using ns20;

namespace Newtonsoft.Json.Serialization
{
	public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
	{
		public CamelCasePropertyNamesContractResolver()
			: base(shareCache: true)
		{
		}

		protected internal override string ResolvePropertyName(string propertyName)
		{
			return Class199.smethod_10(propertyName);
		}
	}
}
