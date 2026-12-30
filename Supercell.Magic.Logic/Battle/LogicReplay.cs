using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Command;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Battle
{
	public class LogicReplay
	{
		private readonly LogicLevel m_level;
		private readonly LogicBattleModifierData m_battleModifierData;
		private LogicJSONObject m_replayObject;
		private LogicJSONNumber m_endTickNumber;

		public LogicReplay(LogicLevel level, LogicBattleModifierData battleModifierData)
		{
			m_level = level;
			m_battleModifierData = battleModifierData;
			m_replayObject = new LogicJSONObject();
			StartRecord();
		}

		public void Destruct()
		{
			m_replayObject = null;
			m_endTickNumber = null;
		}

		public void StartRecord()
		{
			m_replayObject = new LogicJSONObject();
			m_endTickNumber = new LogicJSONNumber();

			LogicJSONObject levelObject = new LogicJSONObject();
			LogicJSONObject visitorObject = new LogicJSONObject();
			LogicJSONObject homeOwnerAvatarObject = new LogicJSONObject();

			if (m_level.GetValue1296() != null)
			{
				m_level.SaveClanCapitalToJSON(levelObject, -1);
			}
			else
			{
				m_level.SaveToJSON(levelObject);
			}

			if (m_level.RecordNpcReplay())
			{
				LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar()).SaveToReplay((LogicClientAvatar)m_level.GetVisitorAvatar(), m_level.GetHomeOwnerAvatar(),
																								visitorObject, homeOwnerAvatarObject, levelObject);
			}
			else
			{
				m_level.GetVisitorAvatar().SaveToReplay(visitorObject);
				m_level.GetHomeOwnerAvatar().SaveToReplay(homeOwnerAvatarObject);
			}

			m_replayObject.Put("level", levelObject);
			m_replayObject.Put("attacker", visitorObject);
			m_replayObject.Put("defender", homeOwnerAvatarObject);
			m_replayObject.Put("end_tick", m_endTickNumber);
			m_replayObject.Put("timestamp", new LogicJSONNumber(m_level.GetGameMode().GetStartTime()));

			if (m_battleModifierData != null)
			{
				m_replayObject.Put("battleModifier", new LogicJSONNumber(m_battleModifierData.GetGlobalID()));
			}

			m_replayObject.Put("cmd", new LogicJSONArray());
			m_replayObject.Put("calendar", LogicCalendar.CreateJsonObject(m_level.GetCalendar().GetActiveCalendarEventsForReplay()));

			if (m_level.GetGameMode().GetConfiguration().GetJson() != null)
			{
				m_replayObject.Put("globals", m_level.GetGameMode().GetConfiguration().GetJson());
			}
		}

		public void SubTick()
		{
			m_endTickNumber.SetIntValue(m_level.GetLogicTime().GetTick() + 1);
		}

		public void RecordCommand(LogicCommand command)
		{
			LogicJSONArray commandArray = m_replayObject.GetJSONArray("cmd");
			LogicJSONObject commandObject = new LogicJSONObject();
			LogicCommandManager.SaveCommandToJSON(commandObject, command);

			commandArray.Add(commandObject);
		}

		public LogicJSONObject GetJson()
		{
			return m_replayObject;
		}
	}
}