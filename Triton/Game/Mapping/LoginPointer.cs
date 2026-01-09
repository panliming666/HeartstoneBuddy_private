using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("LoginPointer")]
	public class LoginPointer : PegUIElement
	{
		public LoginPointer(IntPtr address, string className)
			: base(address, className)
		{
		}

		public LoginPointer(IntPtr address)
			: this(address, "LoginPointer")
		{
		}

		public new void OnPress()
		{
			method_8("OnPress");
		}
	}
}
