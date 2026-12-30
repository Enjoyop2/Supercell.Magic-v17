using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardPoolData (random_reward_pools): the boxes that are drawn before the pool fills up again.</summary>
	public class LogicRandomRewardPoolData : LogicData
	{
		private LogicRandomRewardBoxData[] m_boxes;
		private int[] ai_amounts;
		private int i_initialRarity;

		public LogicRandomRewardPoolData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardPoolData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_boxes = new LogicRandomRewardBoxData[GetArraySize("Box")];
			ai_amounts = new int[GetArraySize("Amount")];
			i_initialRarity = GetIntegerValue("InitialRarity", 0);

			for (int i = 0; i < m_boxes.Length; i++)
			{
				m_boxes[i] = LogicDataTables.GetRandomRewardBoxByName(GetValue("Box", i), null);
			}

			for (int i = 0; i < ai_amounts.Length; i++)
			{
				ai_amounts[i] = GetIntegerValue("Amount", i);
			}
		}

		public int GetBoxCount()
		{
			return m_boxes.Length;
		}

		public LogicRandomRewardBoxData GetBox(int index)
		{
			return m_boxes[index];
		}

		public int GetAmount(int index)
		{
			return ai_amounts[index];
		}

		public int GetInitialRarity()
		{
			return i_initialRarity;
		}
	}
}