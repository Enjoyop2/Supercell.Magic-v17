using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBillingPackageData : LogicData
	{
		private bool
			b_enabled,
			b_existsApple,
			b_existsAndroid,
			b_existsAmazon,
			b_red,
			b_kunlunOnly,
			b_isOfferPackage,
			b_giftCard,
			b_scidStore,
			b_passClaimToken,
			b_value145;

		private int
			i_diamonds,
			i_usd,
			i_order,
			i_rmb,
			i_lenovoID,
			i_huaweiID,
			i_kunlunID,
			i_regionId;

		private string
			s_shopItemExportName,
			s_offerItemExportName,
			s_tencentID,
			s_midasProductId;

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

		public bool IsEnabled() =>
			b_enabled && (b_value145 || b_existsApple);

		public bool ExistsOnPlatform() =>
			b_value145 || b_existsApple;

		public bool ExistsApple() =>
			b_existsApple;

		public bool ExistsAndroid() =>
			b_existsAndroid;

		public bool ExistsAmazon() =>
			b_existsAmazon;

		public int GetDiamonds() =>
			i_diamonds;

		public int GetUSD() =>
			i_usd;

		public string GetShopItemExportName() =>
			s_shopItemExportName;

		public string GetOfferItemExportName() =>
			s_offerItemExportName;

		public int GetOrder() =>
			i_order;

		public int GetRegionId() =>
			i_regionId;

		public bool IsRED() =>
			b_red;

		public int GetRMB() =>
			i_rmb;

		public bool IsKunlunOnly() =>
			b_kunlunOnly;

		public int GetLenovoID() =>
			i_lenovoID;

		public int GetHuaweiID() =>
			i_huaweiID;

		public int GetKunlunID() =>
			i_kunlunID;

		public string GetTencentID() =>
			s_tencentID;

		public bool IsOfferPackage() =>
			b_isOfferPackage;

		public bool IsGiftCard() =>
			b_giftCard;

		public bool IsSCIDStore() =>
			b_scidStore;

		public string GetMidasProductId() =>
			s_midasProductId;

		public bool IsPassClaimToken() =>
			b_passClaimToken;
	}
}