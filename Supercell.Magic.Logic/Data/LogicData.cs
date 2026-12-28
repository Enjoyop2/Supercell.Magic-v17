namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicData
    {
        protected readonly int m_globalId;
        
        protected short m_tidIndex;
        protected short m_infoTidIndex;
        protected short m_iconExportNameIndex;
        protected short m_iconSWFIndex;

        private bool m_deprecated;
        private readonly LogicArrayList<int> m_statBars = new LogicArrayList<int>();

        protected CSVRow m_row;
        protected readonly LogicDataTable m_table;

        public LogicData(CSVRow row, LogicDataTable table)
        {
            this.m_row = row;
            this.m_table = table;
            this.m_globalId = table != null ? GlobalID.CreateGlobalID((int) table.GetTableIndex() + 1, table.GetItemCount()) : 0;
            
            this.m_tidIndex = -1;
            this.m_infoTidIndex = -1;
            this.m_iconSWFIndex = -1;
            this.m_iconExportNameIndex = -1;
        }
        
        public virtual void CreateReferences()
        {
            this.m_iconSWFIndex = (short) this.m_row.GetColumnIndexByName("IconSWF");
            this.m_iconExportNameIndex = (short) this.m_row.GetColumnIndexByName("IconExportName");
            this.m_tidIndex = (short) this.m_row.GetColumnIndexByName("TID");
            this.m_infoTidIndex = (short) this.m_row.GetColumnIndexByName("InfoTID");
            this.m_deprecated = this.GetBooleanValue("Deprecated", 0);
        }

        // LogicData::parseStatBars (0x100a143c4, 0x100a1444c).
        public void ParseStatBars()
        {
            int column = this.m_row.GetColumnIndexByName("StatBars");
            this.m_statBars.Clear();

            if (column >= 0)
            {
                this.ParseStatBars(this.m_row.GetValueAt(column, 0), this.m_statBars);
            }
        }

        public void ParseStatBars(string statBars, LogicArrayList<int> result)
        {
            result.Clear();

            if (statBars.Length > 0)
            {
                foreach (string name in statBars.Split(';', System.StringSplitOptions.RemoveEmptyEntries))
                {
                    int stat = LogicGameObjectStats.StringToStatType(name, false);

                    if (stat >= 0)
                    {
                        result.Add(stat);
                    }
                }
            }
        }

        public virtual void CreateReferences2()
        {
        }

        public void SetCSVRow(CSVRow row)
        {
            this.m_row = row;
        }

        public int GetArraySize(string column)
        {
            return this.m_row.GetArraySize(column);
        }

        public LogicDataType GetDataType()
        {
            return this.m_table != null ? this.m_table.GetTableIndex() : (LogicDataType) (-1);
        }

        public virtual bool IsCapitalObject()
        {
            switch (this.GetDataType())
            {
                case LogicDataType.CAPITAL_RUIN:
                case LogicDataType.CAPITAL_BUILDING:
                case LogicDataType.CAPITAL_DECO:
                case LogicDataType.CAPITAL_OBSTACLE:
                case LogicDataType.CAPITAL_TRAP:
                case LogicDataType.CAPITAL_VILLAGE_OBJECT:
                case LogicDataType.CAPITAL_CHARACTER:
                case LogicDataType.CAPITAL_SPELL:
                case LogicDataType.CAPITAL_PROJECTILE:
                case LogicDataType.CAPITAL_SQUAD:
                case LogicDataType.CAPITAL_MISSION:
                    return true;
                default:
                    return false;
            }
        }

        public int GetGlobalID()
        {
            return this.m_globalId;
        }

        public int GetInstanceID()
        {
            return GlobalID.GetInstanceID(this.m_globalId);
        }

        public int GetColumnIndex(string name)
        {
            int columnIndex = this.m_row.GetColumnIndexByName(name);

            if (columnIndex == -1)
            {
                Debugger.Warning(string.Format("Unable to find column {0} from {1} ({2})", name, this.m_row.GetName(), this.m_table.GetTableName()));
            }

            return this.m_row.GetColumnIndexByName(name);
        }

        public string GetDebuggerName()
        {
            return this.m_row.GetName() + " (" + this.m_table.GetTableName() + ")";
        }

        public bool GetBooleanValue(string columnName, int index)
        {
            return this.m_row.GetBooleanValue(columnName, index);
        }

        public bool GetClampedBooleanValue(string columnName, int index)
        {
            return this.m_row.GetClampedBooleanValue(columnName, index);
        }

        public int GetIntegerValue(string columnName, int index)
        {
            return this.m_row.GetIntegerValue(columnName, index);
        }

        public int GetClampedIntegerValue(string columnName, int index)
        {
            return this.m_row.GetClampedIntegerValue(columnName, index);
        }

        public string GetValue(string columnName, int index)
        {
            return this.m_row.GetValue(columnName, index);
        }

        public string GetClampedValue(string columnName, int index)
        {
            return this.m_row.GetClampedValue(columnName, index);
        }

        public string GetName()
        {
            return this.m_row.GetName();
        }

        public virtual string GetTID()
        {
            if (this.m_tidIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_tidIndex, 0);
        }

        public string GetInfoTID()
        {
            if (this.m_infoTidIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_infoTidIndex, 0);
        }

        public string GetIconExportName()
        {
            if (this.m_iconExportNameIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_iconExportNameIndex, 0);
        }
        
        /// <summary>v17.360.13 LogicData::createReferences (0x100A142D0) reads it for the rows of every table.</summary>
        public bool IsDeprecated()
        {
            return this.m_deprecated;
        }

        public virtual bool IsEnableByCalendar()
        {
            return false;
        }

    }

    public enum LogicDataType
    {
        BUILDING = 0,
        LOCALE = 1,
        RESOURCE = 2,
        CHARACTER = 3,
        ANIMATION = 4,
        PROJECTILE = 5,
        BUILDING_CLASS = 6,
        OBSTACLE = 7,
        EFFECT = 8,
        PARTICLE_EMITTER = 9,
        EXPERIENCE_LEVEL = 10,
        TRAP = 11,
        ALLIANCE_BADGE = 12,
        GLOBAL = 13,
        TOWNHALL_LEVEL = 14,
        ALLIANCE_PORTAL = 15,
        NPC = 16,
        DECO = 17,
        RESOURCE_PACK = 18,
        SHIELD = 19,
        MISSION = 20,
        BILLING_PACKAGE = 21,
        ACHIEVEMENT = 22,
        CREDIT = 23,
        STARTER_PASS_TASK = 24,
        SPELL = 25,
        HINT = 26,
        HERO = 27,
        LEAGUE = 28,
        STARTER_PASS = 29,
        WAR = 30,
        REGION = 31,
        CLIENT_GLOBAL = 32,
        ALLIANCE_BADGE_LAYER = 33,
        ALLIANCE_LEVEL = 34,
        HELPSHIFT = 35,
        VARIABLE = 36,
        GEM_BUNDLE = 37,
        VILLAGE_OBJECT = 38,
        CALENDAR_EVENT_FUNCTION = 39,
        BOOMBOX = 40,
        EVENT_ENTRY = 41,
        DEEPLINK = 42,
        LEAGUE_VILLAGE2 = 43,
        TASK = 44,
        BOOSTER = 45,
        BB_UNIT_SLOT = 46,
        WAR_LEAGUE = 47,
        WEAPON = 48,
        OFFER_SETTINGS = 49,
        CHAT_RULES = 50,
        SKIN = 51,
        PASS_TASK = 52,
        DEPLOY_STEP = 53,
        UPGRADE_TASK = 54,
        CLAN_TAG = 55,
        PLAYER_TAG = 56,
        PARTICLE_3D_EFFECT = 57,
        SUPER_LICENCE = 58,
        VILLAGE_BACKGROUND = 59,
        SKIN_PROJECTILE_VIS = 60,
        CAPITAL_RUIN = 61,
        CAPITAL_BUILDING = 62,
        CAPITAL_DECO = 63,
        CAPITAL_OBSTACLE = 64,
        FORGE = 65,
        CAPITAL_TRAP = 66,
        CAPITAL_VILLAGE_OBJECT = 67,
        DATA_3D = 68,
        CAPITAL_DISTRICT = 69,
        CAPITAL_REPUTATION = 70,
        ASSET = 71,
        PET = 72,
        DATA_3D_ENVIRONMENT = 73,
        CHAT_LOCALE = 74,
        CAPITAL_CHARACTER = 75,
        CAPITAL_SPELL = 76,
        CAPITAL_PROJECTILE = 77,
        CAPITAL_SQUAD = 78,
        CAPITAL_MISSION = 79,
        PREVIEW_SCENARIO = 80,
        BUILDING_PART = 81,
        BUILDING_PART_LAYOUT = 82,
        CHIEFS_JOURNEY_FEATURE = 83,
        CAPITAL_LEAGUE = 84,
        SPECIAL_ABILITY = 85,
        BB_TROPHIES = 86,
        BB_STAGE = 87,
        REENGAGEMENT_PASS_TASK = 88,
        CHARACTER_ITEM = 89,
        RESERVED_90 = 90,
        BATTLE_MODIFIER = 91,
        VILLAGER_APPRENTICE = 92,
        HERO_FLAG = 93,
        MINI_LEVEL = 94,
        RANDOM_REWARD_BOX = 95,
        RANDOM_REWARD = 96,
        CONSUMABLE = 97,
        RANDOM_REWARD_POOL = 98,
        PRICE_POINT = 99,
        SEASONAL_DEFENSE = 100,
        SEASONAL_DEFENSE_MODULE = 101,
        SEASONAL_DEFENSE_ARCHETYPE = 102,
        COOKBOOK_ARMY = 103
    }
}
