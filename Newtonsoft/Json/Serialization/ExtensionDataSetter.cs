using Newtonsoft.Json.Linq;

namespace Newtonsoft.Json.Serialization
{
	public delegate void ExtensionDataSetter(object o, string key, JToken value);
}
