namespace Supercell.Magic.Logic.Achievement
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicAchievementManager : LogicActionsListener
    {
        private LogicLevel m_level;

        public LogicAchievementManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Destruct()
        {
            this.m_level = null;
        }

        public void DebugClaimLeagueAchievements(int count)
        {
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            for (int i = 0; count > 0 && i < table.GetItemCount(); i++)
            {
                var data = (LogicAchievementData) table.GetItemAt(i);
                if (data?.GetActionType() != LogicAchievementData.ACTION_TYPE_LEAGUE)
                    continue;

                avatar.SetAchievementProgress(data, data.GetActionCount());
                avatar.GetChangeListener().CommodityCountChanged(0, data, data.GetActionCount());
                avatar.SetAchievementRewardClaimed(data, true);
                avatar.GetChangeListener().CommodityCountChanged(1, data, 1);
                count--;
            }
        }

        public void DebugMigrateLeagueAchievements()
        {
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            if (!avatar.GetVariableFlag(256))
                return;

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            int earned = 0;
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var data = (LogicAchievementData) table.GetItemAt(i);
                if (data?.GetActionType() == LogicAchievementData.ACTION_TYPE_LEAGUE && avatar.IsAchievementRewardClaimed(data))
                    earned += data.GetDiamondReward();
            }

            if (earned > 0)
            {
                int tier = LogicDataTables.GetTownHallLevel(avatar.GetTownHallLevel()).GetLeagueTier();
                int total = 0;
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    var data = (LogicAchievementData) table.GetItemAt(i);
                    if (data == null || data.GetValue("Action", 0) != "ranked" || data.GetActionCount() > tier)
                        continue;

                    total += data.GetDiamondReward();
                    if (total <= earned && !avatar.IsAchievementRewardClaimed(data))
                    {
                        avatar.SetAchievementRewardClaimed(data, true);
                        avatar.GetChangeListener().CommodityCountChanged(1, data, 1);
                    }
                }
            }
            avatar.SetVariableFlag(256, false);
        }

        public override void ObstacleCleared()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            LogicDataTable dataTable = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);

            if (homeOwnerAvatar != null)
            {
                if (homeOwnerAvatar.IsClientAvatar())
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) homeOwnerAvatar;

                    for (int i = 0; i < dataTable.GetItemCount(); i++)
                    {
                        LogicAchievementData achievementData = (LogicAchievementData) dataTable.GetItemAt(i);

                        if (achievementData.GetActionType() == LogicAchievementData.ACTION_TYPE_CLEAR_OBSTACLES)
                        {
                            this.RefreshAchievementProgress(clientAvatar, achievementData, clientAvatar.GetAchievementProgress(achievementData) + 1);
                        }
                    }
                }
            }
        }

        public override void BossKilled(LogicCharacterData characterData)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);

                if (data.GetActionType() == LogicAchievementData.ACTION_TYPE_SLAY && data.GetCharacterData() == characterData)
                {
                    this.RefreshAchievementProgress(playerAvatar, data, playerAvatar.GetAchievementProgress(data) + 1);
                }
            }
        }

        public override void RefreshStatus()
        {
            if (this.m_level.GetState() == 1)
            {
                LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
                LogicDataTable dataTable = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);

                for (int i = 0, progress = 0; i < dataTable.GetItemCount(); i++, progress = 0)
                {
                    LogicAchievementData achievementData = (LogicAchievementData) dataTable.GetItemAt(i);

                    if (achievementData.IsDeprecated())
                        continue;

                    switch (achievementData.GetActionType())
                    {
                        case LogicAchievementData.ACTION_TYPE_NPC_STARS:
                            progress = playerAvatar.GetTotalNpcStars();

                            if (LogicDataTables.GetGlobals().UseGoblinPracticeStarBugWorkaround() && playerAvatar.GetAchievementProgress(achievementData) > progress)
                            {
                                playerAvatar.SetAchievementProgress(achievementData, progress);
                                playerAvatar.GetChangeListener().CommodityCountChanged(0, achievementData, progress);
                            }

                            break;
                        case LogicAchievementData.ACTION_TYPE_UPGRADE:
                            progress = this.m_level.GetGameObjectManager().GetHighestBuildingLevel(achievementData.GetBuildingData()) + 1;
                            break;
                        case LogicAchievementData.ACTION_TYPE_VICTORY_POINTS:
                            progress = playerAvatar.GetScore();
                            break;
                        case LogicAchievementData.ACTION_TYPE_UNIT_UNLOCK:
                            LogicCharacterData character = achievementData.GetCharacterData();
                            int productionLevel = this.m_level.GetComponentManagerById(character.GetVillageType())
                                                      .GetMaxUnitProductionBuildingLevel(character.GetProductionHouseData());
                            progress = character.IsUnlockedForBarrackLevel(LogicMath.Max(productionLevel, 0)) ? 1 : 0;
                            break;
                        case 28:
                        case -1 when achievementData.GetValue("Action", 0) == "ranked":
                            progress = playerAvatar.GetLeagueTier();
                            break;
                        case LogicAchievementData.ACTION_TYPE_LEAGUE:
                            progress = playerAvatar.GetLeagueType();
                            break;
                        case LogicAchievementData.ACTION_TYPE_ACCOUNT_BOUND:
                            progress = playerAvatar.IsAccountBound() ? 1 : 0;
                            break;
                        case LogicAchievementData.ACTION_TYPE_VERSUS_BATTLE_TROPHIES:
                            progress = playerAvatar.GetBuilderBaseTrophies();
                            break;
                        case LogicAchievementData.ACTION_TYPE_GEAR_UP:
                            progress = this.m_level.GetGameObjectManagerAt(0).GetGearUpBuildingCount();
                            break;
                        case LogicAchievementData.ACTION_TYPE_REPAIR_BUILDING:
                            LogicArrayList<LogicAchievementData> achievementLevels = achievementData.GetAchievementLevels();

                            if (achievementLevels.Size() > 0)
                            {
                                for (int j = 0; j < achievementLevels.Size(); j++)
                                {
                                    if (!this.IsBuildingUnlocked(achievementLevels[j].GetBuildingData()))
                                    {
                                        break;
                                    }

                                    if (achievementLevels[j] == achievementData)
                                    {
                                        progress = 1;
                                        break;
                                    }
                                }
                            }

                            break;
                        case LogicAchievementData.ACTION_TYPE_SCID_BOUND:
                            progress = playerAvatar.IsAccountBound(LogicAvatar.ACCOUNT_BOUND_SUPERCELL_ID) &&
                                       !playerAvatar.IsAccountBound(LogicAvatar.ACCOUNT_BOUND_LOST_SUPERCELL_ID)
                                ? 1
                                : 0;
                            break;
                        case LogicAchievementData.ACTION_TYPE_CAPITAL_DONATIONS:
                            progress = playerAvatar.GetCapitalReputation();
                            break;
                        case LogicAchievementData.ACTION_TYPE_SUPERCHARGE:
                            progress = this.m_level.GetMiniLevelManager().GetMiniLevelCount();
                            break;
                        case LogicAchievementData.ACTION_TYPE_SEASONAL_DEFENSE:
                            progress = this.m_level.GetSeasonalDefenseManager().GetUpgradeCount();
                            break;
                    }

                    this.RefreshAchievementProgress(playerAvatar, achievementData, progress);
                }
            }
        }

        public void RefreshAchievementProgress(LogicClientAvatar avatar, LogicAchievementData data, int value)
        {
            if (this.m_level.GetState() != 5 && !data.IsDeprecated())
            {
                int currentValue = avatar.GetAchievementProgress(data);
                int newValue = LogicMath.Min(value, 2000000000);

                if (currentValue < newValue)
                {
                    avatar.SetAchievementProgress(data, newValue);
                    avatar.GetChangeListener().CommodityCountChanged(0, data, newValue);
                }

                int tmp = LogicMath.Min(newValue, data.GetActionCount());

                if (currentValue < tmp)
                {
                    LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

                    if (playerAvatar == avatar)
                    {
                        if (tmp == data.GetActionCount())
                        {
                            this.m_level.GetGameListener().AchievementCompleted(data);
                        }
                        else
                        {
                            this.m_level.GetGameListener().AchievementProgress(data);
                        }
                    }
                }
            }
        }

        public override void AllianceUnitDonated(LogicCharacterData data, LogicLong streamId)
        {
            if (data != null)
            {
                if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_DONATE_SIEGES, 1);
                }
                else
                {
                    this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_DONATE_UNITS, data.GetHousingSpace());
                }
            }
        }

        public override void AllianceSpellDonated(LogicSpellData data)
        {
            if (data != null)
            {
                this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_DONATE_SPELLS, data.GetHousingSpace());
            }
        }

        public override void EarnedAllianceGamesPoints(int taskScore, int scoreGain)
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_CLAN_GAMES_POINTS, taskScore);
        }

        public override void EarnedSeasonChallengePoints(int count)
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_SEASON_CHALLENGE_POINTS, count);
        }

        public override void ActivatedSuperLicence()
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_ACTIVATE_SUPER_LICENCE, 1);
        }

        public override void LegendLeagueDefenseWon()
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_WIN_PVP_DEFENSE, 1);
        }

        private void AddAchievementProgress(int actionType, int count)
        {
            this.AddAchievementProgress(this.m_level.GetPlayerAvatar(), actionType, count);
        }

        private void AddAchievementProgress(LogicClientAvatar avatar, int actionType, int count)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);

                if (data.GetActionType() == actionType)
                {
                    this.RefreshAchievementProgress(avatar, data, avatar.GetAchievementProgress(data) + count);
                }
            }
        }

        public override void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            if (stars != 0)
            {
                this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_WIN_PVP_ATTACK, 1);
            }
            else if (this.m_level.GetHomeOwnerAvatar()?.IsClientAvatar() == true)
            {
                this.AddAchievementProgress((LogicClientAvatar) this.m_level.GetHomeOwnerAvatar(), LogicAchievementData.ACTION_TYPE_WIN_PVP_DEFENSE, 1);
            }
        }

        public override void WarAttackWon(int stars, LogicArrayList<LogicDataSlot> units)
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_WAR_STARS, stars);
        }

        public override void LeagueWarStars(int stars)
        {
            this.AddAchievementProgress(LogicAchievementData.ACTION_TYPE_LEAGUE_WAR_STARS, stars);
        }

        public override void IncreaseLoot(LogicResourceData resourceData, int count)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);

                if (data.GetActionType() == LogicAchievementData.ACTION_TYPE_LOOT && data.GetResourceData() == resourceData)
                {
                    this.RefreshAchievementProgress(playerAvatar, data, playerAvatar.GetAchievementProgress(data) + count);
                }
            }
        }

        public override void AwardWarBonusGold(int count)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);

                if (data.GetActionType() == LogicAchievementData.ACTION_TYPE_WAR_LOOT)
                {
                    this.RefreshAchievementProgress(playerAvatar, data, playerAvatar.GetAchievementProgress(data) + count);
                }
            }
        }

        // Merged buildings also count as their parts.
        public override void BuildingDestroyedInPvP(LogicBuildingData buildingData, int upgLevel)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);

                if (data.GetActionType() != LogicAchievementData.ACTION_TYPE_DESTROY)
                {
                    continue;
                }

                bool counts = data.GetBuildingData() == buildingData && data.GetActionDataLevel() <= upgLevel;
                LogicMergeRequirement mergeRequirement = buildingData.GetMergeRequirements(upgLevel);

                for (int j = 0; mergeRequirement != null && j < mergeRequirement.GetBuildings().Size() && !counts; j++)
                {
                    counts = mergeRequirement.GetBuildings()[j] == data.GetBuildingData() && data.GetActionDataLevel() <= mergeRequirement.GetBuildingLevels()[j];
                }

                if (counts)
                {
                    this.RefreshAchievementProgress(playerAvatar, data, playerAvatar.GetAchievementProgress(data) + 1);
                }
            }
        }

        public bool IsBuildingUnlocked(LogicBuildingData buildingData)
        {
            LogicArrayList<LogicGameObject> gameObjects =
                this.m_level.GetGameObjectManagerAt(buildingData.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];

                if (building.GetData() == buildingData && !building.IsLocked())
                {
                    return true;
                }
            }

            return false;
        }

    }
}