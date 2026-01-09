using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, Inherited = true)]
	internal sealed class Attribute34 : Attribute
	{
		[CompilerGenerated]
		private string string_0;

		[Attribute2]
		public string Name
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

		public Attribute34()
		{
		}

		public Attribute34([Attribute2] string name)
		{
			Name = name;
		}
	}
}
