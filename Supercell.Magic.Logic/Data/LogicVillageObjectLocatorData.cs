namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicVillageObjectLocatorData: where a scenery shows a village object.</summary>
    public class LogicVillageObjectLocatorData
    {
        private LogicVillageObjectData m_villageObjectData;
        private string m_locator;

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_locator = LogicJSONHelper.GetString(jsonObject, "locator", string.Empty, false);
            this.m_villageObjectData =
                LogicJSONHelper.GetDataFromObject(jsonObject, "villageObject", LogicDataType.VILLAGE_OBJECT, null) as LogicVillageObjectData;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            jsonObject.Put("locator", new LogicJSONString(this.m_locator));
            LogicJSONHelper.SetLogicData(jsonObject, "villageObject", this.m_villageObjectData);
            return jsonObject;
        }

        public LogicVillageObjectData GetVillageObjectData()
        {
            return this.m_villageObjectData;
        }

        public string GetLocator()
        {
            return this.m_locator;
        }
    }
}
