using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventTask: a task with a reward that everyone can finish while the event runs.</summary>
	public class LogicCalendarEventTask : LogicCalendarEvent
	{
		private LogicTaskData m_taskData;
		private LogicTask m_task;
		private LogicData m_rewardBooster;
		private int i_rewardXP;
		private int i_rewardGems;
		private int i_rewardBoosterAmount;

		public override void Destruct()
		{
			base.Destruct();

			m_task = null;
			m_taskData = null;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_rewardXP = LogicJSONHelper.GetInt(jsonObject, "rewardXP", 0);
			i_rewardGems = LogicJSONHelper.GetInt(jsonObject, "rewardGems", 0);
			i_rewardBoosterAmount = LogicJSONHelper.GetInt(jsonObject, "rewardBoosterAmount", 0);
			m_rewardBooster = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "rewardBooster", 0));
			m_taskData = ParseTaskData(jsonObject);
			m_task = LogicTaskGenerator.CreateTaskFromData(m_taskData);
			m_task.InstanceId = GetId();

			DoFieldAssert(i_rewardXP >= 0, "rewardXP", "Reward XP cannot be less than 0");
			DoFieldAssert(i_rewardGems >= 0, "rewardGems", "Reward Gems cannot be less than 0");
			DoFieldAssert(i_rewardBoosterAmount >= 0, "rewardBoosterAmount", "Reward Booster Amount cannot be less than 0");
			DoFieldAssert(m_rewardBooster != null || i_rewardBoosterAmount == 0, "rewardBoosterAmount",
							   "Reward Booster Amount cannot be more than 0 when there isn't a booster reward");
			DoFieldAssert(m_rewardBooster == null || i_rewardBoosterAmount > 0, "rewardBoosterAmount",
							   "Reward Booster Amount must be more than 0 when there is a booster reward");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (i_rewardXP >= 1)
			{
				jsonObject.Put("rewardXP", new LogicJSONNumber(i_rewardXP));
			}

			if (i_rewardGems >= 1)
			{
				jsonObject.Put("rewardGems", new LogicJSONNumber(i_rewardGems));
			}

			if (m_rewardBooster != null && i_rewardBoosterAmount >= 1)
			{
				jsonObject.Put("rewardBoosterAmount", new LogicJSONNumber(i_rewardBoosterAmount));
				LogicJSONHelper.SetLogicData(jsonObject, "rewardBooster", m_rewardBooster);
			}

			if (GetCalendarEventType() != LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE)
			{
				jsonObject.Put("objective", new LogicJSONNumber((int)m_taskData.GetObjectiveType()));
				jsonObject.Put("progress", new LogicJSONNumber(m_taskData.GetProgressType()));
				jsonObject.Put("goal", new LogicJSONNumber(m_taskData.GetQuantity()));

				if (m_taskData.GetQuantity2() != 0)
				{
					jsonObject.Put("numberParam", new LogicJSONNumber(m_taskData.GetQuantity2()));
				}

				if (m_taskData.GetData1() != 0)
				{
					jsonObject.Put("dataParam", new LogicJSONString(LogicDataTables.GetDataById(m_taskData.GetData1()).GetName()));
				}

				if (m_taskData.GetData2() != 0)
				{
					jsonObject.Put("dataParam2", new LogicJSONString(LogicDataTables.GetDataById(m_taskData.GetData2()).GetName()));
				}
			}

			return jsonObject;
		}

		protected virtual LogicTaskData ParseTaskData(LogicJSONObject jsonObject)
		{
			LogicDynamicTaskData taskData = new LogicDynamicTaskData();

			taskData.SetType((LogicTaskObjectiveType)LogicJSONHelper.GetInt(jsonObject, "objective"));
			taskData.SetProgressType(LogicJSONHelper.GetInt(jsonObject, "progress"));
			taskData.SetQuantity(LogicJSONHelper.GetInt(jsonObject, "goal"));
			taskData.SetQuantity2(LogicJSONHelper.GetInt(jsonObject, "numberParam", 0));
			taskData.SetData1(GetDataParameter(jsonObject, "dataParam"));
			taskData.SetData2(GetDataParameter(jsonObject, "dataParam2"));

			DoFieldAssert(taskData.GetObjectiveType() != LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS, "objective",
							   "Cannot use npc challenge as an objective in normal Task, use NpcChallengeTask instead!");

			return taskData;
		}

		private LogicData GetDataParameter(LogicJSONObject jsonObject, string key)
		{
			string name = LogicJSONHelper.GetString(jsonObject, key, string.Empty, false);

			if (name.Length != 0)
			{
				LogicDataType[] types = LogicTaskData.GetAllAllowedDataParamTypes();

				for (int i = 0; i < types.Length; i++)
				{
					LogicData data = LogicDataTables.GetTable(types[i]).GetDataByName(name, null);

					if (data != null)
					{
						return data;
					}
				}

				RaiseFieldError(key, name + " is not a valid value");
			}

			return null;
		}

		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
			{
				((LogicClientAvatar)homeOwnerAvatar).SetTaskEventProgress(this, 0);
			}
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_TASK;
		}

		public LogicTaskData GetTaskData()
		{
			return m_taskData;
		}

		public LogicTask GetTask()
		{
			return m_task;
		}

		public int GetRewardXP()
		{
			return i_rewardXP;
		}

		public int GetRewardGems()
		{
			return i_rewardGems;
		}

		public int GetRewardBoosterAmount()
		{
			return i_rewardBoosterAmount;
		}

		public LogicData GetRewardBooster()
		{
			return m_rewardBooster;
		}
	}
}