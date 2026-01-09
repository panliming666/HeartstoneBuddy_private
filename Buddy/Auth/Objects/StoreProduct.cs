using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Buddy.Auth.Objects
{
	[DataContract(Name = "StoreProduct", Namespace = "Buddy.Auth.Objects")]
	public class StoreProduct
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private byte[] byte_0;

		[DataMember]
		public string ProductName
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		[DataMember]
		public string Version
		{
			[CompilerGenerated]
			get
			{
				return string_1;
			}
			[CompilerGenerated]
			set
			{
				string_1 = value;
			}
		}

		[DataMember]
		public int ProductType
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		[DataMember]
		public byte[] Data
		{
			[CompilerGenerated]
			get
			{
				return byte_0;
			}
			[CompilerGenerated]
			set
			{
				byte_0 = value;
			}
		}
	}
}
