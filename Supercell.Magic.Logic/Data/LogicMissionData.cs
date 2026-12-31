namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicMissionData : LogicData
    {
        private bool m_firstStep;
        private bool m_forceCamera;
        private bool m_showMap;
        private bool m_waitUntilPopupIsClosed;
        private int m_delay;
        private string m_clientStartAction;
        private int m_missionType;
        private int m_missionCategory;
        private int m_buildBuildingCount;
        private int m_buildBuildingLevel;
        private int m_trainTroopCount;
        private int m_rewardResourceCount;
        private int m_customData;
        private int m_rewardXp;
        private int m_rewardCharacterCount;
        private int m_villageType;
        private int m_linkedReengagementStep;

        private readonly LogicArrayList<LogicTutorialStep> m_steps240 = new();
        private readonly LogicArrayList<LogicTutorialStep> m_steps256 = new();
        private LogicTutorialStep m_attractStep;
        private readonly LogicTutorialStep[] m_tutorialSteps = new LogicTutorialStep[3];

        private LogicData m_linkedMissionData;
        private LogicNpcData m_defendNpcData;
        private LogicNpcData m_attackNpcData;
        private LogicCharacterData m_characterData;
        private LogicBuildingData m_buildBuildingData;
        private LogicVillageObjectData m_fixVillageObjectData;
        private LogicCharacterData m_rewardCharacterData;
        private LogicResourceData m_rewardResourceData;
        private readonly LogicArrayList<LogicMissionData> m_missionDependencies;

        public LogicMissionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_missionType = -1;
            this.m_missionDependencies = new LogicArrayList<LogicMissionData>();
        }

        public LogicTutorialStep GetFirstNonAttractStep() => this.m_steps240.Size() > 0 ? this.m_steps240[0] : this.m_tutorialSteps[0];
        public LogicTutorialStep GetAttractStep() => this.m_attractStep;
        public LogicTutorialStep GetTutorialStep(int step) => step is >= 1 and <= 3 ? this.m_tutorialSteps[step - 1] : null;
        public bool IsFirstStep() => this.m_firstStep;
        public int GetDelay() => this.m_delay;
        public bool GetShowMap() => this.m_showMap;
        public bool GetForceCamera() => this.m_forceCamera;
        public bool GetWaitUntilPopupIsClosed() => this.m_waitUntilPopupIsClosed;
        public string GetClientStartAction() => this.m_clientStartAction;

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_firstStep = this.GetBooleanValue("FirstStep", 0);
            this.m_forceCamera = this.GetBooleanValue("ForceCamera", 0);
            this.m_waitUntilPopupIsClosed = this.GetBooleanValue("WaitUntilPopupIsClosed", 0);
            this.m_delay = this.GetIntegerValue("Delay", 0);
            this.m_clientStartAction = this.GetValue("ClientStartAction", 0);

            for (int i = 0; i < this.GetArraySize("Dependencies"); i++)
            {
                LogicMissionData dependency = LogicDataTables.GetMissionByName(this.GetValue("Dependencies", i), this);

                if (dependency != null)
                {
                    this.m_missionDependencies.Add(dependency);
                }
            }

            string action = this.GetValue("Action", 0);

            this.m_missionCategory = LogicMissionData.ParseCategory(this.GetValue("MissionCategory", 0));
            this.m_fixVillageObjectData = LogicDataTables.GetVillageObjectByName(this.GetValue("FixVillageObject", 0), this);

            if (this.m_fixVillageObjectData != null)
            {
                this.m_buildBuildingLevel = this.GetIntegerValue("BuildBuildingLevel", 0) - 1;
                this.m_missionType = 11;
            }

            switch (action)
            {
                case "travel":
                    this.m_missionType = 12;
                    break;
                case "upgrade2":
                    this.m_missionType = 15;
                    this.m_characterData = LogicDataTables.GetCharacterByName(this.GetValue("Character", 0), this);
                    break;
                case "duel":
                    this.m_missionType = 16;
                    this.m_attackNpcData = LogicDataTables.GetNpcByName(this.GetValue("AttackNPC", 0), this);
                    break;
                case "duel_end":
                    this.m_missionType = 17;
                    this.m_attackNpcData = LogicDataTables.GetNpcByName(this.GetValue("AttackNPC", 0), this);
                    break;
                case "duel_end2":
                    this.m_missionType = 18;
                    break;
                case "show_builder_menu":
                    this.m_missionType = 19;
                    break;
                case "open_info":
                    this.m_missionType = 9;
                    break;
                case "switch_sides":
                    this.m_missionType = 6;
                    break;
                case "change_name":
                    this.m_missionType = 5;
                    break;
                case "tap_game_object":
                    this.m_missionType = 20;
                    break;
                case "show_wl_menu":
                    this.m_missionType = 22;
                    break;
                case "show_wl_info":
                    this.m_missionType = 23;
                    break;
                case "give_reward":
                    this.m_missionType = 24;
                    break;
                case "enter_age":
                    this.m_missionType = 25;
                    break;
                case "check_parental_consent":
                    this.m_missionType = 26;
                    break;
                case "custom":
                    this.m_missionType = 27;
                    break;
            }

            this.m_buildBuildingData = LogicDataTables.GetBuildingByName(this.GetValue("BuildBuilding", 0), this);

            if (this.m_buildBuildingData != null)
            {
                this.m_buildBuildingCount = this.GetIntegerValue("BuildBuildingCount", 0);
                this.m_buildBuildingLevel = this.GetIntegerValue("BuildBuildingLevel", 0) - 1;

                switch (action)
                {
                    case "info":
                        this.m_missionType = 21;
                        break;
                    case "unlock":
                        this.m_missionType = 13;
                        break;
                    default:
                        this.m_missionType = this.m_buildBuildingLevel != 0 ? 4 : 0;
                        break;
                }

                if (this.m_buildBuildingCount < 0)
                {
                    Debugger.Error("missions.csv: BuildBuildingCount is invalid!");
                }
            }

            if (this.m_missionType == -1)
            {
                this.m_defendNpcData = LogicDataTables.GetNpcByName(this.GetValue("DefendNPC", 0), this);

                if (this.m_defendNpcData != null)
                {
                    this.m_missionType = 1;
                }
                else
                {
                    this.m_attackNpcData = LogicDataTables.GetNpcByName(this.GetValue("AttackNPC", 0), this);
                    this.m_trainTroopCount = this.GetIntegerValue("TrainTroops", 0);

                    if (this.m_attackNpcData != null)
                    {
                        this.m_missionType = 2;
                        this.m_showMap = this.GetBooleanValue("ShowMap", 0);
                    }
                    else if (this.m_trainTroopCount > 0)
                    {
                        this.m_missionType = 3;
                    }
                }
            }

            if (this.GetIntegerValue("Villagers", 0) > 0)
            {
                this.m_missionType = 14;
            }

            if (this.m_missionType == -1)
            {
                Debugger.Warning(string.Format("missions.csv: invalid mission ({0})", this.GetName()));
            }

            this.m_rewardResourceData = LogicDataTables.GetResourceByName(this.GetValue("RewardResource", 0), this);
            this.m_rewardResourceCount = this.GetIntegerValue("RewardResourceCount", 0);

            if (this.m_rewardResourceData != null)
            {
                if (this.m_rewardResourceCount != 0)
                {
                    if (this.m_rewardResourceCount < 0)
                    {
                        Debugger.Error("missions.csv: RewardResourceCount is negative!");

                        this.m_rewardResourceData = null;
                        this.m_rewardResourceCount = 0;
                    }
                }
                else
                {
                    this.m_rewardResourceData = null;
                }
            }
            else if (this.m_rewardResourceCount != 0)
            {
                Debugger.Warning("missions.csv: RewardResourceCount defined but RewardResource is not!");
                this.m_rewardResourceCount = 0;
            }

            this.m_customData = this.GetIntegerValue("CustomData", 0);
            this.m_rewardXp = this.GetIntegerValue("RewardXP", 0);

            if (this.m_rewardXp < 0)
            {
                Debugger.Warning("missions.csv: RewardXP is negative!");
                this.m_rewardXp = 0;
            }

            this.m_rewardCharacterData = LogicDataTables.GetCharacterByName(this.GetValue("RewardTroop", 0), this);
            this.m_rewardCharacterCount = this.GetIntegerValue("RewardTroopCount", 0);

            if (this.m_rewardCharacterData != null)
            {
                if (this.m_rewardCharacterCount != 0)
                {
                    if (this.m_rewardCharacterCount < 0)
                    {
                        Debugger.Error("missions.csv: RewardTroopCount is negative!");

                        this.m_rewardCharacterData = null;
                        this.m_rewardCharacterCount = 0;
                    }
                }
                else
                {
                    this.m_rewardCharacterData = null;
                }
            }
            else if (this.m_rewardCharacterCount != 0)
            {
                Debugger.Warning("missions.csv: RewardTroopCount defined but RewardTroop is not!");
                this.m_rewardCharacterCount = 0;
            }

            this.m_villageType = this.GetIntegerValue("VillageType", 0);
            this.m_linkedReengagementStep = this.GetIntegerValue("LinkedReengagementStep", 0);

            string linkedMission = this.GetValue("LinkedMission", 0);

            if (linkedMission.Length > 0)
            {
                this.m_linkedMissionData = this.IsCapitalObject() ? LogicDataTables.GetMissionByName(linkedMission, null) : LogicDataTables.GetCapitalMissionByName(linkedMission, null);
            }

            int size = this.m_row.GetBiggestArraySize();
            int numbered = this.GetArraySize("TutorialStep");
            bool beforeNumberedStep = true;
            for (int i = 0; i < size; i++)
            {
                var step = new LogicTutorialStep(this.m_row, i);
                int number = i < numbered ? this.GetIntegerValue("TutorialStep", i) : 0;
                if (number > 0)
                    beforeNumberedStep = false;

                if (number == -1)
                    this.m_attractStep ??= step;
                else if (beforeNumberedStep)
                    this.m_steps240.Add(step);
                else if (number == 0)
                    this.m_steps256.Add(step);
                else if (number is >= 1 and <= 3)
                    this.m_tutorialSteps[number - 1] ??= step;
            }
        }

        private static int ParseCategory(string category)
        {
            switch (category)
            {
                case "START": return 0;
                case "WAR": return 1;
                case "SHIP": return 2;
                case "INFO": return 3;
                case "WAR_LEAGUE": return 4;
                case "REENGAGEMENT": return 5;
                case "CAPITAL": return 6;
                case "CLASHOWEEN": return 7;
                case "MEDAL_EVENT": return 8;
                case "MERGE_BUILDINGS": return 9;
                case "CHALLENGE_CAMPAIGN": return 10;
                case "VILLAGER_APPRENTICES": return 11;
                case "COLLECTION_EVENT": return 12;
                case "CRAFTING_EVENT": return 13;
                default:
                    Debugger.Warning(string.Format("Unknown tutorial category '{0}'", category));
                    return 3;
            }
        }

        public static bool IsAnyCompleted(LogicClientAvatar avatar, int missionType)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.MISSION);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicMissionData data = (LogicMissionData) table.GetItemAt(i);

                if (data.m_missionType == missionType && avatar.IsMissionCompleted(data))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsOpenForAvatar(LogicClientAvatar avatar)
        {
            if (this.IsDeprecated() || avatar.GetExpLevel() >= 10 && this.m_missionCategory == 0 || avatar.IsMissionCompleted(this))
            {
                return false;
            }

            for (int i = 0; i < this.m_missionDependencies.Size(); i++)
            {
                if (!avatar.IsMissionCompleted(this.m_missionDependencies[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsAllowedInBattle()
        {
            return this.m_missionCategory == 0 || this.m_missionCategory == 2 || this.m_missionCategory == 5 || this.m_missionCategory == 10;
        }

        public bool DependsOn(LogicMissionData data)
        {
            return this.m_missionDependencies.IndexOf(data) != -1;
        }

        public LogicData GetLinkedMissionData()
        {
            return this.m_linkedMissionData;
        }

        public int GetLinkedReengagementStep()
        {
            return this.m_linkedReengagementStep;
        }

        public int GetMissionType()
        {
            return this.m_missionType;
        }

        public int GetCustomData()
        {
            return this.m_customData;
        }

        public LogicCharacterData GetCharacterData()
        {
            return this.m_characterData;
        }

        public LogicCharacterData GetRewardCharacterData()
        {
            return this.m_rewardCharacterData;
        }

        public LogicVillageObjectData GetFixVillageObjectData()
        {
            return this.m_fixVillageObjectData;
        }

        public LogicBuildingData GetBuildBuildingData()
        {
            return this.m_buildBuildingData;
        }

        public LogicResourceData GetRewardResourceData()
        {
            return this.m_rewardResourceData;
        }

        public LogicNpcData GetAttackNpcData()
        {
            return this.m_attackNpcData;
        }

        public LogicNpcData GetDefendNpcData()
        {
            return this.m_defendNpcData;
        }

        public int GetRewardResourceCount()
        {
            return this.m_rewardResourceCount;
        }

        public int GetRewardCharacterCount()
        {
            return this.m_rewardCharacterCount;
        }

        public int GetRewardXp()
        {
            return this.m_rewardXp;
        }

        public int GetBuildBuildingLevel()
        {
            return this.m_buildBuildingLevel;
        }

        public int GetBuildBuildingCount()
        {
            return this.m_buildBuildingCount;
        }

        public int GetTrainTroopCount()
        {
            return this.m_trainTroopCount;
        }

        public int GetMissionCategory()
        {
            return this.m_missionCategory;
        }

        // Missions of a returning player and of the ship come right after the start.
        public int GetSortValue()
        {
            int value = this.m_missionCategory switch
            {
                5 => 0x10000,
                2 => 0x20000,
                _ => 0xA0000 * this.m_missionCategory
            };

            return this.GetInstanceID() + value;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        public string GetAlternateText(int index) => GetClampedValue("AlternateText", index);
        public string GetAlternateTextCondition(int index) => GetClampedValue("AlternateTextCondition", index);
        public bool GetSingleStepProgression() => GetBooleanValue("SingleStepProgression", 0);
        public string GetDependency() => GetValue("Dependency", 0);
        public bool GetHudVisible(int index) => GetClampedBooleanValue("HudVisible", index);
        public bool GetDisableInput(int index) => GetClampedBooleanValue("DisableInput", index);
        public bool GetDisableGameInput(int index) => GetClampedBooleanValue("DisableGameInput", index);
        public bool GetDisableCameraInput(int index) => GetClampedBooleanValue("DisableCameraInput", index);
        public bool GetDisableObjectSelection(int index) => GetClampedBooleanValue("DisableObjectSelection", index);
        public bool GetFailsafeComplete() => GetBooleanValue("FailsafeComplete", 0);
        public bool GetResetPerEvent() => GetBooleanValue("ResetPerEvent", 0);
    }
}
