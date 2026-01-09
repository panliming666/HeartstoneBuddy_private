using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardDiscoverStringDbfRecord")]
	public class CardDiscoverStringDbfRecord : DbfRecord
	{
		public string m_NoteMiniGuid => method_4("m_NoteMiniGuid");

		public string m_StringId => method_4("m_StringId");

		public string NoteMiniGuid => method_13("get_NoteMiniGuid");

		public string StringId => method_13("get_StringId");

		public CardDiscoverStringDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardDiscoverStringDbfRecord(IntPtr address)
			: this(address, "CardDiscoverStringDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetNoteMiniGuid(string v)
		{
			method_8("SetNoteMiniGuid", v);
		}

		public void SetStringId(string v)
		{
			method_8("SetStringId", v);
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
