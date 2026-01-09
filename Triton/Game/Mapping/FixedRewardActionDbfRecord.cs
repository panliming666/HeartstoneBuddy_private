using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FixedRewardActionDbfRecord")]
	public class FixedRewardActionDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public string m_Type => method_4("m_Type");

		public int m_WingId => method_2<int>("m_WingId");

		public int m_WingProgress => method_2<int>("m_WingProgress");

		public ulong m_WingFlags => method_2<ulong>("m_WingFlags");

		public int m_ClassId => method_2<int>("m_ClassId");

		public int m_HeroLevel => method_2<int>("m_HeroLevel");

		public int m_TutorialProgress => method_2<int>("m_TutorialProgress");

		public ulong m_MetaActionFlags => method_2<ulong>("m_MetaActionFlags");

		public int m_AchieveId => method_2<int>("m_AchieveId");

		public long m_AccountLicenseId => method_2<long>("m_AccountLicenseId");

		public ulong m_AccountLicenseFlags => method_2<ulong>("m_AccountLicenseFlags");

		public string NoteDesc => method_13("get_NoteDesc");

		public string Type => method_13("get_Type");

		public int WingId => method_11<int>("get_WingId", Array.Empty<object>());

		public int WingProgress => method_11<int>("get_WingProgress", Array.Empty<object>());

		public ulong WingFlags => method_11<ulong>("get_WingFlags", Array.Empty<object>());

		public int ClassId => method_11<int>("get_ClassId", Array.Empty<object>());

		public int HeroLevel => method_11<int>("get_HeroLevel", Array.Empty<object>());

		public int TutorialProgress => method_11<int>("get_TutorialProgress", Array.Empty<object>());

		public ulong MetaActionFlags => method_11<ulong>("get_MetaActionFlags", Array.Empty<object>());

		public int AchieveId => method_11<int>("get_AchieveId", Array.Empty<object>());

		public long AccountLicenseId => method_11<long>("get_AccountLicenseId", Array.Empty<object>());

		public ulong AccountLicenseFlags => method_11<ulong>("get_AccountLicenseFlags", Array.Empty<object>());

		public FixedRewardActionDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FixedRewardActionDbfRecord(IntPtr address)
			: this(address, "FixedRewardActionDbfRecord")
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

		public void SetType(string v)
		{
			method_8("SetType", v);
		}

		public void SetWingId(int v)
		{
			method_8("SetWingId", v);
		}

		public void SetWingProgress(int v)
		{
			method_8("SetWingProgress", v);
		}

		public void SetWingFlags(ulong v)
		{
			method_8("SetWingFlags", v);
		}

		public void SetClassId(int v)
		{
			method_8("SetClassId", v);
		}

		public void SetHeroLevel(int v)
		{
			method_8("SetHeroLevel", v);
		}

		public void SetTutorialProgress(int v)
		{
			method_8("SetTutorialProgress", v);
		}

		public void SetMetaActionFlags(ulong v)
		{
			method_8("SetMetaActionFlags", v);
		}

		public void SetAchieveId(int v)
		{
			method_8("SetAchieveId", v);
		}

		public void SetAccountLicenseId(long v)
		{
			method_8("SetAccountLicenseId", v);
		}

		public void SetAccountLicenseFlags(ulong v)
		{
			method_8("SetAccountLicenseFlags", v);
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
