namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicResourceProductionComponent : LogicComponent
    {
        private readonly LogicResourceData m_resourceData;
        private readonly LogicTimer m_resourceTimer;

        private int m_availableLoot;
        private int m_maxResources;
        private int m_productionPer100Hour;

        public LogicResourceProductionComponent(LogicGameObject gameObject, LogicResourceData data) : base(gameObject)
        {
            this.m_resourceTimer = new LogicTimer();
            this.m_resourceData = data;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.RESOURCE_PRODUCTION;
        }

        public LogicResourceData GetResourceData()
        {
            return this.m_resourceData;
        }

        public void RestartTimer()
        {
            int totalTime = 0;

            if (this.m_productionPer100Hour >= 1)
            {
                totalTime = (int) (360000L * this.m_maxResources / this.m_productionPer100Hour);
            }

            this.m_resourceTimer.StartTimer(totalTime, this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void SetProduction(int productionPer100Hour, int maxResources, bool restartTimer)
        {
            this.m_productionPer100Hour = productionPer100Hour;
            this.m_maxResources = maxResources;

            if (restartTimer)
            {
                this.RestartTimer();
            }
        }

        public void SetResourceAmount(int amount)
        {
            // v17.360.13 LogicResourceProductionComponent::setResourceAmount (0x100B6D540)
            int resources = LogicMath.Clamp(amount, 0, this.m_maxResources);

            if (resources >= 1)
            {
                int remainingTime = 0;

                if (this.m_productionPer100Hour >= 1)
                {
                    remainingTime = (int) (360000L * this.m_maxResources / this.m_productionPer100Hour) - (int) (360000L * resources / this.m_productionPer100Hour);
                }

                this.m_resourceTimer.StartTimer(remainingTime, this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }
        }

        public int GetStealableResourceCount()
        {
            return LogicMath.Min(this.GetResourceCount(), this.m_availableLoot);
        }

        public int GetResourceCount()
        {
            if (this.m_productionPer100Hour > 0)
            {
                int totalTime = (int) (360000L * this.m_maxResources / this.m_productionPer100Hour);

                if (totalTime > 0)
                {
                    int remainingTime = this.m_resourceTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                    if (remainingTime != 0)
                    {
                        return (int) ((long) this.m_productionPer100Hour * (totalTime - remainingTime) / 360000L);
                    }

                    return this.m_maxResources;
                }
            }

            return 0;
        }

        /// <summary>v17.360.13 LogicResourceProductionComponent::decreaseResources (0x100B6D3A4)</summary>
        public void DecreaseResources(int count)
        {
            int resourceCount = this.GetResourceCount();
            int removeCount = LogicMath.Min(count, resourceCount);

            if (removeCount >= 1)
            {
                int totalTime = (int) (360000L * this.m_maxResources / this.m_productionPer100Hour);
                int remainingTime;

                if (this.m_productionPer100Hour <= 180000)
                {
                    // Two seconds or more for one piece: the part of the next piece that is done stays.
                    remainingTime = LogicMath.Clamp(this.m_resourceTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) +
                                                    (int) (360000L * removeCount / this.m_productionPer100Hour), 0, totalTime);
                }
                else
                {
                    remainingTime = totalTime - (int) (360000L * (resourceCount - removeCount) / this.m_productionPer100Hour);
                }

                this.m_resourceTimer.StartTimer(remainingTime, this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }
        }

        public int CollectResources(bool updateListener)
        {
            if (this.m_parent.GetLevel().GetHomeOwnerAvatar() != null)
            {
                int resourceCount = this.GetResourceCount();

                if (this.m_parent.GetLevel().GetHomeOwnerAvatar().IsNpcAvatar())
                {
                    Debugger.Error("LogicResourceProductionComponent::collectResources() called for Npc avatar");
                }
                else
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) this.m_parent.GetLevel().GetHomeOwnerAvatar();

                    if (resourceCount != 0)
                    {
                        if (this.m_resourceData.IsPremiumCurrency())
                        {
                            this.DecreaseResources(resourceCount);

                            clientAvatar.SetDiamonds(clientAvatar.GetDiamonds() + resourceCount);
                            clientAvatar.SetFreeDiamonds(clientAvatar.GetFreeDiamonds() + resourceCount);
                            clientAvatar.GetChangeListener().FreeDiamondsAdded(resourceCount, 10);
                        }
                        else
                        {
                            int unusedResourceCap = clientAvatar.GetUnusedResourceCap(this.m_resourceData);

                            if (unusedResourceCap != 0)
                            {
                                if (resourceCount > unusedResourceCap)
                                {
                                    resourceCount = unusedResourceCap;
                                }

                                this.DecreaseResources(resourceCount);
                                this.m_parent.GetLevel().GetActionsTracker().CollectedResource(this.m_resourceData, resourceCount);

                                clientAvatar.CommodityCountChangeHelper(0, this.m_resourceData, resourceCount);
                            }
                            else
                            {
                                resourceCount = 0;
                            }
                        }

                        return resourceCount;
                    }
                }
            }

            return 0;
        }

        public override void FastForwardTime(int time)
        {
            int remainingSeconds = this.m_resourceTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            int boostTime = this.m_parent.GetRemainingBoostTime();

            if (boostTime > 0 && LogicDataTables.GetGlobals().GetResourceProductionBoostMultiplier() > 1 && !this.m_parent.IsBoostPaused())
            {
                time += (LogicDataTables.GetGlobals().GetResourceProductionBoostMultiplier() - 1) * LogicMath.Min(time, boostTime);
            }

            int clockBoostTime = this.m_parent.GetLevel().GetRemainingClockTowerBoostSeconds();

            if (clockBoostTime > 0 && !this.m_parent.GetLevel().GetClockTowerBoostPaused())
            {
                if (this.m_parent.GetData().GetDataType() == LogicDataType.BUILDING && this.m_parent.GetVillageType() == 1)
                {
                    time += (LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier() - 1) * LogicMath.Min(time, clockBoostTime);
                }
            }

            this.m_resourceTimer.StartTimer(remainingSeconds <= time ? 0 : remainingSeconds - time, this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public override void GetChecksum(ChecksumHelper checksum)
        {
            checksum.StartObject("LogicResourceProductionComponent");
            checksum.WriteValue("resourceTimer", this.m_resourceTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()));
            checksum.WriteValue("m_availableLoot", this.m_availableLoot);
            checksum.WriteValue("m_maxResources", this.m_maxResources);
            checksum.WriteValue("m_productionPer100Hour", this.m_productionPer100Hour);
            checksum.EndObject();
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONNumber resourceTimeObject = jsonObject.GetJSONNumber("res_time");
            int time = this.m_productionPer100Hour > 0 ? (int) (360000L * this.m_maxResources / this.m_productionPer100Hour) : 0;

            if (resourceTimeObject != null)
            {
                time = LogicMath.Min(resourceTimeObject.GetIntValue(), time);
            }

            this.m_resourceTimer.StartTimer(time, this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            jsonObject.Put("res_time", new LogicJSONNumber(this.m_resourceTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime())));
        }

        /// <summary>v17.360.13 LogicResourceProductionComponent::recalculateAvailableLoot (0x100B6DC44)</summary>
        public void RecalculateAvailableLoot()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            int matchType = level.GetMatchType();

            if (homeOwnerAvatar.IsNpcAvatar() || matchType == 3 || matchType == 5 || matchType >= 7 && matchType <= 10 || level.IsNpcReplay() || level.GetGameMode().IsWarScout())
            {
                this.m_availableLoot = 0;
                return;
            }

            int resourceProductionLootPercentage = LogicDataTables.GetGlobals().GetResourceProductionLootPercentage(this.m_resourceData);

            if (homeOwnerAvatar.IsClientAvatar())
            {
                LogicAvatar visitorAvatar = level.GetVisitorAvatar();

                if (visitorAvatar != null && visitorAvatar.IsClientAvatar())
                {
                    resourceProductionLootPercentage = resourceProductionLootPercentage *
                                                       LogicDataTables.GetGlobals().GetLootMultiplierByTownHallDiff(visitorAvatar.GetTownHallLevel(),
                                                                                                                    homeOwnerAvatar.GetTownHallLevel()) / 100;
                }
            }

            this.m_availableLoot = (int) ((long) this.GetResourceCount() * LogicMath.Min(resourceProductionLootPercentage, 100) / 100L);
        }

        public void ResourcesStolen(int damage, int hp, int lootIncreasePercentage)
        {
            if (damage > 0 && hp > 0)
            {
                int stealableResource = damage * this.GetStealableResourceCount() / hp;

                if (stealableResource > 0)
                {
                    int extraResource = stealableResource * lootIncreasePercentage / 100;

                    this.m_parent.GetLevel().GetBattleLog().IncreaseStolenResourceCount(this.m_resourceData, stealableResource, extraResource);
                    this.DecreaseResources(stealableResource);

                    LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();

                    int receivedResource = visitorAvatar.CommodityCountChangeHelper(0, this.m_resourceData, extraResource + stealableResource);

                    if (visitorAvatar.IsClientAvatar() && !this.m_parent.GetLevel().GetHomeOwnerAvatar().IsNpcAvatar())
                    {
                        LogicClanProgressEventUtil.ResourcesCollected(this.m_parent.GetLevel(), (LogicClientAvatar) visitorAvatar, this.m_resourceData,
                                                                      extraResource + stealableResource, 2, null);
                    }

                    LogicResourceData bankedResourceData = this.m_resourceData.GetBankedResourceData();

                    if (bankedResourceData != null)
                    {
                        visitorAvatar.CommodityCountChangeHelper(0, bankedResourceData, visitorAvatar.GetVariableByName("PassPerkSavingsMultiplier") * receivedResource);
                    }

                    this.m_availableLoot -= stealableResource;
                }
            }
        }

        public override void Tick()
        {
            if (this.m_parent.GetRemainingBoostTime() > 0 && !this.m_parent.IsBoostPaused())
            {
                this.m_resourceTimer.FastForwardSubticks(4 * LogicDataTables.GetGlobals().GetResourceProductionBoostMultiplier() - 4);
            }

            if (this.m_parent.GetLevel().GetRemainingClockTowerBoostTime() > 0)
            {
                if (this.m_parent.GetData().GetDataType() == LogicDataType.BUILDING && this.m_parent.GetVillageType() == 1)
                {
                    this.m_resourceTimer.FastForwardSubticks(4 * LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier() - 4);
                }
            }
        }
    }
}