using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;

namespace Triton.Common
{
	public class Arguments
	{
		private readonly Dictionary<string, Collection<string>> dictionary_0;

		private string argueKey;

		public int Count => dictionary_0.Count;
		/// <summary>
		/// 索引器允许类或结构的实例就像数组一样进行索引
		/// </summary>
		/// <param name="parameter"></param>
		/// <returns></returns>
		public Collection<string> this[string parameter]
		{
			get
			{
				if (!dictionary_0.ContainsKey(parameter))
				{
					return null;
				}
				return dictionary_0[parameter];
			}
		}

		private static string[] smethod_0(string string_1)
		{
			StringBuilder stringBuilder = new StringBuilder(string_1);
			bool flag = false;
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				if (stringBuilder[i] == '"')
				{
					flag = !flag;
				}
				if (stringBuilder[i] == ' ' && !flag)
				{
					stringBuilder[i] = '\n';
				}
			}
			string[] array = stringBuilder.ToString().Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = RemoveQuotes(array[j]);
			}
			return array;
		}
		/// <summary>
		/// 去除传入值的成对引号
		/// </summary>
		/// <param name="argueValue"></param>
		/// <returns></returns>
		private static string RemoveQuotes(string argueValue)
		{
			int index1 = argueValue.IndexOf('"');
			int index2 = argueValue.LastIndexOf('"');
			while (index1 != index2)
			{
				//删除第一个引号
				argueValue = argueValue.Remove(index1, 1);
				//删除第二个引号，因为删除了第一个引号，所以要减一
				argueValue = argueValue.Remove(index2 - 1, 1);
				index1 = argueValue.IndexOf('"');
				index2 = argueValue.LastIndexOf('"');
			}
			return argueValue;
		}
		/// <summary>
		/// 将命令行参数和值对应储存到dictionary_0里
		/// </summary>
		/// <param name="arguments"></param>
		public Arguments(IEnumerable<string> arguments)
		{
			dictionary_0 = new Dictionary<string, Collection<string>>();
			Regex regex = new Regex("^-{1,2}|^/|=|:", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			foreach (string argument in arguments)
			{
				string[] argueArray = regex.Split(argument, 3);
				switch (argueArray.Length)
				{
				case 1://代表此时是命令行参数中对应值的部分
					SaveArgueValue(argueArray[0]);
					break;
				case 2://代表此时是命令行参数中参数的部分
					SaveArgueKey();
					argueKey = argueArray[1];
					break;
				case 3://多个对应值，用=，不同值用,分割
				{
					SaveArgueKey();
					string argueValueStr = RemoveQuotes(argueArray[2]);
					SaveAllArgueValue(argueArray[1], argueValueStr.Split(','));
					break;
				}
				}
			}
			SaveArgueKey();
		}
		/// <summary>
		/// 储存所有的key对应的值
		/// </summary>
		/// <param name="key"></param>
		/// <param name="valueList"></param>
		private void SaveAllArgueValue(string key, IEnumerable<string> valueList)
		{
			foreach (string value in valueList)
			{
				AddDict(key, value);
			}
		}
		/// <summary>
		/// <para>将现有的argueKey添加到dictionary_0中，值为"true"</para>
		/// 如果argueKey==null，则什么都不做
		/// </summary>
		private void SaveArgueKey()
		{
			if (argueKey != null)
			{
				DictAddValue(argueKey, "true");
				argueKey = null;
			}
		}
		/// <summary>
		/// <para>储存现有参数对应的值</para>
		/// 将现有的argueKey的值argueValue添加到dictionary_0中
		/// 如果argueKey==null，则什么都不做
		/// </summary>
		/// <param name="argueValue">值</param>
		private void SaveArgueValue(string argueValue)
		{
			if (argueKey != null)
			{
				argueValue = RemoveQuotes(argueValue);
				AddDict(argueKey, argueValue);
				argueKey = null;
			}
		}
		/// <summary>
		/// 添加键值对到dictionary_0中
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		private void AddDict(string key, string value)
		{
			if (!dictionary_0.ContainsKey(key))
			{
				dictionary_0.Add(key, new Collection<string>());
			}
			dictionary_0[key].Add(value);
		}
		/// <summary>
		/// 添加值对到key中,
		/// key不存在则抛出异常
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		private void DictAddValue(string key, string value)
		{
			if (dictionary_0.ContainsKey(key))
			{
				throw new ArgumentException($"Argument {key} has already been defined");
			}
			dictionary_0.Add(key, new Collection<string>());
			dictionary_0[key].Add(value);
		}

		private void method_5(string string_1)
		{
			if (dictionary_0.ContainsKey(string_1))
			{
				dictionary_0.Remove(string_1);
			}
		}
		/// <summary>
		/// 检查key对应值是否为true
		/// </summary>
		/// <param name="argueKey"></param>
		/// <returns></returns>
		public bool IsTrue(string argueKey)
		{
			CheckSingle(argueKey);
			return this[argueKey]?[0].Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;
		}
		/// <summary>
		/// 检查参数对应的值是否只有一个
		/// 如果不是则抛出异常
		/// </summary>
		/// <param name="argueKey"></param>
		private void CheckSingle(string argueKey)
		{
			if (this[argueKey] != null && this[argueKey].Count > 1)
			{
				throw new ArgumentException($"{argueKey} has been specified more than once, expecting single value");
			}
		}
		/// <summary>
		/// 获取参数对应的单个值，如果是多个值抛出异常
		/// </summary>
		/// <param name="argueKey"></param>
		/// <returns></returns>
		public string Single(string argueKey)
		{
			CheckSingle(argueKey);
			if (this[argueKey] != null && !IsTrue(argueKey))
			{
				return this[argueKey][0];
			}
			return null;
		}
		/// <summary>
		/// 检查所给argueKey在dictionary_0中是否存在
		/// </summary>
		/// <param name="argueKey"></param>
		/// <returns></returns>
		public bool Exists(string argueKey)
		{
			if (this[argueKey] != null)
			{
				return this[argueKey].Count > 0;
			}
			return false;
		}
	}
}
