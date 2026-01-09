using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("AdventureMissionDbfRecord")]
	public class AdventureMissionDbfRecord : DbfRecord
	{
		public int m_ScenarioId => method_2<int>("m_ScenarioId");

		public string m_NoteDesc => method_4("m_NoteDesc");

		public int m_ReqWingId => method_2<int>("m_ReqWingId");

		public int m_ReqProgress => method_2<int>("m_ReqProgress");

		public ulong m_ReqFlags => method_2<ulong>("m_ReqFlags");

		public int m_GrantsWingId => method_2<int>("m_GrantsWingId");

		public int m_GrantsProgress => method_2<int>("m_GrantsProgress");

		public ulong m_GrantsFlags => method_2<ulong>("m_GrantsFlags");

		public string m_BossDefAssetPath => method_4("m_BossDefAssetPath");

		public string m_ClassChallengePrefabPopup => method_4("m_ClassChallengePrefabPopup");

		public int ScenarioId => method_11<int>("get_ScenarioId", Array.Empty<object>());

		public string NoteDesc => method_13("get_NoteDesc");

		public int ReqWingId => method_11<int>("get_ReqWingId", Array.Empty<object>());

		public int ReqProgress => method_11<int>("get_ReqProgress", Array.Empty<object>());

		public ulong ReqFlags => method_11<ulong>("get_ReqFlags", Array.Empty<object>());

		public int GrantsWingId => method_11<int>("get_GrantsWingId", Array.Empty<object>());

		public int GrantsProgress => method_11<int>("get_GrantsProgress", Array.Empty<object>());

		public ulong GrantsFlags => method_11<ulong>("get_GrantsFlags", Array.Empty<object>());

		public string BossDefAssetPath => method_13("get_BossDefAssetPath");

		public string ClassChallengePrefabPopup => method_13("get_ClassChallengePrefabPopup");

		public AdventureMissionDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public AdventureMissionDbfRecord(IntPtr address)
			: this(address, "AdventureMissionDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetScenarioId(int v)
		{
			method_8("SetScenarioId", v);
		}

		public void SetNoteDesc(string v)
		{
			method_8("SetNoteDesc", v);
		}

		public void SetReqWingId(int v)
		{
			method_8("SetReqWingId", v);
		}

		public void SetReqProgress(int v)
		{
			method_8("SetReqProgress", v);
		}

		public void SetReqFlags(ulong v)
		{
			method_8("SetReqFlags", v);
		}

		public void SetGrantsWingId(int v)
		{
			method_8("SetGrantsWingId", v);
		}

		public void SetGrantsProgress(int v)
		{
			method_8("SetGrantsProgress", v);
		}

		public void SetGrantsFlags(ulong v)
		{
			method_8("SetGrantsFlags", v);
		}

		public void SetBossDefAssetPath(string v)
		{
			method_8("SetBossDefAssetPath", v);
		}

		public void SetClassChallengePrefabPopup(string v)
		{
			method_8("SetClassChallengePrefabPopup", v);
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
