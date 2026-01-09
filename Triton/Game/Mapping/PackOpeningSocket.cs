using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("PackOpeningSocket")]
	public class PackOpeningSocket : PegUIElement
	{
		public Spell m_alertSpell => method_3<Spell>("m_alertSpell");

		public PackOpeningSocket(IntPtr address, string className)
			: base(address, className)
		{
		}

		public PackOpeningSocket(IntPtr address)
			: this(address, "PackOpeningSocket")
		{
		}

		public new void Awake()
		{
			method_8("Awake");
		}

		public void OnPackHeld()
		{
			method_8("OnPackHeld");
		}

		public void OnPackReleased()
		{
			method_8("OnPackReleased");
		}
	}
}
