namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicSelectionConfig
    {
        private int m_selectionID;
        private int m_numBuildings;

        private readonly LogicArrayList<LogicData> m_buildingClasses = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicBuildingDataOption> m_buildingDataOptions = new LogicArrayList<LogicBuildingDataOption>();

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_selectionID = LogicJSONHelper.GetInt(jsonObject, "selectionID", 0);
            this.m_numBuildings = LogicJSONHelper.GetInt(jsonObject, "numBuildings", 0);

            LogicJSONObject optionsObject = jsonObject.GetJSONObject("selectionOptions");

            if (optionsObject != null)
            {
                LogicJSONArray optionArray = optionsObject.GetJSONArray("buildingDataOptions");

                for (int i = 0; optionArray != null && i < optionArray.Size(); i++)
                {
                    LogicBuildingDataOption option = new LogicBuildingDataOption();
                    option.Load(optionArray.GetJSONObject(i));
                    this.m_buildingDataOptions.Add(option);
                }

                this.LoadBuildingClasses(optionsObject);
            }
        }

        public void LoadBuildingClasses(LogicJSONObject jsonObject)
        {
            LogicBuildingDataOption.LoadDataList(jsonObject, "buildingClasses", this.m_buildingClasses);
        }

        public int GetSelectionID()
        {
            return this.m_selectionID;
        }

        public int GetNumBuildings()
        {
            return this.m_numBuildings;
        }

        public LogicArrayList<LogicData> GetBuildingClasses()
        {
            return this.m_buildingClasses;
        }

        public LogicArrayList<LogicBuildingDataOption> GetBuildingDataOptions()
        {
            return this.m_buildingDataOptions;
        }
    }
}
