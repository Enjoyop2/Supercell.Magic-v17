using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>What a shop offer holds and who can buy it when. It comes from a calendar event or from a gem bundle.</summary>
	public class LogicOfferConfiguration
	{
		private readonly LogicDeliverableBundle m_deliverableBundle;
		private readonly LogicBillingPackageData m_billingPackageData;

		private readonly bool m_availableFrontPage;
		private readonly bool m_availableTreasurePage;
		private readonly bool m_availableCosmeticsPage;
		private readonly bool m_personallyTargeted;
		private readonly LogicBillingPackageData m_replaceBillingPackage;
		private readonly bool m_timed;
		private readonly bool m_enabled;
		private readonly bool m_gemShopOffer;
		private readonly bool m_scidExclusive;

		private readonly int m_startTime;
		private readonly int m_endTime;
		private readonly int m_availableSeconds;
		private readonly int m_uid;
		private readonly int m_impressionId = 1;
		private readonly int m_townHallLimitMin;
		private readonly int m_townHallLimitMax;
		private readonly int m_amountCanBePurchased;
		private readonly int m_linkedPackageId;
		private readonly int m_villageType;

		public LogicOfferConfiguration(LogicCalendarEventOffer calendarEvent, int storeGroup)
		{
			m_deliverableBundle = calendarEvent.GetDeliverableBundle();
			m_billingPackageData = calendarEvent.GetBillingPackage(storeGroup);
			m_availableFrontPage = calendarEvent.IsAvailableFrontPage();
			m_availableTreasurePage = calendarEvent.IsAvailableTreasurePage();
			m_availableCosmeticsPage = calendarEvent.IsAvailableCosmeticsPage();
			m_personallyTargeted = calendarEvent.IsPersonallyTargeted();
			m_replaceBillingPackage = calendarEvent.GetReplaceBillingPackage(storeGroup);
			m_timed = true;
			m_enabled = true;
			m_gemShopOffer = calendarEvent.IsGemShopOffer();
			m_scidExclusive = calendarEvent.IsScidExclusive();
			m_startTime = calendarEvent.GetStartTime();
			m_endTime = calendarEvent.GetEndTime();
			m_uid = LogicOfferConfiguration.ChronosIdToUid(calendarEvent.GetId());
			m_impressionId = calendarEvent.GetImpressionId();
			m_amountCanBePurchased = calendarEvent.GetAmountCanBePurchased();
			m_linkedPackageId = calendarEvent.GetLinkedPackageId();
			m_villageType = calendarEvent.GetVillageType();
		}

		public LogicOfferConfiguration(LogicGemBundleData data)
		{
			m_deliverableBundle = data.GetDeliverableBundle();
			m_billingPackageData = data.GetBillingPackage();
			m_availableFrontPage = data.IsFrontPageItem();
			m_availableTreasurePage = data.IsTreasureItem();
			m_replaceBillingPackage = data.GetReplaceBillingPackage();
			m_availableSeconds = data.GetAvailableSeconds();
			m_timed = m_availableSeconds > 0;
			m_enabled = data.IsEnabled();
			m_scidExclusive = data.ExistsSCID();
			m_uid = data.GetGlobalID();
			m_townHallLimitMin = data.GetTownHallLimitMin();
			m_townHallLimitMax = data.GetTownHallLimitMax();
			m_amountCanBePurchased = data.GetTimesCanBePurchased();
			m_linkedPackageId = data.GetLinkedPackageId();
			m_villageType = data.GetVillageType();
		}

		public static int ChronosIdToUid(int id)
		{
			return -id;
		}

		public static int ToOriginalId(int uid) => uid < 0 ? -uid : uid;

		public static bool IsChronosOfferUid(int uid)
		{
			return uid < 0;
		}

		public bool IsAvailableAtTownHall(int townHallLevel, int townHallLevelVillage2)
		{
			int level = m_villageType == 1 ? townHallLevelVillage2 : townHallLevel;

			return (m_townHallLimitMin == 0 || m_townHallLimitMin <= level) &&
				   (m_townHallLimitMax == 0 || level <= m_townHallLimitMax);
		}

		public LogicDeliverableBundle GetDeliverableBundle()
		{
			return m_deliverableBundle;
		}

		public LogicBillingPackageData GetBillingPackage()
		{
			return m_billingPackageData;
		}

		public bool IsAvailableFrontPage() => m_availableFrontPage;
		public bool IsAvailableTreasurePage() => m_availableTreasurePage;
		public bool IsAvailableCosmeticsPage() => m_availableCosmeticsPage;
		public bool IsPersonallyTargeted() => m_personallyTargeted;
		public int GetVillageType() => m_villageType;
		public LogicBillingPackageData GetReplaceBillingPackage() => m_replaceBillingPackage;

		public bool IsTimed()
		{
			return m_timed;
		}

		public bool IsEnabled()
		{
			return m_enabled;
		}

		public bool IsGemShopOffer()
		{
			return m_gemShopOffer;
		}

		/// <summary>The offer is sold in the web store only.</summary>
		public bool IsScidExclusive()
		{
			return m_scidExclusive;
		}

		public int GetStartTime()
		{
			return m_startTime;
		}

		public int GetEndTime()
		{
			return m_endTime;
		}

		/// <summary>How long the offer stays after the player first could buy it; 0 for an offer with its own start and end.</summary>
		public int GetAvailableSeconds()
		{
			return m_availableSeconds;
		}

		public int GetUid()
		{
			return m_uid;
		}

		public int GetImpressionId()
		{
			return m_impressionId;
		}

		public int GetAmountCanBePurchased()
		{
			return m_amountCanBePurchased;
		}

		public int GetLinkedPackageId()
		{
			return m_linkedPackageId;
		}
	}
}