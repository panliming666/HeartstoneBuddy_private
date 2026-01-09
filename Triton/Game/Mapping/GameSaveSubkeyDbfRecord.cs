using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("GameSaveSubkeyDbfRecord")]
	public class GameSaveSubkeyDbfRecord : DbfRecord
	{
		public int m_GameSaveKeyId => method_2<int>("m_GameSaveKeyId");

		public string m_NoteDesc => method_4("m_NoteDesc");

		public int GameSaveKeyId => method_11<int>("get_GameSaveKeyId", Array.Empty<object>());

		public string NoteDesc => method_13("get_NoteDesc");

		public GameSaveSubkeyDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public GameSaveSubkeyDbfRecord(IntPtr address)
			: this(address, "GameSaveSubkeyDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetGameSaveKeyId(int v)
		{
			method_8("SetGameSaveKeyId", v);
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
