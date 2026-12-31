namespace Supercell.Magic.Logic.Data
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicTaskData : LogicData
    {
        private static readonly string[] m_typeNames =
        {
            "DestroyBuilding", "WinHomeBattles", "WinBuilderBattles", "WinHomeBattles3Stars",
            "GetStarBonus", "GetHomeBattleStars", "GetBuilderBattleStars", "GetHomeBattleDestruction",
            "GetBuilderBattleDestruction", "LootResources", "DonateTroopCapacity", "ClearObstacles",
            "DonateSpellCapacity", "WinStarsUsingTroop", "GetBuilderStarBonus", "GetHomeBattleStarsNoSpells",
            "GetHomeBattleStarsNoHeroes", "GetHomeBattleStarsVersusHigherTownHall", "WinWarStars", "GetHeroKills",
            "GetHeroLevelKills", "GetHomeBattleStarsVersusLeague", "GetHomeBattleStarsVersusTownHall", "DestroyHomeBuildings",
            "DestroyHomeWalls", "DestroyBuilderBuildings", "DestroyBuilderWalls", "GetHomeStarsUnderTimeLimit",
            "GetBuilderStarsUnderTimeLimit", "DeployTroopHousingSpace", "DeploySpellHousingSpace", "DeploySiegeHousingSpace",
            "DonateSiegeCapacity", "CollectResources", "StartUpgradeHome", "StartUpgradeBuilder",
            "StartUpgradeAny", "WallUpgradeHome", "WallUpgradeBuilder", "WallUpgradeAny",
            "CompleteEventGoal", "GetClanGamesPoints", "GetNpcChallengeStars", "WinStarsUsingSpell",
            "UpgradeBuilding", "UpgradeUnit", "UpgradeHero", "GearUp",
            "WinBattlesUsingTroop", "WinBattlesUsingSpell", "WinWarAttacks", "DeploySuperTroopHousingSpace",
            "GetFriendlyHomeBattleStars", "GetFriendlyBuilderBattleStars", "RequestDonations", "StartLabUpgradeHome",
            "StartLabUpgradeBuilder", "StartLabUpgradeAny", "HaveClan", "SecureAccount",
            "ClaimTotalAchievements", "GetTotalSinglePlayerStars", "GetTotalPracticeStars", "RepairBuilding",
            "DoRaidAttacks", "TotalBuilderHeroLevels", "HighestBuilderDefenceLevel", "HighestBuilderTroopLevel",
            "WinBattlesUsingEquipment",
            "DestroyTownhall", "StartHeroOrPetUpgrade", "WinBattlesUsingHero",
            "GetHeroProgressionStarsWithHero", "GetHeroProgressionStarsWithEquipment", "DeployAnythingInBattle"
        };

        private static readonly LogicDataType[] m_allowedDataParamTypes =
        {
            LogicDataType.BUILDING, LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.LEAGUE,
            LogicDataType.HERO, LogicDataType.NPC, LogicDataType.RESOURCE, LogicDataType.CHARACTER_ITEM
        };

        private static readonly Dictionary<string, int> m_groupIds = new Dictionary<string, int>();
        private static readonly Dictionary<int, LogicArrayList<LogicTaskData>> m_groupTasks = new Dictionary<int, LogicArrayList<LogicTaskData>>();
        private static int m_nextGroupId = 1;

        protected LogicTaskObjectiveType m_type;
        protected int m_progressType;
        protected int m_quantity;
        protected int m_quantity2;
        protected int m_data1;
        protected int m_data2;

        private string m_set;
        private string m_group;
        private int m_score;
        private int m_durationSeconds;
        private int m_selectionWeight;
        private int m_reviveCost;
        private int m_groupId;
        private int m_minTownHallLevel;
        private int m_maxTownHallLevel;
        private int m_minBuilderHallLevel;
        private int m_maxBuilderHallLevel;
        private bool m_disabled;

        public LogicTaskData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicTaskData.
        }

        public override void CreateReferences()
        {
            if (LogicDataTables.GetTable(this.GetDataType())?.GetItemAt(0) == this)
            {
                LogicTaskData.m_groupIds.Clear();
                LogicTaskData.m_groupTasks.Clear();
                LogicTaskData.m_nextGroupId = 1;
            }

            base.CreateReferences();

            string type = this.GetValue("TaskType", 0);
            int typeIndex = Array.IndexOf(LogicTaskData.m_typeNames, type);

            if (typeIndex == -1)
            {
                Debugger.Warning("Invalid LogicTaskData Type:" + type);
                typeIndex = 0;
            }

            this.m_type = (LogicTaskObjectiveType) typeIndex;

            string progressType = this.GetValue("ProgressType", 0);

            switch (progressType)
            {
                case "Accumulative":
                    this.m_progressType = 0;
                    break;
                case "Consecutive":
                    this.m_progressType = 1;
                    break;
                case "Best":
                    this.m_progressType = 2;
                    break;
                default:
                    Debugger.Warning("Invalid LogicTaskData ProgressType:" + progressType);
                    this.m_progressType = 0;
                    break;
            }

            this.m_set = this.GetValue("Set", 0);
            this.m_score = this.GetIntegerValue("Score", 0);
            this.m_quantity = this.GetIntegerValue("Quantity", 0);
            this.m_quantity2 = this.GetIntegerValue("Quantity2", 0);
            this.m_durationSeconds = 60 * this.GetIntegerValue("DurationMinutes", 0);
            this.m_selectionWeight = this.GetIntegerValue("SelectionWeight", 0);
            this.m_reviveCost = this.GetIntegerValue("ReviveCost", 0);
            this.m_disabled = this.GetBooleanValue("Disabled", 0);
            this.m_data1 = this.GetDataParamId("Data1");
            this.m_data2 = this.GetDataParamId("Data2");
            this.m_group = this.GetValue("Group", 0);

            if (this.m_group.Length != 0)
            {
                if (!LogicTaskData.m_groupIds.TryGetValue(this.m_group, out this.m_groupId))
                {
                    this.m_groupId = LogicTaskData.m_nextGroupId++;
                    LogicTaskData.m_groupIds.Add(this.m_group, this.m_groupId);
                    LogicTaskData.m_groupTasks.Add(this.m_groupId, new LogicArrayList<LogicTaskData>());
                }

                LogicTaskData.m_groupTasks[this.m_groupId].Add(this);
            }

            this.m_minTownHallLevel = this.GetIntegerValue("MinTHLevel", 0) - 1;
            this.m_maxTownHallLevel = this.GetIntegerValue("MaxTHLevel", 0) - 1;
            this.m_minBuilderHallLevel = this.GetIntegerValue("MinBHLevel", 0) - 1;
            this.m_maxBuilderHallLevel = this.GetIntegerValue("MaxBHLevel", 0) - 1;
        }

        private int GetDataParamId(string column)
        {
            string name = this.GetValue(column, 0);

            if (name.Length == 0)
            {
                return 0;
            }

            for (int i = 0; i < LogicTaskData.m_allowedDataParamTypes.Length; i++)
            {
                LogicData data = LogicDataTables.GetTable(LogicTaskData.m_allowedDataParamTypes[i]).GetDataByName(name, null);

                if (data != null)
                {
                    return data.GetGlobalID();
                }
            }

            Debugger.Warning("LogicTaskData invalid data name :" + name);
            return 0;
        }

        public static LogicDataType[] GetAllAllowedDataParamTypes()
        {
            return LogicTaskData.m_allowedDataParamTypes;
        }

        public LogicTaskObjectiveType GetObjectiveType()
        {
            return this.m_type;
        }

        public int GetProgressType()
        {
            return this.m_progressType;
        }

        public string GetSet()
        {
            return this.m_set;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public int GetDurationSeconds()
        {
            return this.m_durationSeconds;
        }

        public int GetQuantity()
        {
            return this.m_quantity;
        }

        public int GetQuantity2()
        {
            return this.m_quantity2;
        }

        public int GetSelectionWeight()
        {
            return this.m_selectionWeight;
        }

        public int GetData1()
        {
            return this.m_data1;
        }

        public int GetData2()
        {
            return this.m_data2;
        }

        public int GetVillageType()
        {
            switch (this.m_type)
            {
                case LogicTaskObjectiveType.DESTROY_BUILDING:
                case LogicTaskObjectiveType.WIN_STARS_USING_TROOP:
                case LogicTaskObjectiveType.COLLECT_RESOURCES:
                case LogicTaskObjectiveType.UPGRADE_BUILDING:
                case LogicTaskObjectiveType.UPGRADE_UNIT:
                case LogicTaskObjectiveType.UPGRADE_HERO:
                case LogicTaskObjectiveType.WIN_BATTLES_USING_TROOP:
                case LogicTaskObjectiveType.REPAIR_BUILDING:
                case LogicTaskObjectiveType.WIN_BATTLES_USING_HERO:
                    return LogicDataTables.GetDataById(this.m_data1) switch
                    {
                        LogicBuildingData building => building.GetVillageType(),
                        LogicCharacterData character => character.GetVillageType(),
                        LogicSpellData spell => spell.GetVillageType(),
                        _ => -1
                    };
                case LogicTaskObjectiveType.WIN_HOME_BATTLES:
                case LogicTaskObjectiveType.WIN_HOME_BATTLES_3_STARS:
                case LogicTaskObjectiveType.GET_STAR_BONUS:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_DESTRUCTION:
                case LogicTaskObjectiveType.LOOT_RESOURCES:
                case LogicTaskObjectiveType.DONATE_TROOP_CAPACITY:
                case LogicTaskObjectiveType.DONATE_SPELL_CAPACITY:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_SPELLS:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_HEROES:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
                case LogicTaskObjectiveType.WIN_WAR_STARS:
                case LogicTaskObjectiveType.GET_HERO_KILLS:
                case LogicTaskObjectiveType.GET_HERO_LEVEL_KILLS:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_LEAGUE:
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_TOWN_HALL:
                case LogicTaskObjectiveType.DESTROY_HOME_BUILDINGS:
                case LogicTaskObjectiveType.DESTROY_HOME_WALLS:
                case LogicTaskObjectiveType.GET_HOME_STARS_UNDER_TIME_LIMIT:
                case LogicTaskObjectiveType.DEPLOY_TROOP_HOUSING_SPACE:
                case LogicTaskObjectiveType.DEPLOY_SPELL_HOUSING_SPACE:
                case LogicTaskObjectiveType.DEPLOY_SIEGE_HOUSING_SPACE:
                case LogicTaskObjectiveType.DONATE_SIEGE_CAPACITY:
                case LogicTaskObjectiveType.START_UPGRADE_HOME:
                case LogicTaskObjectiveType.WALL_UPGRADE_HOME:
                case LogicTaskObjectiveType.WIN_STARS_USING_SPELL:
                case LogicTaskObjectiveType.GEAR_UP:
                case LogicTaskObjectiveType.WIN_BATTLES_USING_SPELL:
                case LogicTaskObjectiveType.WIN_WAR_ATTACKS:
                case LogicTaskObjectiveType.DEPLOY_SUPER_TROOP_HOUSING_SPACE:
                case LogicTaskObjectiveType.GET_FRIENDLY_HOME_BATTLE_STARS:
                case LogicTaskObjectiveType.REQUEST_DONATIONS:
                case LogicTaskObjectiveType.START_LAB_UPGRADE_HOME:
                case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
                case LogicTaskObjectiveType.GET_TOTAL_PRACTICE_STARS:
                case LogicTaskObjectiveType.WIN_BATTLES_USING_EQUIPMENT:
                case LogicTaskObjectiveType.START_HERO_OR_PET_UPGRADE:
                case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_HERO:
                case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT:
                    return 0;
                case LogicTaskObjectiveType.WIN_BUILDER_BATTLES:
                case LogicTaskObjectiveType.GET_BUILDER_BATTLE_STARS:
                case LogicTaskObjectiveType.GET_BUILDER_BATTLE_DESTRUCTION:
                case LogicTaskObjectiveType.GET_BUILDER_STAR_BONUS:
                case LogicTaskObjectiveType.DESTROY_BUILDER_BUILDINGS:
                case LogicTaskObjectiveType.DESTROY_BUILDER_WALLS:
                case LogicTaskObjectiveType.GET_BUILDER_STARS_UNDER_TIME_LIMIT:
                case LogicTaskObjectiveType.START_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.WALL_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.GET_FRIENDLY_BUILDER_BATTLE_STARS:
                case LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
                case LogicTaskObjectiveType.HIGHEST_BUILDER_DEFENCE_LEVEL:
                case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
                    return 1;
                default:
                    return -1;
            }
        }

        public int GetReviveCost()
        {
            return this.m_reviveCost;
        }

        public bool IsDisabled()
        {
            return this.m_disabled;
        }

        public int GetGroupId()
        {
            return this.m_groupId;
        }

        public LogicArrayList<LogicTaskData> GetGroupTasks()
        {
            return LogicTaskData.m_groupTasks.TryGetValue(this.m_groupId, out LogicArrayList<LogicTaskData> tasks) ? tasks : null;
        }

        public int GetMinTownHallLevel()
        {
            return this.m_minTownHallLevel;
        }

        public int GetMaxTownHallLevel()
        {
            return this.m_maxTownHallLevel;
        }

        public int GetMinBuilderHallLevel()
        {
            return this.m_minBuilderHallLevel;
        }

        public int GetMaxBuilderHallLevel()
        {
            return this.m_maxBuilderHallLevel;
        }

        public bool IsTrackingIncremental()
        {
            switch (this.m_type)
            {
                case LogicTaskObjectiveType.UPGRADE_BUILDING:
                case LogicTaskObjectiveType.UPGRADE_UNIT:
                case LogicTaskObjectiveType.UPGRADE_HERO:
                case LogicTaskObjectiveType.GEAR_UP:
                case LogicTaskObjectiveType.HAVE_CLAN:
                case LogicTaskObjectiveType.SECURE_ACCOUNT:
                case LogicTaskObjectiveType.CLAIM_TOTAL_ACHIEVEMENTS:
                case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
                case LogicTaskObjectiveType.GET_TOTAL_PRACTICE_STARS:
                case LogicTaskObjectiveType.REPAIR_BUILDING:
                case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
                case LogicTaskObjectiveType.HIGHEST_BUILDER_DEFENCE_LEVEL:
                case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
                    return false;
                default:
                    return true;
            }
        }

        public bool IsPotentiallyIncompletable()
        {
            switch (this.m_type)
            {
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
                case LogicTaskObjectiveType.START_UPGRADE_HOME:
                case LogicTaskObjectiveType.START_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.START_UPGRADE_ANY:
                case LogicTaskObjectiveType.WALL_UPGRADE_HOME:
                case LogicTaskObjectiveType.WALL_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.WALL_UPGRADE_ANY:
                case LogicTaskObjectiveType.START_LAB_UPGRADE_HOME:
                case LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER:
                case LogicTaskObjectiveType.START_LAB_UPGRADE_ANY:
                    return true;
                default:
                    return false;
            }
        }
    }
}
