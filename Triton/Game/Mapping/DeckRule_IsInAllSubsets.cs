using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRule_IsInAllSubsets")]
	public class DeckRule_IsInAllSubsets : DeckRule
	{
		public DeckRule_IsInAllSubsets(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRule_IsInAllSubsets(IntPtr address)
			: this(address, "DeckRule_IsInAllSubsets")
		{
		}

		public new bool Filter(EntityDef def)
		{
			return method_11<bool>("Filter", new object[1] { def });
		}
	}
}
