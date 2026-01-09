using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("KeywordTextDbfRecord")]
	public class KeywordTextDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public int m_Tag => method_2<int>("m_Tag");

		public string m_Name => method_4("m_Name");

		public string m_Text => method_4("m_Text");

		public string m_RefText => method_4("m_RefText");

		public string m_CollectionText => method_4("m_CollectionText");

		public string NoteDesc => method_13("get_NoteDesc");

		public int Tag => method_11<int>("get_Tag", Array.Empty<object>());

		public string Name => method_13("get_Name");

		public string Text => method_13("get_Text");

		public string RefText => method_13("get_RefText");

		public string CollectionText => method_13("get_CollectionText");

		public KeywordTextDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public KeywordTextDbfRecord(IntPtr address)
			: this(address, "KeywordTextDbfRecord")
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

		public void SetTag(int v)
		{
			method_8("SetTag", v);
		}

		public void SetName(string v)
		{
			method_8("SetName", v);
		}

		public void SetText(string v)
		{
			method_8("SetText", v);
		}

		public void SetRefText(string v)
		{
			method_8("SetRefText", v);
		}

		public void SetCollectionText(string v)
		{
			method_8("SetCollectionText", v);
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
