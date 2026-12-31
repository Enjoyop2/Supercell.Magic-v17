namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicSpecialAbilityConfig
    {
        private readonly LogicSelectionConfig m_selectionConfig = new LogicSelectionConfig();
        private readonly LogicArrayList<int> m_gameStates = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_villageTypes = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_matchTypes = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_buildingClassAbilities = new LogicArrayList<LogicData>();

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_selectionConfig.Load(jsonObject);

            LogicJSONObject classOptionObject = jsonObject.GetJSONObject("selectionOptions")?.GetJSONObject("buildingClassOption");

            if (classOptionObject != null)
            {
                this.m_selectionConfig.LoadBuildingClasses(classOptionObject);
                LogicBuildingDataOption.LoadDataList(classOptionObject, "specialAbilities", this.m_buildingClassAbilities);
            }

            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("gameStates"), this.m_gameStates);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("villageTypes"), this.m_villageTypes);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("matchTypes"), this.m_matchTypes);
        }

        public bool IsActive(int gameState, int villageType, int matchType)
        {
            return this.m_villageTypes.IndexOf(villageType) != -1 && this.m_gameStates.IndexOf(gameState) != -1 && this.m_matchTypes.IndexOf(matchType) != -1;
        }

        public LogicSelectionConfig GetSelectionConfig()
        {
            return this.m_selectionConfig;
        }

        public LogicArrayList<LogicData> GetBuildingClassAbilities()
        {
            return this.m_buildingClassAbilities;
        }
    }
}
