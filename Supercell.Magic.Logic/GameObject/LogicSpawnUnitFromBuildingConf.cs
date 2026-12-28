namespace Supercell.Magic.Logic.GameObject
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicSpawnUnitFromBuildingConf: troops which leave a building.</summary>
    public class LogicSpawnUnitFromBuildingConf
    {
        private static readonly string[] ForcedSides = { "FORCED_SIDE_NONE", "FORCED_SIDE_ATTACKER", "FORCED_SIDE_DEFENDER" };

        private LogicBuildingData m_building;
        private LogicCharacterData m_troop;

        private int m_troopCount;
        private int m_troopLevel;
        private int m_invulnerableTime;
        private bool m_showOnBuilding;
        private int m_forcedSide;

        public LogicSpawnUnitFromBuildingConf()
        {
            // LogicSpawnUnitFromBuildingConf.
        }

        public LogicSpawnUnitFromBuildingConf(LogicBuildingData building, LogicCharacterData troop, int troopCount, int troopLevel, int invulnerableTime, bool showOnBuilding, int forcedSide)
        {
            this.m_building = building;
            this.m_troop = troop;
            this.m_troopCount = troopCount;
            this.m_troopLevel = troopLevel;
            this.m_invulnerableTime = invulnerableTime;
            this.m_showOnBuilding = showOnBuilding;
            this.m_forcedSide = forcedSide;
        }

        public LogicJSONObject Save()
        {
            // v17.360.13 LogicSpawnUnitFromBuildingConf::save (0x100806A04)
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("troopCount", new LogicJSONNumber(this.m_troopCount));
            jsonObject.Put("troopLevel", new LogicJSONNumber(this.m_troopLevel));
            jsonObject.Put("invulnerableTime", new LogicJSONNumber(this.m_invulnerableTime));
            jsonObject.Put("showOnBuilding", new LogicJSONBoolean(this.m_showOnBuilding));
            jsonObject.Put("forcedSide", new LogicJSONString(LogicSpawnUnitFromBuildingConf.ForcedSides[this.m_forcedSide]));
            LogicJSONHelper.SetLogicData(jsonObject, "building", this.m_building);
            LogicJSONHelper.SetLogicData(jsonObject, "troop", this.m_troop);

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            // v17.360.13 LogicSpawnUnitFromBuildingConf::load (0x100806BB4)
            this.m_troopCount = LogicJSONHelper.GetInt(jsonObject, "troopCount", 0);
            this.m_troopLevel = LogicJSONHelper.GetInt(jsonObject, "troopLevel", 0);
            this.m_invulnerableTime = LogicJSONHelper.GetInt(jsonObject, "invulnerableTime", 0);
            this.m_showOnBuilding = LogicJSONHelper.GetBool(jsonObject, "showOnBuilding");
            this.m_forcedSide = LogicMath.Max(Array.IndexOf(LogicSpawnUnitFromBuildingConf.ForcedSides, LogicJSONHelper.GetString(jsonObject, "forcedSide", string.Empty, false)), 0);
            this.m_building = LogicJSONHelper.GetLogicData(jsonObject, "building") as LogicBuildingData;
            this.m_troop = LogicJSONHelper.GetLogicData(jsonObject, "troop") as LogicCharacterData;
        }

        public LogicBuildingData GetBuilding()
        {
            return this.m_building;
        }

        public LogicCharacterData GetTroop()
        {
            return this.m_troop;
        }

        public int GetTroopCount()
        {
            return this.m_troopCount;
        }

        public int GetTroopLevel()
        {
            return this.m_troopLevel;
        }

        public int GetInvulnerableTime()
        {
            return this.m_invulnerableTime;
        }

        public bool IsShownOnBuilding()
        {
            return this.m_showOnBuilding;
        }

        public int GetForcedSide()
        {
            return this.m_forcedSide;
        }
    }
}
