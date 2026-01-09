using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackPagingArrowPhone")]
	public class CardBackPagingArrowPhone : CardBackPagingArrowBase
	{
		public PegUIElement button => method_3<PegUIElement>("button");

		public CardBackPagingArrowPhone(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackPagingArrowPhone(IntPtr address)
			: this(address, "CardBackPagingArrowPhone")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void OnButtonReleased(UIEvent e)
		{
			method_8("OnButtonReleased", e);
		}

		public new void EnablePaging(bool enable)
		{
			method_8("EnablePaging", enable);
		}
	}
}
