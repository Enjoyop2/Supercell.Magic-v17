namespace Supercell.Magic.Logic.Mission
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicMissionManager
    {
        private LogicLevel m_level;
        private LogicArrayList<LogicMission> m_missions;

        public LogicMissionManager(LogicLevel level)
        {
            this.m_level = level;
            this.m_missions = new LogicArrayList<LogicMission>();
        }

        public void Destruct()
        {
            if (this.m_missions != null)
            {
                for (int i = this.m_missions.Size() - 1; i >= 0; i--)
                {
                    this.m_missions[i].Destruct();
                    this.m_missions.Remove(i);
                }

                this.m_missions = null;
            }

            this.m_level = null;
        }

        public void LoadingFinished()
        {
            this.RefreshOpenMissions(-1);
        }

        public void Tick()
        {
            bool refresh = false;

            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMission mission = this.m_missions[i];

                if (mission != null)
                {
                    mission.RefreshProgress();

                    if (mission.IsFinished())
                    {
                        this.m_missions.Remove(i--);

                        mission.Destruct();
                        refresh = true;
                    }
                    else
                    {
                        mission.Tick();
                    }
                }
            }

            if (refresh)
            {
                this.RefreshOpenMissions(-1);
            }
        }

        public void RefreshOpenMissions(int missionCategory)
        {
            int state = this.m_level.GetState();

            if (state == 4 && this.m_level.GetGameMode().GetVisitType() != 7 || state == 5)
            {
                return;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicDataTable missionTable = LogicDataTables.GetTable(this.m_level.GetCapitalDistrict() != null ? LogicDataType.CAPITAL_MISSION : LogicDataType.MISSION);

            for (int i = 0; i < missionTable.GetItemCount(); i++)
            {
                LogicMissionData missionData = (LogicMissionData) missionTable.GetItemAt(i);

                if (!missionData.IsDeprecated() && !missionData.GetResetPerEvent() && LogicMissionManager.IsFollowingMissionCompleted(missionData, missionTable, playerAvatar))
                {
                    LogicMissionManager.CompleteMission(playerAvatar, missionData);
                }

                if ((missionCategory == -1 || missionData.GetMissionCategory() == missionCategory) && missionData.IsOpenForAvatar(playerAvatar) && (state != 2 && state != 3 || missionData.IsAllowedInBattle()))
                {
                    int reengagementStep = missionData.GetLinkedReengagementStep();

                    if (this.GetMissionByData(missionData) != null)
                    {
                        continue;
                    }

                    if (reengagementStep == 0 || this.m_level.GetReengagementManager().IsPartActive(reengagementStep))
                    {
                        LogicMission mission = new LogicMission(missionData, this.m_level);
                        mission.RefreshProgress();

                        int index = this.m_missions.Size();

                        while (index > 0 && this.m_missions[index - 1].GetMissionData().GetSortValue() > missionData.GetSortValue())
                        {
                            index -= 1;
                        }

                        this.m_missions.Add(index, mission);
                    }
                    else if (this.m_level.GetReengagementManager().IsFlowActive() && this.m_level.GetReengagementManager().HasFinishedPart(reengagementStep))
                    {
                        LogicMissionManager.CompleteMission(playerAvatar, missionData);
                    }
                }
            }

            this.m_level.GetOfferManager().RefreshStatus();
        }

        private static void CompleteMission(LogicClientAvatar playerAvatar, LogicMissionData missionData)
        {
            if (!playerAvatar.IsMissionCompleted(missionData))
            {
                playerAvatar.SetMissionCompleted(missionData, true);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, missionData, 1, 0);
            }
        }

        private static bool IsFollowingMissionCompleted(LogicMissionData missionData, LogicDataTable missionTable, LogicClientAvatar playerAvatar)
        {
            for (int i = 0; i < missionTable.GetItemCount(); i++)
            {
                LogicMissionData followingData = (LogicMissionData) missionTable.GetItemAt(i);

                if (followingData.DependsOn(missionData))
                {
                    return playerAvatar.IsMissionCompleted(followingData);
                }
            }

            return false;
        }

        public LogicMission GetMissionByData(LogicMissionData data)
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMission mission = this.m_missions[i];

                if (mission.GetMissionData() == data)
                {
                    return mission;
                }
            }

            return null;
        }

        public LogicMission GetTutorialByCategoryIfOpen(int category)
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMission mission = this.m_missions[i];

                if (mission.GetMissionData().GetMissionCategory() == category)
                {
                    return mission;
                }
            }

            return null;
        }

        public LogicMission GetMissionByTypeIfOpen(int type)
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMission mission = this.m_missions[i];
                if (mission?.GetMissionType() == type)
                    return mission;
            }

            return null;
        }

        public bool IsMissionActive(int category)
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMission mission = this.m_missions[i];
                if (mission?.GetMissionData().GetMissionCategory() == category && mission.IsActive())
                    return true;
            }

            return false;
        }

        public void OnBuildingCompleted(LogicBuildingData data, int level)
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
                this.m_missions[i].OnBuildingCompleted(data, level);
        }

        public void OnBuildingBought()
        {
            LogicArrayList<LogicGameObject> buildings = this.m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMissionData data = this.m_missions[i].GetMissionData();

                if (data.GetBuildBuildingData() == null || data.GetMissionType() != 0)
                {
                    continue;
                }

                int count = 0;
                int minLevel = 10000;

                for (int j = 0; j < buildings.Size(); j++)
                {
                    if (buildings[j].GetData() == data.GetBuildBuildingData())
                    {
                        minLevel = LogicMath.Min(minLevel, ((LogicBuilding) buildings[j]).GetUpgradeLevel());
                        count++;
                    }
                }

                if (count > 0 && count <= data.GetBuildBuildingCount() && minLevel == data.GetBuildBuildingLevel())
                {
                    this.m_missions[i].FinishEarly();
                }
            }
        }

        public bool IsTutorialCompleted()
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                if (this.m_missions[i].GetMissionData().GetMissionCategory() == 0)
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsTutorialV2Active()
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                if (this.m_missions[i].GetMissionData().GetMissionCategory() == 2 && this.m_missions[i].CanActivate())
                {
                    return true;
                }
            }

            LogicVillageObject shipyard = this.m_level.GetGameObjectManagerAt(0).GetShipyard();

            return shipyard != null && shipyard.IsConstructing();
        }

        public bool GetIsTravelMissionComplete(LogicAvatar playerAvatar)
        {
            if (playerAvatar == null)
                return false;

            LogicDataTable missionTable = LogicDataTables.GetTable(LogicDataType.MISSION);

            for (int i = 0; i < missionTable.GetItemCount(); i++)
            {
                LogicMissionData missionData = (LogicMissionData) missionTable.GetItemAt(i);

                if (missionData.GetMissionType() == 12)
                {
                    if (playerAvatar.IsMissionCompleted(missionData))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public void DebugCompleteAllTutorials(bool onlyHomeMissions, bool completeNameMission, bool completeWarMissions)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.MISSION);

            bool restartMission = false;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicMissionData data = (LogicMissionData) table.GetItemAt(i);

                if (!completeWarMissions && data.GetMissionCategory() == 1)
                    continue;

                if (onlyHomeMissions)
                {
                    if (data.GetMissionCategory() != 0)
                        continue;
                }
                else if (data.GetMissionCategory() == 2 &&
                         this.m_level.GetGameObjectManagerAt(0).GetShipyard().GetUpgradeLevel() == 0 &&
                         this.m_level.GetVillageType() == 0)
                {
                    continue;
                }

                if (restartMission)
                {
                    playerAvatar.SetMissionCompleted(data, false);
                    playerAvatar.GetChangeListener().CommodityCountChanged(0, data, 0);
                }

                if (!completeNameMission)
                {
                    if (data.GetMissionType() == 5)
                    {
                        restartMission = true;
                        continue;
                    }
                }

                playerAvatar.SetMissionCompleted(data, true);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, data, 1);
            }

            this.RefreshOpenMissions(-1);
        }

        public void DebugCompleteAllTutorials()
        {
            this.DebugCompleteTutorial(-1);
            this.m_level.GetReengagementManager().CancelReengagement();
        }

        public void DebugCompleteTutorial(int category)
        {
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            bool skipBuilderTutorial = this.m_level.GetGameObjectManagerAt(0).GetShipyard()?.GetUpgradeLevel() == 0 &&
                                       this.m_level.GetVillageType() == 0;

            foreach (LogicDataType type in new[] { LogicDataType.MISSION, LogicDataType.CAPITAL_MISSION })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicMissionData mission = (LogicMissionData) table.GetItemAt(i);
                    if (mission != null && (category < 0 || mission.GetMissionCategory() == category) &&
                        !(skipBuilderTutorial && mission.GetMissionCategory() == 2))
                    {
                        avatar.SetMissionCompleted(mission, true);
                        avatar.GetChangeListener().CommodityCountChanged(0, mission, 1);
                    }
                }
            }

            this.DebugRefreshMissions();
        }

        public void DebugCompleteTutorialsUntilFirstWithType(int type)
        {
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.MISSION);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicMissionData mission = (LogicMissionData) table.GetItemAt(i);
                if (mission.GetMissionType() == type)
                    return;
                avatar.SetMissionCompleted(mission, true);
                avatar.GetChangeListener().CommodityCountChanged(0, mission, 1);
            }

            this.DebugRefreshMissions();
        }

        public void DebugRefreshMissions()
        {
            for (int i = 0; i < this.m_missions.Size(); i++)
                this.m_missions[i].Destruct();

            this.m_missions.Clear();
            this.RefreshOpenMissions(-1);
        }

        public void DebugResetAllTutorials()
        {
            this.DebugResetTutorials(-1);
        }

        public void DebugResetHeroTavernTutorials()
        {
            this.DebugResetTutorials(-1, "tavern");
        }

        public void DebugResetSeasonalDefenseTutorials()
        {
            this.DebugResetTutorials(-1, "seasonal_defense");
        }

        public void DebugResetTutorials(int category, string namePart = null, bool onlyPerEvent = false)
        {
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            foreach (LogicDataType type in new[] { LogicDataType.MISSION, LogicDataType.CAPITAL_MISSION })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicMissionData mission = (LogicMissionData) table.GetItemAt(i);
                    if (mission != null && (category < 0 || mission.GetMissionCategory() == category) &&
                        (namePart == null || mission.GetName().Contains(namePart)) && (!onlyPerEvent || mission.GetResetPerEvent()) &&
                        avatar.IsMissionCompleted(mission))
                    {
                        avatar.SetMissionCompleted(mission, false);
                        avatar.GetChangeListener().CommodityCountChanged(0, mission, 0);
                    }
                }
            }

            for (int i = 0; i < this.m_missions.Size(); i++)
            {
                LogicMissionData mission = this.m_missions[i].GetMissionData();

                if ((category < 0 || mission.GetMissionCategory() == category) && (!onlyPerEvent || mission.GetResetPerEvent()))
                {
                    this.m_missions[i].Destruct();
                    this.m_missions.Remove(i--);
                }
            }

            this.RefreshOpenMissions(-1);
        }

        public void DebugResetNamedTutorials(string namePrefix)
        {
            if (string.IsNullOrEmpty(namePrefix))
                return;

            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            bool found = false;
            foreach (LogicDataType type in new[] { LogicDataType.MISSION, LogicDataType.CAPITAL_MISSION })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicMissionData data = (LogicMissionData) table.GetItemAt(i);
                    if (!data.GetName().StartsWith(namePrefix, System.StringComparison.Ordinal))
                        continue;

                    avatar.SetMissionCompleted(data, false);
                    found = true;
                    LogicMission mission = this.GetMissionByData(data);
                    if (mission != null)
                    {
                        this.m_missions.Remove(this.m_missions.IndexOf(mission));
                        mission.Destruct();
                    }
                }
            }

            if (found)
                this.RefreshOpenMissions(-1);
        }

        public void DebugResetWarTutorials()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.MISSION);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicMissionData data = (LogicMissionData)table.GetItemAt(i);

                if (data.GetMissionCategory() == 1)
                {
                    playerAvatar.SetMissionCompleted(data, false);
                    playerAvatar.GetChangeListener().CommodityCountChanged(0, data, 0);
                }
            }

            while (this.m_missions.Size() > 0)
            {
                this.m_missions[0].Destruct();
                this.m_missions.Remove(0);
            }

            this.RefreshOpenMissions(-1);
        }

        public void OnBuildingPlacementStarted(LogicData data)
        {
            if (data is LogicBuildingData buildingData && buildingData.GetMergeRequirements().Size() >= 1 && buildingData.GetMergeRequirements()[0].GetUpgradeLevel() == 0)
            {
                this.RefreshOpenMissions(9);
            }
        }

        public void OnCollectionSeasonStarted()
        {
            this.DebugResetTutorials(12);
        }

        public void OnCraftingEventStarted()
        {
            this.DebugResetTutorials(13, null, true);
        }

        public void OnProgressTrackEventStarted()
        {
            this.RefreshOpenMissions(8);
        }
    }
}