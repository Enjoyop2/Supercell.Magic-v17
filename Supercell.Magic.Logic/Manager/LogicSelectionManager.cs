namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    // Chooses the buildings that take part in an event. Every client chooses the same ones.
    public class LogicSelectionManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<int> m_selectionIDs = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicArrayList<LogicBuilding>> m_selections = new LogicArrayList<LogicArrayList<LogicBuilding>>();

        public LogicSelectionManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public LogicArrayList<LogicBuilding> GetSelection(LogicSelectionConfig config, int timestamp)
        {
            if (config == null)
            {
                return new LogicArrayList<LogicBuilding>();
            }

            if (config.GetSelectionID() != 0)
            {
                int index = this.m_selectionIDs.IndexOf(config.GetSelectionID());

                if (index != -1)
                {
                    return this.m_selections[index];
                }
            }

            LogicArrayList<LogicBuilding> selection = this.CreateSelection(config, timestamp);

            this.m_selectionIDs.Add(config.GetSelectionID());
            this.m_selections.Add(selection);

            return selection;
        }

        private LogicArrayList<LogicBuilding> CreateSelection(LogicSelectionConfig config, int timestamp)
        {
            LogicArrayList<LogicBuilding> selection = new LogicArrayList<LogicBuilding>();
            LogicArrayList<LogicBuildingDataOption> options = config.GetBuildingDataOptions();
            LogicArrayList<int> priorities = LogicSelectionManager.GetSortedPriorities(options);
            LogicRandom random = LogicSelectionManager.CreateRandom(this.m_level, timestamp);
            LogicArrayList<LogicGameObject> buildings = this.m_level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);

            int round = 0;

            do
            {
                if (selection.Size() >= config.GetNumBuildings())
                {
                    break;
                }

                LogicArrayList<LogicBuilding> candidates = new LogicArrayList<LogicBuilding>();

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];
                    LogicBuildingData data = building.GetBuildingData();

                    if (LogicSelectionManager.CanBeSelected(building) &&
                        (round < priorities.Size() && LogicSelectionManager.IsInOptions(options, priorities[round], data) ||
                         round == 0 && config.GetBuildingClasses().IndexOf(data.GetBuildingClass()) != -1))
                    {
                        candidates.Add(building);
                    }
                }

                LogicSelectionManager.Shuffle(candidates, random);

                for (int i = 0, count = LogicMath.Min(config.GetNumBuildings() - selection.Size(), candidates.Size()); i < count; i++)
                {
                    selection.Add(candidates[i]);
                }
            } while (++round < priorities.Size());

            return selection;
        }

        private static LogicArrayList<int> GetSortedPriorities(LogicArrayList<LogicBuildingDataOption> options)
        {
            LogicArrayList<int> priorities = new LogicArrayList<int>();

            for (int i = 0; i < options.Size(); i++)
            {
                int priority = options[i].GetPriority();

                if (priorities.IndexOf(priority) == -1)
                {
                    int index = 0;

                    while (index < priorities.Size() && priorities[index] < priority)
                    {
                        index += 1;
                    }

                    priorities.Add(index, priority);
                }
            }

            return priorities;
        }

        private static bool IsInOptions(LogicArrayList<LogicBuildingDataOption> options, int priority, LogicData data)
        {
            for (int i = 0; i < options.Size(); i++)
            {
                if (options[i].GetPriority() == priority && options[i].GetBuildings().IndexOf(data) != -1)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool CanBeSelected(LogicBuilding building)
        {
            return (!building.IsConstructing() || building.IsUpgrading()) && !building.IsLocked() && building.GetEventResourceAmount() <= 0;
        }

        public static LogicRandom CreateRandom(LogicLevel level, int timestamp)
        {
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            LogicLong id = homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() ? ((LogicClientAvatar) homeOwnerAvatar).GetId() : null;

            if (id == null)
            {
                return new LogicRandom(timestamp);
            }

            unchecked
            {
                uint seed = (uint) timestamp - 1255572915u * ((uint) id.GetHigherInt() + 198491317u * (uint) id.GetLowerInt());

                seed = (seed ^ (seed >> 8)) + 1759714724u;
                seed = 458671337u * (seed ^ (seed << 8));

                return new LogicRandom((int) (seed ^ (seed >> 8)));
            }
        }

        public static void Shuffle(LogicArrayList<LogicBuilding> buildings, LogicRandom random)
        {
            for (int i = buildings.Size(); i > 1; i--)
            {
                int index = random.Rand(i);
                LogicBuilding building = buildings[i - 1];

                buildings[i - 1] = buildings[index];
                buildings[index] = building;
            }
        }
    }
}
