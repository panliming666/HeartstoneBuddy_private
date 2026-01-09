using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("HiddenLicenseDbfRecord")]
	public class HiddenLicenseDbfRecord : DbfRecord
	{
		public int m_AccountLicenseId => method_2<int>("m_AccountLicenseId");

		public string m_NoteDesc => method_4("m_NoteDesc");

		public int AccountLicenseId => method_11<int>("get_AccountLicenseId", Array.Empty<object>());

		public string NoteDesc => method_13("get_NoteDesc");

		public HiddenLicenseDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public HiddenLicenseDbfRecord(IntPtr address)
			: this(address, "HiddenLicenseDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetAccountLicenseId(int v)
		{
			method_8("SetAccountLicenseId", v);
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
