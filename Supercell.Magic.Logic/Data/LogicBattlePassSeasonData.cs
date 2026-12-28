namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicBattlePassSeasonData: a season without end that comes with the game, such as the starter pass.</summary>
    public class LogicBattlePassSeasonData : LogicData
    {
        private LogicBattlePassSeason m_season;

        public LogicBattlePassSeasonData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBattlePassSeasonData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            int count = this.GetArraySize("Tasks");
            int townHallUnlock = this.GetIntegerValue("TownHallUnlock", 0);

            this.m_season = new LogicBattlePassSeason();
            this.m_season.Type = LogicBattlePassSeason.TYPE_STARTER_PASS;
            this.m_season.Id = this.GetGlobalID();
            this.m_season.SeasonValue140 = 0;
            this.m_season.SeasonValue144 = 0;
            this.m_season.MinimumTownHall = townHallUnlock;
            this.m_season.MaximumTownHall = this.GetIntegerValue("TownHallUnlock", count - 1);
            this.m_season.SeasonFlag200 = this.GetBooleanValue("ResourceScalingEnabled", 0);

            LogicDataTable taskTable = LogicDataTables.GetTable(LogicDataType.STARTER_PASS_TASK);
            LogicArrayList<LogicData> taskSet = new LogicArrayList<LogicData>();

            for (int i = 0; i < count; i++)
            {
                int previousTownHallUnlock = townHallUnlock;
                townHallUnlock = this.GetIntegerValue("TownHallUnlock", i);

                if (townHallUnlock > previousTownHallUnlock)
                {
                    this.m_season.AddTaskSet(taskSet);
                    taskSet = new LogicArrayList<LogicData>();
                }

                LogicTaskData task = (LogicTaskData) taskTable.GetDataByName(this.GetValue("Tasks", i), this);
                string prequisite = this.GetValue("Prerequisite", i);

                taskSet.Add(task);

                if (prequisite.Length != 0)
                {
                    this.m_season.AddPrequisite(task, (LogicTaskData) taskTable.GetDataByName(prequisite, this));
                }
            }

            this.m_season.AddTaskSet(taskSet);
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            int count = this.GetArraySize("TierScores");

            for (int i = 0; i < count; i++)
            {
                string rewardType = this.GetValue("RewardType", i);
                LogicData reward = rewardType.Length != 0 ? this.GetRewardByName(rewardType) : null;

                this.m_season.AddRewardTier(this.GetIntegerValue("TierScores", i), new LogicDataSlot(reward, this.GetIntegerValue("RewardAmount", i)), null);
            }
        }

        private LogicData GetRewardByName(string name)
        {
            LogicData reward = (LogicData) LogicDataTables.GetResourceByName(name, null) ?? LogicDataTables.GetBoosterByName(name, null);

            if (reward == null)
            {
                Debugger.Warning(name + " is not a known resource or a booster.");
            }

            return reward;
        }

        public LogicBattlePassSeason GetSeason()
        {
            return this.m_season;
        }
    }
}
