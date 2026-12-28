namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicMiniLevelUpgradeEntry: what the player paid for a running mini level upgrade.</summary>
    public class LogicMiniLevelUpgradeEntry
    {
        private int m_gameObjectId;
        private int m_cost;
        private LogicResourceData m_resourceData;

        public LogicMiniLevelUpgradeEntry()
        {
            // LogicMiniLevelUpgradeEntry.
        }

        public LogicMiniLevelUpgradeEntry(int gameObjectId, LogicResourceData resourceData, int cost)
        {
            this.m_gameObjectId = gameObjectId;
            this.m_resourceData = resourceData;
            this.m_cost = cost;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }

        public int GetCost()
        {
            return this.m_cost;
        }

        public LogicResourceData GetResourceData()
        {
            return this.m_resourceData;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("g", new LogicJSONNumber(this.m_gameObjectId));
            jsonObject.Put("c", new LogicJSONNumber(this.m_cost));

            if (this.m_resourceData != null)
            {
                jsonObject.Put("r", new LogicJSONNumber(this.m_resourceData.GetGlobalID()));
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_gameObjectId = LogicJSONHelper.GetInt(jsonObject, "g", 0);
            this.m_cost = LogicJSONHelper.GetInt(jsonObject, "c", 0);
            this.m_resourceData = (LogicResourceData) LogicJSONHelper.GetDataFromObject(jsonObject, "r", LogicDataType.RESOURCE, null);
        }
    }
}
