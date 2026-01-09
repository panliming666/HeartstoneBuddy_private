using System;
using System.Runtime.CompilerServices;
using ns16;

namespace Newtonsoft.Json.Serialization
{
	public class JsonISerializableContract : JsonContainerContract
	{
		[CompilerGenerated]
		private ObjectConstructor<object> objectConstructor_0;

		public ObjectConstructor<object> ISerializableCreator
		{
			[CompilerGenerated]
			get
			{
				return objectConstructor_0;
			}
			[CompilerGenerated]
			set
			{
				objectConstructor_0 = value;
			}
		}

		public JsonISerializableContract(Type underlyingType)
			: base(underlyingType)
		{
			enum15_0 = Enum15.Serializable;
		}
	}
}
