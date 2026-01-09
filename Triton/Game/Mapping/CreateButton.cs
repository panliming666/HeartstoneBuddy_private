using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CreateButton")]
	public class CreateButton : CraftingButton
	{
		public CreateButton(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CreateButton(IntPtr address)
			: this(address, "CreateButton")
		{
		}

		public new void OnRelease()
		{
			method_8("OnRelease");
		}

		public void OnConfirmCreateResponse(AlertPopup.Response response, object userData)
		{
			method_8("OnConfirmCreateResponse", response, userData);
		}

		public new void EnableButton()
		{
			method_8("EnableButton");
		}

		public void DoCreate()
		{
			method_8("DoCreate");
		}
	}
}
