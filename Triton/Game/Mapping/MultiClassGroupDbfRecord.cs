using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("MultiClassGroupDbfRecord")]
	public class MultiClassGroupDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public string m_IconAssetPath => method_4("m_IconAssetPath");

		public string NoteDesc => method_13("get_NoteDesc");

		public string IconAssetPath => method_13("get_IconAssetPath");

		public MultiClassGroupDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public MultiClassGroupDbfRecord(IntPtr address)
			: this(address, "MultiClassGroupDbfRecord")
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

		public void SetIconAssetPath(string v)
		{
			method_8("SetIconAssetPath", v);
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
