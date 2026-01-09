using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoxLogo")]
	public class BoxLogo : MonoBehaviour
	{
		public enum State
		{
			SHOWN,
			HIDDEN
		}

		public Box m_parent => method_3<Box>("m_parent");

		public BoxLogoStateInfo m_info => method_3<BoxLogoStateInfo>("m_info");

		public State m_state => method_2<State>("m_state");

		public BoxLogo(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoxLogo(IntPtr address)
			: this(address, "BoxLogo")
		{
		}

		public Box GetParent()
		{
			return method_14<Box>("GetParent", Array.Empty<object>());
		}

		public void SetParent(Box parent)
		{
			method_8("SetParent", parent);
		}

		public BoxLogoStateInfo GetInfo()
		{
			return method_14<BoxLogoStateInfo>("GetInfo", Array.Empty<object>());
		}

		public void SetInfo(BoxLogoStateInfo info)
		{
			method_8("SetInfo", info);
		}

		public bool ChangeState(State state)
		{
			return method_11<bool>("ChangeState", new object[1] { state });
		}

		public void UpdateState(State state)
		{
			method_8("UpdateState", state);
		}
	}
}
