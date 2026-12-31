namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicOffer
    {
        private readonly LogicLevel m_level;
        private readonly LogicOfferConfiguration m_configuration;

        private LogicDeliverableBundle m_deliverableBundle;

        private bool m_available;
        private int m_state;
        private int m_payCount;
        private int m_activationTimestamp;

        public LogicOffer(LogicOfferConfiguration configuration, LogicLevel level)
        {
            this.m_configuration = configuration;
            this.m_level = level;
        }

        public LogicOfferConfiguration GetConfiguration()
        {
            return this.m_configuration;
        }

        public int GetUid()
        {
            return this.m_configuration.GetUid();
        }

        public int GetOriginalId() => LogicOfferConfiguration.ToOriginalId(this.GetUid());
        public int GetBillingPackageGlobalId() => this.m_configuration.GetBillingPackage()?.GetGlobalID() ?? 0;

        public bool IsChronosOffer()
        {
            return LogicOfferConfiguration.IsChronosOfferUid(this.m_configuration.GetUid());
        }

        public bool IsScidExclusiveOffer()
        {
            return this.m_configuration.IsScidExclusive();
        }

        public bool IsAvailable()
        {
            return this.m_available;
        }

        public int GetState()
        {
            return this.m_state;
        }

        public void SetState(int value)
        {
            this.m_state = value;
        }

        public void Purchase(int count)
        {
            this.m_payCount += count;
        }

        public int GetRemainingNumberAvailable()
        {
            return LogicMath.Max(0, this.m_configuration.GetAmountCanBePurchased() - this.m_payCount);
        }

        public LogicDeliverableBundle GetDeliverableBundle()
        {
            return this.m_deliverableBundle;
        }

        public bool ContainsPass()
        {
            return this.m_deliverableBundle != null &&
                   (this.m_deliverableBundle.HasDeliverableWithType(10) || this.m_deliverableBundle.HasDeliverableWithType(14) ||
                    this.m_deliverableBundle.HasDeliverableWithType(18) || this.m_deliverableBundle.HasDeliverableWithType(22) ||
                    this.m_deliverableBundle.HasDeliverableWithType(23));
        }

        public bool ContainsUnavailableCollectionItem()
        {
            for (int i = 0; this.m_deliverableBundle != null && i < this.m_deliverableBundle.GetDeliverableCount(); i++)
            {
                if (LogicCollectionItemAvailability.HasUnavailableCollectionItem(this.m_deliverableBundle.GetDeliverable(i), this.m_level))
                {
                    return true;
                }
            }

            return false;
        }

        public int GetSecondsToStart()
        {
            if (!this.m_configuration.IsTimed())
            {
                return 0x7FFFFFFF;
            }

            if (this.m_configuration.GetAvailableSeconds() > 0)
            {
                return 0;
            }

            return LogicMath.Max(0, this.m_configuration.GetStartTime() - this.m_level.GetGameMode().GetCurrentTime());
        }

        public int GetSecondsLeft()
        {
            if (!this.m_configuration.IsTimed())
            {
                return 0x7FFFFFFF;
            }

            int endTime = this.m_configuration.GetAvailableSeconds() < 1
                ? this.m_configuration.GetEndTime()
                : this.m_activationTimestamp + this.m_configuration.GetAvailableSeconds();

            return LogicMath.Max(0, endTime - this.m_level.GetGameMode().GetCurrentTime());
        }

        public bool CheckAvailable(bool ignoreTime)
        {
            if (this.m_level.GetState() != 1)
            {
                return false;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return false;
            }

            if (!this.m_configuration.IsGemShopOffer() && playerAvatar.GetDiamonds() < 0)
            {
                LogicBillingPackageData billingPackageData = this.m_configuration.GetBillingPackage();

                if (billingPackageData == null || !billingPackageData.IsGiftCard())
                {
                    return false;
                }
            }

            if (this.m_state == -1 || !this.m_level.GetMissionManager().IsTutorialCompleted() || !this.m_configuration.IsEnabled())
            {
                return false;
            }

            int amountCanBePurchased = this.m_configuration.GetAmountCanBePurchased();

            if (amountCanBePurchased >= 1 && amountCanBePurchased <= this.m_payCount)
            {
                return false;
            }

            if (this.m_configuration.IsChainOffer()
                ? !this.m_level.GetChainOfferManager().IsPurchaseAvailable(this)
                : !this.m_configuration.IsAvailableAtTownHall(playerAvatar.GetTownHallLevel(), playerAvatar.GetVillage2TownHallLevel()))
            {
                return false;
            }

            if (this.m_configuration.GetLinkedPackageId() != 0)
            {
                LogicOfferManager offerManager = this.m_level.GetOfferManager();

                if (offerManager.GetLinkedPackagesBoughtOut(this.m_configuration.GetLinkedPackageId()) || !offerManager.IsEarliestAvailableLinkedPackage(this))
                {
                    return false;
                }
            }

            if (!this.AreDeliverablesAvailable())
            {
                return false;
            }

            if (ignoreTime || !this.m_configuration.IsTimed())
            {
                return true;
            }

            int availableSeconds = this.m_configuration.GetAvailableSeconds();

            if (availableSeconds > 0)
            {
                return this.m_activationTimestamp < 1 || this.GetSecondsLeft() >= 1;
            }

            return availableSeconds != 0 || this.GetSecondsToStart() <= 0 && this.GetSecondsLeft() >= 1;
        }

        internal bool AreDeliverablesAvailable()
        {
            if (this.m_deliverableBundle != null && this.m_deliverableBundle.GetValue32())
            {
                return false;
            }

            if (!this.m_configuration.IsChainOffer() && this.ContainsUnavailableCollectionItem())
            {
                return false;
            }

            for (int i = 0; this.m_deliverableBundle != null && i < this.m_deliverableBundle.GetDeliverableCount(); i++)
            {
                LogicDeliverable deliverable = this.m_deliverableBundle.GetDeliverable(i);
                int count = 0;

                if (deliverable.GetDeliverableType() == 2)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (this.m_deliverableBundle.GetDeliverable(j).GetData() == deliverable.GetData())
                        {
                            count += 1;
                        }
                    }
                }

                if (!deliverable.IsAvailable(this.m_level, count))
                {
                    return false;
                }
            }

            return true;
        }

        public void RefreshStatus()
        {
            this.m_deliverableBundle = null;

            if (this.m_level.GetHomeOwnerAvatar() is LogicClientAvatar homeOwnerAvatar)
            {
                this.m_deliverableBundle = (LogicDeliverableBundle) this.m_configuration.GetDeliverableBundle()?.CloneFinal(homeOwnerAvatar);
            }

            this.m_available = this.CheckAvailable(false);

            if (this.m_available && this.m_configuration.GetAvailableSeconds() >= 1 && this.m_activationTimestamp == 0)
            {
                this.m_activationTimestamp = this.m_level.GetGameMode().GetCurrentTime();
            }
        }

        public LogicJSONObject Save()
        {
            if (this.m_payCount <= 0 && this.m_activationTimestamp < 1)
            {
                return null;
            }

            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("data", new LogicJSONNumber(this.m_configuration.GetUid()));
            jsonObject.Put("pc", new LogicJSONNumber(this.m_payCount));

            if (this.m_activationTimestamp != 0)
            {
                jsonObject.Put("at", new LogicJSONNumber(this.m_activationTimestamp));
            }

            if (this.m_configuration.GetImpressionId() != 1)
            {
                jsonObject.Put("ii", new LogicJSONNumber(this.m_configuration.GetImpressionId()));
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            if (LogicJSONHelper.GetInt(jsonObject, "ii", 1) == this.m_configuration.GetImpressionId())
            {
                this.m_payCount = LogicJSONHelper.GetInt(jsonObject, "pc", 0);
                this.m_activationTimestamp = LogicJSONHelper.GetInt(jsonObject, "at", 0);
            }
        }
    }
}
