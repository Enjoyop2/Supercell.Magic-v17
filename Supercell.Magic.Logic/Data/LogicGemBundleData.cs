using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicGemBundleData : LogicData
	{
		private bool b_enabled;
		private bool b_existsApple;
		private bool b_existsAndroid;
		private bool b_existsKunlun;
		private bool b_existsBazaar;
		private bool b_existsTencent;
		private bool b_existsAmazon;
		private bool b_existsSCID;
		private bool b_redPackage;
		private bool b_premiumPass;
		private bool b_eventPass;
		private bool b_offeredByCalendar;
		private bool b_resourceAmountFromTownHallCSV;
		private bool b_hideTimer;
		private bool b_frontPageItem;
		private bool b_treasureItem;

		private string s_shopItemExportName;
		private string s_shopItemInfoExportName;
		private string s_shopItemBG;

		private int i_townHallLimitMin;
		private int i_townHallLimitMax;
		private int i_priority;
		private int i_valueForUI;
		private int i_valueStarsForUI;
		private int i_timesCanBePurchased;
		private int i_availableSeconds;
		private int i_linkedPackageId;
		private int i_giftGems;
		private int i_giftUsers;
		private int i_townHallResourceMultiplier;
		private int i_villageType;

		private LogicDeliverableBundle m_deliverableBundle;
		private LogicBillingPackageData m_billingPackageData;
		private LogicBillingPackageData m_replaceBillingPackageData;

		private LogicArrayList<LogicCombatItemData> m_unlockTroopData;
		private LogicArrayList<LogicResourceData> m_resourceData;
		private LogicArrayList<LogicData> m_buildingData;

		private LogicArrayList<int> m_resourceCount;
		private LogicArrayList<int> m_buildingNumber;
		private LogicArrayList<int> m_buildingLevel;
		private LogicArrayList<LogicBoosterData> m_magicItemData;
		private LogicArrayList<int> m_magicItemCount;

		public LogicGemBundleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicGemBundleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_enabled = GetBooleanValue("Disabled", 0) ^ true;
			b_existsApple = GetBooleanValue("ExistsApple", 0);
			b_existsAndroid = GetBooleanValue("ExistsAndroid", 0);
			b_existsKunlun = GetBooleanValue("ExistsKunlun", 0);
			b_existsBazaar = GetBooleanValue("ExistsBazaar", 0);
			b_existsTencent = GetBooleanValue("ExistsTencent", 0);
			b_existsAmazon = GetBooleanValue("ExistsAmazon", 0);
			b_existsSCID = GetBooleanValue("ExistsSCID", 0);
			s_shopItemExportName = GetValue("ShopItemExportName", 0);
			s_shopItemInfoExportName = GetValue("ShopInfoItemExportName", 0);
			s_shopItemBG = GetValue("ShopItemBG", 0);
			b_redPackage = GetBooleanValue("RED", 0);
			b_premiumPass = GetBooleanValue("PremiumPass", 0);
			b_eventPass = GetBooleanValue("EventPass", 0);
			b_offeredByCalendar = GetBooleanValue("OfferedByCalendar", 0);
			i_townHallLimitMin = GetIntegerValue("TownhallLimitMin", 0);
			i_townHallLimitMax = GetIntegerValue("TownhallLimitMax", 0);
			b_resourceAmountFromTownHallCSV = GetBooleanValue("ResourceAmountFromThCSV", 0);

			int arraySize = GetArraySize("Resources");

			m_resourceData = new LogicArrayList<LogicResourceData>(arraySize);
			m_resourceCount = new LogicArrayList<int>(arraySize);

			for (int i = 0; i < arraySize; i++)
			{
				string resourceText = GetValue("Resources", i);

				if (resourceText.Length > 0)
				{
					LogicResourceData data = LogicDataTables.GetResourceByName(resourceText, this);

					if (data != null)
					{
						if (data.GetWarResourceReferenceData() != null)
						{
							Debugger.Error("Can't give WarResource as Resource in GemBundleData");
						}

						if (data.IsPremiumCurrency())
						{
							Debugger.Error("Can't give PremiumCurrency as Resource in GemBundleData");
						}

						m_resourceData.Add(data);
						m_resourceCount.Add(GetIntegerValue("ResourceAmounts", i));
					}
				}
			}

			arraySize = GetArraySize("MagicItems");

			m_magicItemData = new LogicArrayList<LogicBoosterData>(arraySize);
			m_magicItemCount = new LogicArrayList<int>(arraySize);

			for (int i = 0; i < arraySize; i++)
			{
				string magicItemName = GetValue("MagicItems", i);

				if (magicItemName.Length > 0)
				{
					LogicBoosterData data = LogicDataTables.GetBoosterByName(magicItemName, this);

					if (data != null)
					{
						m_magicItemData.Add(data);
						m_magicItemCount.Add(GetIntegerValue("MagicItemAmounts", i));
					}
				}
			}

			arraySize = GetArraySize("Buildings");

			m_buildingData = new LogicArrayList<LogicData>(arraySize);
			m_buildingNumber = new LogicArrayList<int>(arraySize);
			m_buildingLevel = new LogicArrayList<int>(arraySize);

			for (int i = 0; i < arraySize; i++)
			{
				m_buildingNumber.Add(GetIntegerValue("BuildingNumber", i));
				m_buildingLevel.Add(GetIntegerValue("BuildingLevel", i));

				string buildingName = GetValue("Buildings", i);

				if (buildingName.Length > 0)
				{
					LogicData data = null;

					switch (GetValue("BuildingType", i))
					{
						case "building":
							data = LogicDataTables.GetBuildingByName(buildingName, this);
							break;
						case "deco":
							data = LogicDataTables.GetDecoByName(buildingName, this);
							break;
					}

					if (data != null)
					{
						m_buildingData.Add(data);
					}
				}
			}

			arraySize = GetArraySize("UnlocksTroop");

			m_unlockTroopData = new LogicArrayList<LogicCombatItemData>(arraySize);

			for (int i = 0; i < arraySize; i++)
			{
				string unlockTroopName = GetValue("UnlocksTroop", i);

				if (unlockTroopName.Length > 0)
				{
					LogicCombatItemData data = null;

					switch (GetValue("TroopType", i))
					{
						case "troop":
							data = LogicDataTables.GetCharacterByName(unlockTroopName, this);
							break;
						case "spell":
							data = LogicDataTables.GetSpellByName(unlockTroopName, this);
							break;
					}

					if (data != null)
					{
						m_unlockTroopData.Add(data);
					}
				}
			}

			m_billingPackageData = LogicDataTables.GetBillingPackageByName(GetValue("BillingPackage", 0), this);

			if (m_billingPackageData == null)
			{
				Debugger.Warning("No billing package set for gem bundle: " + GetName());
			}

			i_priority = GetIntegerValue("Priority", 0);
			b_frontPageItem = GetBooleanValue("FrontPageItem", 0);
			b_treasureItem = GetBooleanValue("TreasureItem", 0);
			i_valueForUI = GetIntegerValue("ValueForUI", 0);
			i_valueStarsForUI = GetIntegerValue("ValueStarsForUI", 0);
			i_timesCanBePurchased = GetIntegerValue("TimesCanBePurchased", 0);
			i_availableSeconds = 86400 * GetIntegerValue("DurationDays", 0);
			b_hideTimer = GetBooleanValue("HideTimer", 0);
			i_linkedPackageId = GetIntegerValue("LinkedPackageID", 0);
			i_giftGems = GetIntegerValue("GiftGems", 0);
			i_giftUsers = GetIntegerValue("GiftUsers", 0);

			string replacesBillingPackageName = GetValue("ReplacesBillingPackage", 0);

			if (replacesBillingPackageName.Length > 0)
			{
				m_replaceBillingPackageData = LogicDataTables.GetBillingPackageByName(replacesBillingPackageName, this);
			}

			if (i_giftGems > 0 != i_giftUsers > 0)
			{
				Debugger.Error("Gift values should both be ZERO or both be NON-ZERO");
			}

			i_villageType = GetIntegerValue("VillageType", 0);

			if (i_villageType < -1 || i_villageType > 1)
			{
				Debugger.Error("invalid VillageType");
			}

			if (b_offeredByCalendar)
			{
				Debugger.Warning("We no longer support enabling/disabling gem bundles thru chronos. Use chronos offers instead.");
				b_enabled = false;
			}

			i_townHallResourceMultiplier = GetIntegerValue("THResourceMultiplier", 0);

			if (i_townHallResourceMultiplier <= 0)
			{
				i_townHallResourceMultiplier = 100;
			}

			m_deliverableBundle = CreateBundle();
		}

		public LogicDeliverableBundle CreateBundle()
		{
			LogicDeliverableBundle bundle = new LogicDeliverableBundle();

			if (m_buildingData != null)
			{
				for (int i = 0; i < m_buildingData.Size(); i++)
				{
					LogicData data = m_buildingData[i];

					int buildingLevel = m_buildingLevel[i];
					int buildingCount = m_buildingNumber[i];

					switch (data.GetDataType())
					{
						case LogicDataType.BUILDING:
							LogicDeliverableBuilding deliverableBuilding = new LogicDeliverableBuilding();

							deliverableBuilding.SetBuildingData((LogicBuildingData)data);
							deliverableBuilding.SetBuildingLevel(buildingLevel);
							deliverableBuilding.SetBuildingCount(buildingCount);

							bundle.AddDeliverable(deliverableBuilding);

							break;
						case LogicDataType.DECO:
							LogicDeliverableDeco deliverableDecoration = new LogicDeliverableDeco();
							deliverableDecoration.SetDecorationData((LogicDecoData)data);
							bundle.AddDeliverable(deliverableDecoration);

							break;
					}
				}
			}

			for (int i = 0; i < m_resourceData.Size(); i++)
			{
				if (b_resourceAmountFromTownHallCSV)
				{
					LogicDeliverableScaledResource deliverableScaledMultiplier = new LogicDeliverableScaledResource();

					deliverableScaledMultiplier.SetScaledResourceData(m_resourceData[i]);
					deliverableScaledMultiplier.SetScaledResourceMultiplier(i_townHallResourceMultiplier);

					bundle.AddDeliverable(deliverableScaledMultiplier);
				}
				else
				{
					LogicDeliverableResource deliverableResource = new LogicDeliverableResource();

					deliverableResource.SetResourceData(m_resourceData[i]);
					deliverableResource.SetResourceAmount(m_resourceCount[i]);

					bundle.AddDeliverable(deliverableResource);
				}
			}

			for (int i = 0; i < m_magicItemData.Size(); i++)
			{
				LogicDeliverableBooster deliverableBooster = new LogicDeliverableBooster();

				deliverableBooster.SetBoosterData(m_magicItemData[i]);
				deliverableBooster.SetBoosterAmount(m_magicItemCount[i]);

				bundle.AddDeliverable(deliverableBooster);
			}

			if (b_redPackage)
			{
				LogicDeliverableSpecial deliverableSpecial = new LogicDeliverableSpecial();
				deliverableSpecial.SetId(0);
				bundle.AddDeliverable(deliverableSpecial);
			}

			if (i_giftGems > 0)
			{
				LogicDeliverableClanGift deliverableGift = new LogicDeliverableClanGift();

				deliverableGift.AddResources(LogicDataTables.GetDiamondsData(), i_giftGems);
				deliverableGift.SetGiftLimit(i_giftUsers);

				bundle.AddDeliverable(deliverableGift);
			}

			if (b_premiumPass)
			{
				bundle.AddDeliverable(new LogicDeliverablePremiumPass());
			}

			if (b_eventPass)
			{
				// The name decides which pass it is.
				bundle.AddDeliverable(GetName().EndsWith("Mini") ? new LogicDeliverableEventPassMini() : new LogicDeliverableEventPass());
			}

			return bundle;
		}

		public LogicBillingPackageData GetBillingPackage()
		{
			return m_billingPackageData;
		}

		public int GetLinkedPackageId()
		{
			return i_linkedPackageId;
		}

		public LogicDeliverableBundle GetDeliverableBundle()
		{
			return m_deliverableBundle;
		}

		public bool IsEnabled()
		{
			return b_enabled && (b_existsApple || b_existsSCID);
		}

		public bool ExistsSCID()
		{
			return b_existsSCID;
		}

		/// <summary>How long the package stays after the player first could buy it; 0 for one without an end.</summary>
		public bool IsFrontPageItem() => b_frontPageItem;
		public bool IsTreasureItem() => b_treasureItem;
		public LogicBillingPackageData GetReplaceBillingPackage() => m_replaceBillingPackageData;

		public int GetAvailableSeconds()
		{
			return i_availableSeconds;
		}

		public int GetTownHallLimitMin()
		{
			return i_townHallLimitMin;
		}

		public int GetTownHallLimitMax()
		{
			return i_townHallLimitMax;
		}

		public int GetTimesCanBePurchased()
		{
			return i_timesCanBePurchased;
		}

		public int GetVillageType()
		{
			return i_villageType;
		}
	}
}