namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;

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
            this.m_deliverableBundle = calendarEvent.GetDeliverableBundle();
            this.m_billingPackageData = calendarEvent.GetBillingPackage(storeGroup);
            this.m_availableFrontPage = calendarEvent.IsAvailableFrontPage();
            this.m_availableTreasurePage = calendarEvent.IsAvailableTreasurePage();
            this.m_availableCosmeticsPage = calendarEvent.IsAvailableCosmeticsPage();
            this.m_personallyTargeted = calendarEvent.IsPersonallyTargeted();
            this.m_replaceBillingPackage = calendarEvent.GetReplaceBillingPackage(storeGroup);
            this.m_timed = true;
            this.m_enabled = true;
            this.m_gemShopOffer = calendarEvent.IsGemShopOffer();
            this.m_scidExclusive = calendarEvent.IsScidExclusive();
            this.m_startTime = calendarEvent.GetStartTime();
            this.m_endTime = calendarEvent.GetEndTime();
            this.m_uid = LogicOfferConfiguration.ChronosIdToUid(calendarEvent.GetId());
            this.m_impressionId = calendarEvent.GetImpressionId();
            this.m_amountCanBePurchased = calendarEvent.GetAmountCanBePurchased();
            this.m_linkedPackageId = calendarEvent.GetLinkedPackageId();
            this.m_villageType = calendarEvent.GetVillageType();
        }

        public LogicOfferConfiguration(LogicGemBundleData data)
        {
            this.m_deliverableBundle = data.GetDeliverableBundle();
            this.m_billingPackageData = data.GetBillingPackage();
            this.m_availableFrontPage = data.IsFrontPageItem();
            this.m_availableTreasurePage = data.IsTreasureItem();
            this.m_replaceBillingPackage = data.GetReplaceBillingPackage();
            this.m_availableSeconds = data.GetAvailableSeconds();
            this.m_timed = this.m_availableSeconds > 0;
            this.m_enabled = data.IsEnabled();
            this.m_scidExclusive = data.ExistsSCID();
            this.m_uid = data.GetGlobalID();
            this.m_townHallLimitMin = data.GetTownHallLimitMin();
            this.m_townHallLimitMax = data.GetTownHallLimitMax();
            this.m_amountCanBePurchased = data.GetTimesCanBePurchased();
            this.m_linkedPackageId = data.GetLinkedPackageId();
            this.m_villageType = data.GetVillageType();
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
            int level = this.m_villageType == 1 ? townHallLevelVillage2 : townHallLevel;

            return (this.m_townHallLimitMin == 0 || this.m_townHallLimitMin <= level) &&
                   (this.m_townHallLimitMax == 0 || level <= this.m_townHallLimitMax);
        }

        public LogicDeliverableBundle GetDeliverableBundle()
        {
            return this.m_deliverableBundle;
        }

        public LogicBillingPackageData GetBillingPackage()
        {
            return this.m_billingPackageData;
        }

        public bool IsAvailableFrontPage() => this.m_availableFrontPage;
        public bool IsAvailableTreasurePage() => this.m_availableTreasurePage;
        public bool IsAvailableCosmeticsPage() => this.m_availableCosmeticsPage;
        public bool IsPersonallyTargeted() => this.m_personallyTargeted;
        public int GetVillageType() => this.m_villageType;
        public LogicBillingPackageData GetReplaceBillingPackage() => this.m_replaceBillingPackage;

        public bool IsTimed()
        {
            return this.m_timed;
        }

        public bool IsEnabled()
        {
            return this.m_enabled;
        }

        public bool IsGemShopOffer()
        {
            return this.m_gemShopOffer;
        }

        /// <summary>The offer is sold in the web store only.</summary>
        public bool IsScidExclusive()
        {
            return this.m_scidExclusive;
        }

        public int GetStartTime()
        {
            return this.m_startTime;
        }

        public int GetEndTime()
        {
            return this.m_endTime;
        }

        /// <summary>How long the offer stays after the player first could buy it; 0 for an offer with its own start and end.</summary>
        public int GetAvailableSeconds()
        {
            return this.m_availableSeconds;
        }

        public int GetUid()
        {
            return this.m_uid;
        }

        public int GetImpressionId()
        {
            return this.m_impressionId;
        }

        public int GetAmountCanBePurchased()
        {
            return this.m_amountCanBePurchased;
        }

        public int GetLinkedPackageId()
        {
            return this.m_linkedPackageId;
        }
    }
}
