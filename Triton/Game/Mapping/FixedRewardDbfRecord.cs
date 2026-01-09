using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FixedRewardDbfRecord")]
	public class FixedRewardDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public string m_Type => method_4("m_Type");

		public int m_CardId => method_2<int>("m_CardId");

		public int m_CardPremium => method_2<int>("m_CardPremium");

		public int m_CardBackId => method_2<int>("m_CardBackId");

		public int m_MetaActionId => method_2<int>("m_MetaActionId");

		public ulong m_MetaActionFlags => method_2<ulong>("m_MetaActionFlags");

		public string NoteDesc => method_13("get_NoteDesc");

		public string Type => method_13("get_Type");

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public int CardPremium => method_11<int>("get_CardPremium", Array.Empty<object>());

		public int CardBackId => method_11<int>("get_CardBackId", Array.Empty<object>());

		public int MetaActionId => method_11<int>("get_MetaActionId", Array.Empty<object>());

		public ulong MetaActionFlags => method_11<ulong>("get_MetaActionFlags", Array.Empty<object>());

		public FixedRewardDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FixedRewardDbfRecord(IntPtr address)
			: this(address, "FixedRewardDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetNoteDesc(string v)
		{
			method_8("SetNoteDesc", v);
		}

		public void SetType(string v)
		{
			method_8("SetType", v);
		}

		public void SetCardId(int v)
		{
			method_8("SetCardId", v);
		}

		public void SetCardPremium(int v)
		{
			method_8("SetCardPremium", v);
		}

		public void SetCardBackId(int v)
		{
			method_8("SetCardBackId", v);
		}

		public void SetMetaActionId(int v)
		{
			method_8("SetMetaActionId", v);
		}

		public void SetMetaActionFlags(ulong v)
		{
			method_8("SetMetaActionFlags", v);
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
