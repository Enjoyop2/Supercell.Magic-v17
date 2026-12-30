using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarBonusMultiplayerTroop
	{
		private readonly LogicCharacterData m_data;
		private readonly int m_count;
		private readonly int m_minTownHallLevel;
		private readonly int m_maxTownHallLevel;

		public LogicCalendarBonusMultiplayerTroop(LogicCharacterData data, int count, int minTownHallLevel, int maxTownHallLevel)
		{
			m_data = data;
			m_count = count;
			m_minTownHallLevel = minTownHallLevel;
			m_maxTownHallLevel = maxTownHallLevel;
		}

		public LogicCharacterData GetData()
		{
			return m_data;
		}

		public int GetCount()
		{
			return m_count;
		}

		public int GetMinTownHallLevel()
		{
			return m_minTownHallLevel;
		}

		public int GetMaxTownHallLevel()
		{
			return m_maxTownHallLevel;
		}
	}
}