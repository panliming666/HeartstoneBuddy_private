using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("WingDbfRecord")]
	public class WingDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public int m_AdventureId => method_2<int>("m_AdventureId");

		public int m_SortOrder => method_2<int>("m_SortOrder");

		public int m_UnlockOrder => method_2<int>("m_UnlockOrder");

		public string m_Release => method_4("m_Release");

		public string m_RequiredEvent => method_4("m_RequiredEvent");

		public int m_OwnershipPrereqWingId => method_2<int>("m_OwnershipPrereqWingId");

		public DbfLocValue m_Name => method_3<DbfLocValue>("m_Name");

		public DbfLocValue m_NameShort => method_3<DbfLocValue>("m_NameShort");

		public DbfLocValue m_ClassChallengeRewardSource => method_3<DbfLocValue>("m_ClassChallengeRewardSource");

		public string m_AdventureWingDefPrefab => method_4("m_AdventureWingDefPrefab");

		public DbfLocValue m_ComingSoonLabel => method_3<DbfLocValue>("m_ComingSoonLabel");

		public DbfLocValue m_RequiresLabel => method_3<DbfLocValue>("m_RequiresLabel");

		public int m_OpenPrereqWingId => method_2<int>("m_OpenPrereqWingId");

		public DbfLocValue m_OpenDiscouragedLabel => method_3<DbfLocValue>("m_OpenDiscouragedLabel");

		public DbfLocValue m_OpenDiscouragedWarning => method_3<DbfLocValue>("m_OpenDiscouragedWarning");

		public bool m_MustCompleteOpenPrereq => method_2<bool>("m_MustCompleteOpenPrereq");

		public bool m_UnlocksAutomatically => method_2<bool>("m_UnlocksAutomatically");

		public string NoteDesc => method_13("get_NoteDesc");

		public int AdventureId => method_11<int>("get_AdventureId", Array.Empty<object>());

		public int SortOrder => method_11<int>("get_SortOrder", Array.Empty<object>());

		public int UnlockOrder => method_11<int>("get_UnlockOrder", Array.Empty<object>());

		public string Release => method_13("get_Release");

		public string RequiredEvent => method_13("get_RequiredEvent");

		public int OwnershipPrereqWingId => method_11<int>("get_OwnershipPrereqWingId", Array.Empty<object>());

		public DbfLocValue Name => method_14<DbfLocValue>("get_Name", Array.Empty<object>());

		public DbfLocValue NameShort => method_14<DbfLocValue>("get_NameShort", Array.Empty<object>());

		public DbfLocValue ClassChallengeRewardSource => method_14<DbfLocValue>("get_ClassChallengeRewardSource", Array.Empty<object>());

		public string AdventureWingDefPrefab => method_13("get_AdventureWingDefPrefab");

		public DbfLocValue ComingSoonLabel => method_14<DbfLocValue>("get_ComingSoonLabel", Array.Empty<object>());

		public DbfLocValue RequiresLabel => method_14<DbfLocValue>("get_RequiresLabel", Array.Empty<object>());

		public int OpenPrereqWingId => method_11<int>("get_OpenPrereqWingId", Array.Empty<object>());

		public DbfLocValue OpenDiscouragedLabel => method_14<DbfLocValue>("get_OpenDiscouragedLabel", Array.Empty<object>());

		public DbfLocValue OpenDiscouragedWarning => method_14<DbfLocValue>("get_OpenDiscouragedWarning", Array.Empty<object>());

		public bool MustCompleteOpenPrereq => method_11<bool>("get_MustCompleteOpenPrereq", Array.Empty<object>());

		public bool UnlocksAutomatically => method_11<bool>("get_UnlocksAutomatically", Array.Empty<object>());

		public WingDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public WingDbfRecord(IntPtr address)
			: this(address, "WingDbfRecord")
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

		public void SetAdventureId(int v)
		{
			method_8("SetAdventureId", v);
		}

		public void SetSortOrder(int v)
		{
			method_8("SetSortOrder", v);
		}

		public void SetUnlockOrder(int v)
		{
			method_8("SetUnlockOrder", v);
		}

		public void SetRelease(string v)
		{
			method_8("SetRelease", v);
		}

		public void SetRequiredEvent(string v)
		{
			method_8("SetRequiredEvent", v);
		}

		public void SetOwnershipPrereqWingId(int v)
		{
			method_8("SetOwnershipPrereqWingId", v);
		}

		public void SetName(DbfLocValue v)
		{
			method_8("SetName", v);
		}

		public void SetNameShort(DbfLocValue v)
		{
			method_8("SetNameShort", v);
		}

		public void SetClassChallengeRewardSource(DbfLocValue v)
		{
			method_8("SetClassChallengeRewardSource", v);
		}

		public void SetAdventureWingDefPrefab(string v)
		{
			method_8("SetAdventureWingDefPrefab", v);
		}

		public void SetComingSoonLabel(DbfLocValue v)
		{
			method_8("SetComingSoonLabel", v);
		}

		public void SetRequiresLabel(DbfLocValue v)
		{
			method_8("SetRequiresLabel", v);
		}

		public void SetOpenPrereqWingId(int v)
		{
			method_8("SetOpenPrereqWingId", v);
		}

		public void SetOpenDiscouragedLabel(DbfLocValue v)
		{
			method_8("SetOpenDiscouragedLabel", v);
		}

		public void SetOpenDiscouragedWarning(DbfLocValue v)
		{
			method_8("SetOpenDiscouragedWarning", v);
		}

		public void SetMustCompleteOpenPrereq(bool v)
		{
			method_8("SetMustCompleteOpenPrereq", v);
		}

		public void SetUnlocksAutomatically(bool v)
		{
			method_8("SetUnlocksAutomatically", v);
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
