using System;
using System.Runtime.CompilerServices;

namespace ns22
{
	[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
	internal sealed class Attribute37 : Attribute
	{
		[CompilerGenerated]
		private Type type_0;

		public Type Type_0
		{
			[CompilerGenerated]
			get
			{
				return type_0;
			}
			[CompilerGenerated]
			set
			{
				type_0 = value;
			}
		}

		public Attribute37(Type overrideWithSubtypesOf)
		{
			Type_0 = overrideWithSubtypesOf;
		}
	}
}
