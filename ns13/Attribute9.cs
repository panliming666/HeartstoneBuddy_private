using System;
using System.Runtime.CompilerServices;

namespace ns13
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[Attribute9(typeof(Attribute))]
	internal sealed class Attribute9 : Attribute
	{
		[CompilerGenerated]
		private Type type_0;

		[Attribute2]
		public Type Type_0
		{
			[CompilerGenerated]
			get
			{
				return type_0;
			}
			[CompilerGenerated]
			private set
			{
				type_0 = value;
			}
		}

		public Attribute9([Attribute2] Type baseType)
		{
			Type_0 = baseType;
		}
	}
}
