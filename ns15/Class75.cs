using System.Runtime.CompilerServices;

namespace ns15
{
	internal class Class75 : Class74
	{
		[CompilerGenerated]
		private int int_1;

		[CompilerGenerated]
		private bool bool_0;

		public int Int32_1
		{
			[CompilerGenerated]
			get
			{
				return int_1;
			}
			[CompilerGenerated]
			set
			{
				int_1 = value;
			}
		}

		public bool Boolean_0
		{
			[CompilerGenerated]
			get
			{
				return bool_0;
			}
			[CompilerGenerated]
			set
			{
				bool_0 = value;
			}
		}

		public Class75(object value, bool includeLength)
			: base(value, Enum11.String)
		{
			Boolean_0 = includeLength;
		}
	}
}
