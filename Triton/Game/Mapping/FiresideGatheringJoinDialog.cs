using System;
using ns27;
using Triton.Game.Mono;

namespace Triton.Game.Mapping
{
	[Attribute38("FiresideGatheringJoinDialog")]
	public class FiresideGatheringJoinDialog : DialogBase
	{
		[Attribute38("FiresideGatheringJoinDialog.Info")]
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

		public UIBButton m_joinButton => method_3<UIBButton>("m_joinButton");

		public UIBButton m_declineButton => method_3<UIBButton>("m_declineButton");

		public FiresideGatheringJoinDialog(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FiresideGatheringJoinDialog(IntPtr address)
			: this(address, "FiresideGatheringJoinDialog")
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

		public void OnDeclineButtonPress(UIEvent e)
		{
			method_8("OnDeclineButtonPress", e);
		}
	}
}
