using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventSeasonalDefense: the time of one season of the seasonal defense platform.</summary>
	public class LogicCalendarEventSeasonalDefense : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 49;

		private LogicSeasonalDefenseConf m_config;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LogicJSONObject configObject = jsonObject.GetJSONObject("config");

			m_config = null;

			if (configObject != null)
			{
				m_config = new LogicSeasonalDefenseConf();
				m_config.Load(configObject);
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (m_config != null)
			{
				jsonObject.Put("config", m_config.Save());
			}

			return jsonObject;
		}

		public override bool IsNeededForReplay()
		{
			return true;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventSeasonalDefense.EVENT_TYPE;
		}

		public LogicSeasonalDefenseConf GetConfig()
		{
			return m_config;
		}

		public bool IsActiveForPlayer(int timestamp, int townHallLevel)
		{
			// v17.360.13 LogicCalendarEventSeasonalDefense::isActiveForPlayer (0x1007D3924)
			return m_config != null && m_config.GetMinTH() <= townHallLevel && GetStartTime() <= timestamp && GetEndTime() >= timestamp;
		}
	}
}