using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Serialization;
using ns20;

namespace Newtonsoft.Json.Converters
{
	public class KeyValuePairConverter : JsonConverter
	{
		private const string string_0 = "Key";

		private const string string_1 = "Value";

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			Type type = value.GetType();
			PropertyInfo property = type.GetProperty("Key");
			PropertyInfo property2 = type.GetProperty("Value");
			DefaultContractResolver defaultContractResolver = serializer.IContractResolver_0 as DefaultContractResolver;
			writer.WriteStartObject();
			writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName("Key") : "Key");
			serializer.Serialize(writer, Class195.smethod_23(property, value));
			writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName("Value") : "Value");
			serializer.Serialize(writer, Class195.smethod_23(property2, value));
			writer.WriteEndObject();
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			bool flag = Class195.smethod_10(objectType);
			if (reader.JsonToken_0 == JsonToken.Null)
			{
				if (!flag)
				{
					throw JsonSerializationException.smethod_1(reader, "Cannot convert null value to KeyValuePair.");
				}
				return null;
			}
			Type type = (flag ? Nullable.GetUnderlyingType(objectType) : objectType);
			IList<Type> genericArguments = type.GetGenericArguments();
			Type objectType2 = genericArguments[0];
			Type objectType3 = genericArguments[1];
			object obj = null;
			object obj2 = null;
			reader.Read();
			while (reader.JsonToken_0 == JsonToken.PropertyName)
			{
				string a = reader.Object_0.ToString();
				if (string.Equals(a, "Key", StringComparison.OrdinalIgnoreCase))
				{
					reader.Read();
					obj = serializer.Deserialize(reader, objectType2);
				}
				else if (string.Equals(a, "Value", StringComparison.OrdinalIgnoreCase))
				{
					reader.Read();
					obj2 = serializer.Deserialize(reader, objectType3);
				}
				else
				{
					reader.Skip();
				}
				reader.Read();
			}
			return Activator.CreateInstance(type, obj, obj2);
		}

		public override bool CanConvert(Type objectType)
		{
			Type type = (Class195.smethod_10(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType);
			if (type.smethod_12() && type.smethod_4())
			{
				return type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >);
			}
			return false;
		}
	}
}
