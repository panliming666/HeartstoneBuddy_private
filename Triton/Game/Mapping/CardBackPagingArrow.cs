using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackPagingArrow")]
	public class CardBackPagingArrow : CardBackPagingArrowBase
	{
		public ArrowModeButton button => method_3<ArrowModeButton>("button");

		public CardBackPagingArrow(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackPagingArrow(IntPtr address)
			: this(address, "CardBackPagingArrow")
		{
		}

		public new void EnablePaging(bool enable)
		{
			method_8("EnablePaging", enable);
		}
	}
}
