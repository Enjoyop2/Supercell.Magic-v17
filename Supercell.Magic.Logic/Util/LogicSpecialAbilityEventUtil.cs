namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicSpecialAbilityEventUtil
    {
        private const int EVENT_TYPE = 57;

        public static void InitSpecialAbilities(LogicLevel level, int timestamp)
        {
            if (level.GetCapitalDistrict() != null)
            {
                return;
            }

            LogicArrayList<LogicCalendarEvent> calendarEvents = new LogicArrayList<LogicCalendarEvent>();
            level.GetCalendar().GetActiveCalendarEventsOfType(LogicSpecialAbilityEventUtil.EVENT_TYPE, calendarEvents);

            for (int i = 0; i < calendarEvents.Size(); i++)
            {
                LogicJSONObject configObject = ((LogicCalendarEventConfiguration) calendarEvents[i]).GetConfig("specialAbilityConfig");

                if (configObject == null)
                {
                    continue;
                }

                LogicSpecialAbilityConfig config = new LogicSpecialAbilityConfig();
                config.Load(configObject);

                if (config.IsActive(level.GetState(), level.GetVillageType(), level.GetMatchType()))
                {
                    LogicArrayList<LogicBuilding> buildings = level.GetSelectionManager().GetSelection(config.GetSelectionConfig(), timestamp);

                    for (int j = 0; j < buildings.Size(); j++)
                    {
                        LogicSpecialAbilityEventUtil.AddSpecialAbilities(buildings[j], config, level.GetTownHallLevel(level.GetVillageType()));
                    }
                }
            }
        }

        private static void AddSpecialAbilities(LogicBuilding building, LogicSpecialAbilityConfig config, int townHallLevel)
        {
            LogicSpecialAbilityComponent component = building.GetSpecialAbilityComponent();

            if (component == null)
            {
                component = new LogicSpecialAbilityComponent(building);
                building.AddComponent(component);
            }

            LogicBuildingData data = building.GetBuildingData();
            LogicArrayList<LogicBuildingDataOption> options = config.GetSelectionConfig().GetBuildingDataOptions();

            if (config.GetSelectionConfig().GetBuildingClasses().IndexOf(data.GetBuildingClass()) != -1)
            {
                LogicSpecialAbilityEventUtil.AddSpecialAbilities(component, config.GetBuildingClassAbilities(), townHallLevel);
            }

            for (int i = 0; i < options.Size(); i++)
            {
                if (options[i].GetBuildings().IndexOf(data) != -1)
                {
                    LogicSpecialAbilityEventUtil.AddSpecialAbilities(component, options[i].GetSpecialAbilities(), townHallLevel);
                }
            }
        }

        private static void AddSpecialAbilities(LogicSpecialAbilityComponent component, LogicArrayList<LogicData> abilities, int townHallLevel)
        {
            for (int i = 0; i < abilities.Size(); i++)
            {
                LogicSpecialAbilityData data = (LogicSpecialAbilityData) abilities[i];
                int level = LogicMath.Min(townHallLevel, data.GetLevelCount() - 1);
                LogicSpecialAbility specialAbility = new LogicSpecialAbility(data, data.GetCombatData(level), component, level);

                component.AddSpecialAbility(specialAbility);
                specialAbility.SetActivatedFromGameSystem(true);
            }
        }
    }
}
