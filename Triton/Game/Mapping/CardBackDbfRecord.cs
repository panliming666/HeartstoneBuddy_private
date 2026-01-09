using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardBackDbfRecord")]
	public class CardBackDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public long m_Data1 => method_2<long>("m_Data1");

		public string m_Source => method_4("m_Source");

		public bool m_Enabled => method_2<bool>("m_Enabled");

		public int m_SortCategory => method_2<int>("m_SortCategory");

		public int m_SortOrder => method_2<int>("m_SortOrder");

		public string m_PrefabName => method_4("m_PrefabName");

		public DbfLocValue m_Name => method_3<DbfLocValue>("m_Name");

		public DbfLocValue m_Description => method_3<DbfLocValue>("m_Description");

		public DbfLocValue m_SourceDescription => method_3<DbfLocValue>("m_SourceDescription");

		public string NoteDesc => method_13("get_NoteDesc");

		public long Data1 => method_11<long>("get_Data1", Array.Empty<object>());

		public string Source => method_13("get_Source");

		public bool Enabled => method_11<bool>("get_Enabled", Array.Empty<object>());

		public int SortCategory => method_11<int>("get_SortCategory", Array.Empty<object>());

		public int SortOrder => method_11<int>("get_SortOrder", Array.Empty<object>());

		public string PrefabName => method_13("get_PrefabName");

		public DbfLocValue Name => method_14<DbfLocValue>("get_Name", Array.Empty<object>());

		public DbfLocValue Description => method_14<DbfLocValue>("get_Description", Array.Empty<object>());

		public DbfLocValue SourceDescription => method_14<DbfLocValue>("get_SourceDescription", Array.Empty<object>());

		public CardBackDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardBackDbfRecord(IntPtr address)
			: this(address, "CardBackDbfRecord")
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

		public void SetData1(long v)
		{
			method_8("SetData1", v);
		}

		public void SetSource(string v)
		{
			method_8("SetSource", v);
		}

		public void SetEnabled(bool v)
		{
			method_8("SetEnabled", v);
		}

		public void SetSortCategory(int v)
		{
			method_8("SetSortCategory", v);
		}

		public void SetSortOrder(int v)
		{
			method_8("SetSortOrder", v);
		}

		public void SetPrefabName(string v)
		{
			method_8("SetPrefabName", v);
		}

		public void SetName(DbfLocValue v)
		{
			method_8("SetName", v);
		}

		public void SetDescription(DbfLocValue v)
		{
			method_8("SetDescription", v);
		}

		public void SetSourceDescription(DbfLocValue v)
		{
			method_8("SetSourceDescription", v);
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
