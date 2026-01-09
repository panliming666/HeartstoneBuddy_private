using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	internal sealed class Attribute5 : Attribute
	{
		[CompilerGenerated]
		private string string_0;

		public string String_0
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

		public Attribute5()
		{
		}

		public Attribute5(string parameterName)
		{
			String_0 = parameterName;
		}
	}
}
