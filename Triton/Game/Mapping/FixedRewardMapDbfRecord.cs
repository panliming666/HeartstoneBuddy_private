using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("FixedRewardMapDbfRecord")]
	public class FixedRewardMapDbfRecord : DbfRecord
	{
		public int m_ActionId => method_2<int>("m_ActionId");

		public int m_RewardId => method_2<int>("m_RewardId");

		public int m_RewardCount => method_2<int>("m_RewardCount");

		public string m_NoteDesc => method_4("m_NoteDesc");

		public bool m_UseQuestToast => method_2<bool>("m_UseQuestToast");

		public string m_RewardTiming => method_4("m_RewardTiming");

		public DbfLocValue m_ToastName => method_3<DbfLocValue>("m_ToastName");

		public DbfLocValue m_ToastDescription => method_3<DbfLocValue>("m_ToastDescription");

		public int m_SortOrder => method_2<int>("m_SortOrder");

		public int ActionId => method_11<int>("get_ActionId", Array.Empty<object>());

		public int RewardId => method_11<int>("get_RewardId", Array.Empty<object>());

		public int RewardCount => method_11<int>("get_RewardCount", Array.Empty<object>());

		public string NoteDesc => method_13("get_NoteDesc");

		public bool UseQuestToast => method_11<bool>("get_UseQuestToast", Array.Empty<object>());

		public string RewardTiming => method_13("get_RewardTiming");

		public DbfLocValue ToastName => method_14<DbfLocValue>("get_ToastName", Array.Empty<object>());

		public DbfLocValue ToastDescription => method_14<DbfLocValue>("get_ToastDescription", Array.Empty<object>());

		public int SortOrder => method_11<int>("get_SortOrder", Array.Empty<object>());

		public FixedRewardMapDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public FixedRewardMapDbfRecord(IntPtr address)
			: this(address, "FixedRewardMapDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetActionId(int v)
		{
			method_8("SetActionId", v);
		}

		public void SetRewardId(int v)
		{
			method_8("SetRewardId", v);
		}

		public void SetRewardCount(int v)
		{
			method_8("SetRewardCount", v);
		}

		public void SetNoteDesc(string v)
		{
			method_8("SetNoteDesc", v);
		}

		public void SetUseQuestToast(bool v)
		{
			method_8("SetUseQuestToast", v);
		}

		public void SetRewardTiming(string v)
		{
			method_8("SetRewardTiming", v);
		}

		public void SetToastName(DbfLocValue v)
		{
			method_8("SetToastName", v);
		}

		public void SetToastDescription(DbfLocValue v)
		{
			method_8("SetToastDescription", v);
		}

		public void SetSortOrder(int v)
		{
			method_8("SetSortOrder", v);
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
