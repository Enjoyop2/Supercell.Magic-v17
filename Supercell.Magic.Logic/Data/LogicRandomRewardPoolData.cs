using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardPoolData (random_reward_pools): the boxes that are drawn before the pool fills up again.</summary>
	public class LogicRandomRewardPoolData : LogicData
	{
		private LogicRandomRewardBoxData[] m_boxes;
		private int[] m_amounts;
		private int m_initialRarity;

		public LogicRandomRewardPoolData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardPoolData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_boxes = new LogicRandomRewardBoxData[GetArraySize("Box")];
			m_amounts = new int[GetArraySize("Amount")];
			m_initialRarity = GetIntegerValue("InitialRarity", 0);

			for (int i = 0; i < m_boxes.Length; i++)
			{
				m_boxes[i] = LogicDataTables.GetRandomRewardBoxByName(GetValue("Box", i), null);
			}

			for (int i = 0; i < m_amounts.Length; i++)
			{
				m_amounts[i] = GetIntegerValue("Amount", i);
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
			return m_amounts[index];
		}

		public int GetInitialRarity()
		{
			return m_initialRarity;
		}
	}
}