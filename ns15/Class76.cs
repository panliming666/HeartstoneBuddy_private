using System.Runtime.CompilerServices;

namespace ns15
{
	internal class Class76 : Class74
	{
		[CompilerGenerated]
		private Enum9 enum9_0;

		public Enum9 Enum9_0
		{
			[CompilerGenerated]
			get
			{
				return enum9_0;
			}
			[CompilerGenerated]
			set
			{
				enum9_0 = value;
			}
		}

		public Class76(byte[] value, Enum9 binaryType)
			: base(value, Enum11.Binary)
		{
			Enum9_0 = binaryType;
		}
	}
}
