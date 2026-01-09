using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class Attribute16 : Attribute15
	{
		[CompilerGenerated]
		private string string_1;

		[Attribute2]
		public string String_1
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

		public Attribute16()
		{
		}

		public Attribute16([Attribute2] string anonymousProperty)
		{
			String_1 = anonymousProperty;
		}
	}
}
