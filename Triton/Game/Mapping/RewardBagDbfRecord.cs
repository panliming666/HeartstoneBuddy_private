using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RewardBagDbfRecord")]
	public class RewardBagDbfRecord : DbfRecord
	{
		public int m_BagId => method_2<int>("m_BagId");

		public string m_Reward => method_4("m_Reward");

		public int BagId => method_11<int>("get_BagId", Array.Empty<object>());

		public string Reward => method_13("get_Reward");

		public RewardBagDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RewardBagDbfRecord(IntPtr address)
			: this(address, "RewardBagDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetBagId(int v)
		{
			method_8("SetBagId", v);
		}

		public void SetReward(string v)
		{
			method_8("SetReward", v);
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
