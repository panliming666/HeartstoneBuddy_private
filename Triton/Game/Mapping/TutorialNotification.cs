using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TutorialNotification")]
	public class TutorialNotification : Notification
	{
		public UIBButton m_ButtonStart => method_3<UIBButton>("m_ButtonStart");

		public UberText m_WantedText => method_3<UberText>("m_WantedText");

		public TutorialNotification(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TutorialNotification(IntPtr address)
			: this(address, "TutorialNotification")
		{
		}

		public void SetWantedText(string txt)
		{
			method_8("SetWantedText", txt);
		}
	}
}
