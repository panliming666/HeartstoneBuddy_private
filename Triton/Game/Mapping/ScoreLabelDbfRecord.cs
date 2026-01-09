using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("ScoreLabelDbfRecord")]
	public class ScoreLabelDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public DbfLocValue m_Text => method_3<DbfLocValue>("m_Text");

		public string NoteDesc => method_13("get_NoteDesc");

		public DbfLocValue Text => method_14<DbfLocValue>("get_Text", Array.Empty<object>());

		public ScoreLabelDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public ScoreLabelDbfRecord(IntPtr address)
			: this(address, "ScoreLabelDbfRecord")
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

		public void SetText(DbfLocValue v)
		{
			method_8("SetText", v);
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
