using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using GreyMagic;
using log4net;
using ns27;
using Triton.Common;
using Triton.Common.LogUtilities;
using System.IO;
using System.Text;

namespace Triton.Game.Mono
{
	public class MonoClass : IDisposable
	{
		internal class Class273
		{
			[CompilerGenerated]
			private string string_0;

			[CompilerGenerated]
			private Class276.Enum20[] enum20_0;

			[CompilerGenerated]
			private IntPtr intptr_0;

			public string Name
			{
				[CompilerGenerated]
				get
				{
					return string_0;
				}
				[CompilerGenerated]
				internal set
				{
					string_0 = value;
				}
			}

			public Class276.Enum20[] Enum20_0
			{
				[CompilerGenerated]
				get
				{
					return enum20_0;
				}
				[CompilerGenerated]
				set
				{
					enum20_0 = value;
				}
			}

			public IntPtr IntPtr_0
			{
				[CompilerGenerated]
				get
				{
					return intptr_0;
				}
				[CompilerGenerated]
				set
				{
					intptr_0 = value;
				}
			}

			public Class273(string name, IntPtr address, Class276.Enum20[] parameters)
			{
				Name = name;
				IntPtr_0 = address;
				Enum20_0 = parameters;
			}

			public bool method_0(string string_1, params Class276.Enum20[] enum20_1)
			{
				if (Name != string_1)
				{
					return false;
				}
				if (enum20_1 == null)
				{
					if (Enum20_0 != null && Enum20_0.Length != 0)
					{
						return false;
					}
					return true;
				}
				if (enum20_1.Length != Enum20_0.Length)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					if (num < enum20_1.Length)
					{
						if (enum20_1[num] != Enum20_0[num])
						{
							break;
						}
						num++;
						continue;
					}
					return true;
				}
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class Class274
		{
			public string string_0;

			public Class276.Enum20[] enum20_0;

			internal bool method_0(Class273 class273_0)
			{
				return class273_0.method_0(string_0, enum20_0);
			}
		}

		private static readonly ILog ilog_0;

		private static readonly List<uint> list_0;

		private const int int_0 = 32;

		private static readonly AllocatedMemory[] allocatedMemory_0;

		public static readonly object OutLock;

		internal static readonly Dictionary<string, Type> dictionary_0;

		internal static Dictionary<string, IntPtr> dictionary_1;

		internal static Dictionary<string, IntPtr> dictionary_2;

		private IntPtr? nullable_0;

		private IntPtr? nullable_1;

		[CompilerGenerated]
		private IntPtr intptr_0;

		[CompilerGenerated]
		private uint uint_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		[CompilerGenerated]
		private string string_2;

		[CompilerGenerated]
		private string string_3;

		private bool bool_0;

		private static readonly Dictionary<IntPtr, Dictionary<string, List<Class273>>> dictionary_3;

		private static readonly Dictionary<IntPtr, Dictionary<string, IntPtr>> dictionary_4;

		private static readonly Dictionary<string, Dictionary<string, IntPtr>> dictionary_5;

		private static Dictionary<string, IntPtr> Dictionary_0
		{
			get
			{
				if (dictionary_1 == null)
				{
					smethod_1();
				}
				return dictionary_1;
			}
		}

		private static Dictionary<string, IntPtr> Dictionary_1
		{
			get
			{
				if (dictionary_2 == null)
				{
					smethod_1();
				}
				return dictionary_2;
			}
		}

		public IntPtr Address
		{
			[CompilerGenerated]
			get
			{
				return intptr_0;
			}
			[CompilerGenerated]
			internal set
			{
				intptr_0 = value;
			}
		}

		internal uint UInt32_0
		{
			[CompilerGenerated]
			get
			{
				return uint_0;
			}
			[CompilerGenerated]
			set
			{
				uint_0 = value;
			}
		}

		public string AssemblyPath
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			private set
			{
				string_0 = value;
			}
		}

		public string ClassNamespace
		{
			[CompilerGenerated]
			get
			{
				return string_1;
			}
			[CompilerGenerated]
			private set
			{
				string_1 = value;
			}
		}

		public string ClassName
		{
			[CompilerGenerated]
			get
			{
				return string_2;
			}
			[CompilerGenerated]
			private set
			{
				string_2 = value;
			}
		}

