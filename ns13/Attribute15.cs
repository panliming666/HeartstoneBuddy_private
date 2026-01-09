using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Parameter)]
	internal class Attribute15 : Attribute
	{
		[CompilerGenerated]
		private string string_0;

		[Attribute2]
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

		public Attribute15()
		{
		}

		public Attribute15([Attribute15] string basePath)
		{
			String_0 = basePath;
		}
	}
}
