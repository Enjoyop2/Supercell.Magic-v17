namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicSpecialBuildingConf: which building of a type is special, and how it looks. -1 stands for every index, level or count.</summary>
    public class LogicSpecialBuildingConf
    {
        private int m_index;
        private int m_buildingLevel;
        private int m_requiredBuildingCount;

        private string m_infoTid;
        private string m_exportName;
        private string m_swf;
        private string m_exportNameDamaged;
        private string m_exportNameDamagedSWF;
        private string m_exportNameBase;
        private string m_swfBase;
        private string m_pickupEffect;
        private string m_destroyEffect;

        private bool m_forceBottomLayer;

        private LogicSpawnUnitFromBuildingConf m_buildingSpawnTroops;

        public LogicSpawnUnitFromBuildingConf GetBuildingSpawnTroops()
        {
            return this.m_buildingSpawnTroops;
        }

        public int GetIndex()
        {
            return this.m_index;
        }

        public int GetBuildingLevel()
        {
            return this.m_buildingLevel;
        }

        public int GetRequiredBuildingCount()
        {
            return this.m_requiredBuildingCount;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("index", new LogicJSONNumber(this.m_index));
            jsonObject.Put("buildingLevel", new LogicJSONNumber(this.m_buildingLevel));
            jsonObject.Put("requiredBuildingCount", new LogicJSONNumber(this.m_requiredBuildingCount));
            jsonObject.Put("infoTid", new LogicJSONString(this.m_infoTid));
            jsonObject.Put("exportName", new LogicJSONString(this.m_exportName));
            jsonObject.Put("swf", new LogicJSONString(this.m_swf));
            jsonObject.Put("exportNameDamaged", new LogicJSONString(this.m_exportNameDamaged));
            jsonObject.Put("exportNameDamagedSWF", new LogicJSONString(this.m_exportNameDamagedSWF));
            jsonObject.Put("exportNameBase", new LogicJSONString(this.m_exportNameBase));
            jsonObject.Put("swfBase", new LogicJSONString(this.m_swfBase));
            jsonObject.Put("forceBottomLayer", new LogicJSONBoolean(this.m_forceBottomLayer));
            jsonObject.Put("pickupEffect", new LogicJSONString(this.m_pickupEffect));
            jsonObject.Put("destroyEffect", new LogicJSONString(this.m_destroyEffect));

            if (this.m_buildingSpawnTroops != null)
            {
                jsonObject.Put("buildingSpawnTroops", this.m_buildingSpawnTroops.Save());
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_index = LogicJSONHelper.GetInt(jsonObject, "index", -1);
            this.m_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", -1);
            this.m_requiredBuildingCount = LogicJSONHelper.GetInt(jsonObject, "requiredBuildingCount", -1);
            this.m_infoTid = LogicJSONHelper.GetString(jsonObject, "infoTid", string.Empty, false);
            this.m_exportName = LogicJSONHelper.GetString(jsonObject, "exportName", string.Empty, false);
            this.m_swf = LogicJSONHelper.GetString(jsonObject, "swf", string.Empty, false);
            this.m_exportNameDamaged = LogicJSONHelper.GetString(jsonObject, "exportNameDamaged", string.Empty, false);
            this.m_exportNameDamagedSWF = LogicJSONHelper.GetString(jsonObject, "exportNameDamagedSWF", string.Empty, false);
            this.m_exportNameBase = LogicJSONHelper.GetString(jsonObject, "exportNameBase", string.Empty, false);
            this.m_swfBase = LogicJSONHelper.GetString(jsonObject, "swfBase", string.Empty, false);
            this.m_forceBottomLayer = LogicJSONHelper.GetBool(jsonObject, "forceBottomLayer");
            this.m_pickupEffect = LogicJSONHelper.GetString(jsonObject, "pickupEffect", string.Empty, false);
            this.m_destroyEffect = LogicJSONHelper.GetString(jsonObject, "destroyEffect", string.Empty, false);

            LogicJSONObject buildingSpawnTroopsObject = jsonObject.GetJSONObject("buildingSpawnTroops");

            this.m_buildingSpawnTroops = null;

            if (buildingSpawnTroopsObject != null)
            {
                this.m_buildingSpawnTroops = new LogicSpawnUnitFromBuildingConf();
                this.m_buildingSpawnTroops.Load(buildingSpawnTroopsObject);
            }
        }
    }
}
