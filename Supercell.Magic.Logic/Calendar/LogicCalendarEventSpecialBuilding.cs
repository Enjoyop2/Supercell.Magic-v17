namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventSpecialBuilding: some buildings of a type look different and let troops out when they are destroyed.</summary>
    public class LogicCalendarEventSpecialBuilding : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 47;

        private LogicData m_building;

        private readonly LogicArrayList<LogicSpecialBuildingConf> m_configs = new LogicArrayList<LogicSpecialBuildingConf>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONArray jsonArray = jsonObject.GetJSONArray("configs");

            this.m_configs.Clear();

            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                LogicJSONObject configObject = jsonArray.GetJSONObject(i);

                if (configObject != null)
                {
                    LogicSpecialBuildingConf conf = new LogicSpecialBuildingConf();
                    conf.Load(configObject);
                    this.m_configs.Add(conf);
                }
            }

            this.m_building = LogicJSONHelper.GetLogicData(jsonObject, "building");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_configs.Size() > 0)
            {
                LogicJSONArray jsonArray = new LogicJSONArray(this.m_configs.Size());

                for (int i = 0; i < this.m_configs.Size(); i++)
                {
                    jsonArray.Add(this.m_configs[i].Save());
                }

                jsonObject.Put("configs", jsonArray);
            }

            LogicJSONHelper.SetLogicData(jsonObject, "building", this.m_building);

            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventSpecialBuilding.EVENT_TYPE;
        }

        public override LogicSpawnUnitFromBuildingConf GetSpawnUnitFromBuildingConf(LogicBuilding building)
        {
            return this.GetSpecialBuildingConf(building)?.GetBuildingSpawnTroops();
        }

        public LogicSpecialBuildingConf GetSpecialBuildingConf(LogicBuilding building)
        {
            // v17.360.13 LogicCalendarEventSpecialBuilding::getSpecialBuildingConf (0x1007D5FAC)
            LogicGameObjectManager gameObjectManager = building.GetGameObjectManager();

            return this.GetSpecialBuildingConf(building.GetBuildingData(), gameObjectManager.GetGameObjectIndex(building), building.GetUpgradeLevel(),
                                               gameObjectManager.GetGameObjectCountByData(building.GetBuildingData()));
        }

        public LogicSpecialBuildingConf GetSpecialBuildingConf(LogicBuildingData building, int index, int buildingLevel, int buildingCount)
        {
            // v17.360.13 LogicCalendarEventSpecialBuilding::getSpecialBuildingConf (0x1007D605C)
            if (this.m_building != building)
            {
                return null;
            }

            for (int i = 0; i < this.m_configs.Size(); i++)
            {
                LogicSpecialBuildingConf conf = this.m_configs[i];

                if ((conf.GetIndex() < 0 || conf.GetIndex() == index) && (conf.GetBuildingLevel() < 0 || conf.GetBuildingLevel() == buildingLevel) &&
                    conf.GetRequiredBuildingCount() <= buildingCount)
                {
                    return conf;
                }
            }

            return null;
        }
    }
}
