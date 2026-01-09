using System;
using ns16;

namespace Newtonsoft.Json.Serialization
{
	public class JsonLinqContract : JsonContract
	{
		public JsonLinqContract(Type underlyingType)
			: base(underlyingType)
		{
			enum15_0 = Enum15.Linq;
		}
	}
}
