using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("QuestLogButton")]
	public class QuestLogButton : PegUIElement
	{
		public HighlightState m_highlight => method_3<HighlightState>("m_highlight");

		public QuestLogButton(IntPtr address, string className)
			: base(address, className)
		{
		}

		public QuestLogButton(IntPtr address)
			: this(address, "QuestLogButton")
		{
		}

		public void Start()
		{
			method_8("Start");
		}

		public void OnButtonOver(UIEvent e)
		{
			method_8("OnButtonOver", e);
		}

		public void OnButtonOut(UIEvent e)
		{
			method_8("OnButtonOut", e);
		}
	}
}
