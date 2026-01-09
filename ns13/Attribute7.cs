using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
	internal sealed class Attribute7 : Attribute
	{
		[CompilerGenerated]
		private bool bool_0;

		public bool Boolean_0
		{
			[CompilerGenerated]
			get
			{
				return bool_0;
			}
			[CompilerGenerated]
			private set
			{
				bool_0 = value;
			}
		}

		public Attribute7()
			: this(required: true)
		{
		}

		public Attribute7(bool required)
		{
			Boolean_0 = required;
		}
	}
}
