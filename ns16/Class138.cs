using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using ns18;
using ns20;

namespace ns16
{
	internal class Class138 : Class136
	{
		private JsonContract jsonContract_0;

		private readonly List<object> list_0 = new List<object>();

		private Class113 class113_0;

		public Class138(JsonSerializer serializer)
			: base(serializer)
		{
		}

		public void method_3(JsonWriter jsonWriter_0, object object_0, Type type_0)
		{
			if (jsonWriter_0 == null)
			{
				throw new ArgumentNullException("jsonWriter");
			}
			if (type_0 != null)
			{
				jsonContract_0 = jsonSerializer_0.icontractResolver_0.ResolveContract(type_0);
			}
			method_7(jsonWriter_0, object_0, method_5(object_0), null, null, null);
		}

		private Class113 method_4()
		{
			if (class113_0 == null)
			{
				class113_0 = new Class113(this);
			}
			return class113_0;
		}

		private JsonContract method_5(object object_0)
		{
			if (object_0 == null)
			{
				return null;
			}
			return jsonSerializer_0.icontractResolver_0.ResolveContract(object_0.GetType());
		}

		private void method_6(JsonWriter jsonWriter_0, object object_0, JsonPrimitiveContract jsonPrimitiveContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			if (jsonPrimitiveContract_0.Enum17_0 == Enum17.Bytes && method_33(TypeNameHandling.Objects, jsonPrimitiveContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1))
			{
				jsonWriter_0.WriteStartObject();
				method_21(jsonWriter_0, jsonPrimitiveContract_0.CreatedType);
				jsonWriter_0.WritePropertyName("$value", escape: false);
				JsonWriter.smethod_3(jsonWriter_0, jsonPrimitiveContract_0.Enum17_0, object_0);
				jsonWriter_0.WriteEndObject();
			}
			else
			{
				JsonWriter.smethod_3(jsonWriter_0, jsonPrimitiveContract_0.Enum17_0, object_0);
			}
		}

