namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicBuildingDataOption
    {
        private int m_priority;

        private readonly LogicArrayList<LogicData> m_buildings = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_specialAbilities = new LogicArrayList<LogicData>();

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_priority = LogicJSONHelper.GetInt(jsonObject, "priority", 0);

            LogicBuildingDataOption.LoadDataList(jsonObject, "buildings", this.m_buildings);
            LogicBuildingDataOption.LoadDataList(jsonObject, "specialAbilities", this.m_specialAbilities);
        }

        public static void LoadDataList(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> list)
        {
            LogicJSONArray array = jsonObject.GetJSONArray(key);

            for (int i = 0; array != null && i < array.Size(); i++)
            {
                list.Add(LogicJSONHelper.GetDataFromArray(array, i));
            }
        }

        public int GetPriority()
        {
            return this.m_priority;
        }

        public LogicArrayList<LogicData> GetBuildings()
        {
            return this.m_buildings;
        }

        public LogicArrayList<LogicData> GetSpecialAbilities()
        {
            return this.m_specialAbilities;
        }
    }
}
