namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicUpgradeBuildingWithUpgradeTasksCommand (0x100951154): finished tasks pay for the next level of a building.</summary>
    public sealed class LogicUpgradeBuildingWithUpgradeTasksCommand : LogicCommand
    {
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            this.m_gameObjectId = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_gameObjectId);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_BUILDING_WITH_UPGRADE_TASKS;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -2;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (!building.GetBuildingData().HasUpgradeTasks())
            {
                return -3;
            }

            if (!level.HasFreeWorkers(this, -1))
            {
                return 0;
            }

            return LogicUpgradeBuildingWithUpgradeTasksCommand.UpgradeBuildingWithTasks(building, level.GetUpgradeTaskManager().GetTaskInfo(building));
        }

        /// <summary>One level per command, even when the tasks of several levels are finished.</summary>
        private static int UpgradeBuildingWithTasks(LogicBuilding building, LogicUpgradeTaskInfo taskInfo)
        {
            if (taskInfo == null)
            {
                return -10;
            }

            if (building.IsConstructing())
            {
                return -12;
            }

            if (LogicUpgradeBuildingWithUpgradeTasksCommand.GetUpgradeLevelFromTasks(building.GetBuildingData(), taskInfo) <= building.GetUpgradeLevel())
            {
                return -11;
            }

            building.StartUpgrading(true, false);

            if (building.IsConstructing())
            {
                building.FinishConstruction(false, true);
            }

            return 0;
        }

        /// <summary>The highest level whose tasks, and those of all levels before it, are finished.</summary>
        private static int GetUpgradeLevelFromTasks(LogicBuildingData data, LogicUpgradeTaskInfo taskInfo)
        {
            int maxUpgradeLevel = LogicMath.Max(data.GetUpgradeLevelCount() - 1, 0);
            int completedTaskCount = taskInfo.GetConsecutiveCompletedTaskCount();

            for (int i = 1; i <= maxUpgradeLevel; i++)
            {
                if (completedTaskCount < data.GetRequiredTasksForLevel(i))
                {
                    return i - 1;
                }
            }

            return maxUpgradeLevel;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }
    }
}
