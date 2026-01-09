using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace Triton.Common
{
	public class JsonSettings : NotificationObject, IDisposable
	{
		[CompilerGenerated]
		private string string_0;

		[JsonIgnore]
		public string FilePath
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}
		/// <summary>
		/// 程序集路径
		/// </summary>
		public static string AssemblyPath => Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
		/// <summary>
		/// 设置文件夹
		/// </summary>
		public static string SettingsPath => Path.Combine(AssemblyPath, "Settings");

		public static string hashCode="";

		public static void SetMyHashCode(string code)
		{
			hashCode = code;
		}

		public static string GetMyHashCode()
		{
			return hashCode;
		}

		public JsonSettings(string path)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			FilePath = path;
			Load();
		}

		public void Reload(string path)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			FilePath = path;
			Load();
		}

		public void Save()
		{
			if (FilePath != null)
			{
				SaveAs(FilePath);
			}
		}

		protected T GetDefaultValue<T>(Expression<Func<T>> exp)
		{
			if (exp.NodeType != ExpressionType.Lambda)
			{
				throw new ArgumentException("Value must be a lambda expression", "exp");
			}
			if (!(exp.Body is MemberExpression))
			{
				throw new ArgumentException("The body of the expression must be a memberref", "exp");
			}
			DefaultValueAttribute defaultValueAttribute = ((MemberExpression)exp.Body).Member.GetCustomAttributes(typeof(DefaultValueAttribute), inherit: true).FirstOrDefault() as DefaultValueAttribute;
			if (defaultValueAttribute != null)
			{
				return (T)defaultValueAttribute.Value;
			}
			return default(T);
		}

		public virtual bool Validate(out List<string> errors)
		{
			errors = null;
			return true;
		}

		public void SaveAs(string file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (!File.Exists(file))
			{
				string directoryName = Path.GetDirectoryName(file);
				if (directoryName != null && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
			File.WriteAllText(file, contents);
		}
		/// <summary>
		/// 加载需要的文件和属性(Attribute)
		/// </summary>
		protected void Load()
		{
			LoadFrom(FilePath);
		}
		/// <summary>
		/// 对每一个属性(Property)通过DefaultValue属性(Attribute)设置默认值<br/>
		/// 从所给设置文件路径读取设置
		/// </summary>
		/// <param name="file"></param>
		protected void LoadFrom(string file)
		{
			//获取当前实例的所有公共属性
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				//获取自定义属性（Attribute）数组
				object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(DefaultValueAttribute), inherit: true);
				if (customAttributes.Length == 0)
				{
					continue;
				}
				object[] array = customAttributes;
				//对每一个属性(Property)通过DefaultValue属性(Attribute)设置默认值
				for (int j = 0; j < array.Length; j++)
				{
					DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)array[j];
					if (propertyInfo.GetSetMethod() != null)
					{
						propertyInfo.SetValue(this, defaultValueAttribute.Value, null);
					}
				}
			}
			if (File.Exists(file))
			{
				string value = File.ReadAllText(file);
				try
				{
					JsonConvert.PopulateObject(value, this);
				}
				catch (Exception)
				{
					File.Delete(file);
				}
			}
		}
		/// <summary>
		/// 获取设置文件路径
		/// </summary>
		/// <param name="subPathParts">setting下每一层文件名或文件夹名</param>
		/// <returns></returns>
		public static string GetSettingsFilePath(params string[] subPathParts)
		{
			List<string> list = new List<string>();
			list.Add(SettingsPath);
			list.AddRange(subPathParts);
			return Path.Combine(list.ToArray());
		}

		public void Dispose()
		{
			try
			{
				Save();
			}
			catch
			{
			}
		}

		~JsonSettings()
		{
			Dispose();
		}
	}
}