		private void method_7(JsonWriter jsonWriter_0, object object_0, JsonContract jsonContract_1, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			if (object_0 == null)
			{
				jsonWriter_0.WriteNull();
				return;
			}
			JsonConverter jsonConverter;
			if (((jsonConverter = jsonProperty_0?.Converter) != null || (jsonConverter = jsonProperty_1?.ItemConverter) != null || (jsonConverter = jsonContainerContract_0?.ItemConverter) != null || (jsonConverter = jsonContract_1.Converter) != null || (jsonConverter = jsonSerializer_0.method_2(jsonContract_1.UnderlyingType)) != null || (jsonConverter = jsonContract_1.JsonConverter_0) != null) && jsonConverter.CanWrite)
			{
				method_25(jsonWriter_0, jsonConverter, object_0, jsonContract_1, jsonContainerContract_0, jsonProperty_1);
				return;
			}
			switch (jsonContract_1.enum15_0)
			{
			case Enum15.Object:
				method_17(jsonWriter_0, object_0, (JsonObjectContract)jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				break;
			case Enum15.Array:
			{
				JsonArrayContract jsonArrayContract = (JsonArrayContract)jsonContract_1;
				if (!jsonArrayContract.IsMultidimensionalArray)
				{
					method_26(jsonWriter_0, (IEnumerable)object_0, jsonArrayContract, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				}
				else
				{
					method_27(jsonWriter_0, (Array)object_0, jsonArrayContract, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				}
				break;
			}
			case Enum15.Primitive:
				method_6(jsonWriter_0, object_0, (JsonPrimitiveContract)jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				break;
			case Enum15.String:
				method_14(jsonWriter_0, object_0, (JsonStringContract)jsonContract_1);
				break;
			case Enum15.Dictionary:
			{
				JsonDictionaryContract jsonDictionaryContract = (JsonDictionaryContract)jsonContract_1;
				method_34(jsonWriter_0, (object_0 is IDictionary) ? ((IDictionary)object_0) : jsonDictionaryContract.method_5(object_0), jsonDictionaryContract, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				break;
			}
			case Enum15.Dynamic:
				method_31(jsonWriter_0, (IDynamicMetaObjectProvider)object_0, (JsonDynamicContract)jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				break;
			case Enum15.Serializable:
				method_30(jsonWriter_0, (ISerializable)object_0, (JsonISerializableContract)jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				break;
			case Enum15.Linq:
				((JToken)object_0).WriteTo(jsonWriter_0, jsonSerializer_0.JsonConverterCollection_0.ToArray());
				break;
			}
		}

		private bool? method_8(JsonContract jsonContract_1, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			bool? result = null;
			if (jsonProperty_0 != null)
			{
				result = jsonProperty_0.IsReference;
			}
			if (!result.HasValue && jsonProperty_1 != null)
			{
				result = jsonProperty_1.ItemIsReference;
			}
			if (!result.HasValue && jsonContainerContract_0 != null)
			{
				result = jsonContainerContract_0.ItemIsReference;
			}
			if (!result.HasValue)
			{
				result = jsonContract_1.IsReference;
			}
			return result;
		}

		private bool method_9(object object_0, JsonProperty jsonProperty_0, JsonContract jsonContract_1, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			if (object_0 == null)
			{
				return false;
			}
			if (jsonContract_1.enum15_0 != Enum15.Primitive && jsonContract_1.enum15_0 != Enum15.String)
			{
				bool? flag = method_8(jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
				if (!flag.HasValue)
				{
					flag = ((jsonContract_1.enum15_0 != Enum15.Array) ? new bool?(method_23(jsonSerializer_0.preserveReferencesHandling_0, PreserveReferencesHandling.Objects)) : new bool?(method_23(jsonSerializer_0.preserveReferencesHandling_0, PreserveReferencesHandling.Arrays)));
				}
				if (!flag.Value)
				{
					return false;
				}
				return jsonSerializer_0.method_1().IsReferenced(this, object_0);
			}
			return false;
		}

		private bool method_10(object object_0, JsonProperty jsonProperty_0)
		{
			if (jsonProperty_0.NullValueHandling.GetValueOrDefault(jsonSerializer_0.nullValueHandling_0) == NullValueHandling.Ignore && object_0 == null)
			{
				return false;
			}
			if (method_22(jsonProperty_0.DefaultValueHandling.GetValueOrDefault(jsonSerializer_0.defaultValueHandling_0), DefaultValueHandling.Ignore) && Class194.smethod_0(object_0, jsonProperty_0.method_1()))
			{
				return false;
			}
			return true;
		}

		private bool method_11(JsonWriter jsonWriter_0, object object_0, JsonProperty jsonProperty_0, JsonContract jsonContract_1, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			if (object_0 != null && jsonContract_1.enum15_0 != Enum15.Primitive && jsonContract_1.enum15_0 != Enum15.String)
			{
				ReferenceLoopHandling? referenceLoopHandling = null;
				if (jsonProperty_0 != null)
				{
					referenceLoopHandling = jsonProperty_0.ReferenceLoopHandling;
				}
				if (!referenceLoopHandling.HasValue && jsonProperty_1 != null)
				{
					referenceLoopHandling = jsonProperty_1.ItemReferenceLoopHandling;
				}
				if (!referenceLoopHandling.HasValue && jsonContainerContract_0 != null)
				{
					referenceLoopHandling = jsonContainerContract_0.ItemReferenceLoopHandling;
				}
				if (list_0.IndexOf(object_0) != -1)
				{
					string text = "Self referencing loop detected";
					if (jsonProperty_0 != null)
					{
						text += " for property '{0}'".smethod_0(CultureInfo.InvariantCulture, jsonProperty_0.PropertyName);
					}
					text += " with type '{0}'.".smethod_0(CultureInfo.InvariantCulture, object_0.GetType());
					switch (referenceLoopHandling.GetValueOrDefault(jsonSerializer_0.referenceLoopHandling_0))
					{
					case ReferenceLoopHandling.Error:
						throw JsonSerializationException.smethod_3(null, jsonWriter_0.String_0, text, null);
					case ReferenceLoopHandling.Ignore:
						if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
						{
							itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, text + ". Skipping serializing self referenced value."), null);
						}
						return false;
					case ReferenceLoopHandling.Serialize:
						if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
						{
							itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, text + ". Serializing self referenced value."), null);
						}
						return true;
					}
				}
				return true;
			}
			return true;
		}

		private void method_12(JsonWriter jsonWriter_0, object object_0)
		{
			string text = method_13(jsonWriter_0, object_0);
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Info)
			{
				itraceWriter_0.Trace(TraceLevel.Info, Struct25.smethod_2(null, jsonWriter_0.Path, "Writing object reference to Id '{0}' for {1}.".smethod_1(CultureInfo.InvariantCulture, text, object_0.GetType())), null);
			}
			jsonWriter_0.WriteStartObject();
			jsonWriter_0.WritePropertyName("$ref", escape: false);
			jsonWriter_0.WriteValue(text);
			jsonWriter_0.WriteEndObject();
		}

		private string method_13(JsonWriter jsonWriter_0, object object_0)
		{
			try
			{
				return jsonSerializer_0.method_1().GetReference(this, object_0);
			}
			catch (Exception exception_)
			{
				throw JsonSerializationException.smethod_3(null, jsonWriter_0.String_0, "Error writing object reference for '{0}'.".smethod_0(CultureInfo.InvariantCulture, object_0.GetType()), exception_);
			}
		}

		internal static bool smethod_0(object object_0, Type type_0, out string string_0)
		{
			TypeConverter typeConverter = Class182.smethod_13(type_0);
			if (typeConverter != null && !(typeConverter is ComponentConverter) && typeConverter.GetType() != typeof(TypeConverter) && typeConverter.CanConvertTo(typeof(string)))
			{
				string_0 = typeConverter.ConvertToInvariantString(object_0);
				return true;
			}
			if (object_0 is Type)
			{
				string_0 = ((Type)object_0).AssemblyQualifiedName;
				return true;
			}
			string_0 = null;
			return false;
		}

		private void method_14(JsonWriter jsonWriter_0, object object_0, JsonStringContract jsonStringContract_0)
		{
			method_15(jsonWriter_0, jsonStringContract_0, object_0);
			smethod_0(object_0, jsonStringContract_0.UnderlyingType, out var string_);
			jsonWriter_0.WriteValue(string_);
			method_16(jsonWriter_0, jsonStringContract_0, object_0);
		}

		private void method_15(JsonWriter jsonWriter_0, JsonContract jsonContract_1, object object_0)
		{
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Info)
			{
				itraceWriter_0.Trace(TraceLevel.Info, Struct25.smethod_2(null, jsonWriter_0.Path, "Started serializing {0}".smethod_0(CultureInfo.InvariantCulture, jsonContract_1.UnderlyingType)), null);
			}
			jsonContract_1.method_0(object_0, jsonSerializer_0.streamingContext_0);
		}

		private void method_16(JsonWriter jsonWriter_0, JsonContract jsonContract_1, object object_0)
		{
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Info)
			{
				itraceWriter_0.Trace(TraceLevel.Info, Struct25.smethod_2(null, jsonWriter_0.Path, "Finished serializing {0}".smethod_0(CultureInfo.InvariantCulture, jsonContract_1.UnderlyingType)), null);
			}
			jsonContract_1.method_1(object_0, jsonSerializer_0.streamingContext_0);
		}

		private void method_17(JsonWriter jsonWriter_0, object object_0, JsonObjectContract jsonObjectContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			method_15(jsonWriter_0, jsonObjectContract_0, object_0);
			list_0.Add(object_0);
			method_19(jsonWriter_0, object_0, jsonObjectContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			int top = jsonWriter_0.Top;
			for (int i = 0; i < jsonObjectContract_0.Properties.Count; i++)
			{
				JsonProperty jsonProperty = jsonObjectContract_0.Properties[i];
				try
				{
					if (method_18(jsonWriter_0, object_0, jsonObjectContract_0, jsonProperty_0, jsonProperty, out var jsonContract_, out var object_))
					{
						jsonProperty.method_2(jsonWriter_0);
						method_7(jsonWriter_0, object_, jsonContract_, jsonProperty, jsonObjectContract_0, jsonProperty_0);
					}
				}
				catch (Exception exception_)
				{
					if (!method_2(object_0, jsonObjectContract_0, jsonProperty.PropertyName, null, jsonWriter_0.String_0, exception_))
					{
						throw;
					}
					method_36(jsonWriter_0, top);
				}
			}
			jsonWriter_0.WriteEndObject();
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonObjectContract_0, object_0);
		}

		private bool method_18(JsonWriter jsonWriter_0, object object_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_0, JsonProperty jsonProperty_1, out JsonContract jsonContract_1, out object object_1)
		{
			if (!jsonProperty_1.Ignored && jsonProperty_1.Readable && method_37(jsonWriter_0, jsonProperty_1, object_0) && method_38(jsonWriter_0, jsonProperty_1, object_0))
			{
				if (jsonProperty_1.JsonContract_0 == null)
				{
					jsonProperty_1.JsonContract_0 = jsonSerializer_0.icontractResolver_0.ResolveContract(jsonProperty_1.PropertyType);
				}
				object_1 = jsonProperty_1.ValueProvider.GetValue(object_0);
				jsonContract_1 = (jsonProperty_1.JsonContract_0.bool_2 ? jsonProperty_1.JsonContract_0 : method_5(object_1));
				if (method_10(object_1, jsonProperty_1))
				{
					if (method_9(object_1, jsonProperty_1, jsonContract_1, jsonContainerContract_0, jsonProperty_0))
					{
						jsonProperty_1.method_2(jsonWriter_0);
						method_12(jsonWriter_0, object_1);
						return false;
					}
					if (!method_11(jsonWriter_0, object_1, jsonProperty_1, jsonContract_1, jsonContainerContract_0, jsonProperty_0))
					{
						return false;
					}
					if (object_1 == null)
					{
						JsonObjectContract jsonObjectContract = jsonContainerContract_0 as JsonObjectContract;
						Required required = jsonProperty_1.nullable_0 ?? jsonObjectContract?.ItemRequired ?? Required.Default;
						if (required == Required.Always)
						{
							throw JsonSerializationException.smethod_3(null, jsonWriter_0.String_0, "Cannot write a null value for property '{0}'. Property requires a value.".smethod_0(CultureInfo.InvariantCulture, jsonProperty_1.PropertyName), null);
						}
					}
					return true;
				}
			}
			jsonContract_1 = null;
			object_1 = null;
			return false;
		}

		private void method_19(JsonWriter jsonWriter_0, object object_0, JsonContract jsonContract_1, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			jsonWriter_0.WriteStartObject();
			if (method_8(jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1) ?? method_23(jsonSerializer_0.preserveReferencesHandling_0, PreserveReferencesHandling.Objects))
			{
				method_20(jsonWriter_0, jsonContract_1.UnderlyingType, object_0);
			}
			if (method_33(TypeNameHandling.Objects, jsonContract_1, jsonProperty_0, jsonContainerContract_0, jsonProperty_1))
			{
				method_21(jsonWriter_0, jsonContract_1.UnderlyingType);
			}
		}

		private void method_20(JsonWriter jsonWriter_0, Type type_0, object object_0)
		{
			string text = method_13(jsonWriter_0, object_0);
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
			{
				itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, "Writing object reference Id '{0}' for {1}.".smethod_1(CultureInfo.InvariantCulture, text, type_0)), null);
			}
			jsonWriter_0.WritePropertyName("$id", escape: false);
			jsonWriter_0.WriteValue(text);
		}

