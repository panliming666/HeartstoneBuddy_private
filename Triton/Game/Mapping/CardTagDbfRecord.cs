using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardTagDbfRecord")]
	public class CardTagDbfRecord : DbfRecord
	{
		public int m_CardId => method_2<int>("m_CardId");

		public int m_TagId => method_2<int>("m_TagId");

		public int m_TagValue => method_2<int>("m_TagValue");

		public bool m_IsReferenceTag => method_2<bool>("m_IsReferenceTag");

		public bool m_IsPowerKeywordTag => method_2<bool>("m_IsPowerKeywordTag");

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public int TagId => method_11<int>("get_TagId", Array.Empty<object>());

		public int TagValue => method_11<int>("get_TagValue", Array.Empty<object>());

		public bool IsReferenceTag => method_11<bool>("get_IsReferenceTag", Array.Empty<object>());

		public bool IsPowerKeywordTag => method_11<bool>("get_IsPowerKeywordTag", Array.Empty<object>());

		public CardTagDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardTagDbfRecord(IntPtr address)
			: this(address, "CardTagDbfRecord")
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

		public void SetTagId(int v)
		{
			method_8("SetTagId", v);
		}

		public void SetTagValue(int v)
		{
			method_8("SetTagValue", v);
		}

		public void SetIsReferenceTag(bool v)
		{
			method_8("SetIsReferenceTag", v);
		}

		public void SetIsPowerKeywordTag(bool v)
		{
			method_8("SetIsPowerKeywordTag", v);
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
