using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
	internal sealed class Attribute26 : Attribute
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

		public Attribute26()
		{
		}

		public Attribute26([Attribute2] string anonymousProperty)
		{
			String_0 = anonymousProperty;
		}
	}
}
