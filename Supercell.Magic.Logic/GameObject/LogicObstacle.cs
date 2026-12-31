namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicObstacle : LogicGameObject
    {
        private LogicTimer m_clearTimer;

        private int m_lootMultiplyVersion = 1;
        private int m_lootCount;
        private int m_tombstoneCount;
        private int m_fadeTime;
        private bool m_shoveled;
        private bool m_miniLeveled;
        private bool m_buildingMode;

        public LogicObstacle(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            LogicObstacleData obstacleData = this.GetObstacleData();

            if (obstacleData.GetSpawnObstacle() != null)
            {
                this.AddComponent(new LogicSpawnerComponent(this, obstacleData.GetSpawnObstacle(), obstacleData.GetSpawnRadius(), obstacleData.GetSpawnIntervalSeconds(),
                                                          obstacleData.GetSpawnCount(), obstacleData.GetMaxSpawned(), obstacleData.GetMaxLifetimeSpawns()));
            }

            if (obstacleData.IsLegacyLootCart())
            {
                LogicSafeResourceStorageComponent safeResourceStorageComponent = new LogicSafeResourceStorageComponent(this);
                LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                LogicBuilding townHall = this.GetGameObjectManager().GetTownHall();

                LogicArrayList<int> max = new LogicArrayList<int>();

                for (int i = 0; i < resourceTable.GetItemCount(); i++)
                {
                    LogicResourceData resourceData = (LogicResourceData) resourceTable.GetItemAt(i);

                    max.Add(townHall != null && resourceData.IsNormalResource()
                                ? LogicDataTables.GetTownHallLevel(townHall.GetUpgradeLevel()).GetResourceCapLootCart(resourceData)
                                : 0);
                }

                safeResourceStorageComponent.SetMaxArray(max);

                this.AddComponent(safeResourceStorageComponent);
            }
        }

        public int GetTombstoneCount()
        {
            return this.m_tombstoneCount;
        }

        public void SetTombstoneCount(int value)
        {
            this.m_tombstoneCount = value;
        }

        public bool HasMaxTombstones()
        {
            return !this.GetObstacleData().IsTombstone() || this.m_tombstoneCount >= (this.m_level.GetCapitalDistrict() != null ? 3 : 1);
        }

        public LogicObstacleData GetObstacleData()
        {
            return (LogicObstacleData) this.m_data;
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_clearTimer != null)
            {
                this.m_clearTimer.Destruct();
                this.m_clearTimer = null;
            }

            this.m_fadeTime = 0;
        }

        public override int PassableSubtilesAtEdge()
        {
            return this.GetObstacleData().GetPassableSubtilesAtEdge();
        }

        public override bool IsPassable()
        {
            LogicObstacleData data = this.GetObstacleData();

            return this.IsFrozen() && data.IsWater() || data.IsFadedAndPassableInCombat() && this.m_level.IsInCombatState() || data.IsPassable();
        }

        public override void FastForwardTime(int time)
        {
            base.FastForwardTime(time);

            if (this.m_clearTimer != null)
            {
                int remainingSeconds = this.m_clearTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                if (remainingSeconds <= time)
                {
                    if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                    {
                        this.m_clearTimer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                    }
                    else
                    {
                        this.ClearingFinished(true);
                    }
                }
                else
                {
                    this.m_clearTimer.StartTimer(remainingSeconds - time, this.m_level.GetLogicTime(), false, -1);
                }
            }
        }

        public override void Tick()
        {
            base.Tick();

            if (this.m_clearTimer != null)
            {
                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_clearTimer, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_clearTimer, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_clearTimer, this.m_level, this.m_globalId, this.m_data.GetVillageType(), -1);
            }

            if (this.m_fadeTime < 1)
            {
                if (this.m_clearTimer != null)
                {
                    if (this.m_clearTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) <= 0)
                    {
                        this.ClearingFinished(false);
                    }
                }
            }
            else
            {
                this.m_fadeTime = LogicMath.Min(this.m_fadeTime + 64, this.GetFadingOutTime());
            }
        }

        public override bool ShouldDestruct()
        {
            return this.m_fadeTime >= this.GetFadingOutTime();
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            base.Save(jsonObject, villageType);

            if (this.m_clearTimer != null)
            {
                jsonObject.Put("clear_t", new LogicJSONNumber(this.m_clearTimer.GetRemainingSeconds(this.m_level.GetLogicTime())));
                if (this.m_clearTimer.GetEndTimestamp() != -1)
                {
                    jsonObject.Put("clear_t_end", new LogicJSONNumber(this.m_clearTimer.GetEndTimestamp()));
                }
                if (this.m_clearTimer.GetFastForward() > 0)
                {
                    jsonObject.Put("clear_ff", new LogicJSONNumber(this.m_clearTimer.GetFastForward()));
                }
            }

            if (this.m_shoveled)
            {
                jsonObject.Put("sh", new LogicJSONBoolean(true));
            }

            if (this.m_lootMultiplyVersion != 1)
            {
                jsonObject.Put("lmv", new LogicJSONNumber(this.m_lootMultiplyVersion));
            }

            if (this.m_lootCount >= 1)
            {
                jsonObject.Put("lc", new LogicJSONNumber(this.m_lootCount));
            }

            if (this.m_tombstoneCount >= 1)
            {
                jsonObject.Put("tc", new LogicJSONNumber(this.m_tombstoneCount));
            }

            this.SaveFlags(jsonObject);
        }

        private void SaveFlags(LogicJSONObject jsonObject)
        {
            if (this.m_miniLeveled)
            {
                jsonObject.Put("mini_leveled", new LogicJSONBoolean(true));
            }
            if (this.m_buildingMode)
            {
                jsonObject.Put("ed", new LogicJSONBoolean(true));
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (!this.m_shoveled)
            {
                jsonObject.Put("x", new LogicJSONNumber(this.GetTileX() & 63));
                jsonObject.Put("y", new LogicJSONNumber(this.GetTileY() & 63));

                if (this.GetStage() >= 1)
                {
                    jsonObject.Put("s", new LogicJSONNumber(this.GetStage()));
                }
            }

            base.SaveToSnapshot(jsonObject, layoutId, saveState);

            if (this.m_tombstoneCount >= 1)
            {
                jsonObject.Put("tc", new LogicJSONNumber(this.m_tombstoneCount));
            }

            if (this.m_shoveled)
            {
                jsonObject.Put("sh", new LogicJSONBoolean(true));
            }
            this.SaveFlags(jsonObject);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONBoolean shoveledObject = jsonObject.GetJSONBoolean("sh");

            if (shoveledObject != null && shoveledObject.IsTrue())
            {
                this.SetShoveled();
            }

            this.LoadFlags(jsonObject);
            base.Load(jsonObject);
            this.m_clearTimer?.Destruct();
            this.m_clearTimer = LogicTimer.Load(jsonObject, this.m_level.GetLogicTime(), "clear_t", "clear_t_end", "clear_ff");

            this.m_lootCount = LogicJSONHelper.GetInt(jsonObject, "lc", 0);
            this.m_tombstoneCount = LogicJSONHelper.GetInt(jsonObject, "tc", 0);

            LogicJSONNumber lootMultiplyVersionObject = jsonObject.GetJSONNumber("loot_multiply_ver");

            if (lootMultiplyVersionObject == null)
            {
                lootMultiplyVersionObject = jsonObject.GetJSONNumber("lmv");

                if (lootMultiplyVersionObject == null)
                {
                    this.m_lootMultiplyVersion = 1;
                    return;
                }
            }

            this.m_lootMultiplyVersion = lootMultiplyVersionObject.GetIntValue();
        }

        private void LoadFlags(LogicJSONObject jsonObject)
        {
            if (LogicJSONHelper.GetBool(jsonObject, "mini_leveled"))
            {
                this.ActivateMiniLevel();
            }
            if (LogicJSONHelper.GetBool(jsonObject, "ed"))
            {
                this.m_buildingMode = true;
            }
        }

        public bool IsMiniLeveled()
        {
            return this.m_miniLeveled;
        }

        public bool CanActivateMiniLevel()
        {
            return this.m_level.IsMiniLevelUnlocked() && this.m_data.GetVillageType() == 0 && !this.m_data.IsCapitalObject() && this.m_shoveled && !this.m_miniLeveled;
        }

        public void ActivateMiniLevel()
        {
            if (!this.m_miniLeveled)
            {
                this.m_miniLeveled = true;
                this.m_listener?.RefreshState();
            }
        }

        public void ToggleBuildingMode()
        {
            this.m_buildingMode = !this.m_buildingMode;
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            if (LogicJSONHelper.GetBool(jsonObject, "sh"))
            {
                this.SetShoveled();
            }

            this.LoadFlags(jsonObject);
            base.LoadFromSnapshot(jsonObject, loadState);
            this.m_tombstoneCount = LogicJSONHelper.GetInt(jsonObject, "tc", 0);
        }

        public override void LoadingFinished()
        {
            base.LoadingFinished();

            this.m_clearTimer?.Clamp(this.m_level, this.GetObstacleData().GetClearTime(), true);

            if (this.m_listener != null)
            {
                this.m_listener.LoadedFromJSON();
            }
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.OBSTACLE;
        }

        public override bool IsJumpable()
        {
            return this.GetObstacleData().IsJumpable();
        }

        public override bool IsUnbuildable()
        {
            return !this.GetObstacleData().IsBuildable();
        }

        public override int GetWidthInTiles()
        {
            return this.GetObstacleData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetObstacleData().GetHeight();
        }

        public bool IsShoveled()
        {
            return this.m_shoveled;
        }

        public void SetShoveled()
        {
            if (!this.m_shoveled)
            {
                this.m_shoveled = true;
                this.AddComponent(new LogicLayoutComponent(this));
            }
        }

        public bool IsTombstone()
        {
            return this.GetObstacleData().IsTombstone();
        }

        public bool IsGrassTombstone()
        {
            return this.GetObstacleData().GetTombGroup() == 4;
        }

        public int GetTombGroup()
        {
            return this.GetObstacleData().GetTombGroup();
        }

        public int GetFadeTime()
        {
            return this.m_fadeTime;
        }

        public int GetFadingOutTime()
        {
            return this.GetObstacleData().GetFadeTimeMs();
        }

        public int GetLootMultiplyVersion()
        {
            return this.m_lootMultiplyVersion;
        }

        public void SetLootMultiplyVersion(int version)
        {
            this.m_lootMultiplyVersion = version;
        }

        public int GetRemainingClearingTime()
        {
            if (this.m_clearTimer != null)
            {
                return this.m_clearTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingClearingTimeMS()
        {
            if (this.m_clearTimer != null)
            {
                return this.m_clearTimer.GetRemainingMS(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public bool IsFadingOut()
        {
            return this.m_fadeTime > 0;
        }

        public bool CanStartClearing()
        {
            return this.m_clearTimer == null && this.m_fadeTime == 0 && !this.IsCapitalObject();
        }

        public bool IsClearingOnGoing()
        {
            return this.m_clearTimer != null;
        }

        public void StartClearing()
        {
            if (this.m_clearTimer == null && this.m_fadeTime == 0 && !this.IsCapitalObject())
            {
                if (this.GetObstacleData().GetClearTime() != 0)
                {

                    this.m_clearTimer = new LogicTimer();
                    this.m_clearTimer.StartTimer(this.GetObstacleData().GetClearTime(), this.m_level.GetLogicTime(), false, -1);

                    if (this.m_listener != null)
                    {
                        // Listener.
                    }
                }
                else
                {
                    this.ClearingFinished(false);
                }
            }
        }

        public void CancelClearing()
        {
            if (this.m_clearTimer != null)
            {
                this.m_clearTimer.Destruct();
                this.m_clearTimer = null;
            }
        }

        public void ClearingFinished(bool ignoreState)
        {
            int state = this.m_level.GetState();

            if (state == 1 || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
            {
                if (this.m_level.GetHomeOwnerAvatar().IsClientAvatar())
                {
                    LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_level.GetHomeOwnerAvatar();
                    LogicObstacleData obstacleData = this.GetObstacleData();
                    LogicResourceData lootResourceData = obstacleData.GetLootResourceData();

                    int lootCount = obstacleData.GetLootCount() - this.m_lootCount;

                    // Loot that the player cannot store yet counts for the gems.
                    if (lootResourceData != null && !lootResourceData.IsPremiumCurrency() && !lootResourceData.IsUncapped() &&
                        homeOwnerAvatar.GetResourceCap(lootResourceData) == 0)
                    {
                        lootResourceData = LogicDataTables.GetDiamondsData();
                        lootCount = 0;
                    }

                    if (!obstacleData.IsTombstone())
                    {
                        this.m_level.GetActionsTracker().ObstacleCleared();
                    }

                    this.XpGainHelper(LogicGamePlayUtil.TimeToExp(obstacleData.GetClearTime()), homeOwnerAvatar, ignoreState || state == 1);

                    if (lootResourceData != null && (lootCount > 0 || lootResourceData.IsPremiumCurrency()))
                    {
                        if (homeOwnerAvatar != null)
                        {
                            if (lootResourceData.IsPremiumCurrency())
                            {
                                int lootMultipler = 1;

                                if (this.m_lootMultiplyVersion >= 2)
                                {
                                    lootMultipler = obstacleData.GetLootMultiplierVersion2();
                                }

                                int diamondsCount = lootCount > 0
                                    ? lootCount * lootMultipler
                                    : this.m_level.GetGameObjectManagerAt(this.m_villageType).IncreaseObstacleClearCounter(lootMultipler);

                                if (diamondsCount > 0)
                                {
                                    homeOwnerAvatar.SetDiamonds(homeOwnerAvatar.GetDiamonds() + diamondsCount);
                                    homeOwnerAvatar.SetFreeDiamonds(homeOwnerAvatar.GetFreeDiamonds() + diamondsCount);
                                    homeOwnerAvatar.GetChangeListener().FreeDiamondsAdded(diamondsCount, 6);
                                }
                            }
                            else
                            {
                                int gainCount = lootResourceData.IsUncapped() ? lootCount : LogicMath.Min(homeOwnerAvatar.GetUnusedResourceCap(lootResourceData), lootCount);

                                if (gainCount > 0)
                                {
                                    homeOwnerAvatar.CommodityCountChangeHelper(0, lootResourceData, gainCount);
                                }
                            }
                        }
                        else
                        {
                            Debugger.Error("LogicObstacle::clearingFinished - Home owner avatar is NULL!");
                        }
                    }

                    if (obstacleData.IsEnabledInVillageType(this.m_level.GetVillageType()))
                    {
                    }

                    if (this.m_clearTimer != null)
                    {
                        this.m_clearTimer.Destruct();
                        this.m_clearTimer = null;
                    }

                    this.m_fadeTime = 1;
                }
            }
        }

        public bool SpeedUpClearing()
        {
            if (this.m_clearTimer != null)
            {
                LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
                int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(this.m_clearTimer.GetRemainingSeconds(this.m_level.GetLogicTime()), 0, this.m_villageType, this.m_level);

                if (playerAvatar.HasEnoughDiamonds(speedUpCost, true, this.m_level))
                {
                    playerAvatar.UseDiamonds(speedUpCost);
                    playerAvatar.GetChangeListener().DiamondPurchaseMade(3, this.m_data.GetGlobalID(), 0, speedUpCost, this.m_level.GetVillageType());

                    this.ClearingFinished(false);
                    return true;
                }
            }

            return false;
        }

        public bool CollectLoot(int count, LogicClientAvatar avatar)
        {
            LogicObstacleData obstacleData = this.GetObstacleData();
            int lootCount = obstacleData.GetLootCount();
            int collectedCount = LogicMath.Clamp(lootCount - this.m_lootCount, 0, obstacleData.GetCollectLootOnSelect());

            if (collectedCount >= 1)
            {
                LogicResourceData lootResourceData = obstacleData.GetLootResourceData();

                if (!lootResourceData.IsUncapped())
                {
                    collectedCount = LogicMath.Min(collectedCount, avatar.GetUnusedResourceCap(lootResourceData));

                    if (collectedCount < 1)
                    {
                        return false;
                    }
                }

                avatar.CommodityCountChangeHelper(0, lootResourceData, collectedCount);
                this.m_listener?.ResourcesCollected(lootResourceData, collectedCount, false);
                this.m_lootCount += collectedCount;
            }

            if (this.m_lootCount >= lootCount)
            {
                this.ClearingFinished(false);
            }

            return true;
        }

        public int GetTotalClearingTime()
        {
            return this.GetObstacleData().GetClearTime();
        }
    }
}