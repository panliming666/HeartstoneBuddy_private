using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackPagingArrowBase")]
	public class CardBackPagingArrowBase : MonoBehaviour
	{
		public CardBackPagingArrowBase(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackPagingArrowBase(IntPtr address)
			: this(address, "CardBackPagingArrowBase")
		{
		}

		public void EnablePaging(bool enable)
		{
			method_8("EnablePaging", enable);
		}
	}
}
