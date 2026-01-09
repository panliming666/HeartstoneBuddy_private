using System;
using ns16;

namespace Newtonsoft.Json.Serialization
{
	public class JsonStringContract : JsonPrimitiveContract
	{
		public JsonStringContract(Type underlyingType)
			: base(underlyingType)
		{
			enum15_0 = Enum15.String;
		}
	}
}
