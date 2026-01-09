using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DeckCardDbfRecord")]
	public class DeckCardDbfRecord : DbfRecord
	{
		public int m_NextCard => method_2<int>("m_NextCard");

		public int m_CardId => method_2<int>("m_CardId");

		public int m_DeckId => method_2<int>("m_DeckId");

		public DbfLocValue m_Description => method_3<DbfLocValue>("m_Description");

		public int NextCard => method_11<int>("get_NextCard", Array.Empty<object>());

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public int DeckId => method_11<int>("get_DeckId", Array.Empty<object>());

		public DbfLocValue Description => method_14<DbfLocValue>("get_Description", Array.Empty<object>());

		public DeckCardDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DeckCardDbfRecord(IntPtr address)
			: this(address, "DeckCardDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetNextCard(int v)
		{
			method_8("SetNextCard", v);
		}

		public void SetCardId(int v)
		{
			method_8("SetCardId", v);
		}

		public void SetDeckId(int v)
		{
			method_8("SetDeckId", v);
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
