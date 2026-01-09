using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRulesetRuleSubsetDbfRecord")]
	public class DeckRulesetRuleSubsetDbfRecord : DbfRecord
	{
		public int m_DeckRulesetRuleId => method_2<int>("m_DeckRulesetRuleId");

		public int m_SubsetId => method_2<int>("m_SubsetId");

		public int DeckRulesetRuleId => method_11<int>("get_DeckRulesetRuleId", Array.Empty<object>());

		public int SubsetId => method_11<int>("get_SubsetId", Array.Empty<object>());

		public DeckRulesetRuleSubsetDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRulesetRuleSubsetDbfRecord(IntPtr address)
			: this(address, "DeckRulesetRuleSubsetDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetDeckRulesetRuleId(int v)
		{
			method_8("SetDeckRulesetRuleId", v);
		}

		public void SetSubsetId(int v)
		{
			method_8("SetSubsetId", v);
		}

		public new object GetVar(string name)
		{
			return method_14<object>("GetVar", new object[1] { name });
		}

		public new void SetVar(string name, object val)
		{
			method_8("SetVar", name, val);
		}

		public new Type GetVarType(string name)
		{
			return method_14<Type>("GetVarType", new object[1] { name });
		}
	}
}
