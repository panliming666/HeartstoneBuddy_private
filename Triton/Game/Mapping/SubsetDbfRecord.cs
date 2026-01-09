using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("SubsetDbfRecord")]
	public class SubsetDbfRecord : DbfRecord
	{
		public SubsetDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public SubsetDbfRecord(IntPtr address)
			: this(address, "SubsetDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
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
