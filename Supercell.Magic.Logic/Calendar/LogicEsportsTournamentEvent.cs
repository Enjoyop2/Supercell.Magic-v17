using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicEsportsTournamentEvent: a tournament with wars that have their own size and times.</summary>
	public class LogicEsportsTournamentEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 24;

		private int i_warSize;
		private int i_preparationLengthMinutes;
		private int i_warLengthMinutes;
		private int i_numAttacks;
		private LogicData m_minParticipatingLeague;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_warSize = LogicJSONHelper.GetInt(jsonObject, "warSize", 0);
			i_preparationLengthMinutes = LogicJSONHelper.GetInt(jsonObject, "preparationLengthMinutes", 0);
			i_warLengthMinutes = LogicJSONHelper.GetInt(jsonObject, "warLengthMinutes", 0);
			i_numAttacks = LogicJSONHelper.GetInt(jsonObject, "numAttacks", 0);
			m_minParticipatingLeague = LogicJSONHelper.GetLogicData(jsonObject, "minParticipatingLeague");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("warSize", new LogicJSONNumber(i_warSize));
			jsonObject.Put("preparationLengthMinutes", new LogicJSONNumber(i_preparationLengthMinutes));
			jsonObject.Put("warLengthMinutes", new LogicJSONNumber(i_warLengthMinutes));
			jsonObject.Put("numAttacks", new LogicJSONNumber(i_numAttacks));

			if (m_minParticipatingLeague != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "minParticipatingLeague", m_minParticipatingLeague);
			}

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicEsportsTournamentEvent.EVENT_TYPE;
		}

		public override bool SupportsVisibleTime()
		{
			return GetSCFile() != null && GetImageFile() != null;
		}

		public int GetWarSize()
		{
			return i_warSize;
		}
	}
}