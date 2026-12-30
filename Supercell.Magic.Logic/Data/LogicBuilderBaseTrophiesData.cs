using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicBuilderBaseTrophiesData : LogicData
	{
		private readonly LogicArrayList<int> m_baseStar = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_dPctPerTrophyStar = new LogicArrayList<int>();

		public LogicBuilderBaseTrophiesData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();
			CreateReferencesCustom();
		}

		// LogicBuilderBaseTrophiesData::createReferencesCustom (0x1009CE520).
		private void CreateReferencesCustom()
		{
			m_baseStar.Clear();
			m_dPctPerTrophyStar.Clear();

			for (int i = 0; m_row.GetColumnIndexByName("BaseStar" + i) != -1; i++)
			{
				m_baseStar.Add(GetIntegerValue("BaseStar" + i, 0));
				m_dPctPerTrophyStar.Add(GetIntegerValue("DPctPerTrophyStar" + i, 0));
			}
		}

		// LogicBuilderBaseTrophiesData::getTrophyDelta (0x1009CE494).
		public int GetTrophyDelta(int stars, int destructionPercentage)
		{
			int index = LogicMath.Clamp(stars, 0, m_baseStar.Size() - 1);
			int percentage = destructionPercentage % 100;

			if (index == 1 || index == 4)
				percentage--;
			else if (index == 2 || index == 5)
				percentage -= 50;

			return m_baseStar[index] + percentage / m_dPctPerTrophyStar[index];
		}
	}
}