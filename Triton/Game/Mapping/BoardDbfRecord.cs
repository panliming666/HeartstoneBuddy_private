using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("BoardDbfRecord")]
	public class BoardDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public string m_Prefab => method_4("m_Prefab");

		public string NoteDesc => method_13("get_NoteDesc");

		public string Prefab => method_13("get_Prefab");

		public BoardDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public BoardDbfRecord(IntPtr address)
			: this(address, "BoardDbfRecord")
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

		public void SetPrefab(string v)
		{
			method_8("SetPrefab", v);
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
