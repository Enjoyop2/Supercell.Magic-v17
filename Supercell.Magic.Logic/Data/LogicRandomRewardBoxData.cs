using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardBoxData (random_reward_boxes): the rewards and nested boxes that a treasure box can hold.</summary>
	public class LogicRandomRewardBoxData : LogicData
	{
		private LogicRandomRewardData[] m_rewards;
		private LogicRandomRewardBoxData[] m_rewardBoxes;
		private int[] m_weights;
		private int m_boxRarity;

		public LogicRandomRewardBoxData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardBoxData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_rewards = new LogicRandomRewardData[GetArraySize("Reward")];
			m_rewardBoxes = new LogicRandomRewardBoxData[GetArraySize("RewardBox")];
			m_weights = new int[GetArraySize("Weight")];
			m_boxRarity = GetIntegerValue("BoxRarity", 0);

			for (int i = 0; i < m_rewards.Length; i++)
			{
				m_rewards[i] = LogicDataTables.GetRandomRewardByName(GetValue("Reward", i), null);
			}

			for (int i = 0; i < m_rewardBoxes.Length; i++)
			{
				m_rewardBoxes[i] = LogicDataTables.GetRandomRewardBoxByName(GetValue("RewardBox", i), null);
			}

			for (int i = 0; i < m_weights.Length; i++)
			{
				m_weights[i] = GetIntegerValue("Weight", i);
			}
		}

		public int GetRewardCount()
		{
			return m_rewards.Length;
		}

		public LogicRandomRewardData GetReward(int index)
		{
			return m_rewards[index];
		}

		public int GetRewardBoxCount()
		{
			return m_rewardBoxes.Length;
		}

		public LogicRandomRewardBoxData GetRewardBox(int index)
		{
			return m_rewardBoxes[index];
		}

		public int GetWeight(int index)
		{
			return m_weights[index];
		}

		public int GetBoxRarity()
		{
			return m_boxRarity;
		}
	}
}