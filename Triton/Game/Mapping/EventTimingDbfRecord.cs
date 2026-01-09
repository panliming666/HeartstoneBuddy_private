using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("EventTimingDbfRecord")]
	public class EventTimingDbfRecord : DbfRecord
	{
		public string m_RequiresUnlock => method_4("m_RequiresUnlock");

		public string RequiresUnlock => method_13("get_RequiresUnlock");

		public EventTimingDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public EventTimingDbfRecord(IntPtr address)
			: this(address, "EventTimingDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetRequiresUnlock(string v)
		{
			method_8("SetRequiresUnlock", v);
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
