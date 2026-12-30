using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicHintData : LogicData
	{
		private int m_townHallLevelMin;
		private int m_townHallLevelMax;
		private int m_villageType;

		private bool m_hiddenYoungPlayer;

		private string m_iOSTID;

		public LogicHintData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHintData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_townHallLevelMin = GetIntegerValue("TownHallLevelMin", 0) - 1;
			m_townHallLevelMax = LogicMath.Max(GetIntegerValue("TownHallLevelMax", 0) - 1, m_townHallLevelMin);
			m_iOSTID = GetValue("iOSTID", 0);
			m_villageType = GetIntegerValue("VillageType", 0);
			m_hiddenYoungPlayer = GetBooleanValue("HiddenYoungPlayer", 0);
		}

		public bool IsTownHallLevelOk(int townHallLevel, int townHallVillage2Level, int villageType)
		{
			int level = villageType == 1 ? townHallVillage2Level : townHallLevel;

			return level >= m_townHallLevelMin &&
				   level <= m_townHallLevelMax &&
				   (m_villageType == -1 || m_villageType == villageType);
		}

		public override string GetTID()
		{
			string tid = base.GetTID();
			return string.IsNullOrEmpty(tid) ? m_iOSTID : tid;
		}

		public bool IsHiddenYoungPlayer()
		{
			return m_hiddenYoungPlayer;
		}
	}
}