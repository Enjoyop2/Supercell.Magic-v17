using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBillingPackageData : LogicData
	{
		private string s_shopItemExportName;
		private string s_offerItemExportName;
		private string s_tencentID;
		private string s_midasProductId;

		private int i_diamonds;
		private int i_usd;
		private int i_order;
		private int i_rmb;
		private int i_lenovoID;
		private int i_huaweiID;
		private int i_kunlunID;
		private int i_regionId;

		private bool b_enabled;
		private bool b_existsApple;
		private bool b_existsAndroid;
		private bool b_existsAmazon;
		private bool b_red;
		private bool b_kunlunOnly;
		private bool b_isOfferPackage;
		private bool b_giftCard;
		private bool b_scidStore;
		private bool b_passClaimToken;
		private bool b_value145;

		public LogicBillingPackageData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBillingPackageData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_enabled = !GetBooleanValue("Disabled", 0);
			b_existsApple = GetBooleanValue("ExistsApple", 0);
			b_existsAndroid = GetBooleanValue("ExistsAndroid", 0);
			b_existsAmazon = GetBooleanValue("ExistsAmazon", 0);
			i_diamonds = GetIntegerValue("Diamonds", 0);
			i_usd = GetIntegerValue("USD", 0);
			s_shopItemExportName = GetValue("ShopItemExportName", 0);
			s_offerItemExportName = GetValue("OfferItemExportName", 0);
			b_red = GetBooleanValue("RED", 0);
			i_order = GetIntegerValue("Order", 0);
			i_regionId = GetIntegerValue("RegionId", 0);
			i_rmb = GetIntegerValue("RMB", 0);
			i_lenovoID = GetIntegerValue("LenovoID", 0);
			i_huaweiID = GetIntegerValue("HuaweiID", 0);
			i_kunlunID = GetIntegerValue("KunlunID", 0);
			b_kunlunOnly = GetBooleanValue("KunlunOnly", 0);
			b_isOfferPackage = GetBooleanValue("isOfferPackage", 0);
			b_giftCard = GetBooleanValue("GiftCard", 0);
			s_tencentID = GetValue("TencentID", 0);
			b_scidStore = GetBooleanValue("SCIDStore", 0);
			s_midasProductId = GetValue("MidasProductId", 0);
			b_passClaimToken = GetBooleanValue("PassClaimToken", 0);

			// An offer without a price: it needs no store.
			b_value145 = i_usd == 0 && i_rmb == 0 && b_isOfferPackage && !b_giftCard && !b_scidStore;
		}

		public bool IsEnabled()
		{
			return b_enabled && (b_value145 || b_existsApple);
		}

		public bool ExistsOnPlatform()
		{
			return b_value145 || b_existsApple;
		}

		public bool ExistsApple()
		{
			return b_existsApple;
		}

		public bool ExistsAndroid()
		{
			return b_existsAndroid;
		}

		public bool ExistsAmazon()
		{
			return b_existsAmazon;
		}

		public int GetDiamonds()
		{
			return i_diamonds;
		}

		public int GetUSD()
		{
			return i_usd;
		}

		public string GetShopItemExportName()
		{
			return s_shopItemExportName;
		}

		public string GetOfferItemExportName()
		{
			return s_offerItemExportName;
		}

		public int GetOrder()
		{
			return i_order;
		}

		public int GetRegionId()
		{
			return i_regionId;
		}

		public bool IsRED()
		{
			return b_red;
		}

		public int GetRMB()
		{
			return i_rmb;
		}

		public bool IsKunlunOnly()
		{
			return b_kunlunOnly;
		}

		public int GetLenovoID()
		{
			return i_lenovoID;
		}

		public int GetHuaweiID()
		{
			return i_huaweiID;
		}

		public int GetKunlunID()
		{
			return i_kunlunID;
		}

		public string GetTencentID()
		{
			return s_tencentID;
		}

		public bool IsOfferPackage()
		{
			return b_isOfferPackage;
		}

		public bool IsGiftCard()
		{
			return b_giftCard;
		}

		public bool IsSCIDStore()
		{
			return b_scidStore;
		}

		public string GetMidasProductId()
		{
			return s_midasProductId;
		}

		public bool IsPassClaimToken()
		{
			return b_passClaimToken;
		}
	}
}