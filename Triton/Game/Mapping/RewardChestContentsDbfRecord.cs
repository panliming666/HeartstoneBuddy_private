using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RewardChestContentsDbfRecord")]
	public class RewardChestContentsDbfRecord : DbfRecord
	{
		public int m_RewardChestId => method_2<int>("m_RewardChestId");

		public int m_RewardLevel => method_2<int>("m_RewardLevel");

		public int m_Bag1 => method_2<int>("m_Bag1");

		public int m_Bag2 => method_2<int>("m_Bag2");

		public int m_Bag3 => method_2<int>("m_Bag3");

		public int m_Bag4 => method_2<int>("m_Bag4");

		public int m_Bag5 => method_2<int>("m_Bag5");

		public int m_Bag6 => method_2<int>("m_Bag6");

		public int RewardChestId => method_11<int>("get_RewardChestId", Array.Empty<object>());

		public int RewardLevel => method_11<int>("get_RewardLevel", Array.Empty<object>());

		public int Bag1 => method_11<int>("get_Bag1", Array.Empty<object>());

		public int Bag2 => method_11<int>("get_Bag2", Array.Empty<object>());

		public int Bag3 => method_11<int>("get_Bag3", Array.Empty<object>());

		public int Bag4 => method_11<int>("get_Bag4", Array.Empty<object>());

		public int Bag5 => method_11<int>("get_Bag5", Array.Empty<object>());

		public int Bag6 => method_11<int>("get_Bag6", Array.Empty<object>());

		public RewardChestContentsDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RewardChestContentsDbfRecord(IntPtr address)
			: this(address, "RewardChestContentsDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetRewardChestId(int v)
		{
			method_8("SetRewardChestId", v);
		}

		public void SetRewardLevel(int v)
		{
			method_8("SetRewardLevel", v);
		}

		public void SetBag1(int v)
		{
			method_8("SetBag1", v);
		}

		public void SetBag2(int v)
		{
			method_8("SetBag2", v);
		}

		public void SetBag3(int v)
		{
			method_8("SetBag3", v);
		}

		public void SetBag4(int v)
		{
			method_8("SetBag4", v);
		}

		public void SetBag5(int v)
		{
			method_8("SetBag5", v);
		}

		public void SetBag6(int v)
		{
			method_8("SetBag6", v);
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
