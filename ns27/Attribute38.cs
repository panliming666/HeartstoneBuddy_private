using System;
using System.Runtime.CompilerServices;

namespace ns27
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	internal sealed class Attribute38 : Attribute
	{
		[CompilerGenerated]
		private string string_0;

		public string ClassName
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

		public Attribute38(string className)
		{
			ClassName = className;
		}
	}
}
