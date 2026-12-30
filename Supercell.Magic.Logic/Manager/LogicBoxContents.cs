using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicBoxContents: what a treasure box can give to one player.</summary>
	public class LogicBoxContents
	{
		private readonly LogicArrayList<int> m_weights = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_minAmounts = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_maxAmounts = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicData> m_datas = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<LogicBoxContents> m_boxes = new LogicArrayList<LogicBoxContents>();

		/// <param name="box">The contents when the entry is another box, else null.</param>
		public void Add(LogicData data, int weight, int minAmount, int maxAmount, LogicBoxContents box)
		{
			m_datas.Add(data);
			m_weights.Add(weight);
			m_minAmounts.Add(minAmount);
			m_maxAmounts.Add(maxAmount);
			m_boxes.Add(box);
		}

		public int GetTotalWeight()
		{
			int totalWeight = 0;

			for (int i = 0; i < m_weights.Size(); i++)
			{
				totalWeight += m_weights[i];
			}

			return totalWeight;
		}

		/// <returns>The entry in which a number below the total weight falls, or -1.</returns>
		public int GetIndexByWeight(int value)
		{
			for (int i = 0; i < m_weights.Size(); i++)
			{
				value -= m_weights[i];

				if (value < 0)
				{
					return i;
				}
			}

			return -1;
		}

		public int GetMinAmount(int index)
		{
			return m_minAmounts[index];
		}

		public int GetMaxAmount(int index)
		{
			return m_maxAmounts[index];
		}

		public LogicData GetData(int index)
		{
			return m_datas[index];
		}

		public LogicBoxContents GetBox(int index)
		{
			return m_boxes[index];
		}
	}
}