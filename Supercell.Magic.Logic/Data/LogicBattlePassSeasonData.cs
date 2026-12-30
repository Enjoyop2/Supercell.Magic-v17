using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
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

			int count = GetArraySize("Tasks");
			int townHallUnlock = GetIntegerValue("TownHallUnlock", 0);

			m_season = new LogicBattlePassSeason();
			m_season.Type = LogicBattlePassSeason.TYPE_STARTER_PASS;
			m_season.Id = GetGlobalID();
			m_season.SeasonValue140 = 0;
			m_season.SeasonValue144 = 0;
			m_season.MinimumTownHall = townHallUnlock;
			m_season.MaximumTownHall = GetIntegerValue("TownHallUnlock", count - 1);
			m_season.SeasonFlag200 = GetBooleanValue("ResourceScalingEnabled", 0);

			LogicDataTable taskTable = LogicDataTables.GetTable(LogicDataType.STARTER_PASS_TASK);
			LogicArrayList<LogicData> taskSet = new LogicArrayList<LogicData>();

			for (int i = 0; i < count; i++)
			{
				int previousTownHallUnlock = townHallUnlock;
				townHallUnlock = GetIntegerValue("TownHallUnlock", i);

				if (townHallUnlock > previousTownHallUnlock)
				{
					m_season.AddTaskSet(taskSet);
					taskSet = new LogicArrayList<LogicData>();
				}

				LogicTaskData task = (LogicTaskData)taskTable.GetDataByName(GetValue("Tasks", i), this);
				string prequisite = GetValue("Prerequisite", i);

				taskSet.Add(task);

				if (prequisite.Length != 0)
				{
					m_season.AddPrequisite(task, (LogicTaskData)taskTable.GetDataByName(prequisite, this));
				}
			}

			m_season.AddTaskSet(taskSet);
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			int count = GetArraySize("TierScores");

			for (int i = 0; i < count; i++)
			{
				string rewardType = GetValue("RewardType", i);
				LogicData reward = rewardType.Length != 0 ? GetRewardByName(rewardType) : null;

				m_season.AddRewardTier(GetIntegerValue("TierScores", i), new LogicDataSlot(reward, GetIntegerValue("RewardAmount", i)), null);
			}
		}

		private LogicData GetRewardByName(string name)
		{
			LogicData reward = (LogicData)LogicDataTables.GetResourceByName(name, null) ?? LogicDataTables.GetBoosterByName(name, null);

			if (reward == null)
			{
				Debugger.Warning(name + " is not a known resource or a booster.");
			}

			return reward;
		}

		public LogicBattlePassSeason GetSeason()
		{
			return m_season;
		}
	}
}