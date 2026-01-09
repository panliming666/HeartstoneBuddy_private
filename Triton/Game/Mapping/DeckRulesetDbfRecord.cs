using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckRulesetDbfRecord")]
	public class DeckRulesetDbfRecord : DbfRecord
	{
		public DeckRulesetDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckRulesetDbfRecord(IntPtr address)
			: this(address, "DeckRulesetDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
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
