using System;
using System.Globalization;
using Newtonsoft.Json.Bson;
using ns20;

namespace Newtonsoft.Json.Converters
{
	public class BsonObjectIdConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			BsonObjectId bsonObjectId = (BsonObjectId)value;
			BsonWriter bsonWriter = writer as BsonWriter;
			if (bsonWriter != null)
			{
				bsonWriter.WriteObjectId(bsonObjectId.Value);
			}
			else
			{
				writer.WriteValue(bsonObjectId.Value);
			}
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.JsonToken_0 != JsonToken.Bytes)
			{
				throw new JsonSerializationException("Expected Bytes but got {0}.".smethod_0(CultureInfo.InvariantCulture, reader.JsonToken_0));
			}
			byte[] value = (byte[])reader.Object_0;
			return new BsonObjectId(value);
		}

		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(BsonObjectId);
		}
	}
}
