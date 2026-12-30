using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardBoxData (random_reward_boxes): the rewards and nested boxes that a treasure box can hold.</summary>
	public class LogicRandomRewardBoxData : LogicData
	{
		private LogicRandomRewardData[] m_rewards;
		private LogicRandomRewardBoxData[] m_rewardBoxes;
		private int[] ai_weights;
		private int i_boxRarity;

		public LogicRandomRewardBoxData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardBoxData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_rewards = new LogicRandomRewardData[GetArraySize("Reward")];
			m_rewardBoxes = new LogicRandomRewardBoxData[GetArraySize("RewardBox")];
			ai_weights = new int[GetArraySize("Weight")];
			i_boxRarity = GetIntegerValue("BoxRarity", 0);

			for (int i = 0; i < m_rewards.Length; i++)
			{
				m_rewards[i] = LogicDataTables.GetRandomRewardByName(GetValue("Reward", i), null);
			}

			for (int i = 0; i < m_rewardBoxes.Length; i++)
			{
				m_rewardBoxes[i] = LogicDataTables.GetRandomRewardBoxByName(GetValue("RewardBox", i), null);
			}

			for (int i = 0; i < ai_weights.Length; i++)
			{
				ai_weights[i] = GetIntegerValue("Weight", i);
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
			return ai_weights[index];
		}

		public int GetBoxRarity()
		{
			return i_boxRarity;
		}
	}
}