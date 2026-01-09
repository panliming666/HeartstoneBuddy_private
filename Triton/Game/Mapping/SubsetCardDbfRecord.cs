using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SubsetCardDbfRecord")]
	public class SubsetCardDbfRecord : DbfRecord
	{
		public int m_SubsetId => method_2<int>("m_SubsetId");

		public int m_CardId => method_2<int>("m_CardId");

		public int SubsetId => method_11<int>("get_SubsetId", Array.Empty<object>());

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public SubsetCardDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SubsetCardDbfRecord(IntPtr address)
			: this(address, "SubsetCardDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetSubsetId(int v)
		{
			method_8("SetSubsetId", v);
		}

		public void SetCardId(int v)
		{
			method_8("SetCardId", v);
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
