using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("PendingTransaction")]
	public class PendingTransaction : MonoClass
	{
		public string CardID => method_4("CardID");

		public int TransactionAmt => method_2<int>("TransactionAmt");

		public TAG_PREMIUM Premium => method_2<TAG_PREMIUM>("Premium");

		public PendingTransaction(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PendingTransaction(IntPtr address)
			: this(address, "PendingTransaction")
		{
		}
	}
}
