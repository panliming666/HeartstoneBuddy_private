using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GameSaveKeyDbfRecord")]
	public class GameSaveKeyDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public int m_OwnerType => method_2<int>("m_OwnerType");

		public string NoteDesc => method_13("get_NoteDesc");

		public int OwnerType => method_11<int>("get_OwnerType", Array.Empty<object>());

		public GameSaveKeyDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GameSaveKeyDbfRecord(IntPtr address)
			: this(address, "GameSaveKeyDbfRecord")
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

		public void SetOwnerType(int v)
		{
			method_8("SetOwnerType", v);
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