		public string RealClassName
		{
			[CompilerGenerated]
			get
			{
				return string_3;
			}
			[CompilerGenerated]
			private set
			{
				string_3 = value;
			}
		}

		internal static Class276 Class276_0 => TritonHs.Class276_0;

		internal static ExternalProcessMemory ExternalProcessMemory_0 => TritonHs.Memory;

		internal IntPtr IntPtr_0
		{
			get
			{
				IntPtr? intPtr = nullable_0;
				if (!intPtr.HasValue)
				{
					IntPtr? intPtr2 = (nullable_0 = vmethod_0(AssemblyPath, ClassNamespace, ClassName));
					return intPtr2.Value;
				}
				return intPtr.GetValueOrDefault();
			}
		}

		internal IntPtr IntPtr_1
		{
			get
			{
				IntPtr? intPtr = nullable_1;
				if (!intPtr.HasValue)
				{
					IntPtr? intPtr2 = (nullable_1 = vmethod_0(TritonHs.UnityEngineAssemblyPath, "UnityEngine", ClassName));
					return intPtr2.Value;
				}
				return intPtr.GetValueOrDefault();
			}
		}

		public virtual bool IsNull => GetClassInstance() == IntPtr.Zero;

		internal static void smethod_0()
		{
			lock (list_0)
			{
				_ = list_0.Count;
				foreach (uint item in list_0)
				{
					Class276_0.method_11(item);
				}
				list_0.Clear();
			}
		}

		public static bool IsOutParam(int index, out IntPtr addr)
		{
			addr = IntPtr.Zero;
			if (index >= 0 && index < 32)
			{
				if (allocatedMemory_0[index] != null)
				{
					addr = allocatedMemory_0[index].Address;
					return true;
				}
				return false;
			}
			return false;
		}

		public static void SetOutParam(int index, int size)
		{
			if (index < 0 || index >= 32)
			{
				throw new Exception(string.Format("index({0}) < 0 || index({0}) >= MaxOutParams({1})", index, 32));
			}
			allocatedMemory_0[index] = new AllocatedMemory(ExternalProcessMemory_0, size);
		}

		public static T ReadOutParam<T>(int index) where T : struct
		{
			if (index < 0 || index >= 32)
			{
				throw new Exception(string.Format("index({0}) < 0 || index({0}) >= MaxOutParams({1})", index, 32));
			}
			return allocatedMemory_0[index].Read<T>(0);
		}

		public static void ResetOutParams()
		{
			for (int i = 0; i < 32; i++)
			{
				if (allocatedMemory_0[i] != null)
				{
					allocatedMemory_0[i].Dispose();
					allocatedMemory_0[i] = null;
				}
			}
		}

		static MonoClass()
		{
			ilog_0 = Logger.GetLoggerInstanceForType();
			list_0 = new List<uint>();
			allocatedMemory_0 = new AllocatedMemory[32];
			OutLock = new object();
			dictionary_0 = new Dictionary<string, Type>();
			dictionary_3 = new Dictionary<IntPtr, Dictionary<string, List<Class273>>>();
			dictionary_4 = new Dictionary<IntPtr, Dictionary<string, IntPtr>>();
			dictionary_5 = new Dictionary<string, Dictionary<string, IntPtr>>();
			Type[] types = Assembly.GetExecutingAssembly().GetTypes();
			foreach (Type type in types)
			{
				if (type.IsClass)
				{
					object[] customAttributes = type.GetCustomAttributes(typeof(Attribute38), inherit: false);
					for (int j = 0; j < customAttributes.Length; j++)
					{
						Attribute38 attribute = (Attribute38)customAttributes[j];
						dictionary_0.Add(attribute.ClassName, type);
					}
				}
			}
		}

		private static void smethod_1()
		{
			if (dictionary_1 == null)
			{
				dictionary_1 = new Dictionary<string, IntPtr>();
			}
			else
			{
				dictionary_1.Clear();
			}
			if (dictionary_2 == null)
			{
				dictionary_2 = new Dictionary<string, IntPtr>();
			}
			else
			{
				dictionary_2.Clear();
			}
			foreach (KeyValuePair<string, IntPtr> item in TritonHs.Class276_0.method_20(TritonHs.UnityEngineAssemblyPath, ref dictionary_1))
			{
				dictionary_2.Add(item.Key, item.Value);
			}
			foreach (KeyValuePair<string, IntPtr> item2 in TritonHs.Class276_0.method_20(TritonHs.MainAssemblyPath, ref dictionary_1))
			{
				dictionary_2.Add(item2.Key, item2.Value);
			}
		}

