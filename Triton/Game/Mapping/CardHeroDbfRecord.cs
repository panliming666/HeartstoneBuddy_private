using System;
using ns27;

namespace Triton.Game.Mapping
{
	[Attribute38("CardHeroDbfRecord")]
	public class CardHeroDbfRecord : DbfRecord
	{
		public int m_CardId => method_2<int>("m_CardId");

		public int m_CardBackId => method_2<int>("m_CardBackId");

		public DbfLocValue m_Description => method_3<DbfLocValue>("m_Description");

		public DbfLocValue m_StoreDesc => method_3<DbfLocValue>("m_StoreDesc");

		public DbfLocValue m_StoreDescPhone => method_3<DbfLocValue>("m_StoreDescPhone");

		public string m_StoreBannerPrefab => method_4("m_StoreBannerPrefab");

		public string m_StoreBackgroundTexture => method_4("m_StoreBackgroundTexture");

		public int m_StoreSortOrder => method_2<int>("m_StoreSortOrder");

		public DbfLocValue m_PurchaseCompleteMsg => method_3<DbfLocValue>("m_PurchaseCompleteMsg");

		public int CardId => method_11<int>("get_CardId", Array.Empty<object>());

		public int CardBackId => method_11<int>("get_CardBackId", Array.Empty<object>());

		public DbfLocValue Description => method_14<DbfLocValue>("get_Description", Array.Empty<object>());

		public DbfLocValue StoreDesc => method_14<DbfLocValue>("get_StoreDesc", Array.Empty<object>());

		public DbfLocValue StoreDescPhone => method_14<DbfLocValue>("get_StoreDescPhone", Array.Empty<object>());

		public string StoreBannerPrefab => method_13("get_StoreBannerPrefab");

		public string StoreBackgroundTexture => method_13("get_StoreBackgroundTexture");

		public int StoreSortOrder => method_11<int>("get_StoreSortOrder", Array.Empty<object>());

		public DbfLocValue PurchaseCompleteMsg => method_14<DbfLocValue>("get_PurchaseCompleteMsg", Array.Empty<object>());

		public CardHeroDbfRecord(IntPtr address, string className)
			: base(address, className)
		{
		}

		public CardHeroDbfRecord(IntPtr address)
			: this(address, "CardHeroDbfRecord")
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

		public void SetCardBackId(int v)
		{
			method_8("SetCardBackId", v);
		}

		public void SetDescription(DbfLocValue v)
		{
			method_8("SetDescription", v);
		}

		public void SetStoreDesc(DbfLocValue v)
		{
			method_8("SetStoreDesc", v);
		}

		public void SetStoreDescPhone(DbfLocValue v)
		{
			method_8("SetStoreDescPhone", v);
		}

		public void SetStoreBannerPrefab(string v)
		{
			method_8("SetStoreBannerPrefab", v);
		}

		public void SetStoreBackgroundTexture(string v)
		{
			method_8("SetStoreBackgroundTexture", v);
		}

		public void SetStoreSortOrder(int v)
		{
			method_8("SetStoreSortOrder", v);
		}

		public void SetPurchaseCompleteMsg(DbfLocValue v)
		{
			method_8("SetPurchaseCompleteMsg", v);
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
