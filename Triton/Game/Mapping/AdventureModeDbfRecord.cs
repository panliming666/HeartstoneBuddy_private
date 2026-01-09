using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AdventureModeDbfRecord")]
	public class AdventureModeDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public string NoteDesc => method_13("get_NoteDesc");

		public AdventureModeDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AdventureModeDbfRecord(IntPtr address)
			: this(address, "AdventureModeDbfRecord")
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
