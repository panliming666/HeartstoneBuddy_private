using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("NoGTAPPTransactionData")]
	public class NoGTAPPTransactionData : MonoClass
	{
		public int ProductData => method_11<int>("get_ProductData", Array.Empty<object>());

		public int Quantity => method_11<int>("get_Quantity", Array.Empty<object>());

		public NoGTAPPTransactionData(IntPtr address, string className)
			: base(address, className)
		{
		}

		public NoGTAPPTransactionData(IntPtr address)
			: this(address, "NoGTAPPTransactionData")
		{
		}
	}
}
