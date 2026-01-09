using System;
using System.Runtime.CompilerServices;

namespace Triton.Bot.Profiles
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
	public sealed class ProfileElementNameAttribute : Attribute
	{
		[CompilerGenerated]
		private string string_0;

		public string ElementName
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

		public ProfileElementNameAttribute(string elementName)
		{
			ElementName = elementName;
		}
	}
}