		internal MonoClass(string assembly, string classNamespace, string className)
		{
			AssemblyPath = assembly;
			ClassNamespace = classNamespace;
			ClassName = className;
		}

		internal MonoClass(IntPtr address, string className)
			: this(TritonHs.MainAssemblyPath, "", className)
		{
			if (address == IntPtr.Zero)
			{
				throw new InvalidOperationException("Cannot create an instance of MonoClass with a backing pointer of Zero.");
			}
			Address = address;
			UInt32_0 = Class276_0.method_10(address, bool_0: true);
			RealClassName = Class276_0.method_45(IntPtr_0);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (bool_0)
			{
				return;
			}
			if (disposing)
			{
				lock (list_0)
				{
					if (UInt32_0 != 0)
					{
						list_0.Add(UInt32_0);
						UInt32_0 = 0u;
					}
				}
			}
			bool_0 = true;
		}

		~MonoClass()
		{
			Dispose(disposing: true);
		}

		private static IntPtr smethod_2(string string_4)
		{
			if (Dictionary_0.TryGetValue(TritonHs.UnityEngineAssemblyPath + "~" + string_4, out var value))
			{
				return value;
			}
			if (Dictionary_0.TryGetValue(TritonHs.MainAssemblyPath + "~." + string_4, out value))
			{
				return value;
			}
			return IntPtr.Zero;
		}