		private void method_21(JsonWriter jsonWriter_0, Type type_0)
		{
			string text = Class195.smethod_4(type_0, jsonSerializer_0.formatterAssemblyStyle_0, jsonSerializer_0.serializationBinder_0);
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
			{
				itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, "Writing type name '{0}' for {1}.".smethod_1(CultureInfo.InvariantCulture, text, type_0)), null);
			}
			jsonWriter_0.WritePropertyName("$type", escape: false);
			jsonWriter_0.WriteValue(text);
		}

		private bool method_22(DefaultValueHandling defaultValueHandling_0, DefaultValueHandling defaultValueHandling_1)
		{
			return (defaultValueHandling_0 & defaultValueHandling_1) == defaultValueHandling_1;
		}

		private bool method_23(PreserveReferencesHandling preserveReferencesHandling_0, PreserveReferencesHandling preserveReferencesHandling_1)
		{
			return (preserveReferencesHandling_0 & preserveReferencesHandling_1) == preserveReferencesHandling_1;
		}

		private bool method_24(TypeNameHandling typeNameHandling_0, TypeNameHandling typeNameHandling_1)
		{
			return (typeNameHandling_0 & typeNameHandling_1) == typeNameHandling_1;
		}

		private void method_25(JsonWriter jsonWriter_0, JsonConverter jsonConverter_0, object object_0, JsonContract jsonContract_1, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_0)
		{
			if (method_9(object_0, null, jsonContract_1, jsonContainerContract_0, jsonProperty_0))
			{
				method_12(jsonWriter_0, object_0);
			}
			else if (method_11(jsonWriter_0, object_0, null, jsonContract_1, jsonContainerContract_0, jsonProperty_0))
			{
				list_0.Add(object_0);
				if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Info)
				{
					itraceWriter_0.Trace(TraceLevel.Info, Struct25.smethod_2(null, jsonWriter_0.Path, "Started serializing {0} with converter {1}.".smethod_1(CultureInfo.InvariantCulture, object_0.GetType(), jsonConverter_0.GetType())), null);
				}
				jsonConverter_0.WriteJson(jsonWriter_0, object_0, method_4());
				if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Info)
				{
					itraceWriter_0.Trace(TraceLevel.Info, Struct25.smethod_2(null, jsonWriter_0.Path, "Finished serializing {0} with converter {1}.".smethod_1(CultureInfo.InvariantCulture, object_0.GetType(), jsonConverter_0.GetType())), null);
				}
				list_0.RemoveAt(list_0.Count - 1);
			}
		}

		private void method_26(JsonWriter jsonWriter_0, IEnumerable ienumerable_0, JsonArrayContract jsonArrayContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			Interface15 @interface = ienumerable_0 as Interface15;
			object obj = ((@interface != null) ? @interface.Object_0 : ienumerable_0);
			method_15(jsonWriter_0, jsonArrayContract_0, obj);
			list_0.Add(obj);
			bool flag = method_29(jsonWriter_0, obj, jsonArrayContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			jsonWriter_0.WriteStartArray();
			int top = jsonWriter_0.Top;
			int num = 0;
			foreach (object item in ienumerable_0)
			{
				try
				{
					JsonContract jsonContract_ = jsonArrayContract_0.JsonContract_1 ?? method_5(item);
					if (method_9(item, null, jsonContract_, jsonArrayContract_0, jsonProperty_0))
					{
						method_12(jsonWriter_0, item);
					}
					else if (method_11(jsonWriter_0, item, null, jsonContract_, jsonArrayContract_0, jsonProperty_0))
					{
						method_7(jsonWriter_0, item, jsonContract_, null, jsonArrayContract_0, jsonProperty_0);
					}
				}
				catch (Exception exception_)
				{
					if (!method_2(obj, jsonArrayContract_0, num, null, jsonWriter_0.String_0, exception_))
					{
						throw;
					}
					method_36(jsonWriter_0, top);
				}
				finally
				{
					num++;
				}
			}
			jsonWriter_0.WriteEndArray();
			if (flag)
			{
				jsonWriter_0.WriteEndObject();
			}
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonArrayContract_0, obj);
		}

		private void method_27(JsonWriter jsonWriter_0, Array array_0, JsonArrayContract jsonArrayContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			method_15(jsonWriter_0, jsonArrayContract_0, array_0);
			list_0.Add(array_0);
			bool flag = method_29(jsonWriter_0, array_0, jsonArrayContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			method_28(jsonWriter_0, array_0, jsonArrayContract_0, jsonProperty_0, jsonWriter_0.Top, new int[0]);
			if (flag)
			{
				jsonWriter_0.WriteEndObject();
			}
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonArrayContract_0, array_0);
		}

		private void method_28(JsonWriter jsonWriter_0, Array array_0, JsonArrayContract jsonArrayContract_0, JsonProperty jsonProperty_0, int int_0, int[] int_1)
		{
			int num = int_1.Length;
			int[] array = new int[num + 1];
			for (int i = 0; i < num; i++)
			{
				array[i] = int_1[i];
			}
			jsonWriter_0.WriteStartArray();
			for (int j = 0; j < array_0.GetLength(num); j++)
			{
				array[num] = j;
				if (array.Length == array_0.Rank)
				{
					object value = array_0.GetValue(array);
					try
					{
						JsonContract jsonContract_ = jsonArrayContract_0.JsonContract_1 ?? method_5(value);
						if (method_9(value, null, jsonContract_, jsonArrayContract_0, jsonProperty_0))
						{
							method_12(jsonWriter_0, value);
						}
						else if (method_11(jsonWriter_0, value, null, jsonContract_, jsonArrayContract_0, jsonProperty_0))
						{
							method_7(jsonWriter_0, value, jsonContract_, null, jsonArrayContract_0, jsonProperty_0);
						}
					}
					catch (Exception exception_)
					{
						if (!method_2(array_0, jsonArrayContract_0, j, null, jsonWriter_0.String_0, exception_))
						{
							throw;
						}
						method_36(jsonWriter_0, int_0 + 1);
					}
				}
				else
				{
					method_28(jsonWriter_0, array_0, jsonArrayContract_0, jsonProperty_0, int_0 + 1, array);
				}
			}
			jsonWriter_0.WriteEndArray();
		}

		private bool method_29(JsonWriter jsonWriter_0, object object_0, JsonArrayContract jsonArrayContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			bool flag = method_8(jsonArrayContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1) ?? method_23(jsonSerializer_0.preserveReferencesHandling_0, PreserveReferencesHandling.Arrays);
			bool flag2 = method_33(TypeNameHandling.Arrays, jsonArrayContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			bool result;
			if (result = flag || flag2)
			{
				jsonWriter_0.WriteStartObject();
				if (flag)
				{
					method_20(jsonWriter_0, jsonArrayContract_0.UnderlyingType, object_0);
				}
				if (flag2)
				{
					method_21(jsonWriter_0, object_0.GetType());
				}
				jsonWriter_0.WritePropertyName("$values", escape: false);
			}
			if (jsonArrayContract_0.JsonContract_0 == null)
			{
				jsonArrayContract_0.JsonContract_0 = jsonSerializer_0.icontractResolver_0.ResolveContract(jsonArrayContract_0.CollectionItemType ?? typeof(object));
			}
			return result;
		}

		[SecuritySafeCritical]
		private void method_30(JsonWriter jsonWriter_0, ISerializable iserializable_0, JsonISerializableContract jsonISerializableContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			if (!Class140.Boolean_1)
			{
				throw JsonSerializationException.smethod_3(null, jsonWriter_0.String_0, "Type '{0}' implements ISerializable but cannot be serialized using the ISerializable interface because the current application is not fully trusted and ISerializable can expose secure data.\r\nTo fix this error either change the environment to be fully trusted, change the application to not deserialize the type, add JsonObjectAttribute to the type or change the JsonSerializer setting ContractResolver to use a new DefaultContractResolver with IgnoreSerializableInterface set to true.".smethod_0(CultureInfo.InvariantCulture, iserializable_0.GetType()), null);
			}
			method_15(jsonWriter_0, jsonISerializableContract_0, iserializable_0);
			list_0.Add(iserializable_0);
			method_19(jsonWriter_0, iserializable_0, jsonISerializableContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			SerializationInfo serializationInfo = new SerializationInfo(jsonISerializableContract_0.UnderlyingType, new FormatterConverter());
			iserializable_0.GetObjectData(serializationInfo, jsonSerializer_0.streamingContext_0);
			SerializationInfoEnumerator enumerator = serializationInfo.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SerializationEntry current = enumerator.Current;
				JsonContract jsonContract_ = method_5(current.Value);
				if (method_11(jsonWriter_0, current.Value, null, jsonContract_, jsonISerializableContract_0, jsonProperty_0))
				{
					jsonWriter_0.WritePropertyName(current.Name);
					method_7(jsonWriter_0, current.Value, jsonContract_, null, jsonISerializableContract_0, jsonProperty_0);
				}
			}
			jsonWriter_0.WriteEndObject();
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonISerializableContract_0, iserializable_0);
		}

		private void method_31(JsonWriter jsonWriter_0, IDynamicMetaObjectProvider idynamicMetaObjectProvider_0, JsonDynamicContract jsonDynamicContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			method_15(jsonWriter_0, jsonDynamicContract_0, idynamicMetaObjectProvider_0);
			list_0.Add(idynamicMetaObjectProvider_0);
			method_19(jsonWriter_0, idynamicMetaObjectProvider_0, jsonDynamicContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			int top = jsonWriter_0.Top;
			for (int i = 0; i < jsonDynamicContract_0.Properties.Count; i++)
			{
				JsonProperty jsonProperty = jsonDynamicContract_0.Properties[i];
				if (!jsonProperty.HasMemberAttribute)
				{
					continue;
				}
				try
				{
					if (method_18(jsonWriter_0, idynamicMetaObjectProvider_0, jsonDynamicContract_0, jsonProperty_0, jsonProperty, out var jsonContract_, out var object_))
					{
						jsonProperty.method_2(jsonWriter_0);
						method_7(jsonWriter_0, object_, jsonContract_, jsonProperty, jsonDynamicContract_0, jsonProperty_0);
					}
				}
				catch (Exception exception_)
				{
					if (!method_2(idynamicMetaObjectProvider_0, jsonDynamicContract_0, jsonProperty.PropertyName, null, jsonWriter_0.String_0, exception_))
					{
						throw;
					}
					method_36(jsonWriter_0, top);
				}
			}
			foreach (string item in idynamicMetaObjectProvider_0.smethod_0())
			{
				if (!jsonDynamicContract_0.method_5(idynamicMetaObjectProvider_0, item, out var object_2))
				{
					continue;
				}
				try
				{
					JsonContract jsonContract_2 = method_5(object_2);
					if (method_32(object_2) && method_11(jsonWriter_0, object_2, null, jsonContract_2, jsonDynamicContract_0, jsonProperty_0))
					{
						string name = ((jsonDynamicContract_0.PropertyNameResolver != null) ? jsonDynamicContract_0.PropertyNameResolver(item) : item);
						jsonWriter_0.WritePropertyName(name);
						method_7(jsonWriter_0, object_2, jsonContract_2, null, jsonDynamicContract_0, jsonProperty_0);
					}
				}
				catch (Exception exception_2)
				{
					if (!method_2(idynamicMetaObjectProvider_0, jsonDynamicContract_0, item, null, jsonWriter_0.String_0, exception_2))
					{
						throw;
					}
					method_36(jsonWriter_0, top);
				}
			}
			jsonWriter_0.WriteEndObject();
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonDynamicContract_0, idynamicMetaObjectProvider_0);
		}

		private bool method_32(object object_0)
		{
			if (jsonSerializer_0.nullValueHandling_0 == NullValueHandling.Ignore && object_0 == null)
			{
				return false;
			}
			if (method_22(jsonSerializer_0.defaultValueHandling_0, DefaultValueHandling.Ignore) && (object_0 == null || Class194.smethod_0(object_0, Class195.smethod_41(object_0.GetType()))))
			{
				return false;
			}
			return true;
		}

		private bool method_33(TypeNameHandling typeNameHandling_0, JsonContract jsonContract_1, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			TypeNameHandling typeNameHandling_ = jsonProperty_0?.TypeNameHandling ?? jsonProperty_1?.ItemTypeNameHandling ?? jsonContainerContract_0?.ItemTypeNameHandling ?? jsonSerializer_0.typeNameHandling_0;
			if (method_24(typeNameHandling_, typeNameHandling_0))
			{
				return true;
			}
			if (method_24(typeNameHandling_, TypeNameHandling.Auto))
			{
				if (jsonProperty_0 != null)
				{
					if (jsonContract_1.UnderlyingType != jsonProperty_0.JsonContract_0.CreatedType)
					{
						return true;
					}
				}
				else if (jsonContainerContract_0 != null)
				{
					if (jsonContainerContract_0.JsonContract_0 == null || jsonContract_1.UnderlyingType != jsonContainerContract_0.JsonContract_0.CreatedType)
					{
						return true;
					}
				}
				else if (jsonContract_0 != null && list_0.Count == 1 && jsonContract_1.UnderlyingType != jsonContract_0.CreatedType)
				{
					return true;
				}
			}
			return false;
		}

		private void method_34(JsonWriter jsonWriter_0, IDictionary idictionary_0, JsonDictionaryContract jsonDictionaryContract_0, JsonProperty jsonProperty_0, JsonContainerContract jsonContainerContract_0, JsonProperty jsonProperty_1)
		{
			Interface16 @interface = idictionary_0 as Interface16;
			object obj = ((@interface != null) ? @interface.Object_0 : idictionary_0);
			method_15(jsonWriter_0, jsonDictionaryContract_0, obj);
			list_0.Add(obj);
			method_19(jsonWriter_0, obj, jsonDictionaryContract_0, jsonProperty_0, jsonContainerContract_0, jsonProperty_1);
			if (jsonDictionaryContract_0.JsonContract_0 == null)
			{
				jsonDictionaryContract_0.JsonContract_0 = jsonSerializer_0.icontractResolver_0.ResolveContract(jsonDictionaryContract_0.DictionaryValueType ?? typeof(object));
			}
			if (jsonDictionaryContract_0.JsonContract_2 == null)
			{
				jsonDictionaryContract_0.JsonContract_2 = jsonSerializer_0.icontractResolver_0.ResolveContract(jsonDictionaryContract_0.DictionaryKeyType ?? typeof(object));
			}
			int top = jsonWriter_0.Top;
			foreach (DictionaryEntry item in idictionary_0)
			{
				string text = method_35(jsonWriter_0, item, jsonDictionaryContract_0.JsonContract_2, out var bool_);
				text = ((jsonDictionaryContract_0.PropertyNameResolver != null) ? jsonDictionaryContract_0.PropertyNameResolver(text) : text);
				try
				{
					object value = item.Value;
					JsonContract jsonContract_ = jsonDictionaryContract_0.JsonContract_1 ?? method_5(value);
					if (method_9(value, null, jsonContract_, jsonDictionaryContract_0, jsonProperty_0))
					{
						jsonWriter_0.WritePropertyName(text, bool_);
						method_12(jsonWriter_0, value);
					}
					else if (method_11(jsonWriter_0, value, null, jsonContract_, jsonDictionaryContract_0, jsonProperty_0))
					{
						jsonWriter_0.WritePropertyName(text, bool_);
						method_7(jsonWriter_0, value, jsonContract_, null, jsonDictionaryContract_0, jsonProperty_0);
					}
				}
				catch (Exception exception_)
				{
					if (!method_2(obj, jsonDictionaryContract_0, text, null, jsonWriter_0.String_0, exception_))
					{
						throw;
					}
					method_36(jsonWriter_0, top);
				}
			}
			jsonWriter_0.WriteEndObject();
			list_0.RemoveAt(list_0.Count - 1);
			method_16(jsonWriter_0, jsonDictionaryContract_0, obj);
		}

		private string method_35(JsonWriter jsonWriter_0, DictionaryEntry dictionaryEntry_0, JsonContract jsonContract_1, out bool bool_1)
		{
			object key = dictionaryEntry_0.Key;
			JsonPrimitiveContract jsonPrimitiveContract = jsonContract_1 as JsonPrimitiveContract;
			if (jsonPrimitiveContract != null)
			{
				if (jsonPrimitiveContract.Enum17_0 != Enum17.DateTime && jsonPrimitiveContract.Enum17_0 != Enum17.DateTimeNullable)
				{
					if (jsonPrimitiveContract.Enum17_0 != Enum17.DateTimeOffset && jsonPrimitiveContract.Enum17_0 != Enum17.DateTimeOffsetNullable)
					{
						bool_1 = true;
						return Convert.ToString(key, CultureInfo.InvariantCulture);
					}
					bool_1 = false;
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					Class185.smethod_21(stringWriter, (DateTimeOffset)key, jsonWriter_0.DateFormatHandling, jsonWriter_0.DateFormatString, jsonWriter_0.Culture);
					return stringWriter.ToString();
				}
				bool_1 = false;
				StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
				Class185.smethod_16(stringWriter2, (DateTime)key, jsonWriter_0.DateFormatHandling, jsonWriter_0.DateFormatString, jsonWriter_0.Culture);
				return stringWriter2.ToString();
			}
			if (smethod_0(key, key.GetType(), out var string_))
			{
				bool_1 = true;
				return string_;
			}
			bool_1 = true;
			return key.ToString();
		}

		private void method_36(JsonWriter jsonWriter_0, int int_0)
		{
			method_1();
			if (jsonWriter_0.WriteState == WriteState.Property)
			{
				jsonWriter_0.WriteNull();
			}
			while (jsonWriter_0.Top > int_0)
			{
				jsonWriter_0.WriteEnd();
			}
		}

		private bool method_37(JsonWriter jsonWriter_0, JsonProperty jsonProperty_0, object object_0)
		{
			if (jsonProperty_0.ShouldSerialize == null)
			{
				return true;
			}
			bool flag = jsonProperty_0.ShouldSerialize(object_0);
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
			{
				itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, "ShouldSerialize result for property '{0}' on {1}: {2}".smethod_2(CultureInfo.InvariantCulture, jsonProperty_0.PropertyName, jsonProperty_0.DeclaringType, flag)), null);
			}
			return flag;
		}

		private bool method_38(JsonWriter jsonWriter_0, JsonProperty jsonProperty_0, object object_0)
		{
			if (jsonProperty_0.GetIsSpecified == null)
			{
				return true;
			}
			bool flag = jsonProperty_0.GetIsSpecified(object_0);
			if (itraceWriter_0 != null && itraceWriter_0.LevelFilter >= TraceLevel.Verbose)
			{
				itraceWriter_0.Trace(TraceLevel.Verbose, Struct25.smethod_2(null, jsonWriter_0.Path, "IsSpecified result for property '{0}' on {1}: {2}".smethod_2(CultureInfo.InvariantCulture, jsonProperty_0.PropertyName, jsonProperty_0.DeclaringType, flag)), null);
			}
			return flag;
		}
	}
}
