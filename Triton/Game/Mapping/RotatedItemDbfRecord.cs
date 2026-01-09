using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("RotatedItemDbfRecord")]
	public class RotatedItemDbfRecord : DbfRecord
	{
		public string m_RotationEvent => method_4("m_RotationEvent");

		public int m_ItemType => method_2<int>("m_ItemType");

		public int m_ItemId => method_2<int>("m_ItemId");

		public int m_CardSetId => method_2<int>("m_CardSetId");

		public int m_CardId => method_2<int>("m_CardId");

		public string RotationEvent => method_13("get_RotationEvent");

		public int ItemType => method_11<int>("get_ItemType", Array.Empty<object>());

		public int ItemId => method_11<int>("get_ItemId", Array.Empty<object>());

		public int CardSetId => method_11<int>("get_CardSetId", Array.Empty<object>());

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public RotatedItemDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public RotatedItemDbfRecord(IntPtr address)
			: this(address, "RotatedItemDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetRotationEvent(string v)
		{
			method_8("SetRotationEvent", v);
		}

		public void SetItemType(int v)
		{
			method_8("SetItemType", v);
		}

		public void SetItemId(int v)
		{
			method_8("SetItemId", v);
		}

		public void SetCardSetId(int v)
		{
			method_8("SetCardSetId", v);
		}

		public void SetCardId(int v)
		{
			method_8("SetCardId", v);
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
