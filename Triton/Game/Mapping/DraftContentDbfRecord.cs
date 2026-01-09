using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("DraftContentDbfRecord")]
	public class DraftContentDbfRecord : DbfRecord
	{
		public string m_NoteDesc => method_4("m_NoteDesc");

		public int m_Slot => method_2<int>("m_Slot");

		public int m_DeckId => method_2<int>("m_DeckId");

		public int m_SlotType => method_2<int>("m_SlotType");

		public string NoteDesc => method_13("get_NoteDesc");

		public int Slot => method_11<int>("get_Slot", Array.Empty<object>());

		public int DeckId => method_11<int>("get_DeckId", Array.Empty<object>());

		public int SlotType => method_11<int>("get_SlotType", Array.Empty<object>());

		public DraftContentDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public DraftContentDbfRecord(IntPtr address)
			: this(address, "DraftContentDbfRecord")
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

		public void SetSlot(int v)
		{
			method_8("SetSlot", v);
		}

		public void SetDeckId(int v)
		{
			method_8("SetDeckId", v);
		}

		public void SetSlotType(int v)
		{
			method_8("SetSlotType", v);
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
