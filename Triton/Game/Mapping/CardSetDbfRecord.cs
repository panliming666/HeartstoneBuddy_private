using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardSetDbfRecord")]
	public class CardSetDbfRecord : DbfRecord
	{
		public string m_StandardEvent => method_4("m_StandardEvent");

		public bool m_CraftableWhenWild => method_2<bool>("m_CraftableWhenWild");

		public string m_CardWatermarkTexture => method_4("m_CardWatermarkTexture");

		public string m_FilterIconTexture => method_4("m_FilterIconTexture");

		public float m_FilterIconOffsetX => method_2<float>("m_FilterIconOffsetX");

		public float m_FilterIconOffsetY => method_2<float>("m_FilterIconOffsetY");

		public string StandardEvent => method_13("get_StandardEvent");

		public bool CraftableWhenWild => method_11<bool>("get_CraftableWhenWild", Array.Empty<object>());

		public string CardWatermarkTexture => method_13("get_CardWatermarkTexture");

		public string FilterIconTexture => method_13("get_FilterIconTexture");

		public float FilterIconOffsetX => method_11<float>("get_FilterIconOffsetX", Array.Empty<object>());

		public float FilterIconOffsetY => method_11<float>("get_FilterIconOffsetY", Array.Empty<object>());

		public CardSetDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardSetDbfRecord(IntPtr address)
			: this(address, "CardSetDbfRecord")
		{
		}

		public new void StripUnusedLocales()
		{
			method_8("StripUnusedLocales");
		}

		public void SetStandardEvent(string v)
		{
			method_8("SetStandardEvent", v);
		}

		public void SetCraftableWhenWild(bool v)
		{
			method_8("SetCraftableWhenWild", v);
		}

		public void SetCardWatermarkTexture(string v)
		{
			method_8("SetCardWatermarkTexture", v);
		}

		public void SetFilterIconTexture(string v)
		{
			method_8("SetFilterIconTexture", v);
		}

		public void SetFilterIconOffsetX(float v)
		{
			method_8("SetFilterIconOffsetX", v);
		}

		public void SetFilterIconOffsetY(float v)
		{
			method_8("SetFilterIconOffsetY", v);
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
