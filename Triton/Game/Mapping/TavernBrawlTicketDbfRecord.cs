using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("TavernBrawlTicketDbfRecord")]
	public class TavernBrawlTicketDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public bool m_CanBeOwned => method_2<bool>("m_CanBeOwned");

		public bool m_CanBePurchased => method_2<bool>("m_CanBePurchased");

		public DbfLocValue m_StoreName => method_3<DbfLocValue>("m_StoreName");

		public string NoteDesc => method_13("get_NoteDesc");

		public bool CanBeOwned => method_11<bool>("get_CanBeOwned", Array.Empty<object>());

		public bool CanBePurchased => method_11<bool>("get_CanBePurchased", Array.Empty<object>());

		public DbfLocValue StoreName => method_14<DbfLocValue>("get_StoreName", Array.Empty<object>());

		public TavernBrawlTicketDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public TavernBrawlTicketDbfRecord(IntPtr address)
			: this(address, "TavernBrawlTicketDbfRecord")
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

		public void SetCanBeOwned(bool v)
		{
			method_8("SetCanBeOwned", v);
		}

		public void SetCanBePurchased(bool v)
		{
			method_8("SetCanBePurchased", v);
		}

		public void SetStoreName(DbfLocValue v)
		{
			method_8("SetStoreName", v);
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
