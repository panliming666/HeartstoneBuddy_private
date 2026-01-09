using System.Runtime.CompilerServices;

namespace ns15
{
	internal class Class77 : Class71
	{
		[CompilerGenerated]
		private Class75 class75_0;

		[CompilerGenerated]
		private Class75 class75_1;

		public Class75 Class75_0
		{
			[CompilerGenerated]
			get
			{
				return class75_0;
			}
			[CompilerGenerated]
			set
			{
				class75_0 = value;
			}
		}

		public Class75 Class75_1
		{
			[CompilerGenerated]
			get
			{
				return class75_1;
			}
			[CompilerGenerated]
			set
			{
				class75_1 = value;
			}
		}

		public override Enum11 Enum11_0 => Enum11.Regex;

		public Class77(string pattern, string options)
		{
			Class75_0 = new Class75(pattern, includeLength: false);
			Class75_1 = new Class75(options, includeLength: false);
		}
	}
}