		public static IntPtr ReflectionTypeGetType(string type)
		{
			IntPtr intPtr = smethod_2(type);
			if (intPtr == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			return Class276_0.method_5(intPtr);
		}

		internal static IntPtr smethod_3(string string_4, string string_5, string string_6)
		{
			string key = string_4 + "~" + string_5 + "." + string_6;
			if (!Dictionary_1.TryGetValue(key, out var value))
			{
				value = Class276_0.method_21(string_4, string_5, string_6);
				if (value != IntPtr.Zero)
				{
					Dictionary_1.Add(key, value);
				}
			}
			return value;
		}

		internal virtual IntPtr vmethod_0(string string_4, string string_5, string string_6)
		{
			if (Address != IntPtr.Zero)
			{
				return Class276_0.method_23(Address);
			}
			return smethod_3(string_4, string_5, string_6);
		}

		public virtual IntPtr GetClassInstance()
		{
			return Address;
		}

		internal IntPtr method_0(string string_4, Class276.Enum20[] enum20_0)
		{
			if (IntPtr_0 == IntPtr.Zero)
			{
				throw new InvalidOperationException("Cannot get a method pointer on an object that has no MonoClass pointer.");
			}
			return smethod_4(IntPtr_0, string_4, enum20_0);
		}

		private static IntPtr smethod_4(IntPtr intptr_1, string string_4, Class276.Enum20[] enum20_0)
		{
			if (!dictionary_3.TryGetValue(intptr_1, out var value))
			{
				dictionary_3.Add(intptr_1, new Dictionary<string, List<Class273>>());
				value = dictionary_3[intptr_1];
			}
			if (!value.TryGetValue(string_4, out var value2))
			{
				value.Add(string_4, new List<Class273>());
				value2 = value[string_4];
			}
			Class273 @class = value2.FirstOrDefault((Class273 class273_0) => class273_0.method_0(string_4, enum20_0));
			if (@class == null)
			{
				IntPtr intPtr = Class276_0.method_33(intptr_1, string_4, enum20_0);
				if (intPtr != IntPtr.Zero)
				{
					@class = new Class273(string_4, intPtr, enum20_0);
					value2.Add(@class);
				}
			}
			return @class?.IntPtr_0 ?? IntPtr.Zero;
		}

		internal static IntPtr smethod_5(string string_4, string string_5, string string_6, string string_7)
		{
			string key = string_6 + "." + string_7;
			if (!dictionary_5.TryGetValue(key, out var value))
			{
				dictionary_5.Add(key, new Dictionary<string, IntPtr>());
				value = dictionary_5[key];
			}
			IntPtr intptr_ = smethod_3(string_4, string_5, string_6);
			if (!value.TryGetValue(string_7, out var value2))
			{
				value2 = Class276_0.method_34(intptr_, string_7);
				if (value2 != IntPtr.Zero)
				{
					value.Add(string_7, value2);
				}
			}
			return value2;
		}

		internal IntPtr method_1(string string_4)
		{
			if (!dictionary_4.TryGetValue(IntPtr_0, out var value))
			{
				dictionary_4.Add(IntPtr_0, new Dictionary<string, IntPtr>());
				value = dictionary_4[IntPtr_0];
			}
			if (!value.TryGetValue(string_4, out var value2))
			{
				value2 = Class276_0.method_34(IntPtr_0, string_4);
				if (value2 != IntPtr.Zero)
				{
					value.Add(string_4, value2);
				}
			}
			return value2;
		}
		public static StreamWriter streamWriter;
		internal static T smethod_6<T>(string string_4, string string_5, string string_6, string string_7) where T : struct
		{

			IntPtr intPtr = smethod_9(string_4, string_5, string_6, string_7);
			
			if (intPtr == IntPtr.Zero)
			{
				return default(T);
			}
			IntPtr intPtr_1 = Class276_0.method_26(intPtr);//intPtr+8

			T a = ExternalProcessMemory_0.Read<T>(intPtr_1);
			return a;
			
		}


		internal  T smethod_612<T>(string string_4, string string_5, string string_6, string string_7, T value) where T : struct
		{
			IntPtr classInstance = GetClassInstance();
			IntPtr intPtr = smethod_5(string_4, string_5, string_6, string_7);
			if (intPtr == IntPtr.Zero)
			{
				throw new MissingFieldException(string_6, string_7);
			}
			Class276_0.method_2211<T>(classInstance, intPtr, value);
			return (T)value;
		}
		internal static T smethod_613<T>(string string_4, string string_5, string string_6, string string_7) where T : struct
		{
			//IntPtr classInstance = GetClassInstance();
			IntPtr intPtr = smethod_911(string_4, string_5, string_6, string_7);
			if (intPtr == IntPtr.Zero)
			{
				return default(T);
			}
			IntPtr intPtr_1 = Class276_0.method_26(intPtr);//intPtr+8
			T a = ExternalProcessMemory_0.Read<T>(intPtr_1);
			return a;
		}

		internal static T smethod_7<T>(string string_4, string string_5, string string_6, string string_7) where T : class
		{
			IntPtr intPtr = smethod_9(string_4, string_5, string_6, string_7);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return FastObjectFactory.CreateObjectInstance<T>(intPtr);
		}

		internal static string smethod_8(string string_4, string string_5, string string_6, string string_7)
		{
			IntPtr intPtr = smethod_9(string_4, string_5, string_6, string_7);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return Class276_0.method_24(intPtr);
		}

		internal static IntPtr smethod_9(string string_4, string string_5, string string_6, string string_7)
		{
			IntPtr intPtr = smethod_5(string_4, string_5, string_6, string_7);

			if (intPtr == IntPtr.Zero)
			{
				throw new MissingFieldException(string_6, string_7);
			}

			IntPtr re = Class276_0.method_22(IntPtr.Zero, intPtr);

			return re;
		}

		internal static IntPtr smethod_911(string string_4, string string_5, string string_6, string string_7)
		{
			IntPtr intPtr = smethod_5(string_4, string_5, string_6, string_7);

			if (intPtr == IntPtr.Zero)
			{
				throw new MissingFieldException(string_6, string_7);
			}

			
			IntPtr re = Class276_0.smethod_2211<IntPtr>(intPtr);

			return re;
		}
		internal static void ssmethod_911<T>(string string_4, string string_5, string string_6, string string_7,T value) where T : struct
		{
			IntPtr intPtr = smethod_5(string_4, string_5, string_6, string_7);

			if (intPtr == IntPtr.Zero)
			{
				throw new MissingFieldException(string_6, string_7);
			}


			Class276_0.smethod_22111<T>(intPtr, value);

		}

		internal T method_2<T>(string string_4) where T : struct
		{
			IntPtr intPtr = method_5(string_4);
			if (intPtr == IntPtr.Zero)
			{
				return default(T);
			}
			return ExternalProcessMemory_0.Read<T>(Class276_0.method_26(intPtr));
		}

		internal T method_3<T>(string string_4) where T : class
		{
			IntPtr intPtr = method_5(string_4);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return FastObjectFactory.CreateObjectInstance<T>(intPtr);
		}

		internal string method_4(string string_4)
		{
			IntPtr intPtr = method_5(string_4);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return Class276_0.method_24(intPtr);
		}

		internal IntPtr method_5(string string_4)
		{
			IntPtr classInstance = GetClassInstance();
			if (classInstance == IntPtr.Zero)
			{
				throw new Exception("Cannot call a method on an object instance that has no address!");
			}
			IntPtr intPtr = method_1(string_4);
			if (intPtr == IntPtr.Zero)
			{
				throw new MissingFieldException(ClassName, string_4);
			}
			return Class276_0.method_22(classInstance, intPtr);
		}

		internal static IntPtr smethod_10(string string_4, string string_5, string string_6, string string_7, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			string key = string_4 + "~" + string_5 + "." + string_6;
			if (!Dictionary_1.TryGetValue(key, out var value))
			{
				value = Class276_0.method_21(string_4, string_5, string_6);
				Dictionary_1.Add(key, value);
			}
			IntPtr intPtr = smethod_4(value, string_7, enum20_0);
			if (intPtr == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			return Class276_0.method_43(intPtr, IntPtr.Zero, object_0);
		}

		internal static T smethod_11<T>(string string_4, string string_5, string string_6, string string_7, Class276.Enum20[] enum20_0, params object[] object_0) where T : struct
		{
			IntPtr intPtr = smethod_10(string_4, string_5, string_6, string_7, enum20_0, object_0);
			if (intPtr == IntPtr.Zero)
			{
				return default(T);
			}
			if (typeof(T) == typeof(bool))
			{
				IntPtr addr = Class276_0.method_26(intPtr);
				return (T)(object)(ExternalProcessMemory_0.Read<byte>(addr) != 0);
			}
			return ExternalProcessMemory_0.Read<T>(Class276_0.method_26(intPtr));
		}

		internal static string smethod_12(string string_4, string string_5, string string_6, string string_7, params object[] object_0)
		{
			return smethod_13(string_4, string_5, string_6, string_7, null, object_0);
		}

		internal static string smethod_13(string string_4, string string_5, string string_6, string string_7, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			IntPtr intPtr = smethod_10(string_4, string_5, string_6, string_7, enum20_0, object_0);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return Class276_0.method_24(intPtr);
		}

		internal static T smethod_14<T>(string string_4, string string_5, string string_6, string string_7, params object[] object_0) where T : struct
		{
			return smethod_11<T>(string_4, string_5, string_6, string_7, null, object_0);
		}

		internal static T smethod_15<T>(string string_4, string string_5, string string_6, string string_7, params object[] object_0) where T : MonoClass
		{
			return smethod_16<T>(string_4, string_5, string_6, string_7, null, object_0);
		}

		internal static T smethod_16<T>(string string_4, string string_5, string string_6, string string_7, Class276.Enum20[] enum20_0, params object[] object_0) where T : MonoClass
		{
			IntPtr intPtr = smethod_10(string_4, string_5, string_6, string_7, enum20_0, object_0);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return FastObjectFactory.CreateObjectInstance<T>(intPtr);
		}

		internal static void smethod_17(string string_4, string string_5, string string_6, string string_7)
		{
			smethod_10(string_4, string_5, string_6, string_7, null);
		}

		internal static void smethod_18(string string_4, string string_5, string string_6, string string_7, params object[] object_0)
		{
			smethod_10(string_4, string_5, string_6, string_7, null, object_0);
		}

		internal static void smethod_19(string string_4, string string_5, string string_6, string string_7, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			smethod_10(string_4, string_5, string_6, string_7, enum20_0, object_0);
		}

		internal IntPtr method_6(string string_4, params object[] object_0)
		{
			return method_7(string_4, null, object_0);
		}

		internal IntPtr method_7(string string_4, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			IntPtr classInstance = GetClassInstance();
			if (classInstance == IntPtr.Zero)
			{
				throw new Exception("Cannot call a method on an object instance that has no address!");
			}
			IntPtr intPtr = method_0(string_4, enum20_0);
			if (intPtr == IntPtr.Zero)
			{
				throw new MissingMethodException(ClassName, string_4);
			}
			return Class276_0.method_43(intPtr, classInstance, object_0);//bald 这里变了
		}

		internal void method_8(string string_4, params object[] object_0)
		{
			method_9(string_4, null, object_0);
		}

		internal void method_9(string string_4, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			method_7(string_4, enum20_0, object_0);
		}

		internal T method_10<T>(string string_4, Class276.Enum20[] enum20_0, params object[] object_0) where T : struct
		{

			IntPtr intPtr = method_7(string_4, enum20_0, object_0);
			
			if (intPtr == IntPtr.Zero)
			{
				return default(T);
			}
			if (typeof(T) == typeof(bool))
			{
				IntPtr addr = Class276_0.method_26(intPtr);
				return (T)(object)(ExternalProcessMemory_0.Read<byte>(addr) != 0);
			}
			return ExternalProcessMemory_0.Read<T>(Class276_0.method_26(intPtr));
		}

		internal T method_11<T>(string string_4, params object[] object_0) where T : struct
		{
			return method_10<T>(string_4, null, object_0);
		}

		internal string method_12(string string_4, Class276.Enum20[] enum20_0, params object[] object_0)
		{
			IntPtr intPtr = method_7(string_4, enum20_0, object_0);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return Class276_0.method_24(intPtr);
		}

		internal string method_13(string string_4, params object[] object_0)
		{
			if(object_0== null){
				object_0 = Array.Empty<object>();

			}
			return method_12(string_4, null, object_0);
		}

		internal T method_14<T>(string string_4, params object[] object_0) where T : class
		{
			return method_15<T>(string_4, null, object_0);
		}

		internal T method_15<T>(string string_4, Class276.Enum20[] enum20_0, params object[] object_0) where T : class
		{
			if (!typeof(T).IsClass)
			{
				throw new InvalidOperationException(string.Concat(typeof(T), " is not a class type. Please fix the method invocation for ", ClassName, ".", string_4, " to use Get<T> or GetString instead."));
			}
			IntPtr intPtr = method_7(string_4, enum20_0, object_0);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return FastObjectFactory.CreateObjectInstance<T>(intPtr);
		}

		private int method_16()
		{
			return Class276_0.method_8(Class276_0.method_23(Address));
		}

		internal int method_17()
		{
			return Class276_0.method_7(Address);
		}

		private IntPtr method_18(int int_1)
		{
			return Class276_0.method_9(Address, method_16(), int_1);
		}

		private T method_19<T>(IntPtr intptr_1) where T : class
		{
			if (intptr_1 == IntPtr.Zero)
			{
				return null;
			}
			return FastObjectFactory.CreateObjectInstance<T>(intptr_1);
		}

		private T method_20<T>(IntPtr intptr_1) where T : struct
		{
			if (intptr_1 == IntPtr.Zero)
			{
				return default(T);
			}
			if (typeof(T) == typeof(bool))
			{
				IntPtr addr = Class276_0.method_26(intptr_1);
				return (T)(object)(ExternalProcessMemory_0.Read<byte>(addr) != 0);
			}
			return ExternalProcessMemory_0.Read<T>(Class276_0.method_26(intptr_1));
		}

		internal T method_21<T>(int int_1) where T : class
		{
			if (int_1 < 0 || int_1 >= method_17())
			{
				throw new InvalidOperationException($"The index {int_1} is invalid for this array.");
			}
			IntPtr addr = method_18(int_1);
			IntPtr intptr_ = ExternalProcessMemory_0.Read<IntPtr>(addr);
			return method_19<T>(intptr_);
		}

		internal T method_22<T>(int int_1) where T : struct
		{
			if (int_1 < 0 || int_1 >= method_17())
			{
				throw new InvalidOperationException($"The index {int_1} is invalid for this array.");
			}
			IntPtr addr = method_18(int_1);
			return ExternalProcessMemory_0.Read<T>(addr);
		}

		internal string method_23(int int_1)
		{
			if (int_1 < 0 || int_1 >= method_17())
			{
				throw new InvalidOperationException($"The index {int_1} is invalid for this array.");
			}
			IntPtr addr = method_18(int_1);
			IntPtr intptr_ = ExternalProcessMemory_0.Read<IntPtr>(addr);
			return Class276_0.method_24(intptr_);
		}
	}
}
