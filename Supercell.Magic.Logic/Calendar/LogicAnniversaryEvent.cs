using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicAnniversaryEvent: maps of old town halls that open day by day, with rewards for their stars.</summary>
	public class LogicAnniversaryEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 26;

		private bool b_availableInVillage;
		private bool b_availableInBuilderBase;

		private readonly LogicArrayList<LogicNpcData> m_levels = new LogicArrayList<LogicNpcData>();
		private readonly LogicArrayList<int> m_levelUnlockTimes = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_rewardStars = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicData> m_rewardTypes = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<int> m_rewardQuantities = new LogicArrayList<int>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			b_availableInVillage = LogicJSONHelper.GetBool(jsonObject, "availableInVillage");
			b_availableInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "availableInBuilderBase");

			LogicJSONArray levelArray = jsonObject.GetJSONArray("levels");

			for (int i = 0; levelArray != null && i < levelArray.Size(); i++)
			{
				LogicJSONObject levelObject = levelArray.GetJSONObject(i);

				m_levels.Add((LogicNpcData)LogicJSONHelper.GetLogicData(levelObject, "level"));
				m_levelUnlockTimes.Add(LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(levelObject, "availableFrom"), false));
			}

			LogicJSONArray rewardArray = jsonObject.GetJSONArray("rewards");

			for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
			{
				LogicJSONObject rewardObject = rewardArray.GetJSONObject(i);

				m_rewardStars.Add(LogicJSONHelper.GetInt(rewardObject, "stars"));
				m_rewardTypes.Add(LogicJSONHelper.GetLogicData(rewardObject, "type"));
				m_rewardQuantities.Add(LogicJSONHelper.GetInt(rewardObject, "quantity"));
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("availableInVillage", new LogicJSONBoolean(b_availableInVillage));
			jsonObject.Put("availableInBuilderBase", new LogicJSONBoolean(b_availableInBuilderBase));

			LogicJSONArray levelArray = new LogicJSONArray(m_levels.Size());

			for (int i = 0; i < m_levels.Size(); i++)
			{
				LogicJSONObject levelObject = new LogicJSONObject();

				LogicJSONHelper.SetLogicData(levelObject, "level", m_levels[i]);
				levelObject.Put("availableFrom", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_levelUnlockTimes[i])));
				levelArray.Add(levelObject);
			}

			jsonObject.Put("levels", levelArray);

			LogicJSONArray rewardArray = new LogicJSONArray(m_rewardTypes.Size());

			for (int i = 0; i < m_rewardTypes.Size(); i++)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();

				rewardObject.Put("stars", new LogicJSONNumber(m_rewardStars[i]));
				LogicJSONHelper.SetLogicData(rewardObject, "type", m_rewardTypes[i]);
				rewardObject.Put("quantity", new LogicJSONNumber(m_rewardQuantities[i]));
				rewardArray.Add(rewardObject);
			}

			jsonObject.Put("rewards", rewardArray);
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicAnniversaryEvent.EVENT_TYPE;
		}

		/// <summary>The event starts with its maps empty.</summary>
		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
			{
				for (int i = 0; i < m_levels.Size(); i++)
				{
					((LogicClientAvatar)homeOwnerAvatar).ResetNpcTaskData(m_levels[i]);
				}
			}

			level?.ClearClaimedAnniversaryRewards();
		}

		public LogicArrayList<LogicNpcData> GetLevels() => m_levels;

		public LogicArrayList<LogicData> GetRewardTypes()
		{
			return m_rewardTypes;
		}

		public LogicArrayList<int> GetRewardQuantities()
		{
			return m_rewardQuantities;
		}

		public bool HasPlayableLevel(int timestamp)
		{
			return m_levels.Size() > 0 && m_levelUnlockTimes[0] <= timestamp;
		}

		public bool IsLevelTimeRequirementMet(LogicNpcData level, int timestamp)
		{
			int index = m_levels.IndexOf(level);
			return index != -1 && m_levelUnlockTimes[index] <= timestamp;
		}

		/// <summary>Each map needs a star on the one before.</summary>
		public bool IsLevelPriorRequirementMet(LogicNpcData level, LogicClientAvatar avatar)
		{
			int index = m_levels.IndexOf(level);
			return index != -1 && (index == 0 || avatar.GetNpcStars(m_levels[index - 1]) > 0);
		}

		public int GetLevelUnlockTime(LogicNpcData level)
		{
			int index = m_levels.IndexOf(level);
			return index != -1 ? m_levelUnlockTimes[index] : -1;
		}

		public int GetTotalStars(LogicClientAvatar avatar)
		{
			int stars = 0;

			for (int i = 0; i < m_levels.Size(); i++)
			{
				stars += avatar.GetNpcStars(m_levels[i]);
			}

			return stars;
		}

		public bool CanClaimReward(int rewardIndex, LogicClientAvatar avatar)
		{
			return GetTotalStars(avatar) >= m_rewardStars[rewardIndex];
		}

		public bool HasClaimedReward(int rewardIndex, LogicLevel level)
		{
			return level.GetClaimedAnniversaryRewards().IndexOf(rewardIndex) != -1;
		}
	}
}