using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventTaskNpcChallenge: win the stars of a map that comes with the event.</summary>
	public class LogicCalendarEventTaskNpcChallenge : LogicCalendarEventTask
	{
		private LogicCalendarInlineFile m_challengeData;
		private LogicCalendarInlineFile m_levelJSON;
		private LogicNpcData m_eventSlot;
		private int m_villageType;

		public override void Destruct()
		{
			base.Destruct();

			m_challengeData = null;
			m_levelJSON = null;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LogicJSONObject challengeDataObject = jsonObject.GetJSONObject("challengeData");

			if (challengeDataObject != null)
			{
				m_challengeData = new LogicCalendarInlineFile(challengeDataObject);
			}

			LogicJSONObject levelObject = jsonObject.GetJSONObject("levelJSON");

			if (levelObject != null)
			{
				m_levelJSON = new LogicCalendarInlineFile(levelObject);
			}

			m_villageType = LogicJSONHelper.GetInt(jsonObject, "villageType", 0);
			m_eventSlot = (LogicNpcData)LogicJSONHelper.GetDataFromObject(jsonObject, "eventSlot", LogicDataType.NPC, null);

			if (m_eventSlot == null)
			{
				RaiseFieldError("eventSlot", "Missing event slot");
			}
			else if (m_eventSlot.GetNpcType() != 4)
			{
				RaiseFieldError("eventSlot", "Invalid event slot: " + m_eventSlot.GetName());
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (m_challengeData != null)
			{
				jsonObject.Put("challengeData", m_challengeData.Save());
			}

			if (m_levelJSON != null)
			{
				jsonObject.Put("levelJSON", m_levelJSON.Save());
			}

			if (m_villageType != 0)
			{
				jsonObject.Put("villageType", new LogicJSONNumber(m_villageType));
			}

			if (m_eventSlot != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "eventSlot", m_eventSlot);
			}

			return jsonObject;
		}

		protected override LogicTaskData ParseTaskData(LogicJSONObject jsonObject)
		{
			LogicDynamicTaskData taskData = new LogicDynamicTaskData();

			taskData.SetType(LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS);
			taskData.SetProgressType(2);
			taskData.SetQuantity(3);

			return taskData;
		}

		/// <summary>A new challenge clears the map of its slot. The last letter of the map is the number of the slot.</summary>
		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && m_eventSlot != null)
			{
				string name = m_eventSlot.GetName();
				int slot = LogicStringUtil.ConvertToInt(name.Substring(name.Length - 1)) - 1;

				if (level.GetLastEventIdStore().GetLastNpcChallengeEventId(slot) != GetId())
				{
					((LogicClientAvatar)homeOwnerAvatar).ResetNpcTaskData(m_eventSlot);
					level.GetLastEventIdStore().SetLastNpcChallengeEventId(slot, GetId());
				}
			}
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE;
		}

		public LogicNpcData GetEventSlot()
		{
			return m_eventSlot;
		}

		public LogicCalendarInlineFile GetChallengeData()
		{
			return m_challengeData;
		}

		public LogicCalendarInlineFile GetLevelJSON()
		{
			return m_levelJSON;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}
	}
}