using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DisenchantButton")]
	public class DisenchantButton : CraftingButton
	{
		public string m_lastwarnedCard => method_4("m_lastwarnedCard");

		public DisenchantButton(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DisenchantButton(IntPtr address)
			: this(address, "DisenchantButton")
		{
		}

		public new void EnableButton()
		{
			method_8("EnableButton");
		}

		public new void OnRelease()
		{
			method_8("OnRelease");
		}

		public void OnReadyToStartDisenchant()
		{
			method_8("OnReadyToStartDisenchant");
		}

		public void OnConfirmDisenchantResponse(AlertPopup.Response response, object userData)
		{
			method_8("OnConfirmDisenchantResponse", response, userData);
		}

		public void DoDisenchant()
		{
			method_8("DoDisenchant");
		}

		public List<string> GetPostDisenchantInvalidDeckNames()
		{
			return method_14<Class272>("GetPostDisenchantInvalidDeckNames", Array.Empty<object>())?.method_25();
		}
	}
}
