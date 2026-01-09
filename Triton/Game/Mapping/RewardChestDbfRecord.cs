using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RewardChestDbfRecord")]
	public class RewardChestDbfRecord : DbfRecord
	{
		public DbfLocValue m_Name => method_3<DbfLocValue>("m_Name");

		public DbfLocValue m_Description => method_3<DbfLocValue>("m_Description");

		public DbfLocValue Name => method_14<DbfLocValue>("get_Name", Array.Empty<object>());

		public DbfLocValue Description => method_14<DbfLocValue>("get_Description", Array.Empty<object>());

		public RewardChestDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RewardChestDbfRecord(IntPtr address)
			: this(address, "RewardChestDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetName(DbfLocValue v)
		{
			method_8("SetName", v);
		}

		public void SetDescription(DbfLocValue v)
		{
			method_8("SetDescription", v);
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
