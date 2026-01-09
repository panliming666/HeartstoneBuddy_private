using System;
using System.Collections.Generic;
using ns26;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MultiColumnTooltipPanel")]
	public class MultiColumnTooltipPanel : ResizableTooltipPanel
	{
		public List<UberText> m_textColumns => method_3<Class271<UberText>>("m_textColumns")?.method_25();

		public MultiColumnTooltipPanel(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MultiColumnTooltipPanel(IntPtr address)
			: this(address, "MultiColumnTooltipPanel")
		{
		}

		public new void Initialize(string keywordName, string keywordText)
		{
			method_8("Initialize", keywordName, keywordText);
		}
	}
}
