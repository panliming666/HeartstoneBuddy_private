using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("QuestDialogDbfRecord")]
	public class QuestDialogDbfRecord : DbfRecord
	{
		public int m_OnCompleteBannerId => method_2<int>("m_OnCompleteBannerId");

		public string m_NoteDesc => method_4("m_NoteDesc");

		public int OnCompleteBannerId => method_11<int>("get_OnCompleteBannerId", Array.Empty<object>());

		public string NoteDesc => method_13("get_NoteDesc");

		public QuestDialogDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public QuestDialogDbfRecord(IntPtr address)
			: this(address, "QuestDialogDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetOnCompleteBannerId(int v)
		{
			method_8("SetOnCompleteBannerId", v);
		}

		public void SetNoteDesc(string v)
		{
			method_8("SetNoteDesc", v);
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
