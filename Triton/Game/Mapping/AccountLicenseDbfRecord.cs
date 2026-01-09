using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AccountLicenseDbfRecord")]
	public class AccountLicenseDbfRecord : DbfRecord
	{
		public long m_LicenseId => method_2<long>("m_LicenseId");

		public long LicenseId => method_11<long>("get_LicenseId", Array.Empty<object>());

		public AccountLicenseDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AccountLicenseDbfRecord(IntPtr address)
			: this(address, "AccountLicenseDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetLicenseId(long v)
		{
			method_8("SetLicenseId", v);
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
