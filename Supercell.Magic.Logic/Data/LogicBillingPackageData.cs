using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBillingPackageData : LogicData
	{
		private string m_shopItemExportName;
		private string m_offerItemExportName;
		private string m_tencentID;
		private string m_midasProductId;

		private int m_diamonds;
		private int m_usd;
		private int m_order;
		private int m_rmb;
		private int m_lenovoID;
		private int m_huaweiID;
		private int m_kunlunID;
		private int m_regionId;

		private bool m_enabled;
		private bool m_existsApple;
		private bool m_existsAndroid;
		private bool m_existsAmazon;
		private bool m_red;
		private bool m_kunlunOnly;
		private bool m_isOfferPackage;
		private bool m_giftCard;
		private bool m_scidStore;
		private bool m_passClaimToken;
		private bool m_value145;

		public LogicBillingPackageData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBillingPackageData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_enabled = !GetBooleanValue("Disabled", 0);
			m_existsApple = GetBooleanValue("ExistsApple", 0);
			m_existsAndroid = GetBooleanValue("ExistsAndroid", 0);
			m_existsAmazon = GetBooleanValue("ExistsAmazon", 0);
			m_diamonds = GetIntegerValue("Diamonds", 0);
			m_usd = GetIntegerValue("USD", 0);
			m_shopItemExportName = GetValue("ShopItemExportName", 0);
			m_offerItemExportName = GetValue("OfferItemExportName", 0);
			m_red = GetBooleanValue("RED", 0);
			m_order = GetIntegerValue("Order", 0);
			m_regionId = GetIntegerValue("RegionId", 0);
			m_rmb = GetIntegerValue("RMB", 0);
			m_lenovoID = GetIntegerValue("LenovoID", 0);
			m_huaweiID = GetIntegerValue("HuaweiID", 0);
			m_kunlunID = GetIntegerValue("KunlunID", 0);
			m_kunlunOnly = GetBooleanValue("KunlunOnly", 0);
			m_isOfferPackage = GetBooleanValue("isOfferPackage", 0);
			m_giftCard = GetBooleanValue("GiftCard", 0);
			m_tencentID = GetValue("TencentID", 0);
			m_scidStore = GetBooleanValue("SCIDStore", 0);
			m_midasProductId = GetValue("MidasProductId", 0);
			m_passClaimToken = GetBooleanValue("PassClaimToken", 0);

			// An offer without a price: it needs no store.
			m_value145 = m_usd == 0 && m_rmb == 0 && m_isOfferPackage && !m_giftCard && !m_scidStore;
		}

		public bool IsEnabled()
		{
			return m_enabled && (m_value145 || m_existsApple);
		}

		public bool ExistsOnPlatform()
		{
			return m_value145 || m_existsApple;
		}

		public bool ExistsApple()
		{
			return m_existsApple;
		}

		public bool ExistsAndroid()
		{
			return m_existsAndroid;
		}

		public bool ExistsAmazon()
		{
			return m_existsAmazon;
		}

		public int GetDiamonds()
		{
			return m_diamonds;
		}

		public int GetUSD()
		{
			return m_usd;
		}

		public string GetShopItemExportName()
		{
			return m_shopItemExportName;
		}

		public string GetOfferItemExportName()
		{
			return m_offerItemExportName;
		}

		public int GetOrder()
		{
			return m_order;
		}

		public int GetRegionId()
		{
			return m_regionId;
		}

		public bool IsRED()
		{
			return m_red;
		}

		public int GetRMB()
		{
			return m_rmb;
		}

		public bool IsKunlunOnly()
		{
			return m_kunlunOnly;
		}

		public int GetLenovoID()
		{
			return m_lenovoID;
		}

		public int GetHuaweiID()
		{
			return m_huaweiID;
		}

		public int GetKunlunID()
		{
			return m_kunlunID;
		}

		public string GetTencentID()
		{
			return m_tencentID;
		}

		public bool IsOfferPackage()
		{
			return m_isOfferPackage;
		}

		public bool IsGiftCard()
		{
			return m_giftCard;
		}

		public bool IsSCIDStore()
		{
			return m_scidStore;
		}

		public string GetMidasProductId()
		{
			return m_midasProductId;
		}

		public bool IsPassClaimToken()
		{
			return m_passClaimToken;
		}
	}
}