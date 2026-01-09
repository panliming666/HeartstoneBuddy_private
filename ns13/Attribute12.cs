using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[Attribute11]
	internal sealed class Attribute12 : Attribute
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

		public Attribute12()
		{
		}

		public Attribute12([Attribute2] string comment)
		{
			String_0 = comment;
		}
	}
}
