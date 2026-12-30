using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarBonusMultiplayerTroop
	{
		private readonly int
			m_count,
			m_minTownHallLevel,
			m_maxTownHallLevel;

		private readonly LogicCharacterData m_data;

		public LogicCalendarBonusMultiplayerTroop(LogicCharacterData data, int count, int minTownHallLevel, int maxTownHallLevel)
		{
			m_data = data;
			m_count = count;
			m_minTownHallLevel = minTownHallLevel;
			m_maxTownHallLevel = maxTownHallLevel;
		}

		public LogicCharacterData GetData() =>
			m_data;

		public int GetCount() =>
			m_count;

		public int GetMinTownHallLevel() =>
			m_minTownHallLevel;

		public int GetMaxTownHallLevel() =>
			m_maxTownHallLevel;
	}
}