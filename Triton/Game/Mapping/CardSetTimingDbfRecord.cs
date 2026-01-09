using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSetTimingDbfRecord")]
	public class CardSetTimingDbfRecord : DbfRecord
	{
		public int m_CardId => method_2<int>("m_CardId");

		public int m_CardSetId => method_2<int>("m_CardSetId");

		public string m_EventTimingEvent => method_4("m_EventTimingEvent");

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public int CardSetId => method_11<int>("get_CardSetId", Array.Empty<object>());

		public string EventTimingEvent => method_13("get_EventTimingEvent");

		public CardSetTimingDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSetTimingDbfRecord(IntPtr address)
			: this(address, "CardSetTimingDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetCardId(int v)
		{
			method_8("SetCardId", v);
		}

		public void SetCardSetId(int v)
		{
			method_8("SetCardSetId", v);
		}

		public void SetEventTimingEvent(string v)
		{
			method_8("SetEventTimingEvent", v);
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
