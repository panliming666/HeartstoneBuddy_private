using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FiresideGatheringFindEventDialog")]
	public class FiresideGatheringFindEventDialog : DialogBase
	{
		[Attribute38("FiresideGatheringFindEventDialog.Info")]
		public class Info : MonoClass
		{
			public Info(IntPtr address, string className)
				: base(address, className)
			{
			}

			public Info(IntPtr address)
				: this(address, "Info")
			{
			}
		}

		public UberText m_titleHeader => method_3<UberText>("m_titleHeader");

		public UIBButton m_joinButton => method_3<UIBButton>("m_joinButton");

		public UIBButton m_whereButton => method_3<UIBButton>("m_whereButton");

		public PegUIElement m_offClickCatcher => method_3<PegUIElement>("m_offClickCatcher");

		public FiresideGatheringFindEventDialog(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FiresideGatheringFindEventDialog(IntPtr address)
			: this(address, "FiresideGatheringFindEventDialog")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void Update()
		{
			method_8("Update");
		}

		public new void Show()
		{
			method_8("Show");
		}

		public new void Hide()
		{
			method_8("Hide");
		}

		public void SetInfo(Info info)
		{
			method_8("SetInfo", info);
		}

		public void OnJoinButtonPress(UIEvent e)
		{
			method_8("OnJoinButtonPress", e);
		}

		public void OnWhereButtonPress(UIEvent e)
		{
			method_8("OnWhereButtonPress", e);
		}
	}
}
